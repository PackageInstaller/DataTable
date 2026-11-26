using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Azur.Core.Generic;

public class Vector2Converter : JsonConverter<Vector2>
{
	public override void WriteJson(JsonWriter writer, Vector2 value, JsonSerializer serializer)
	{
		writer.WriteValue($"{value.x},{value.y}");
	}

	public override Vector2 ReadJson(JsonReader reader, Type objectType, Vector2 existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		if (reader.TokenType != JsonToken.String)
		{
			return default;
		}
		string text = reader.Value.ToString();
		ReadOnlySpan<char> readOnlySpan = text;
		float result = 0f;
		float result2 = 0f;
		int num = text.IndexOf(',');
		if (num < 0)
		{
			float.TryParse(text, out result);
			return new Vector2(result, result2);
		}
		float.TryParse(readOnlySpan.Slice(num + 1), out result2);
		return new Vector2(result, result2);
	}
}
