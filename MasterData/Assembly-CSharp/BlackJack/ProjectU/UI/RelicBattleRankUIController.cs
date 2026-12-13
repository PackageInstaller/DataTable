using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RelicBattleRankUIController : CommonActivityRankUIController
{
	private List<RelicBattleCompletedInfo> m_records;

	private RelicBattleRankUICharTipController m_charTipCtrl;

	private RelicBattleRankUISkillTipController m_skillTipCtrl;

	private RelicBattleRankUIAllTipController m_allTipCtrl;

	private RelicBattleSeasonsController m_seasonCtrl;

	private Vector3 m_clickCtrlWorldPos;

	public Action<string> EventOnDetailBtnClick;

	public Action<int> EventOnSeasonBtnClick;

	[AutoBind("./Detail/ContentGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_seasonPanel;

	[AutoBind("./ZhenRongPanel", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_charTipPanel;

	[AutoBind("./YiJiPanel", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_skillTipPanel;

	private RelicBattleRankUICharTipController CharTipCtrl
	{
		get
		{
			if (null == m_charTipCtrl)
			{
				m_charTipCtrl = GameObjectUtility.AddControllerToGameObject<RelicBattleRankUICharTipController>(m_charTipPanel);
			}
			return m_charTipCtrl;
		}
	}

	private RelicBattleRankUISkillTipController SkillTipCtrl
	{
		get
		{
			if (null == m_skillTipCtrl)
			{
				m_skillTipCtrl = GameObjectUtility.AddControllerToGameObject<RelicBattleRankUISkillTipController>(m_skillTipPanel);
			}
			return m_skillTipCtrl;
		}
	}

	private RelicBattleRankUIAllTipController AllTipCtrl
	{
		get
		{
			if (null == m_allTipCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/LingQiZhanPrefab_ABS/LingQiShangHaiUIPrefab.prefab"), transform);
				m_allTipCtrl = GameObjectUtility.AddControllerToGameObject<RelicBattleRankUIAllTipController>(gameObject);
			}
			return m_allTipCtrl;
		}
	}

	protected override void InitOnBindFieldsCompleted()
	{
		GameObjectUtility.AddControllerToGameObject<RelicBattleRankListItemController>(ScrollPool.poolInfo[0].prefab);
		ScrollPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		ScrollPool.CreatePools();
		m_selfItemCtrl = GameObjectUtility.AddControllerToGameObject<RelicBattleRankListItemController>(SelfItem);
		m_selfItemCtrl.EventOnPlayerStrongCharClick = OnSelfDetailBtnClick;
		m_seasonCtrl = GameObjectUtility.AddControllerToGameObject<RelicBattleSeasonsController>(m_seasonPanel);
		m_seasonCtrl.OnSelectSeasonEvent = OnSeasonSelectBtnClick;
	}

	protected override void OnPoolObjectCreated(string _1, GameObject _1)
	{
		RankingListItemController component = _1.GetComponent<RankingListItemController>();
		component.Init(component);
		component.EventOnUIItemNeedFill = OnUIItemNeedFill;
		component.EventOnUIItemClick = OnUIItemClick;
		component.EventOnPlayerStrongCharClick = OnPlayerDetailBtnClick;
	}

	protected override void OnUIItemNeedFill(UIControllerBase _1)
	{
		base.OnUIItemNeedFill(_1);
		RelicBattleRankListItemController relicBattleRankListItemController = _1 as RelicBattleRankListItemController;
		RankingListPlayerInfo playerInfo = RankingListUIUtil.GetPlayerInfo(m_rankingListInfo, relicBattleRankListItemController.ItemIndex);
		if (playerInfo != null && playerInfo.UserSummary != null)
		{
			relicBattleRankListItemController.UpdateRelicBattleRecordInfo(playerInfo.UserSummary.UserId, m_rankingListInfo.RankingListType, m_rankingListInfo, m_records);
		}
	}

	public void UpdateRelicRank(RankingListType _1, int _1, RankingListInfo _1, List<RelicBattleCompletedInfo> _1)
	{
		m_records = _1;
		m_seasonCtrl.UpdatePanel(_1);
		m_seasonCtrl.ShowOrHidePanel(false, true);
		UpdateRankingList(_1, _1);
		(m_selfItemCtrl as RelicBattleRankListItemController).UpdateRelicBattleRecordInfo(GameStaticVar.gamePlayer._0024PeD(), _1, _1, m_records);
	}

	public void ShowDetailTip(RankingListType _1, int _1, RelicBattleCompletedInfo _1)
	{
		if (_1 == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RelicBattleRankNoRecordTip);
			return;
		}
		if (_1 == RankingListType.RankingListType_RelicBattleTotalDamage)
		{
			AllTipCtrl.ShowOrHidePanel(true, false);
			AllTipCtrl.UpdatePanel(_1, _1);
		}
		if (_1 == RankingListType.RankingListType_RelicBattleSkillDamage)
		{
			SkillTipCtrl.ShowOrHidePanel(true, false);
			Vector2 alignAnchorPos = CommonUITask.GetAlignAnchorPos(SkillTipCtrl.m_detailRoot, m_clickCtrlWorldPos, false, true);
			SkillTipCtrl.UpdatePanel(_1, _1);
			SkillTipCtrl.m_detailRoot.anchoredPosition = alignAnchorPos;
		}
		if (_1 == RankingListType.RankingListType_RelicBattleCharDamage)
		{
			CharTipCtrl.ShowOrHidePanel(true, false);
			Vector2 alignAnchorPos2 = CommonUITask.GetAlignAnchorPos(CharTipCtrl.m_detailRoot, m_clickCtrlWorldPos, false, true);
			CharTipCtrl.UpdatePanel(_1, _1);
			CharTipCtrl.m_detailRoot.anchoredPosition = alignAnchorPos2;
		}
	}

	private void OnPlayerDetailBtnClick(UIControllerBase _1)
	{
		RankingListItemController rankingListItemController = _1 as RankingListItemController;
		RankingListPlayerInfo rankingListPlayerInfo = ((m_rankingListInfo != null && m_rankingListInfo.PlayerList.Count > rankingListItemController.ItemIndex) ? m_rankingListInfo.PlayerList.get_Item(rankingListItemController.ItemIndex) : null);
		if (rankingListPlayerInfo != null)
		{
			m_clickCtrlWorldPos = _1.transform.position;
			if (EventOnDetailBtnClick != null)
			{
				EventOnDetailBtnClick(rankingListPlayerInfo.UserSummary.UserId);
			}
		}
	}

	private void OnSelfDetailBtnClick(UIControllerBase _1)
	{
		m_clickCtrlWorldPos = _1.transform.position;
		if (EventOnDetailBtnClick != null)
		{
			EventOnDetailBtnClick(GameStaticVar.gamePlayer._0024PeD());
		}
	}

	private void OnSeasonSelectBtnClick(int _1)
	{
		if (EventOnSeasonBtnClick != null)
		{
			EventOnSeasonBtnClick(_1);
		}
	}
}
