using System;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

public class CommandJsonConverter : JsonConverter
{
	public override void WriteJson(Newtonsoft.Json.JsonWriter p1, object p2, JsonSerializer p3)
	{
		JObject jObject = new JObject();
		Type type = p2.GetType();
		jObject.Add("CommandType", type.Name);
		PropertyInfo[] properties = type.GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.CanRead)
			{
				object value = propertyInfo.GetValue(p2, null);
				jObject.Add(propertyInfo.Name, JToken.FromObject(value));
			}
		}
		jObject.WriteTo(p1);
	}

	public override object ReadJson(Newtonsoft.Json.JsonReader p1, Type p2, object p3, JsonSerializer p4)
	{
		JObject jObject = JObject.Load(p1);
		string text = jObject.get_Item("CommandType").Value<string>();
		Command command = null;
		command = text switch
		{
			"StartGameCommand" => (Command)new StartGameCommand(), 
			"EndGameCommand" => new EndGameCommand(), 
			_ => throw new Exception("CommandJsonConverter.ReadJson: Unknown Command Type:" + text), 
		};
		p4.Populate(jObject.CreateReader(), command);
		return command;
	}

	public override bool CanConvert(Type p1)
	{
		return typeof(Command).IsAssignableFrom(p1);
	}
}
