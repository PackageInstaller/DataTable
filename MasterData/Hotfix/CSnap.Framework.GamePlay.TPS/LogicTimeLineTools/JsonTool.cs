using JsonExtension;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace LogicTimeLineTools;

public static class JsonTool
{
	public static JsonSerializerSettings GetJsonSerializerSettings(bool isTrace = false)
	{
		JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
		{
			TypeNameHandling = TypeNameHandling.All,
			TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Simple,
			Formatting = Formatting.Indented
		};
		if (isTrace)
		{
			jsonSerializerSettings.TraceWriter = new MemoryTraceWriter();
		}
		jsonSerializerSettings.Converters.Add(new Vector3JsonConverter());
		jsonSerializerSettings.Converters.Add(new Int2JsonConverter());
		jsonSerializerSettings.Converters.Add(new Float3JsonConverter());
		return jsonSerializerSettings;
	}
}
