using System.Collections.Generic;
using UnityEngine;

public class LogStackManager
{
	public static Dictionary<GameObject, Dictionary<LogType, LogStack>> _logPool = new Dictionary<GameObject, Dictionary<LogType, LogStack>>();

	public static void Log(GameObject go, LogType tag, string log)
	{
		if (HotApp.inst.IsEditor && AppOptions.inst.ShowLog)
		{
			LogStack logStack;
			if (!_logPool.ContainsKey(go))
			{
				Dictionary<LogType, LogStack> dictionary = new Dictionary<LogType, LogStack>();
				logStack = LogStack.Create(go, tag.ToString());
				dictionary.set_Item(tag, logStack);
				_logPool.set_Item(go, dictionary);
			}
			else if (!_logPool.get_Item(go).ContainsKey(tag))
			{
				logStack = LogStack.Create(go, tag.ToString());
				_logPool.get_Item(go).set_Item(tag, logStack);
			}
			else
			{
				logStack = _logPool.get_Item(go).get_Item(tag);
			}
			logStack.Log(log);
		}
	}

	public static void LogRound(int curRound, bool start)
	{
		if (!HotApp.inst.IsEditor || !AppOptions.inst.ShowLog)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, Dictionary<LogType, LogStack>> item in _logPool)
		{
			Dictionary<LogType, LogStack> value = item.Value;
			foreach (KeyValuePair<LogType, LogStack> item2 in value)
			{
				if (start)
				{
					item2.Value.Log("---------------回合:" + curRound + "开始---------------");
				}
				else
				{
					item2.Value.Log(" ");
				}
			}
		}
	}

	public static void Clear()
	{
		_logPool.Clear();
	}

	public static List<string> GetStateLogsByTag(GameObject go, LogType tag)
	{
		if (Contains(go, tag))
		{
			return _logPool.get_Item(go).get_Item(tag).stateLogs;
		}
		return null;
	}

	public static List<string> GetLogStackByTag(GameObject go, LogType tag)
	{
		if (Contains(go, tag))
		{
			return _logPool.get_Item(go).get_Item(tag).LogStacks;
		}
		return null;
	}

	private static bool Contains(GameObject go, LogType tag)
	{
		return _logPool.ContainsKey(go) && _logPool.get_Item(go).ContainsKey(tag) && _logPool.get_Item(go).get_Item(tag) != null;
	}
}
