using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace IQIGame.Onigao.GamePlay;

public class JsonHelper
{
	private class NoGetPropertyResolver : DefaultContractResolver
	{
		protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
		{
			return (from x in base.CreateProperties(type, memberSerialization)
				where x.Writable
				select x).ToList();
		}
	}

	private static Encoding _UTF8;

	private static JsonSerializerSettings settings;

	static JsonHelper()
	{
		_UTF8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
		settings = new JsonSerializerSettings
		{
			Formatting = Formatting.Indented,
			TypeNameHandling = TypeNameHandling.Auto,
			ContractResolver = new NoGetPropertyResolver()
		};
	}

	public static T DeserializeJson<T>(string json)
	{
		return DeserializeJson<T>(json, settings);
	}

	public static T DeserializeJson<T>(byte[] byteArray)
	{
		return DeserializeJson<T>(byteArray, settings);
	}

	public static string SerializeObject(object value)
	{
		return SerializeObject(value, settings);
	}

	public static T DeserializeJson<T>(string json, JsonSerializerSettings settings)
	{
		return JsonConvert.DeserializeObject<T>(json, settings);
	}

	public static T DeserializeJson<T>(byte[] byteArray, JsonSerializerSettings settings)
	{
		return JsonConvert.DeserializeObject<T>(_UTF8.GetString(byteArray), settings);
	}

	public static object DeserializeJson(string json, Type type, JsonSerializerSettings settings)
	{
		return JsonConvert.DeserializeObject(json, type, settings);
	}

	public static string SerializeObject(object value, JsonSerializerSettings settings)
	{
		return JsonConvert.SerializeObject(value, settings);
	}
}
