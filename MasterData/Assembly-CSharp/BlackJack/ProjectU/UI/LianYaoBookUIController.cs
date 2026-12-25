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

public class LianYaoBookUIController : UIControllerBase
{
	public CommonUIStateController m_mainUIState;

	public List<ILBGamePlayerProcessingMissionBase> m_completedCanRewardMissions = new List<ILBGamePlayerProcessingMissionBase>();

	public List<ILBGamePlayerProcessingMissionBase> m_processingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	public List<ConfigDataMissionInfo> m_completedMissionInfos = new List<ConfigDataMissionInfo>();

	public GameObjectPool m_achievementItemPool;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/ToggleGroup/LineImage2/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_challengeBtn;

	[AutoBind("./Detail/ToggleGroup/LineImage1/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_handBookBtn;

	[AutoBind("./Detail/Scroll/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_scrollContent;

	[AutoBind("./Detail/Scroll/Viewport/Content/MissionItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionItemPrefab;

	[AutoBind("./Detail/Scroll", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	public event Action<int> EventOnRewardBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState = GetComponent<CommonUIStateController>();
		InitAchievementItemPool();
	}

	public UIProcess ShowMainUI(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SetToggleBtn(bool p1)
	{
		m_challengeBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(p1 ? "Normal" : "Gray");
		m_handBookBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra((!p1) ? "Normal" : "Gray");
	}

	public void RefreshMissionScrollView(List<ILBGamePlayerProcessingMissionBase> p1, List<int> p2, MissionType p3, bool p4 = true)
	{
		m_achievementItemPool.ReleaseAll();
		m_completedCanRewardMissions.Clear();
		m_processingMissions.Clear();
		m_completedMissionInfos.Clear();
		foreach (ILBGamePlayerProcessingMissionBase item in p1)
		{
			if (item._0024ije() || !item._0024Gje().IsClientHide)
			{
				if (item._0024ije())
				{
					m_completedCanRewardMissions.Add(item);
				}
				else
				{
					m_processingMissions.Add(item);
				}
			}
		}
		foreach (int item2 in p2)
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item2);
			if (configDataMissionInfo != null && configDataMissionInfo.MissionType == p3)
			{
				m_completedMissionInfos.Add(configDataMissionInfo);
			}
		}
		FillScrollView();
		if (p4)
		{
			m_scrollRect.ScrollToTop();
		}
	}

	private void InitAchievementItemPool()
	{
		m_missionItemPrefab.SetActiveSafely(p2: false);
		m_achievementItemPool = gameObject.AddComponent<GameObjectPool>();
		GameObjectUtility.AddControllerToGameObject<LianYaoBookMissionItemUI>(m_missionItemPrefab).InitController();
		m_achievementItemPool.Init(m_missionItemPrefab);
		Debug.Log("初始化任务UI池");
	}

	private void FillScrollView()
	{
		AddMissionByMissionInfo(m_completedCanRewardMissions);
		AddMissionByMissionInfo(m_processingMissions);
		AddMissionByConfigInfo(m_completedMissionInfos);
	}

	private void AddMissionByMissionInfo(List<ILBGamePlayerProcessingMissionBase> p1)
	{
		foreach (ILBGamePlayerProcessingMissionBase item in p1)
		{
			CreateAchievementItemUI(item).transform.SetParent(m_scrollContent.transform);
		}
	}

	private void AddMissionByConfigInfo(List<ConfigDataMissionInfo> p1)
	{
		foreach (ConfigDataMissionInfo item in p1)
		{
			CreateAchievementItemUI(item).transform.SetParent(m_scrollContent.transform);
		}
	}

	private LianYaoBookMissionItemUI CreateAchievementItemUI(ILBGamePlayerProcessingMissionBase p1)
	{
		GameObject obj = m_achievementItemPool.Fetch().obj;
		obj.SetActiveSafely(p2: true);
		LianYaoBookMissionItemUI component = obj.GetComponent<LianYaoBookMissionItemUI>();
		component.UpdateView(p1);
		component.m_receiveButton.OnClick.RemoveAllListeners();
		component.m_receiveButton.OnClick.AddListener(() =>
		{
			if (EventOnRewardBtnClick != null)
			{
				EventOnRewardBtnClick(p1._0024Hje());
			}
		});
		return component;
	}

	private LianYaoBookMissionItemUI CreateAchievementItemUI(ConfigDataMissionInfo p1)
	{
		LianYaoBookMissionItemUI component = m_achievementItemPool.Fetch().obj.GetComponent<LianYaoBookMissionItemUI>();
		component.UpdateView(p1);
		component.m_receiveButton.OnClick.RemoveAllListeners();
		component.m_receiveButton.OnClick.AddListener(() =>
		{
			if (EventOnRewardBtnClick != null)
			{
				EventOnRewardBtnClick(p1.ID);
			}
		});
		return component;
	}
}
