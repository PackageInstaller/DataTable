using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Azur.Core.Generic;

public class QuaternionConverter : JsonConverter<Quaternion>
{
	private Vector3Converter converter = new Vector3Converter();

	public override void WriteJson(JsonWriter writer, Quaternion value, JsonSerializer serializer)
	{
		Vector3 eulerAngles = value.eulerAngles;
		converter.WriteJson(writer, eulerAngles, serializer);
	}

	public override Quaternion ReadJson(JsonReader reader, Type objectType, Quaternion existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return Quaternion.Euler(converter.ReadJson(reader, typeof(Vector3), Vector3.zero, hasExistingValue, serializer));
	}
}
