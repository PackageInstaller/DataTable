using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace IQIGame.Onigao.GamePlay;

public class RectIntJsonConverter : JsonConverter
{
	public override bool CanConvert(Type objectType)
	{
		return objectType == typeof(RectInt);
	}

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		try
		{
			JToken jToken = JToken.Load(reader);
			int x = jToken.get_Item((object)"X").Value<int>();
			int y = jToken.get_Item((object)"Y").Value<int>();
			int width = jToken.get_Item((object)"Width").Value<int>();
			int height = jToken.get_Item((object)"Height").Value<int>();
			return new RectInt(x, y, width, height);
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			return default(RectInt);
		}
	}

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		RectInt rectInt = (RectInt)value;
		JObject jObject = new JObject();
		jObject.Add("X", rectInt.X);
		jObject.Add("Y", rectInt.Y);
		jObject.Add("Width", rectInt.Width);
		jObject.Add("Height", rectInt.Height);
		jObject.WriteTo(writer);
	}
}
