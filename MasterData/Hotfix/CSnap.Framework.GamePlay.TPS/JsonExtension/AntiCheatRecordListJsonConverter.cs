using System;
using System.Collections;
using System.Reflection;
using CustomGamePlay;
using Newtonsoft.Json;

namespace JsonExtension;

public sealed class AntiCheatRecordListJsonConverter : JsonConverter
{
	public override bool CanRead => false;

	public override bool CanConvert(Type objectType)
	{
		if (objectType.IsGenericType)
		{
			return objectType.GetGenericTypeDefinition() == typeof(AntiCheatRecordList<>);
		}
		return false;
	}

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		if (value == null)
		{
			writer.WriteNull();
			return;
		}
		FieldInfo field = value.GetType().GetField("RecvCount");
		int value2 = ((field != null) ? ((int)(field.GetValue(value) ?? ((object)0))) : 0);
		writer.WriteStartObject();
		writer.WritePropertyName("RecvCount");
		writer.WriteValue(value2);
		writer.WritePropertyName("List");
		writer.WriteStartArray();
		foreach (object item in (IEnumerable)value)
		{
			serializer.Serialize(writer, item);
		}
		writer.WriteEndArray();
		writer.WriteEndObject();
	}

	public override object ReadJson(JsonReader r, Type t, object existingValue, JsonSerializer s)
	{
		throw new NotSupportedException("Print-only converter.");
	}
}
