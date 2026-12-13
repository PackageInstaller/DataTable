using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ClickHomeBuilding)]
public class GuideActionClickHomeBuilding : GuideActionClickBase
{
	private HomeBuildingType m_homeBuildingType;

	private bool m_showMask;

	private bool m_isCameraStarted;

	private static Dictionary<string, HomeBuildingType> m_typeMap;

	static GuideActionClickHomeBuilding()
	{
		m_typeMap = new Dictionary<string, HomeBuildingType>();
		foreach (HomeBuildingType value in Enum.GetValues(typeof(HomeBuildingType)))
		{
			string key = value.ToString().Substring(typeof(HomeBuildingType).Name.Length + 1);
			m_typeMap.Add(key, value);
		}
	}

	public override void OnRelease()
	{
		m_showMask = false;
		m_isCameraStarted = false;
		m_homeBuildingType = HomeBuildingType.HomeBuildingType_None;
		base.OnRelease();
	}

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024MNb(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	protected override void UnRegisterListener()
	{
		base.UnRegisterListener();
		Singleton<EventManager>.Instance._0024pNb(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	private void OnBtnClicked()
	{
		Singleton<EventManager>.Instance._0024RNb(EventID.GuideTouchMaskHide);
		End();
		Singleton<EventManager>.Instance._0024sNb(EventID.HomeBuilding_Click, m_homeBuildingType);
	}

	protected override void OnTickAction(float _1)
	{
		string param = GetParam<string>(0);
		if (m_homeBuildingType == HomeBuildingType.HomeBuildingType_None && !m_typeMap.TryGetValue(param, out m_homeBuildingType))
		{
			return;
		}
		HomeMainUITask homeMainUITask = TaskManager.Instance.FindTaskByName<HomeMainUITask>(typeof(HomeMainUITask).Name);
		if (homeMainUITask == null)
		{
			return;
		}
		BuildingSlotSetting buildingSlot = homeMainUITask.GetBuildingSlot(m_homeBuildingType);
		if (!m_isCameraStarted)
		{
			m_isCameraStarted = true;
			homeMainUITask.SetCameraToBuilding(m_homeBuildingType, () =>
			{
				StartTimer(0f, StartShowMask);
			});
		}
		if (m_showMask)
		{
			HandleCommonParamsFrom(1);
			Singleton<EventManager>.Instance._0024sNb(EventID.GuideTouchMaskShowByBounds, buildingSlot.GetComponentInChildren<Collider>().bounds);
		}
	}

	private void StartShowMask()
	{
		m_showMask = true;
	}
}
