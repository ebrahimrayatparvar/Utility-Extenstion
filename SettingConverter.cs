using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace PayeshReader.Applications.Common
{
    public class SettingConverter<T> : JsonConverter<T> where T : IEnumerable<int>
    {
        public override void WriteJson(JsonWriter writer, T value, JsonSerializer serializer)
        {
            writer.WriteStartArray();
            foreach (var item in value)
            {
                writer.WriteValue(item);
            }
            writer.WriteEndArray();
        }

        public override T ReadJson(JsonReader reader, Type objectType, T existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType != JsonToken.StartArray)
                throw new JsonSerializationException("Expected StartArray token");

            var values = new List<int>();

            while (reader.Read())
            {
                if (reader.TokenType == JsonToken.EndArray)
                    break;

                if (reader.TokenType == JsonToken.Integer)
                {
                    values.Add(Convert.ToInt32(reader.Value));
                }
            }

            var obj = Activator.CreateInstance<T>();

            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                 .OrderBy(p => p.MetadataToken)  
                                 .Where(p => p.CanWrite && p.PropertyType == typeof(int))
                                 .ToList();

            int count = Math.Min(values.Count, props.Count);

            for (int i = 0; i < count; i++)
            {
                props[i].SetValue(obj, values[i]);
            }

            return obj;
        }

    }






//////////////////////////////
/// استفاده از کلاس بالا در برنامه ها
/////////////////////////////

    public class AnalogInput16BitModelApplication
{
    public int Number { get; set; }
    public string Type { get; set; }

    [JsonProperty("Chanal")]
    public string VirtualChanel { get; set; }

    [JsonProperty("Name")]
    public string ChanelName { get; set; }
    public string ChanelType { get; set; }
    public SettingAnalogInput16Bit Setting { get; set; }
    public string ColibX { get; set; }
    public string ColibY { get; set; }
}

[JsonConverter(typeof(SettingConverter<SettingAnalogInput16Bit>))]
public class SettingAnalogInput16Bit : IEnumerable<int>
{
    public int SelectorANP { get; set; }
    public int ANP { get; set; }
    public int ANN { get; set; }
    public int VRef { get; set; }
    public int NumberSample { get; set; }
    public int LED { get; set; }

    public IEnumerator<int> GetEnumerator()
    {
        yield return SelectorANP;
        yield return ANP;
        yield return ANN;
        yield return VRef;
        yield return NumberSample;
        yield return LED;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

}
