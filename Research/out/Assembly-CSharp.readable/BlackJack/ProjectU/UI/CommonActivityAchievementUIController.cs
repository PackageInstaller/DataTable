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

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = UnityEngine.Object.Instantiate(m_missionItemPrefab);
		gameObject.transform.SetParent(m_missionItemRoot.transform, worldPositionStays: false);
		gameObject.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(gameObject);
		GameObjectUtility.AddControllerToGameObject<CommonActivityAchievementItemUIController>(gameObject);
		m_easyObjectPool.GetPoolInfoByName("AchievementItem").prefab = gameObject;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("AchievementItem" != p1))
		{
			CommonActivityAchievementItemUIController component = p2.GetComponent<CommonActivityAchievementItemUIController>();
			component.Init(p1: false);
			component.RegisterItemGetRewardEvent(OnGetRewardButtonClick);
			component.RegisterItemNeedFillEvent(OnMissionItemFill);
		}
	}

	public void UpdateInfo(List<ILBGamePlayerProcessingMissionBase> p1, List<ConfigDataMissionInfo> p2, bool p3 = false)
	{
		m_processingMissionList = p1;
		m_completedMissionList = p2;
		bool flag = false;
		foreach (ILBGamePlayerProcessingMissionBase item in p1)
		{
			if (item._0024ije())
			{
				flag = true;
				break;
			}
		}
		m_getAllButton.SetActiveSafely(flag & p3);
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

	public void SetTitle(string p1)
	{
		m_txtTitle.GetComponent<Text>().SetTextSafely(p1);
	}

	private void OnMissionItemFill(UIControllerBase p1)
	{
		CommonActivityAchievementItemUIController commonActivityAchievementItemUIController = p1 as CommonActivityAchievementItemUIController;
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

	private void OnGetRewardButtonClick(int p1)
	{
		if (EventOnGetRewardButtonClick != null)
		{
			EventOnGetRewardButtonClick(p1);
		}
	}
}
