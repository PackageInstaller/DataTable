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

public class ArenaBattleReportUIController : UIControllerBase
{
	private CommonItemIconUIController m_defendRewardItem;

	private readonly List<ArenaBattleReportInfoWrap> m_arenaReportInfos = new List<ArenaBattleReportInfoWrap>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_commonUIState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_blackBGButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./Detail/PlayListSrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected EasyObjectPool m_reportItemPool;

	[AutoBind("./Detail/PlayListSrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected LoopVerticalScrollRect m_reportLoopScrollRect;

	[AutoBind("./Detail/ReportItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_reportItemPrefab;

	[AutoBind("./Detail/NoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_reportNonePanel;

	[AutoBind("./Detail/RewardGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_defendRewardParent;

	[AutoBind("./Detail/RewardGroup/GetRewardButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_defendRewardButton;

	public bool IsEnable => m_commonUIState.gameObject.activeSelf;

	public event Action<ulong> EventOnRevengeButtonClick;

	public event Action<ulong> EventOnShareButtonClick;

	public event Action<ArenaBattleReportInfo> EventOnReviewButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_closeButton", OnCloseButtonClick);
		SetButtonClickListener("m_blackBGButton", OnCloseButtonClick);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_reportItemPrefab);
		m_reportItemPool.EventOnPoolObjectCreated += OnReportItemPoolObjectCreated;
		m_reportItemPool.CreatePools();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_defendRewardParent);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		m_defendRewardItem = gameObject.GetComponent<CommonItemIconUIController>();
		m_defendRewardItem.RegisterDefaultItemClick();
		m_commonUIState.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		base.Clear();
		if (m_arenaReportInfos != null)
		{
			m_arenaReportInfos.Clear();
		}
		if (m_defendRewardItem != null)
		{
			UnityEngine.Object.Destroy(m_defendRewardItem.gameObject);
			m_defendRewardItem = null;
		}
	}

	public void UpdateReportItemList(List<ArenaBattleReportInfo> p1)
	{
		m_commonUIState.SetToUIStateExtra((p1.Count == 0) ? "ShowNone" : "Show", p2: false, p3: false);
		m_arenaReportInfos.Clear();
		p1.ForEach((ArenaBattleReportInfo reportInfo) =>
		{
			m_arenaReportInfos.Add(new ArenaBattleReportInfoWrap
			{
				ReportInfo = reportInfo
			});
		});
		m_arenaReportInfos.Sort((ArenaBattleReportInfoWrap arenaBattleReportInfoWrap, ArenaBattleReportInfoWrap arenaBattleReportInfoWrap2) => (arenaBattleReportInfoWrap.ReportInfo.CreateTime <= arenaBattleReportInfoWrap2.ReportInfo.CreateTime) ? 1 : (-1));
		m_reportLoopScrollRect.totalCount = m_arenaReportInfos.Count;
		m_reportLoopScrollRect.RefillCells();
	}

	public void UpdateArenaDefendRewardInfo(int p1)
	{
		if (p1 > 0)
		{
			int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ArenaDefendRewardItemId);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
			BagItem bagItem = new BagItem();
			if (configDataItemInfo != null)
			{
				bagItem.m_itemId = num;
				bagItem.m_type = configDataItemInfo.ItemType;
			}
			bagItem.m_count = p1;
			m_defendRewardButton.SetActiveSafely(p2: true);
			m_defendRewardItem.SetActiveSafely(p2: true);
			m_defendRewardItem.SetItemInfo(bagItem);
		}
		else
		{
			m_defendRewardButton.SetActiveSafely(p2: false);
			m_defendRewardItem.SetActiveSafely(p2: false);
		}
	}

	private void OnReportItemPoolObjectCreated(string p1, GameObject p2)
	{
		ArenaBattleReportItemUIController arenaBattleReportItemUIController = GameObjectUtility.AddControllerToGameObject<ArenaBattleReportItemUIController>(p2);
		arenaBattleReportItemUIController.Init();
		arenaBattleReportItemUIController.RegisterItemNeedFillEvent(OnReportItemNeedFill);
		arenaBattleReportItemUIController.RegisterRevengeOnClickEvent(OnReportRevengeButtonClick);
		arenaBattleReportItemUIController.RegisterReviewOnClickEvent(OnReportReviewButtonClick);
		arenaBattleReportItemUIController.RegisterShareOnClickEvent(OnReportShareButtonClick);
	}

	private void OnReportItemNeedFill(UIControllerBase p1)
	{
		ArenaBattleReportItemUIController arenaBattleReportItemUIController = p1 as ArenaBattleReportItemUIController;
		if (!(arenaBattleReportItemUIController == null))
		{
			int itemIndex = arenaBattleReportItemUIController.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_arenaReportInfos.Count)
			{
				arenaBattleReportItemUIController.UpdateView(m_arenaReportInfos.get_Item(itemIndex), itemIndex);
			}
			else
			{
				Debug.LogError("[arena] report index out of range exception");
			}
		}
	}

	private void OnReportRevengeButtonClick(ulong p1)
	{
		if (ArenaHelper._0024Ueb())
		{
			m_commonUIState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
			{
				m_commonUIState.SetActiveSafely(p2: false);
			});
		}
		if (EventOnRevengeButtonClick != null)
		{
			EventOnRevengeButtonClick(p1);
		}
	}

	private void OnReportReviewButtonClick(ArenaBattleReportInfo p1)
	{
		if (EventOnReviewButtonClick != null)
		{
			EventOnReviewButtonClick(p1);
		}
	}

	private void OnReportShareButtonClick(ulong p1)
	{
		if (EventOnShareButtonClick != null)
		{
			EventOnShareButtonClick(p1);
		}
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		m_commonUIState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			m_commonUIState.SetActiveSafely(p2: false);
		});
	}
}
