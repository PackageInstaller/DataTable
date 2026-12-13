using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MiniGameShiLiPoAchievementUIController : UIControllerBase
{
	public MiniGameShiLiPoEntryUITask m_entryUITask;

	private List<ILBGamePlayerProcessingMissionBase> m_completedCanRewardMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private List<ILBGamePlayerProcessingMissionBase> m_processingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private List<ConfigDataMissionInfo> m_completedMissionInfos = new List<ConfigDataMissionInfo>();

	private List<MiniGameShiLiPoAchievementItemUIController> m_achievementItemUIControllers;

	private GameObjectPool m_achievementItemPool;

	[AutoBind("./ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scrollViewContent;

	[AutoBind("./ListScrollView/Viewport/Content/MissionItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionItemPrefab;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	public event Action<int> EventOnRewardBtnClick;

	public void UpdateView(List<ILBGamePlayerProcessingMissionBase> _1, List<int> _1)
	{
		m_achievementItemPool.ReleaseAll();
		m_completedCanRewardMissions.Clear();
		m_processingMissions.Clear();
		m_completedMissionInfos.Clear();
		foreach (ILBGamePlayerProcessingMissionBase item in _1)
		{
			if (item._0024hBe() || !item._0024FBe().IsClientHide)
			{
				if (item._0024hBe())
				{
					m_completedCanRewardMissions.Add(item);
				}
				else
				{
					m_processingMissions.Add(item);
				}
			}
		}
		foreach (int item2 in _1)
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item2);
			if (configDataMissionInfo != null && configDataMissionInfo.MissionType == MissionType.MissionType_ShilipoGame)
			{
				m_completedMissionInfos.Add(configDataMissionInfo);
			}
		}
		FillScrollView();
	}

	public void ClearOnClose()
	{
		m_achievementItemPool.ReleaseAll();
	}

	private void FillScrollView()
	{
		AddMissionByMissionInfo(m_completedCanRewardMissions);
		AddMissionByMissionInfo(m_processingMissions);
		AddMissionByConfigInfo(m_completedMissionInfos);
	}

	private void AddMissionByMissionInfo(List<ILBGamePlayerProcessingMissionBase> _1)
	{
		foreach (ILBGamePlayerProcessingMissionBase item in _1)
		{
			CreateAchievementItemUI(item).transform.SetParent(m_scrollViewContent.transform);
		}
	}

	private void AddMissionByConfigInfo(List<ConfigDataMissionInfo> _1)
	{
		foreach (ConfigDataMissionInfo item in _1)
		{
			CreateAchievementItemUI(item).transform.SetParent(m_scrollViewContent.transform);
		}
	}

	private MiniGameShiLiPoAchievementItemUIController CreateAchievementItemUI(ILBGamePlayerProcessingMissionBase _1)
	{
		MiniGameShiLiPoAchievementItemUIController component = m_achievementItemPool.Fetch().obj.GetComponent<MiniGameShiLiPoAchievementItemUIController>();
		component.UpdateView(_1);
		component.m_goToButton.OnClick.RemoveAllListeners();
		component.m_goToButton.OnClick.AddListener(() =>
		{
			if (EventOnRewardBtnClick != null)
			{
				EventOnRewardBtnClick(_1._0024GBe());
			}
		});
		return component;
	}

	private MiniGameShiLiPoAchievementItemUIController CreateAchievementItemUI(ConfigDataMissionInfo _1)
	{
		MiniGameShiLiPoAchievementItemUIController component = m_achievementItemPool.Fetch().obj.GetComponent<MiniGameShiLiPoAchievementItemUIController>();
		component.UpdateView(_1);
		component.m_goToButton.OnClick.RemoveAllListeners();
		component.m_goToButton.OnClick.AddListener(() =>
		{
			if (EventOnRewardBtnClick != null)
			{
				EventOnRewardBtnClick(_1.ID);
			}
		});
		return component;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitAchievementItemPool();
	}

	private void InitAchievementItemPool()
	{
		m_achievementItemPool = gameObject.AddComponent<GameObjectPool>();
		m_missionItemPrefab.SetActiveSafely(_1: true);
		GameObjectUtility.AddControllerToGameObject<MiniGameShiLiPoAchievementItemUIController>(m_missionItemPrefab).InitController();
		m_achievementItemPool.Init(m_missionItemPrefab);
		m_missionItemPrefab.SetActiveSafely(_1: false);
		Debug.Log("初始化成就UI池");
	}
}
