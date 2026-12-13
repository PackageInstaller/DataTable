using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_CharacterListDetailPanelChanged)]
public class GuideTriggerCharacterListDetailPanelChanged : GuideTrigger
{
	private static Dictionary<string, CharacterListMode> m_typeMap;

	private CharacterListMode m_mode;

	static GuideTriggerCharacterListDetailPanelChanged()
	{
		m_typeMap = new Dictionary<string, CharacterListMode>();
		foreach (CharacterListMode value in Enum.GetValues(typeof(CharacterListMode)))
		{
			string key = value.ToString();
			m_typeMap.Add(key, value);
		}
	}

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024nNb<CharacterListMode>(EventID.CharacterListPanelChangeMode, OnChangeMode);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024PNb<CharacterListMode>(EventID.CharacterListPanelChangeMode, OnChangeMode);
	}

	private void OnChangeMode(CharacterListMode _1)
	{
		m_mode = _1;
		TryTrigger();
	}

	protected override bool CheckTrigger()
	{
		if (!m_typeMap.TryGetValue(GetParam<string>(0), out var value))
		{
			return false;
		}
		return m_mode == value;
	}
}
