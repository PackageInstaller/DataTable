using System;
using CSnap.Math;
using Newtonsoft.Json;

namespace JsonExtension;

public class Float3JsonConverter : JsonConverter<float3>
{
	public override void WriteJson(JsonWriter writer, float3 value, JsonSerializer serializer)
	{
		writer.WriteStartObject();
		writer.WritePropertyName("x");
		writer.WriteValue(value.x);
		writer.WritePropertyName("y");
		writer.WriteValue(value.y);
		writer.WritePropertyName("z");
		writer.WriteValue(value.z);
		writer.WriteEndObject();
	}

	public override float3 ReadJson(JsonReader reader, Type objectType, float3 existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		float x = 0f;
		float y = 0f;
		float z = 0f;
		while (reader.Read())
		{
			if (reader.TokenType == JsonToken.PropertyName)
			{
				string text = (string)reader.Value;
				if (reader.Read())
				{
					switch (text)
					{
					case "x":
						x = Convert.ToSingle(reader.Value);
						break;
					case "y":
						y = Convert.ToSingle(reader.Value);
						break;
					case "z":
						z = Convert.ToSingle(reader.Value);
						break;
					}
				}
			}
			else if (reader.TokenType == JsonToken.EndObject)
			{
				break;
			}
		}
		return new float3(x, y, z);
	}
}
