using System;
using CSnap.Math;
using Newtonsoft.Json;

namespace JsonExtension;

public class Int2JsonConverter : JsonConverter<int2>
{
	public override void WriteJson(JsonWriter writer, int2 value, JsonSerializer serializer)
	{
		writer.WriteStartObject();
		writer.WritePropertyName("x");
		writer.WriteValue(value.x);
		writer.WritePropertyName("y");
		writer.WriteValue(value.y);
		writer.WriteEndObject();
	}

	public override int2 ReadJson(JsonReader reader, Type objectType, int2 existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		int x = 0;
		int y = 0;
		while (reader.Read())
		{
			if (reader.TokenType == JsonToken.PropertyName)
			{
				string text = (string)reader.Value;
				if (!reader.Read())
				{
					continue;
				}
				if (!(text == "x"))
				{
					if (text == "y")
					{
						y = Convert.ToInt32(reader.Value);
					}
				}
				else
				{
					x = Convert.ToInt32(reader.Value);
				}
			}
			else if (reader.TokenType == JsonToken.EndObject)
			{
				break;
			}
		}
		return new int2(x, y);
	}
}
