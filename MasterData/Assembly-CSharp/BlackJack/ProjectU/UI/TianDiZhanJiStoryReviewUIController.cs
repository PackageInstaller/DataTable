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
		m_itemPrefab.SetActiveSafely(_1: false);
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

	private void RefreshReviewListView(bool _1 = true)
	{
		m_scrollView.totalCount = m_reviewDatas.Count;
		m_scrollView.RefillCells((!_1) ? m_scrollView.StartItemIndex : 0, _1);
	}

	private void OnItemCreate(string _1, GameObject _1)
	{
		TianDiZhanJiStoryReviewItemUIController tianDiZhanJiStoryReviewItemUIController = GameObjectUtility.AddControllerToGameObject<TianDiZhanJiStoryReviewItemUIController>(_1);
		tianDiZhanJiStoryReviewItemUIController.EventOnUIItemUpdate = OnItemUpdate;
		tianDiZhanJiStoryReviewItemUIController.EventOnReviewBtnClick = OnItemReviewBtnClick;
	}

	private void OnItemUpdate(TianDiZhanJiStoryReviewItemUIController _1)
	{
		if ((bool)_1)
		{
			_1.RefreshView(m_reviewDatas.GetValueSafely(_1.ItemIndex));
		}
	}

	private void OnItemReviewBtnClick(TianDiZhanJiStoryReviewItemUIController _1)
	{
		if (_1.Data == null || _1.Data.isLocked)
		{
			return;
		}
		MessageBox.Show(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TianDiZhanJiConfirmReview), _1.Data.title), () =>
		{
			if (EventOnReview != null)
			{
				EventOnReview(_1.Data.id);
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
					isLocked = !GameStaticVar.gamePlayer._0024xTD(i),
					title = ConfigDataUtils._0024kGb(configDataUnrealSeaInfo.NameStrKey),
					content = ConfigDataUtils._0024kGb(configDataUnrealSeaInfo.ScenarioStrKey)
				});
			}
		}
	}
}
