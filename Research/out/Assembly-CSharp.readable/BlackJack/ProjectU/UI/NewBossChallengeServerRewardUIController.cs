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

public class NewBossChallengeServerRewardUIController : UIControllerBase
{
	private List<ILBGamePlayerProcessingMissionBase> m_processingMissionList;

	private List<ConfigDataMissionInfo> m_completedMissionList;

	private const string MissionItemPoolName = "missionItem";

	[AutoBind("./Prefab/ServerRewardPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionItemPrefab;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionItemRoot;

	[AutoBind("./ServerRewardScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./ServerRewardScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	public event Action<int> EventOnGetRewardButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = UnityEngine.Object.Instantiate(m_missionItemPrefab);
		gameObject.transform.SetParent(m_missionItemRoot.transform, worldPositionStays: false);
		gameObject.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(gameObject);
		GameObjectUtility.AddControllerToGameObject<MissionItemUIController>(gameObject);
		m_easyObjectPool.GetPoolInfoByName("missionItem").prefab = gameObject;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_missionItemRoot.SetActiveSafely(p2: false);
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("missionItem" != p1))
		{
			MissionItemUIController component = p2.GetComponent<MissionItemUIController>();
			component.Init();
			component.RegisterItemGetRewardEvent(OnGetRewardButtonClick);
			component.RegisterItemNeedFillEvent(OnMissionItemFill);
		}
	}

	private void OnMissionItemFill(UIControllerBase p1)
	{
		MissionItemUIController missionItemUIController = p1 as MissionItemUIController;
		if (missionItemUIController != null)
		{
			int itemIndex = missionItemUIController.ScrollItemCtrl.ItemIndex;
			int count = m_processingMissionList.Count;
			if (itemIndex >= count)
			{
				missionItemUIController.UpdateView(m_completedMissionList.get_Item(itemIndex - count));
			}
			else
			{
				missionItemUIController.UpdateView(m_processingMissionList.get_Item(itemIndex));
			}
		}
	}

	public void UpdatePanel(List<ILBGamePlayerProcessingMissionBase> p1, List<ConfigDataMissionInfo> p2)
	{
		m_processingMissionList = p1;
		m_completedMissionList = p2;
		m_scrollRect.totalCount = m_processingMissionList.Count + m_completedMissionList.Count;
		m_scrollRect.RefillCells();
	}

	private void OnGetRewardButtonClick(int p1)
	{
		if (EventOnGetRewardButtonClick != null)
		{
			EventOnGetRewardButtonClick(p1);
		}
	}
}
