using System;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

public class CommandJsonConverter : JsonConverter
{
	public override void WriteJson(Newtonsoft.Json.JsonWriter _1, object _1, JsonSerializer _1)
	{
		JObject jObject = new JObject();
		Type type = _1.GetType();
		jObject.Add("CommandType", type.Name);
		PropertyInfo[] properties = type.GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.CanRead)
			{
				object value = propertyInfo.GetValue(_1, null);
				jObject.Add(propertyInfo.Name, JToken.FromObject(value));
			}
		}
		jObject.WriteTo(_1);
	}

	public override object ReadJson(Newtonsoft.Json.JsonReader _1, Type _1, object _1, JsonSerializer _1)
	{
		JObject jObject = JObject.Load(_1);
		string text = jObject.get_Item("CommandType").Value<string>();
		Command command = null;
		command = text switch
		{
			"StartGameCommand" => (Command)new StartGameCommand(), 
			"EndGameCommand" => new EndGameCommand(), 
			_ => throw new Exception("CommandJsonConverter.ReadJson: Unknown Command Type:" + text), 
		};
		_1.Populate(jObject.CreateReader(), command);
		return command;
	}

	public override bool CanConvert(Type _1)
	{
		return typeof(Command).IsAssignableFrom(_1);
	}
}
