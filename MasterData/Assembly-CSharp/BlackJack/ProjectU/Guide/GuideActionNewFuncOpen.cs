using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_NewFuncOpen)]
public class GuideActionNewFuncOpen : GuideAction
{
	private static Dictionary<string, GameFunctionType> m_typeMap;

	static GuideActionNewFuncOpen()
	{
		m_typeMap = new Dictionary<string, GameFunctionType>();
		Array values = Enum.GetValues(typeof(GameFunctionType));
		for (int i = 0; i < values.Length; i++)
		{
			object value = values.GetValue(i);
			string text = value.ToString();
			text = text.Substring(text.IndexOf("_", StringComparison.Ordinal) + 1);
			m_typeMap.Add(text, (GameFunctionType)value);
		}
	}

	public static GameFunctionType GetFuncType(string p1)
	{
		if (!m_typeMap.TryGetValue(p1, out var value))
		{
			Debug.LogError("StartGuide: Type配置错误: " + p1);
			return GameFunctionType.GameFunctionType_None;
		}
		return value;
	}

	protected override void OnHandle()
	{
		GameFunctionType funcType = GetFuncType(GetParam<string>(0));
		if (funcType == GameFunctionType.GameFunctionType_None)
		{
			End();
		}
		else
		{
			NewFuncTipUITask.StartTask(funcType, End);
		}
	}

	protected override void OnAbort()
	{
		TaskManager.Instance.PauseTaskWithTaskName(typeof(NewFuncTipUITask).Name);
	}
}
