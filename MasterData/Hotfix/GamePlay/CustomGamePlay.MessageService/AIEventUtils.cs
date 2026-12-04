using System.Collections.Generic;

namespace CustomGamePlay.MessageService;

public static class AIEventUtils
{
	private static readonly Dictionary<EAIEvent, string> Cache = new Dictionary<EAIEvent, string>();

	public const string AICheckBDName = "AICheckBD";

	public static string GetEventString(EAIEvent aiEvent)
	{
		if (Cache.TryGetValue(aiEvent, out string value))
		{
			return value;
		}
		string text = aiEvent.ToString();
		Cache.Add(aiEvent, text);
		return text;
	}
}
