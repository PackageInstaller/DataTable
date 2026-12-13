using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ClickCampSlotActor)]
public class GuideActionClickCampSlotActor : GuideActionClickBase
{
	private CampCharacter m_campActor;

	private static Dictionary<string, CampSlotType> m_typeMap;

	static GuideActionClickCampSlotActor()
	{
		m_typeMap = new Dictionary<string, CampSlotType>();
		foreach (CampSlotType value in Enum.GetValues(typeof(CampSlotType)))
		{
			string key = value.ToString().Substring(typeof(CampSlotType).Name.Length + 1);
			m_typeMap.Add(key, value);
		}
	}

	public override void OnRelease()
	{
		base.OnRelease();
		m_campActor = null;
	}

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024qNb(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	protected override void UnRegisterListener()
	{
		base.UnRegisterListener();
		Singleton<EventManager>.Instance._0024SNb(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	private void OnBtnClicked()
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.GuideTouchMaskHide);
		End();
		if (CampMapTask.Instance != null)
		{
			m_campActor.OnInteraction();
		}
	}

	protected override void OnTickAction(float _1)
	{
		string param = GetParam<string>(0);
		if (!m_typeMap.TryGetValue(param, out var value) || CampMapTask.Instance == null)
		{
			return;
		}
		CharacterSlotSetting characterSlotSetting = CampMapTask.Instance.FindCharacterSlotSettingBySlotType(value);
		if (!(characterSlotSetting == null))
		{
			m_campActor = characterSlotSetting.Character;
			if (m_campActor != null && !(m_campActor.GetShowCharObj == null) && CampMapTask.Instance.CanInteractionWithScene())
			{
				HandleCommonParamsFrom(1);
				Singleton<EventManager>.Instance._0024VNb(EventID.GuideTouchMaskShowByBounds, m_campActor.GetShowCharObj.GetComponentInChildren<Collider>().bounds);
			}
		}
	}
}
