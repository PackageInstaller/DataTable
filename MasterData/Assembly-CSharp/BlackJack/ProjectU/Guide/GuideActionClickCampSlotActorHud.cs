using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ClickCampSlotActorHud)]
public class GuideActionClickCampSlotActorHud : GuideActionClickBase
{
	private CampCharacter m_campActor;

	private CampSlotType m_slotType;

	private static Dictionary<string, CampSlotType> m_typeMap;

	static GuideActionClickCampSlotActorHud()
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
		Singleton<EventManager>.Instance._0024wob(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	protected override void UnRegisterListener()
	{
		base.UnRegisterListener();
		Singleton<EventManager>.Instance._0024Yob(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	private void OnBtnClicked()
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.GuideTouchMaskHide);
		End();
		if (m_slotType == CampSlotType.CampSlotType_Food)
		{
			AppointUtils.EnterAppointUI(WorldMapUITask.Instance.CurrentIntent);
		}
		else if (CampMapTask.Instance != null)
		{
			m_campActor.OnInteraction();
		}
	}

	protected override void OnTickAction(float p1)
	{
		string param = GetParam<string>(0);
		if (!m_typeMap.TryGetValue(param, out m_slotType) || CampMapTask.Instance == null)
		{
			return;
		}
		CharacterSlotSetting characterSlotSetting = CampMapTask.Instance.FindCharacterSlotSettingBySlotType(m_slotType);
		if (!(characterSlotSetting == null))
		{
			m_campActor = characterSlotSetting.Character;
			if (m_campActor != null && !(m_campActor.GetShowCharObj == null) && CampMapTask.Instance.CanInteractionWithScene())
			{
				HandleCommonParamsFrom(1);
				Singleton<EventManager>.Instance._0024BOb(EventID.GuideTouchMaskShowByRect, m_campActor.Hud.m_mainRoot.gameObject.GetComponent<RectTransform>());
			}
		}
	}
}
