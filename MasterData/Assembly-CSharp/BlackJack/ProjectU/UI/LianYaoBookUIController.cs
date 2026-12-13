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

	public UIProcess ShowMainUI(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, _1 ? "Show" : "close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SetToggleBtn(bool _1)
	{
		m_challengeBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(_1 ? "Normal" : "Gray");
		m_handBookBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra((!_1) ? "Normal" : "Gray");
	}

	public void RefreshMissionScrollView(List<ILBGamePlayerProcessingMissionBase> _1, List<int> _1, MissionType _1, bool _1 = true)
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
			if (configDataMissionInfo != null && configDataMissionInfo.MissionType == _1)
			{
				m_completedMissionInfos.Add(configDataMissionInfo);
			}
		}
		FillScrollView();
		if (_1)
		{
			m_scrollRect.ScrollToTop();
		}
	}

	private void InitAchievementItemPool()
	{
		m_missionItemPrefab.SetActiveSafely(_1: false);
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

	private void AddMissionByMissionInfo(List<ILBGamePlayerProcessingMissionBase> _1)
	{
		foreach (ILBGamePlayerProcessingMissionBase item in _1)
		{
			CreateAchievementItemUI(item).transform.SetParent(m_scrollContent.transform);
		}
	}

	private void AddMissionByConfigInfo(List<ConfigDataMissionInfo> _1)
	{
		foreach (ConfigDataMissionInfo item in _1)
		{
			CreateAchievementItemUI(item).transform.SetParent(m_scrollContent.transform);
		}
	}

	private LianYaoBookMissionItemUI CreateAchievementItemUI(ILBGamePlayerProcessingMissionBase _1)
	{
		GameObject obj = m_achievementItemPool.Fetch().obj;
		obj.SetActiveSafely(_1: true);
		LianYaoBookMissionItemUI component = obj.GetComponent<LianYaoBookMissionItemUI>();
		component.UpdateView(_1);
		component.m_receiveButton.OnClick.RemoveAllListeners();
		component.m_receiveButton.OnClick.AddListener(() =>
		{
			if (EventOnRewardBtnClick != null)
			{
				EventOnRewardBtnClick(_1._0024GBe());
			}
		});
		return component;
	}

	private LianYaoBookMissionItemUI CreateAchievementItemUI(ConfigDataMissionInfo _1)
	{
		LianYaoBookMissionItemUI component = m_achievementItemPool.Fetch().obj.GetComponent<LianYaoBookMissionItemUI>();
		component.UpdateView(_1);
		component.m_receiveButton.OnClick.RemoveAllListeners();
		component.m_receiveButton.OnClick.AddListener(() =>
		{
			if (EventOnRewardBtnClick != null)
			{
				EventOnRewardBtnClick(_1.ID);
			}
		});
		return component;
	}
}
