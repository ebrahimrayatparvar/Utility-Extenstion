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

}
