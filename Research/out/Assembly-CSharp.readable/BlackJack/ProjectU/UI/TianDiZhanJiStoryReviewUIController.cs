using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiStoryReviewUIController : UIControllerBase
{
	private List<TianDiZhanJiStoryReviewItemData> m_reviewDatas = new List<TianDiZhanJiStoryReviewItemData>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBgBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./Detail/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_itemPool;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/Tip1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemPrefab;

	public event Action<int> EventOnReview;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.EventOnPoolObjectCreated += OnItemCreate;
		m_itemPool.CreatePools();
		m_itemPrefab.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnReview = null;
	}

	public void RefreshView()
	{
		UpdateData();
		RefreshReviewListView();
	}

	private void RefreshReviewListView(bool p1 = true)
	{
		m_scrollView.totalCount = m_reviewDatas.Count;
		m_scrollView.RefillCells((!p1) ? m_scrollView.StartItemIndex : 0, p1);
	}

	private void OnItemCreate(string p1, GameObject p2)
	{
		TianDiZhanJiStoryReviewItemUIController tianDiZhanJiStoryReviewItemUIController = GameObjectUtility.AddControllerToGameObject<TianDiZhanJiStoryReviewItemUIController>(p2);
		tianDiZhanJiStoryReviewItemUIController.EventOnUIItemUpdate = OnItemUpdate;
		tianDiZhanJiStoryReviewItemUIController.EventOnReviewBtnClick = OnItemReviewBtnClick;
	}

	private void OnItemUpdate(TianDiZhanJiStoryReviewItemUIController p1)
	{
		if ((bool)p1)
		{
			p1.RefreshView(m_reviewDatas.GetValueSafely(p1.ItemIndex));
		}
	}

	private void OnItemReviewBtnClick(TianDiZhanJiStoryReviewItemUIController p1)
	{
		if (p1.Data == null || p1.Data.isLocked)
		{
			return;
		}
		MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_TianDiZhanJiConfirmReview), p1.Data.title), () =>
		{
			if (EventOnReview != null)
			{
				EventOnReview(p1.Data.id);
			}
		}, null);
	}

	private void UpdateData()
	{
		m_reviewDatas.Clear();
		ConfigDataTianDiZhanJiEntryInfo entryConf = TianDiZhanJiUtils.GetEntryConf();
		if (entryConf == null)
		{
			return;
		}
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(entryConf.UnrealSeaId);
		if (configDataUnrealSeaSetting == null)
		{
			return;
		}
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i);
			TianDiZhanJiWaypointType storyWaypointType4UI = TianDiZhanJiUtils.GetStoryWaypointType4UI(configDataUnrealSeaInfo);
			if (storyWaypointType4UI == TianDiZhanJiWaypointType.Battle || storyWaypointType4UI == TianDiZhanJiWaypointType.Dialog)
			{
				m_reviewDatas.Add(new TianDiZhanJiStoryReviewItemData
				{
					id = i,
					isLocked = !GameStaticVar.gamePlayer._0024Qae(i),
					title = ConfigDataUtils._0024Shb(configDataUnrealSeaInfo.NameStrKey),
					content = ConfigDataUtils._0024Shb(configDataUnrealSeaInfo.ScenarioStrKey)
				});
			}
		}
	}
}
