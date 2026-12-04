using System;
using CSnap.Math;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CustomGamePlay;

public class Float3Converter : JsonConverter<float3>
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
		JObject jObject = JObject.Load(reader);
		return new float3((float)jObject.get_Item("x"), (float)jObject.get_Item("y"), (float)jObject.get_Item("z"));
	}
}
