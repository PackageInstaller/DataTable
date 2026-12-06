using System.Collections.Generic;

public class WeatherData
{
	public Weather weatherType = Weather.Sun;

	public int priority;

	public int duration = 1;

	public List<int> startRounds = new List<int>();

	public int minStartRound = 1;

	public int maxStartRound = 1;

	public int minInterval = 1;

	public int maxInterval = 1;

	public string StartRoundsToString()
	{
		string text = string.Empty;
		for (int i = 0; i < startRounds.Count; i++)
		{
			text = text + startRounds.get_Item(i) + "_";
		}
		return text.TrimEnd('_');
	}

	public static List<int> ParseStartRounds(string startRoundsStr)
	{
		List<int> list = new List<int>();
		if (!string.IsNullOrEmpty(startRoundsStr))
		{
			string[] array = startRoundsStr.Split('_');
			for (int i = 0; i < array.Length; i++)
			{
				list.Add(int.Parse(array[i]));
			}
		}
		return list;
	}

	public object Serialize()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("weatherType", (object)(int)weatherType);
		dictionary.set_Item("priority", (object)priority);
		dictionary.set_Item("duration", (object)duration);
		dictionary.set_Item("minStartRound", (object)minStartRound);
		dictionary.set_Item("maxStartRound", (object)maxStartRound);
		dictionary.set_Item("minInterval", (object)minInterval);
		dictionary.set_Item("maxInterval", (object)maxInterval);
		dictionary.set_Item("startRounds", (object)StartRoundsToString());
		return dictionary;
	}

	public static WeatherData Deserialize(object obj)
	{
		WeatherData weatherData = new WeatherData();
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		weatherData.weatherType = (Weather)int.Parse(dictionary.get_Item("weatherType").ToString());
		weatherData.priority = int.Parse(dictionary.get_Item("priority").ToString());
		weatherData.duration = int.Parse(dictionary.get_Item("duration").ToString());
		weatherData.minStartRound = int.Parse(dictionary.get_Item("minStartRound").ToString());
		weatherData.maxStartRound = int.Parse(dictionary.get_Item("maxStartRound").ToString());
		weatherData.minInterval = int.Parse(dictionary.get_Item("minInterval").ToString());
		weatherData.maxInterval = int.Parse(dictionary.get_Item("maxInterval").ToString());
		weatherData.startRounds = ParseStartRounds(dictionary.get_Item("startRounds").ToString());
		return weatherData;
	}
}
