using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CSnap.Client;

public class JsonParser
{
	public static string ParseJson(string jsonString)
	{
		return JsonConvert.SerializeObject(ProcessToken(JToken.Parse(jsonString)), Formatting.Indented);
	}

	private static object ProcessToken(JToken token)
	{
		return token.Type switch
		{
			JTokenType.Object => ProcessObject(token as JObject), 
			JTokenType.Array => ProcessArray(token as JArray), 
			_ => token, 
		};
	}

	private static Dictionary<string, object> ProcessObject(JObject jObject)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (JProperty item in jObject.Properties())
		{
			if (item.Value.Type == JTokenType.Object)
			{
				dictionary.set_Item(item.Name, (object)JsonConvert.SerializeObject(item.Value));
			}
			else
			{
				dictionary.set_Item(item.Name, ProcessToken(item.Value));
			}
		}
		return dictionary;
	}

	private static object ProcessArray(JArray jArray)
	{
		List<object> list = new List<object>();
		foreach (JToken item in jArray)
		{
			if (item.Type == JTokenType.Object)
			{
				list.Add(JsonConvert.SerializeObject(item));
			}
			else
			{
				list.Add(ProcessToken(item));
			}
		}
		return list;
	}
}
