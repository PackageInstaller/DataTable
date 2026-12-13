using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CommonActivityAchievementUIController : UIControllerBase
{
	private List<ILBGamePlayerProcessingMissionBase> m_processingMissionList;

	private List<ConfigDataMissionInfo> m_completedMissionList;

	private const string MissionItemPoolName = "AchievementItem";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_txtTitle;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/Prefab/AchievementItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionItemPrefab;

	[AutoBind("./Detail/Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionItemRoot;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Detail/GetAllRewardButton", AutoBindAttribute.InitState.Inactive, true)]
	public ButtonEx m_getAllButton;

	public event Action<int> EventOnGetRewardButtonClick;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = UnityEngine.Object.Instantiate(m_missionItemPrefab);
		gameObject.transform.SetParent(m_missionItemRoot.transform, worldPositionStays: false);
		gameObject.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(gameObject);
		GameObjectUtility.AddControllerToGameObject<CommonActivityAchievementItemUIController>(gameObject);
		m_easyObjectPool.GetPoolInfoByName("AchievementItem").prefab = gameObject;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("AchievementItem" != _1))
		{
			CommonActivityAchievementItemUIController component = _1.GetComponent<CommonActivityAchievementItemUIController>();
			component.Init(_1: false);
			component.RegisterItemGetRewardEvent(OnGetRewardButtonClick);
			component.RegisterItemNeedFillEvent(OnMissionItemFill);
		}
	}

	public void UpdateInfo(List<ILBGamePlayerProcessingMissionBase> _1, List<ConfigDataMissionInfo> _1, bool _1 = false)
	{
		m_processingMissionList = _1;
		m_completedMissionList = _1;
		bool flag = false;
		foreach (ILBGamePlayerProcessingMissionBase item in _1)
		{
			if (item._0024hBe())
			{
				flag = true;
				break;
			}
		}
		m_getAllButton.SetActiveSafely(flag & _1);
		UpdateTab();
		UpdateMissionList();
	}

	public void UpdateTab()
	{
	}

	public void UpdateMissionList()
	{
		m_scrollRect.totalCount = m_processingMissionList.Count + m_completedMissionList.Count;
		m_scrollRect.RefillCells();
	}

	public void SetTitle(string _1)
	{
		m_txtTitle.GetComponent<Text>().SetTextSafely(_1);
	}

	private void OnMissionItemFill(UIControllerBase _1)
	{
		CommonActivityAchievementItemUIController commonActivityAchievementItemUIController = _1 as CommonActivityAchievementItemUIController;
		if (commonActivityAchievementItemUIController != null)
		{
			int index = commonActivityAchievementItemUIController.GetIndex();
			int count = m_processingMissionList.Count;
			if (index >= count)
			{
				commonActivityAchievementItemUIController.UpdateItem(m_completedMissionList.get_Item(index - count));
			}
			else
			{
				commonActivityAchievementItemUIController.UpdateItem(m_processingMissionList.get_Item(index));
			}
		}
	}

	private void OnGetRewardButtonClick(int _1)
	{
		if (EventOnGetRewardButtonClick != null)
		{
			EventOnGetRewardButtonClick(_1);
		}
	}
}
