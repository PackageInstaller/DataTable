using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_Trigger)]
public class GuideActionTrigger : GuideAction
{
	private static Dictionary<string, UserGuideTriggerType> m_enumValueMap;

	static GuideActionTrigger()
	{
		m_enumValueMap = new Dictionary<string, UserGuideTriggerType>();
		Array values = Enum.GetValues(typeof(UserGuideTriggerType));
		int startIndex = ((values.Length > 0) ? (values.GetValue(0).ToString().IndexOf("_", StringComparison.Ordinal) + 1) : 0);
		for (int i = 0; i < values.Length; i++)
		{
			object value = values.GetValue(i);
			string key = value.ToString().Substring(startIndex);
			m_enumValueMap.Add(key, (UserGuideTriggerType)value);
		}
	}

	protected override void OnHandle()
	{
		string param = GetParam<string>(0);
		if (!m_enumValueMap.TryGetValue(param, out var value))
		{
			Debug.LogError("触发时机类型填写错误：" + param);
			return;
		}
		Debug.Log($"StartGuide: Trigger {param}");
		List<string> list = new List<string>();
		for (int i = 1; i < m_paramList.Count; i++)
		{
			list.Add(m_paramList.get_Item(i));
		}
		End();
		Singleton<GuideManager>.Instance.ManualTriggerGuide(value, list);
	}
}
