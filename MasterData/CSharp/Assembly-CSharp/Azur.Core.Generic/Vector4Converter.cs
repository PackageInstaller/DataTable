using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Azur.Core.Generic;

public class Vector4Converter : JsonConverter<Vector4>
{
	public override void WriteJson(JsonWriter writer, Vector4 value, JsonSerializer serializer)
	{
		writer.WriteValue($"{value.x},{value.y},{value.z},{value.w}");
	}

	public override Vector4 ReadJson(JsonReader reader, Type objectType, Vector4 existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		if (reader.TokenType != JsonToken.String)
		{
			return default;
		}
		string text = reader.Value.ToString();
		ReadOnlySpan<char> readOnlySpan = text;
		float result = 0f;
		float result2 = 0f;
		float result3 = 0f;
		float result4 = 0f;
		int num = text.IndexOf(',');
		if (num < 0)
		{
			float.TryParse(text, out result);
			return new Vector4(result, result2, result3);
		}
		float.TryParse(readOnlySpan.Slice(0, num), out result);
		int num2 = text.IndexOf(',', num + 1);
		if (num2 < 0)
		{
			float.TryParse(readOnlySpan.Slice(num + 1), out result2);
			return new Vector4(result, result2, result3);
		}
		float.TryParse(readOnlySpan.Slice(num + 1, num2 - num - 1), out result2);
		int num3 = text.IndexOf(',', num2 + 1);
		if (num3 < 0)
		{
			float.TryParse(readOnlySpan.Slice(num2 + 1), out result3);
			return new Vector4(result, result2, result3);
		}
		float.TryParse(readOnlySpan.Slice(num2 + 1, num3 - num2 - 1), out result3);
		float.TryParse(readOnlySpan.Slice(num3 + 1), out result4);
		return new Vector4(result, result2, result3, result4);
	}
}
