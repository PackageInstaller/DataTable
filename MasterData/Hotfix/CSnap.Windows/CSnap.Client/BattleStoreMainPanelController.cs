#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using Model;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using cfg;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class BattleStoreMainPanelController : ABattlePanelController
{
	private enum eLanguageID : ulong
	{
		LevelTitle = 8011uL,
		CDTips = 12058uL,
		RefreshTip = 12082uL,
		RoleBD = 12071uL,
		NormalBD = 29001uL,
		Purchase_Buy = 12084uL,
		Purchase_Sell = 12085uL,
		Purchase_FullSlot = 12086uL,
		Purchase_CD = 12087uL,
		Purchase_CurrencyNotEnough = 12088uL,
		Purchase_SoldOut = 12090uL,
		RoleCaptive = 12089uL,
		StoreLevelTip = 12097uL,
		StoreMaxLevelTip = 13106uL,
		BuyLimit = 13108uL
	}

	[Flags]
	private enum eInvalidType : ushort
	{
		None = 0,
		SoldOut = 1,
		ShowCD = 2,
		SlotFull = 4,
		LessCurrency = 8,
		End = SoldOut | LessCurrency
	}

	private MonoBattleStoreMainPanelController _monoData;

	private const uint ProcessInterval = 15u;

	private const int CommonBDSlotNum = 8;

	private int ReplaceAniDelayTime;

	private const string RoleBDSlotRefreshAniName = "Ani_BattleStoreMainPanelController_btn_roleBdSlot_Re";

	private const string LevelUpAniName = "Ani_BattleStoreMainPanelController_LevelUp";

	private World m_world;

	private Entity m_playerEntity;

	private PlayerStoreComponent m_storeComponent;

	private PlayerBDDataComponent m_bdDataComponent;

	private ModelBattleStore m_modelStore;

	private Animation m_rootAni;

	private Canvas m_refreshTipsCanvas;

	private List<BattleStoreNormalBDSlotItem> m_listNormalBDSlots = new List<BattleStoreNormalBDSlotItem>(8);

	private List<BattleStoreGoodsItem_RoleBD> m_listRoleBDGoods = new List<BattleStoreGoodsItem_RoleBD>(4);

	private List<BattleStoreGoodsItem_NormalBD> m_listNormalBDGoods = new List<BattleStoreGoodsItem_NormalBD>(4);

	private List<BattleStoreSwitchBDSlot> m_listSwitchBDSlots = new List<BattleStoreSwitchBDSlot>(8);

	private BDNormalCardItem m_SwitchNormalGoods;

	private bool m_GoodsInit;

	private bool m_isListener;

	private int CurrencyId;

	private int BaseRoleId;

	private int RoleSkinId;

	private int cur_level;

	private bool showSwitchPanel;

	private bool selectIsRole;

	private int cur_selectBDSlot = -1;

	private int cur_selectGoodsSlot = -1;

	private int cur_selectBDId;

	private bool cur_showSuit;

	private int cur_targetGoodsIndex;

	private GoodsInfo cur_targetGoods;

	private bool m_showRefreshLimit;

	private bool m_canFreeRefresh;

	private bool m_canCostRefresh;

	private bool m_showRefreshCD;

	private bool m_refreshTimesFull;

	private uint _lastProcessFrame;

	private bool m_roleSlotEnough;

	private bool m_normalSlotEnough;

	private HudState _hudState = HudState.GameResultHideUI | HudState.TimelineHideUI;

	private bool hasRoleRecommand;

	private bool hasNormalRecommand;

	private Image img_suitBg;

	private int roleStoreGroupId;

	private int normalStoreGroupId;

	private const int ExpAniLifeSpeed = 3;

	private bool isPlayingExpAni;

	private bool isLevelUp;

	private float m_fadeSpeed;

	private float m_targetProgress;

	private const string Ani_SwitchPanel_IN = "Ani_BattleStoreMainPanelController_Switch_In";

	private const string Ani_SwitchPanel_OUT = "Ani_BattleStoreMainPanelController_Switch_Out";

	private const string Ani_RefreshStore = "Ani_BattleStoreMainWindowController_Refresh";

	private const string Ani_Recommand_In = "Ani_BattleStore_Recommand_In";

	private const string Ani_Recommand_Loop = "Ani_BattleStore_Recommand_Loop";

	private const string Audio_ChoosePanel_Open = "play_ui_bd_switchdialog_open";

	private const string Audio_ChoosePanel_Close = "play_ui_bd_switchdialog_close";

	private const string Audio_Store_LevelUp = "play_ui_bd_effect_levelup";

	private uint _audioChoosePanel;

	private Animation ani_roleBDSlot;

	private Animation ani_btnRefresh;

	private Animation ani_storePanel;

	private Animation ani_switchPanel;

	private Animation ani_replacePanel;

	private Animation ani_roleBDRecommand;

	private uint roleRecommandTimer;

	private GameObject[] go_nmlBDRecommand;

	private Animation[] ani_nmlBDRecommand;

	private uint nmlRecommandTimer;

	private Animation ani_replaceSelect;

	private uint replaceAniPlayFrame;

	private UnityAction _onClickHelpBtn;

	private UnityAction _onClickReturnBtn;

	private UnityAction _onClickRefreshBtn;

	private UnityAction _onClickRoleBDSlot;

	private UnityAction _onClickChooseBD;

	private UnityAction _onClickChooseCancel;

	private UnityAction _onQuickBuySwitch;

	private UnityAction _onQuickBuyHelp;

	private Action<bool> _onConnectionSuccess;

	private Action<bool> _OnStoreRefresh;

	private Action<int, GoodsInfo, bool> _OnGoodsRefresh;

	private Action<IngameStorePreorderInfo, IngameStorePreorderInfo> _OnPreorderInfoChange;

	private Action<int, int, int> _OnExpChange;

	private Action _OnSelectGoods;

	private Action<int, GoodsInfo> _OpenChoosePanel;

	private Action _OnPlayerDead;

	private Callback<FEnterBackPackInfo> _OnItemEnterBackPack;

	private PlayerBDDataComponent_RoleBDGrooveList_OnRepNotify.ComponentFiled_RoleBDGrooveList_WillModify _onRoleBDGrooveRefresh;

	private PlayerBDDataComponent_BDGrooveList_OnRepNotify.ComponentFiled_BDGrooveList_WillModify _onBDGrooveRefresh;

	protected override bool ExecuteInOBMode => false;

	protected override bool CanOpenInOBMode => false;

	protected override bool ExecuteWhenDisconnected => false;

	private bool IsValid
	{
		get
		{
			if (m_storeComponent != null)
			{
				return m_bdDataComponent != null;
			}
			return false;
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		m_modelStore = ModelFacade4Battle.GetModel<ModelBattleStore>();
		CurrencyId = m_modelStore.CurrencyId;
		m_showRefreshLimit = !m_modelStore.RefreshTimesIsHide;
		m_canFreeRefresh = m_modelStore.RefreshTimes > 0;
		m_canCostRefresh = m_modelStore.RefreshCost >= 0;
		m_world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		m_playerEntity = PawnUtil.LocalPlayerEntity(m_world);
		if (m_playerEntity != null)
		{
			m_storeComponent = m_playerEntity.GetComponent<PlayerStoreComponent, Game>();
			m_bdDataComponent = m_playerEntity.GetComponent<PlayerBDDataComponent, Game>();
			if (m_storeComponent != null)
			{
				m_modelStore.RefreshTimes = m_storeComponent.refresh_timesLimit;
			}
		}
		if (!m_isListener)
		{
			m_isListener = true;
			Signals.Get<ReconnectBattleSignal>().AddListener(_onConnectionSuccess);
			Signals.Get<BattleStoreRefreshSignal>().AddListener(_OnStoreRefresh);
			Signals.Get<BattleStoreRefreshSingleSignal>().AddListener(_OnGoodsRefresh);
			Signals.Get<BattleStorePreorderChangeSignal>().AddListener(_OnPreorderInfoChange);
			Signals.Get<BattleStoreLevelRefreshSignal>().AddListener(_OnExpChange);
			Signals.Get<BattleStoreSelectSignal>().AddListener(_OnSelectGoods);
			Signals.Get<BattleStoreSwitchSignal>().AddListener(_OpenChoosePanel);
			Signals.Get<OnLocalPlayerDeadSignal>().AddListener(_OnPlayerDead);
			m_world.GetService<IMessageSystem>("MessageService")?.AddListenerCB(9006u, _OnItemEnterBackPack);
			AddCompListener();
			AddUpdate();
		}
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		ani_storePanel.enabled = true;
		ani_storePanel.get_Item("Ani_BattleStoreMainWindowController_Refresh").time = 1f;
		ani_storePanel.Sample();
		if (ReplaceAniDelayTime == 0)
		{
			GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(91009);
			if (gameConst != null)
			{
				ReplaceAniDelayTime = gameConst.IntData;
			}
		}
	}

	protected override void OnClose()
	{
		m_isListener = false;
		Signals.Get<ReconnectBattleSignal>().RemoveListener(_onConnectionSuccess);
		Signals.Get<BattleStoreRefreshSignal>().RemoveListener(_OnStoreRefresh);
		Signals.Get<BattleStoreRefreshSingleSignal>().RemoveListener(_OnGoodsRefresh);
		Signals.Get<BattleStorePreorderChangeSignal>().RemoveListener(_OnPreorderInfoChange);
		Signals.Get<BattleStoreLevelRefreshSignal>().RemoveListener(_OnExpChange);
		Signals.Get<BattleStoreSelectSignal>().RemoveListener(_OnSelectGoods);
		Signals.Get<BattleStoreSwitchSignal>().RemoveListener(_OpenChoosePanel);
		Signals.Get<OnLocalPlayerDeadSignal>().RemoveListener(_OnPlayerDead);
		m_world.GetService<IMessageSystem>("MessageService")?.RemoveListenerCB(9006u, _OnItemEnterBackPack);
		RemoveCompListener();
		m_modelStore.CheckNextShowValue(m_storeComponent, BackPackUtils.GetItemNum(m_world, m_playerEntity, CurrencyId), clearCache: true);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		RemoveUpdate();
		cur_level = 0;
		ani_roleBDSlot.Stop();
		ani_roleBDSlot.get_Item("Ani_BattleStoreMainPanelController_btn_roleBdSlot_Re").enabled = true;
		ani_roleBDSlot.get_Item("Ani_BattleStoreMainPanelController_btn_roleBdSlot_Re").time = 0f;
		ani_roleBDSlot.Sample();
		StopRoleAniRecommand();
		StopNmlAniRecommand();
		ani_storePanel.enabled = true;
		ani_storePanel.get_Item("Ani_BattleStoreMainWindowController_Refresh").time = 1f;
		ani_storePanel.Sample();
	}

	private void AddCompListener()
	{
		if (m_bdDataComponent != null)
		{
			m_bdDataComponent.OnRep_RoleBDGrooveList.AddOnRepListener(_onRoleBDGrooveRefresh);
			m_bdDataComponent.OnRep_BDGrooveList.AddOnRepListener(_onBDGrooveRefresh);
		}
	}

	private void RemoveCompListener()
	{
		if (m_bdDataComponent != null)
		{
			m_bdDataComponent.OnRep_RoleBDGrooveList.RemoveOnRepListener(_onRoleBDGrooveRefresh);
			m_bdDataComponent.OnRep_BDGrooveList.RemoveOnRepListener(_onBDGrooveRefresh);
		}
	}

	public override void OnMonitoredHudStateChange()
	{
		base.OnMonitoredHudStateChange();
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void OnShow()
	{
		SendStoreStateChangeMsg(isOpen: true);
		MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.FullScreenHideUI, value: true);
		if (m_playerEntity == null)
		{
			onConnectionSuccess(isSuccess: true);
		}
		if (m_playerEntity != null)
		{
			PlayerRoleConfigComponent component = m_playerEntity.GetComponent<PlayerRoleConfigComponent, Game>();
			if (component == null)
			{
				return;
			}
			BaseRoleId = (int)component.RoleDatas.get_Item(0).RoleId;
			RoleSkinId = component.RoleDatas.get_Item(0).RoleSkinID;
			InitStorePanel();
			ChooseCancel();
			bool flag = cur_selectGoodsSlot > -1;
			int num = ((!flag) ? cur_selectBDSlot : cur_selectGoodsSlot);
			if (num >= 0)
			{
				SetItemSelect(flag, selectIsRole, num, isSelect: true);
			}
			DrawDetailPanel();
		}
		if (MonoSingleton<GameSettingManager>.Instance.s_BDStoreQuickBuyEnabled == 0)
		{
			UIUtils.SetActive(_monoData.goOpen, flag: false);
			UIUtils.SetActive(_monoData.goClose, flag: true);
		}
		else
		{
			UIUtils.SetActive(_monoData.goOpen, flag: true);
			UIUtils.SetActive(_monoData.goClose, flag: false);
		}
	}

	protected override void OnHide()
	{
		SendStoreStateChangeMsg(isOpen: false);
		MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.FullScreenHideUI, value: false);
		m_modelStore.SelectGoods(InGameGoodsType.None, 0);
	}

	protected override void OnBattleUpdate()
	{
		base.OnBattleUpdate();
		UpdateRefreshTimes();
		if (isPlayingExpAni)
		{
			ExcuteExpAni(Time.deltaTime);
		}
		if (!showSwitchPanel || m_world.CommandFrame < replaceAniPlayFrame || _monoData.transSwitchSelectAni.gameObject.activeSelf)
		{
			return;
		}
		_monoData.transSwitchSelectAni.gameObject.SetActive(value: true);
		ani_replaceSelect.Play();
		int index = 0;
		int num = 6;
		for (int i = 0; i < 8; i++)
		{
			PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(m_bdDataComponent.BDGrooveList.get_Item(i));
			if (passiveSkillGroup != null && passiveSkillGroup.GradeLevel < num)
			{
				index = i;
				num = passiveSkillGroup.GradeLevel;
			}
		}
		_monoData.transSwitchSelectAni.localPosition = m_listSwitchBDSlots.get_Item(index).transform.localPosition;
	}

	protected override void OnReset()
	{
	}

	protected override void OnClear()
	{
		base.OnClear();
		for (int i = 0; i < m_listRoleBDGoods.Count; i++)
		{
			m_listRoleBDGoods.get_Item(i).Clear();
		}
		for (int j = 0; j < m_listNormalBDGoods.Count; j++)
		{
			m_listNormalBDGoods.get_Item(j).Clear();
		}
		for (int k = 0; k < m_listNormalBDSlots.Count; k++)
		{
			m_listNormalBDSlots.get_Item(k).Clear();
		}
		for (int l = 0; l < m_listSwitchBDSlots.Count; l++)
		{
			m_listSwitchBDSlots.get_Item(l).Clear();
		}
	}

	private void DrawTopPanel()
	{
		RefreshStoreLevel(m_storeComponent.curExp, m_storeComponent.curExp, playAni: false);
		RefreshRefreshTimes();
		int itemNum = BackPackUtils.GetItemNum(m_world, m_playerEntity.ID, CurrencyId);
		UpdateCurrency(itemNum);
	}

	private void InitGroovyPanel()
	{
		m_listNormalBDSlots.Clear();
		_monoData.listNormalBDSlot.BeginPreloadedItemsUsage();
		for (int i = 0; i < 8; i++)
		{
			GameObject nextPreloadedItem = _monoData.listNormalBDSlot.GetNextPreloadedItem();
			if (nextPreloadedItem != null)
			{
				BattleStoreNormalBDSlotItem component = nextPreloadedItem.GetComponent<BattleStoreNormalBDSlotItem>();
				if (component != null)
				{
					component.SetCallback(OnClickNormalBDSlot);
					m_listNormalBDSlots.Add(component);
				}
			}
		}
		_monoData.listNormalBDSlot.FinishPreloadedItemsUsage();
		InitStoreGroupLimit();
	}

	private void DrawGroovyPanel()
	{
		RefreshRoleInfo();
		RefreshRoleBDSlot();
		RefreshNormalBDSlot();
	}

	private void InitStorePanel()
	{
		_monoData.listRoleTag.BeginPreloadedItemsUsage();
		_monoData.listRoleTag.FinishPreloadedItemsUsage();
		if (m_listRoleBDGoods.Count == 0)
		{
			BattleStoreGoodsItem_RoleBD component = _monoData.goRoleBDGoodsItem1.GetComponent<BattleStoreGoodsItem_RoleBD>();
			if (component != null)
			{
				m_listRoleBDGoods.Add(component);
			}
			component = _monoData.goRoleBDGoodsItem2.GetComponent<BattleStoreGoodsItem_RoleBD>();
			if (component != null)
			{
				m_listRoleBDGoods.Add(component);
			}
			component = _monoData.goRoleBDGoodsItem3.GetComponent<BattleStoreGoodsItem_RoleBD>();
			if (component != null)
			{
				m_listRoleBDGoods.Add(component);
			}
		}
		if (m_listNormalBDGoods.Count == 0)
		{
			BattleStoreGoodsItem_NormalBD component2 = _monoData.goNormalBDGoodsItem1.GetComponent<BattleStoreGoodsItem_NormalBD>();
			if (component2 != null)
			{
				m_listNormalBDGoods.Add(component2);
			}
			component2 = _monoData.goNormalBDGoodsItem2.GetComponent<BattleStoreGoodsItem_NormalBD>();
			if (component2 != null)
			{
				m_listNormalBDGoods.Add(component2);
			}
			component2 = _monoData.goNormalBDGoodsItem3.GetComponent<BattleStoreGoodsItem_NormalBD>();
			if (component2 != null)
			{
				m_listNormalBDGoods.Add(component2);
			}
		}
	}

	private void DrawStorePanel(bool isRefresh)
	{
		int roundIdx = MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<GameStateComponent>().CurrentRound - 1;
		bool flag = DrawStoreGroupLimit(roleStoreGroupId, roundIdx, m_storeComponent.remainRoleBdBuyTimes, _monoData.txtRoleLimit);
		bool flag2 = DrawStoreGroupLimit(normalStoreGroupId, roundIdx, m_storeComponent.remainNormalBdBuyTimes, _monoData.txtNormalLimit);
		UIUtils.SetActive(_monoData.layoutRoleLimit.gameObject, flag);
		if (flag)
		{
			_monoData.layoutRoleLimit.RefreshLayout();
		}
		UIUtils.SetActive(_monoData.layoutNormalLimit.gameObject, flag2);
		if (flag2)
		{
			_monoData.layoutNormalLimit.RefreshLayout();
		}
		int itemNum = BackPackUtils.GetItemNum(m_world, m_playerEntity.ID, CurrencyId);
		bool disable = m_storeComponent.remainRoleBdBuyTimes <= 0;
		m_roleSlotEnough = !HaveEmptySlot(isRole: true);
		for (int i = 0; i < m_listRoleBDGoods.Count; i++)
		{
			if (m_storeComponent.roleBDGoodsList.Count > i)
			{
				bool isPreorder = m_storeComponent.preorderInfo.goodsType == InGameGoodsType.SpBD && m_storeComponent.preorderInfo.goodsIdx == i;
				m_listRoleBDGoods.get_Item(i).ShowItemView(i, m_storeComponent.roleBDGoodsList.get_Item(i), BaseRoleId, m_roleSlotEnough, isPreorder);
				m_listRoleBDGoods.get_Item(i).CheckCurrencyEnough(itemNum, force: true);
				m_listRoleBDGoods.get_Item(i).SetDisable(disable);
				m_listRoleBDGoods.get_Item(i).DoRefreshAni(!isRefresh);
			}
			else
			{
				m_listRoleBDGoods.get_Item(i).ShowEmpty();
			}
		}
		DrawRecommandTag(InGameGoodsType.SpBD);
		disable = m_storeComponent.remainNormalBdBuyTimes <= 0;
		m_normalSlotEnough = !HaveEmptySlot(isRole: false);
		for (int j = 0; j < m_listNormalBDGoods.Count; j++)
		{
			if (m_storeComponent.normalBDGoodsList.Count > j)
			{
				bool isPreorder2 = m_storeComponent.preorderInfo.goodsType == InGameGoodsType.NmlBD && m_storeComponent.preorderInfo.goodsIdx == j;
				m_listNormalBDGoods.get_Item(j).ShowItemView(j, m_storeComponent.normalBDGoodsList.get_Item(j), BaseRoleId, m_normalSlotEnough, isPreorder2, m_modelStore.HasSuitTagFunc);
				m_listNormalBDGoods.get_Item(j).CheckCurrencyEnough(itemNum, force: true);
				m_listNormalBDGoods.get_Item(j).SetDisable(disable);
				m_listNormalBDGoods.get_Item(j).DoRefreshAni(!isRefresh);
			}
			else
			{
				m_listNormalBDGoods.get_Item(j).ShowEmpty();
			}
		}
		DrawRecommandTag(InGameGoodsType.NmlBD);
		CheckSelect();
	}

	private void InitStoreGroupLimit()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Tables tables = PbConfigManager.GetTables();
		GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>();
		GameStoreMode gameStoreMode = tables.TbGameStoreMode.Get((int)singletonComponent.GameMode);
		for (int i = 0; i < gameStoreMode.GroupIds.Count; i++)
		{
			GameStoreGroup gameStoreGroup = tables.TbGameStoreGroup.Get(gameStoreMode.GroupIds.get_Item(i));
			if (gameStoreGroup != null)
			{
				switch ((InGameGoodsType)(ushort)gameStoreGroup.ItemType.get_Item(0))
				{
				case InGameGoodsType.SpBD:
					roleStoreGroupId = gameStoreGroup.Id;
					break;
				case InGameGoodsType.NmlBD:
					normalStoreGroupId = gameStoreGroup.Id;
					break;
				}
			}
		}
	}

	private bool DrawStoreGroupLimit(int grpId, int roundIdx, int remain, UITextMeshPro text)
	{
		int num = 0;
		GameStoreGroup gameStoreGroup = PbConfigManager.GetTables().TbGameStoreGroup.Get(grpId);
		switch (gameStoreGroup.RoundResetType)
		{
		case 1:
		{
			int num2 = math.min(gameStoreGroup.BuyLimitArr.Count, roundIdx + 1);
			for (int i = 0; i < num2; i++)
			{
				if (gameStoreGroup.BuyLimitArr.get_Item(i) < 0)
				{
					num = gameStoreGroup.BuyLimitArr.get_Item(i);
					break;
				}
				num += gameStoreGroup.BuyLimitArr.get_Item(i);
			}
			break;
		}
		case 2:
			if (gameStoreGroup.BuyLimitArr.Count > roundIdx)
			{
				num = gameStoreGroup.BuyLimitArr.get_Item(roundIdx);
			}
			break;
		default:
			num = gameStoreGroup.BuyLimitArr.get_Item(0);
			break;
		}
		if (num < 0)
		{
			return false;
		}
		text.SetText(13108uL, $"{remain}/{num}");
		return true;
	}

	private void DrawRecommandTag(InGameGoodsType goodsType)
	{
		if (MonoSingleton<GameSettingManager>.Instance.s_BDStoreRecommandEnabled == 0)
		{
			hasRoleRecommand = true;
			hasNormalRecommand = true;
			StopRoleAniRecommand();
			StopNmlAniRecommand();
			UpdateRefreshHighlight();
			return;
		}
		switch (goodsType)
		{
		case InGameGoodsType.SpBD:
		{
			if (m_storeComponent.remainRoleBdBuyTimes > 0 && m_modelStore.GetRoleBDRecommand(m_storeComponent, out var recommandIdx))
			{
				_monoData.goRoleRecommand.transform.localPosition = m_listRoleBDGoods.get_Item(recommandIdx).transform.localPosition;
				DoRoleAniRecommand();
			}
			else
			{
				StopRoleAniRecommand();
			}
			break;
		}
		case InGameGoodsType.NmlBD:
			RefreshNmlAniRecommand();
			break;
		}
		UpdateRefreshHighlight();
	}

	private void InitReplacePanel()
	{
		m_listSwitchBDSlots.Clear();
		_monoData.listGroovyBD.BeginPreloadedItemsUsage();
		for (int i = 0; i < m_bdDataComponent.BDGrooveList.Count; i++)
		{
			GameObject nextPreloadedItem = _monoData.listGroovyBD.GetNextPreloadedItem();
			if (nextPreloadedItem != null)
			{
				BattleStoreSwitchBDSlot component = nextPreloadedItem.GetComponent<BattleStoreSwitchBDSlot>();
				if (component != null)
				{
					component.SetCallback(OnClickNormalBDSlot, SendPurchaseMsg);
					m_listSwitchBDSlots.Add(component);
				}
			}
		}
		_monoData.listGroovyBD.FinishPreloadedItemsUsage();
	}

	private void DrawReplacePanel(int index, GoodsInfo targerGoods)
	{
		if (m_listSwitchBDSlots.Count == 0)
		{
			InitReplacePanel();
		}
		cur_targetGoodsIndex = index;
		cur_targetGoods = targerGoods;
		for (int i = 0; i < m_bdDataComponent.BDGrooveList.Count; i++)
		{
			m_listSwitchBDSlots.get_Item(i).ShowItemView(i, m_bdDataComponent.BDGrooveList.get_Item(i), BaseRoleId);
		}
		if (m_SwitchNormalGoods != null)
		{
			m_SwitchNormalGoods.SetData(targerGoods.actuaId, BaseRoleId, m_modelStore.HasSuitTagFunc);
			m_SwitchNormalGoods.SetPreorder(isActive: false);
		}
	}

	private void DrawDetailPanel()
	{
		if (cur_selectBDId == 0)
		{
			UIUtils.SetActive(_monoData.goNoSelect, flag: true);
			UIUtils.SetActive(_monoData.goSelectDetail, flag: false);
			return;
		}
		UIUtils.SetActive(_monoData.goNoSelect, flag: false);
		UIUtils.SetActive(_monoData.goSelectDetail, flag: true);
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(cur_selectBDId);
		if (passiveSkillGroup == null)
		{
			Log.Error($"[Store] PassiveSkillGroup not fount, id = {cur_selectBDId}.");
			return;
		}
		bool flag = passiveSkillGroup.RoleBaseID != 0;
		_ = passiveSkillGroup.GradeLevel;
		SetQualityImg(_monoData.imgIconBg, passiveSkillGroup.GradeLevel);
		if (img_suitBg == null)
		{
			img_suitBg = _monoData.layoutSuit.GetComponent<Image>();
		}
		if (passiveSkillGroup.BdTypeDesc > 0)
		{
			_monoData.txtSuit.SetText((ulong)passiveSkillGroup.BdTypeDesc);
			_monoData.txtSuit.color = Color.black;
			UIUtils.SetColor(img_suitBg, passiveSkillGroup.BdTypeColor);
		}
		else
		{
			ulong text = (ulong)((!flag) ? 29001 : 12071);
			_monoData.txtSuit.SetText(text);
			_monoData.txtSuit.color = UIUtils.Color_c1c1c1;
			img_suitBg.color = Color.black;
		}
		_monoData.layoutSuit.RefreshLayout();
		bool flag2 = passiveSkillGroup.CdTime > 0;
		if (flag2)
		{
			float num = (float)passiveSkillGroup.CdTime / 1000f;
			if (num == Mathf.Floor(num))
			{
				_monoData.txtState.SetText(12058uL, IntToStringCache.ToStringCached((int)num));
			}
			else
			{
				_monoData.txtState.SetText(12058uL, num.ToString("F1"));
			}
		}
		UIUtils.SetActive(_monoData.layoutState.gameObject, flag2);
		_monoData.layoutState.RefreshLayout();
		if (_monoData.listBdTags != null)
		{
			_monoData.listBdTags.BeginPreloadedItemsUsage();
			for (int i = 0; i < passiveSkillGroup.ShowTag.Count; i++)
			{
				GameObject nextPreloadedItem = _monoData.listBdTags.GetNextPreloadedItem();
				if (nextPreloadedItem != null)
				{
					InGameCommonBDTag component = nextPreloadedItem.GetComponent<InGameCommonBDTag>();
					bool showSuit = false;
					if (cur_showSuit)
					{
						showSuit = m_modelStore.HasSuitTagFunc != null && m_modelStore.HasSuitTagFunc(passiveSkillGroup.ShowTag.get_Item(i));
					}
					component.ShowItemView(passiveSkillGroup.ShowTag.get_Item(i), showSuit);
				}
			}
			_monoData.listBdTags.FinishPreloadedItemsUsage();
			if (_monoData.listBdTags.layoutGrp != null)
			{
				_monoData.listBdTags.layoutGrp.RefreshLayout();
			}
		}
		UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, _monoData.imgIcon);
		ulong text2 = (ulong)((!passiveSkillGroup.SkillGroupName.ContainsKey(passiveSkillGroup.RoleBaseID)) ? passiveSkillGroup.SkillGroupName.get_Item(0) : passiveSkillGroup.SkillGroupName.get_Item(passiveSkillGroup.RoleBaseID));
		_monoData.txtName.SetText(text2);
		ulong text3 = (ulong)((!passiveSkillGroup.SkillGroupDetailedDescribe.ContainsKey(passiveSkillGroup.RoleBaseID)) ? passiveSkillGroup.SkillGroupDetailedDescribe.get_Item(0) : passiveSkillGroup.SkillGroupDetailedDescribe.get_Item(passiveSkillGroup.RoleBaseID));
		_monoData.txtDesc.SetText(text3);
		_monoData.layoutName.RefreshLayout();
	}

	private void UpdateCurrency(int currencyNum)
	{
		if (currencyNum < 0)
		{
			currencyNum = 0;
		}
		_monoData.txtCurrency.SetText(currencyNum.ToString());
		ChangeRefreshBtnState(m_storeComponent.refresh_times, BackPackUtils.GetItemNum(m_world, m_playerEntity.ID, CurrencyId));
		if (showSwitchPanel)
		{
			return;
		}
		foreach (BattleStoreGoodsItem_RoleBD listRoleBDGood in m_listRoleBDGoods)
		{
			listRoleBDGood.CheckCurrencyEnough(currencyNum);
		}
		foreach (BattleStoreGoodsItem_NormalBD listNormalBDGood in m_listNormalBDGoods)
		{
			listNormalBDGood.CheckCurrencyEnough(currencyNum);
		}
	}

	private void RefreshStoreLevel(int oldExp, int newExp, bool playAni)
	{
		_monoData.aniLevel.Stop();
		_monoData.aniLevel.get_Item("Ani_BattleStoreMainPanelController_LevelUp").enabled = true;
		_monoData.aniLevel.get_Item("Ani_BattleStoreMainPanelController_LevelUp").normalizedTime = 1f;
		_monoData.aniLevel.Sample();
		if (cur_level == 0)
		{
			cur_level = m_storeComponent.curLevel;
		}
		else if (cur_level != m_storeComponent.curLevel)
		{
			isLevelUp = true;
		}
		if (playAni)
		{
			PlayExpAni(oldExp, newExp);
			return;
		}
		isPlayingExpAni = false;
		isLevelUp = false;
		m_modelStore.GetNextLevelExp(m_storeComponent.curExp, out var lastLvExp, out var nextNeedExp, out cur_level);
		float value = 1f;
		bool flag = nextNeedExp <= 0;
		SetStoreLevel(flag);
		if (!flag)
		{
			value = (float)(newExp - lastLvExp) / (float)nextNeedExp;
		}
		_monoData.sliderExpShadow.value = value;
		_monoData.sliderExp.value = value;
	}

	private void DoRoleAniRecommand()
	{
		hasRoleRecommand = true;
		UIUtils.SetActive(_monoData.goRoleRecommand, flag: true);
		ani_roleBDRecommand.get_Item("Ani_BattleStore_Recommand_In").time = 0f;
		ani_roleBDRecommand.Play("Ani_BattleStore_Recommand_In");
		if (roleRecommandTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(roleRecommandTimer);
		}
		roleRecommandTimer = MonoSingleton<TimerManager>.Instance.AddTimer(OnRoleAniRecommandInEnd, ani_roleBDRecommand.get_Item("Ani_BattleStore_Recommand_In").clip);
	}

	private void StopRoleAniRecommand()
	{
		hasRoleRecommand = false;
		UIUtils.SetActive(_monoData.goRoleRecommand, flag: false);
		if (roleRecommandTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(roleRecommandTimer);
		}
	}

	private void OnRoleAniRecommandInEnd()
	{
		ani_roleBDRecommand.get_Item("Ani_BattleStore_Recommand_In").time = 1f;
		ani_roleBDRecommand.Play("Ani_BattleStore_Recommand_In");
		ani_roleBDRecommand.Sample();
		ani_roleBDRecommand.Play("Ani_BattleStore_Recommand_Loop");
	}

	private void RefreshNmlAniRecommand()
	{
		hasNormalRecommand = false;
		if (m_storeComponent.remainNormalBdBuyTimes <= 0)
		{
			for (int i = 0; i < go_nmlBDRecommand.Length; i++)
			{
				UIUtils.SetActive(go_nmlBDRecommand[i], flag: false);
			}
			return;
		}
		for (int j = 0; j < m_storeComponent.normalBDGoodsList.Count; j++)
		{
			bool flag = m_storeComponent.normalBDGoodsList.get_Item(j).weight > 0;
			UIUtils.SetActive(go_nmlBDRecommand[j], flag);
			if (flag)
			{
				hasNormalRecommand = true;
				ani_nmlBDRecommand[j].get_Item("Ani_BattleStore_Recommand_In").time = 0f;
				ani_nmlBDRecommand[j].Play("Ani_BattleStore_Recommand_In");
			}
		}
		if (nmlRecommandTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(nmlRecommandTimer);
			nmlRecommandTimer = 0u;
		}
		if (hasNormalRecommand)
		{
			nmlRecommandTimer = MonoSingleton<TimerManager>.Instance.AddTimer(OnNmlAniRecommandInEnd, ani_nmlBDRecommand[0].get_Item("Ani_BattleStore_Recommand_In").clip);
		}
	}

	private void StopNmlAniRecommand()
	{
		hasNormalRecommand = false;
		if (nmlRecommandTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(nmlRecommandTimer);
		}
		for (int i = 0; i < m_storeComponent.normalBDGoodsList.Count; i++)
		{
			UIUtils.SetActive(go_nmlBDRecommand[i], flag: false);
		}
	}

	private void OnNmlAniRecommandInEnd()
	{
		for (int i = 0; i < m_storeComponent.normalBDGoodsList.Count; i++)
		{
			if (m_storeComponent.normalBDGoodsList.get_Item(i).weight > 0)
			{
				OnNmlAniRecommandInEnd_Internal(i);
			}
		}
	}

	private void OnNmlAniRecommandInEnd_Internal(int idx)
	{
		ani_nmlBDRecommand[idx].get_Item("Ani_BattleStore_Recommand_In").time = 1f;
		ani_nmlBDRecommand[idx].Play("Ani_BattleStore_Recommand_In");
		ani_nmlBDRecommand[idx].Sample();
		ani_nmlBDRecommand[idx].Play("Ani_BattleStore_Recommand_Loop");
	}

	private void PlayExpAni(int oldExp, int newExp)
	{
		if (m_modelStore.ExpIntervalList.Count < cur_level)
		{
			SetStoreLevel(isMax: true);
			return;
		}
		m_modelStore.GetNextLevelExp(newExp, out var lastLvExp, out var nextNeedExp, out var level);
		float value = _monoData.sliderExp.value;
		float num = 0f;
		if (level > cur_level)
		{
			num = 1f;
		}
		else
		{
			num = ((nextNeedExp <= 0) ? 1f : ((float)(newExp - lastLvExp) / (float)nextNeedExp));
		}
		_monoData.sliderExpShadow.value = num;
		m_targetProgress = num;
		m_fadeSpeed = (num - value) * 3f;
		isPlayingExpAni = true;
	}

	private void ExcuteExpAni(float dt)
	{
		float num = _monoData.sliderExp.value + m_fadeSpeed * dt;
		if (num >= m_targetProgress)
		{
			num = m_targetProgress;
			if (isLevelUp)
			{
				cur_level++;
				isLevelUp = cur_level < m_storeComponent.curLevel;
				PlayLevelUpAni();
				PlayExpAni(0, m_storeComponent.curExp);
			}
			else
			{
				isPlayingExpAni = false;
			}
		}
		_monoData.sliderExp.value = num;
	}

	private void PlayLevelUpAni()
	{
		_monoData.aniLevel.Play();
		AudioManager.Instance.PostVFXEvent("play_ui_bd_effect_levelup");
		bool storeLevel = m_modelStore.ExpIntervalList.Count < cur_level;
		SetStoreLevel(storeLevel);
	}

	private void SetStoreLevel(bool isMax)
	{
		_monoData.txtLevel.SetText(cur_level.ToString());
		if (isMax)
		{
			_monoData.txtLvTitle.color = UIUtils.StringToColor("f5e925");
			_monoData.txtLevel.color = UIUtils.StringToColor("f5e925");
			_monoData.txtExpTip.SetText(13106uL);
			UIUtils.SetActive(_monoData.goStoreExpFull, flag: true);
			UIUtils.SetActive(_monoData.sliderExp.gameObject, flag: false);
		}
		else
		{
			_monoData.txtLvTitle.color = Color.white;
			_monoData.txtLevel.color = Color.white;
			_monoData.txtExpTip.SetText(12097uL);
			UIUtils.SetActive(_monoData.goStoreExpFull, flag: false);
			UIUtils.SetActive(_monoData.sliderExp.gameObject, flag: true);
		}
	}

	private void RefreshRefreshTimes()
	{
		if (!IsValid)
		{
			return;
		}
		bool flag = m_canFreeRefresh || m_canCostRefresh;
		UIUtils.SetActive(_monoData.btnRefresh.gameObject, flag);
		if (!flag)
		{
			return;
		}
		bool flag2 = m_modelStore.RefreshTimes > 0;
		if (flag2)
		{
			if (m_showRefreshLimit)
			{
				_monoData.txtTimesLimit.text = "/" + IntToStringCache.ToStringCached(m_modelStore.RefreshTimes);
			}
			_monoData.txtTimes.SetText(IntToStringCache.ToStringCached(m_storeComponent.refresh_times));
			if (m_storeComponent.refresh_times > 0)
			{
				_monoData.txtTimes.color = Color.black;
			}
			else
			{
				_monoData.txtTimes.color = UIUtils.Color_7f7f7f;
			}
		}
		UIUtils.SetActive(_monoData.layoutRefreshTimes.gameObject, flag2);
		UIUtils.SetActive(_monoData.txtTimesLimit.gameObject, m_showRefreshLimit);
		_monoData.layoutRefreshTimes.RefreshLayout();
		bool flag3 = m_storeComponent.refresh_times > 0 || m_modelStore.RefreshCost < 0;
		bool flag4 = false;
		UIUtils.SetActive(_monoData.goRefreshCost, !flag3);
		UIUtils.SetActive(_monoData.goRefreshFree, flag3);
		if (!flag3)
		{
			_monoData.txtRefreshCost.SetText(m_modelStore.RefreshCost.ToString());
		}
		if (m_storeComponent.refresh_times == 0)
		{
			UIUtils.SetImage(300021, _monoData.imgRefreshBg);
			UIUtils.SetImage(300018, _monoData.imgRefreshIcon);
		}
		else if (m_storeComponent.refresh_times == m_modelStore.RefreshTimes)
		{
			UIUtils.SetImage(300023, _monoData.imgRefreshBg);
			UIUtils.SetImage(300020, _monoData.imgRefreshIcon);
			flag4 = true;
		}
		else
		{
			UIUtils.SetImage(300022, _monoData.imgRefreshBg);
			UIUtils.SetImage(300019, _monoData.imgRefreshIcon);
		}
		m_showRefreshCD = m_modelStore.RefreshInterval > 0;
		UIUtils.SetActive(_monoData.sliderRefresh.gameObject, m_showRefreshCD);
		if (m_showRefreshCD)
		{
			_monoData.rectRefreshMain.offsetMin = new Vector2(0f, 15f);
			if (flag4)
			{
				UIUtils.SetActive(_monoData.goFillFull, flag: true);
				_monoData.sliderRefresh.value = 0f;
			}
			else
			{
				UIUtils.SetActive(_monoData.goFillFull, flag: false);
				float num = (float)(m_storeComponent.refresh_addFrame - m_world.CommandFrame) / (float)(m_modelStore.RefreshInterval * m_world.CommandFrameRate);
				_monoData.sliderRefresh.value = 1f - num;
			}
		}
		else
		{
			_monoData.rectRefreshMain.offsetMin = Vector2.zero;
		}
		if (!flag2)
		{
			m_refreshTimesFull = false;
		}
		else
		{
			m_refreshTimesFull = flag4;
		}
		UpdateRefreshHighlight();
		ChangeRefreshBtnState(m_storeComponent.refresh_times, BackPackUtils.GetItemNum(m_world, m_playerEntity.ID, CurrencyId));
	}

	private void UpdateRefreshHighlight()
	{
		if (m_refreshTimesFull || (!hasRoleRecommand && !hasNormalRecommand))
		{
			if (!_monoData.aniFxGlow02.gameObject.activeSelf)
			{
				_monoData.aniFxGlow02.gameObject.SetActive(value: true);
				_monoData.aniFxGlow02.Play();
			}
		}
		else
		{
			UIUtils.SetActive(_monoData.aniFxGlow02.gameObject, flag: false);
		}
	}

	private void UpdateRefreshTimes()
	{
		if ((!m_canFreeRefresh && !m_canCostRefresh) || !m_showRefreshCD || m_storeComponent.refresh_times == m_modelStore.RefreshTimes)
		{
			return;
		}
		if (m_storeComponent.refresh_addFrame < m_world.CommandFrame)
		{
			m_storeComponent.refresh_times++;
			if (m_storeComponent.refresh_times >= m_modelStore.RefreshTimes)
			{
				m_storeComponent.refresh_addFrame = 0u;
				RefreshRefreshTimes();
				return;
			}
			m_storeComponent.refresh_addFrame = m_world.CommandFrame + (uint)(m_modelStore.RefreshInterval * m_world.CommandFrameRate);
			RefreshRefreshTimes();
		}
		float num = (float)(m_storeComponent.refresh_addFrame - m_world.CommandFrame) / (float)(m_modelStore.RefreshInterval * m_world.CommandFrameRate);
		_monoData.sliderRefresh.value = 1f - num;
	}

	private void ChangeRefreshBtnState(int freeTimes, int curNum)
	{
		bool flag = freeTimes > 0;
		if (!flag)
		{
			flag = curNum >= m_modelStore.RefreshCost;
		}
		if (flag)
		{
			_monoData.txtRefreshCost.color = Color.white;
		}
		else
		{
			_monoData.txtRefreshCost.color = UIUtils.Color_f85023;
		}
	}

	private void RefreshRoleInfo()
	{
		int num = 0;
		num = ((RoleSkinId <= 0) ? PbConfigManager.GetTables().TbRoleBase.Get(BaseRoleId).AvatarId : PbConfigManager.GetTables().TbRoleSkin.Get(RoleSkinId).AvatarId);
		if (num > 0)
		{
			UIUtils.SetImageAsync(PbConfigManager.GetTables().TbRoleAvatar.Get(num).RoleCard, _monoData.rawImgRole);
		}
	}

	private void RefreshRoleBDSlot(bool isNew = false)
	{
		ani_roleBDSlot.Stop();
		ani_roleBDSlot.get_Item("Ani_BattleStoreMainPanelController_btn_roleBdSlot_Re").enabled = true;
		ani_roleBDSlot.get_Item("Ani_BattleStoreMainPanelController_btn_roleBdSlot_Re").normalizedTime = 1f;
		ani_roleBDSlot.Sample();
		UIUtils.SetActive(_monoData.goRoleBDSlot, flag: false);
		int num = 0;
		if (m_bdDataComponent.RoleBDGrooveList.Count > 0)
		{
			num = m_bdDataComponent.RoleBDGrooveList.get_Item(0);
		}
		if (num == 0)
		{
			_monoData.btnRoleBdSlot.isGrey = true;
			_monoData.txtRoleBdName.text = string.Empty;
			_monoData.imgRoleBdQuality.color = new Color(0f, 0f, 0f, 0f);
			UIUtils.SetActive(_monoData.imgNone.gameObject, flag: true);
			UIUtils.SetActive(_monoData.goNml.gameObject, flag: false);
			UIUtils.SetActive(_monoData.imgRoleBdIcon.gameObject, flag: false);
			_monoData.listRoleTag.BeginPreloadedItemsUsage();
			for (int i = 0; i < 3; i++)
			{
				_monoData.listRoleTag.GetNextPreloadedItem().GetComponent<InGameCommonBDTag>().ShowItemView(0);
			}
			_monoData.listRoleTag.FinishPreloadedItemsUsage();
			_monoData.txtRoleNum.text = "0/1";
			return;
		}
		_monoData.txtRoleNum.text = "1/1";
		UIUtils.SetActive(_monoData.imgNone.gameObject, flag: false);
		UIUtils.SetActive(_monoData.goNml.gameObject, flag: true);
		UIUtils.SetActive(_monoData.imgRoleBdIcon.gameObject, flag: true);
		_monoData.btnRoleBdSlot.isGrey = false;
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(num);
		ulong text = (ulong)((!passiveSkillGroup.SkillGroupName.ContainsKey(BaseRoleId)) ? passiveSkillGroup.SkillGroupName.get_Item(0) : passiveSkillGroup.SkillGroupName.get_Item(BaseRoleId));
		_monoData.txtRoleBdName.SetText(text);
		UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, _monoData.imgRoleBdIcon);
		EItemQuality gradeLevel = (EItemQuality)passiveSkillGroup.GradeLevel;
		_monoData.imgRoleBdQuality.color = UIUtils.GetQualityColor(gradeLevel, false);
		_monoData.imgRoleQuality3.color = UIUtils.GetQualityColor(gradeLevel, false);
		if (ani_roleBDSlot != null)
		{
			ani_roleBDSlot.Stop();
			ani_roleBDSlot.get_Item("Ani_BattleStoreMainPanelController_btn_roleBdSlot_Re").time = 0f;
			if (isNew)
			{
				ani_roleBDSlot.Play();
			}
		}
		_monoData.listRoleTag.BeginPreloadedItemsUsage();
		for (int j = 0; j < passiveSkillGroup.ShowTag.Count; j++)
		{
			if (PbConfigManager.GetTables().TbSkillPassiveTag.Get(passiveSkillGroup.ShowTag.get_Item(j)) != null)
			{
				_monoData.listRoleTag.GetNextPreloadedItem().GetComponent<InGameCommonBDTag>().ShowItemView(passiveSkillGroup.ShowTag.get_Item(j));
			}
		}
		_monoData.listRoleTag.FinishPreloadedItemsUsage();
	}

	private void RefreshNormalBDSlot(bool isNew = false)
	{
		m_modelStore.SuitTagMap.Clear();
		int num = 0;
		for (int i = 0; i < m_listNormalBDSlots.Count; i++)
		{
			if (m_bdDataComponent.BDGrooveList.Count > i)
			{
				PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(m_bdDataComponent.BDGrooveList.get_Item(i));
				if (passiveSkillGroup != null)
				{
					foreach (int item in passiveSkillGroup.ShowTag)
					{
						m_modelStore.AddSuitTag(item);
					}
				}
				m_listNormalBDSlots.get_Item(i).ShowItemView(i, m_bdDataComponent.BDGrooveList.get_Item(i), BaseRoleId, isNew);
				m_listNormalBDSlots.get_Item(i).SetPreorderTag(isPreorder: false);
				num++;
			}
			else
			{
				m_listNormalBDSlots.get_Item(i).ShowEmpty();
			}
		}
		_monoData.txtNormalNum.text = $"{num}/{8}";
		if (m_storeComponent.preorderInfo.goodsType == InGameGoodsType.NmlBD && m_storeComponent.preorderInfo.tarSlotIdx >= 0 && m_storeComponent.preorderInfo.tarSlotIdx < m_listNormalBDSlots.Count)
		{
			m_listNormalBDSlots.get_Item(m_storeComponent.preorderInfo.tarSlotIdx).SetPreorderTag(isPreorder: true);
		}
	}

	private bool HaveEmptySlot(bool isRole)
	{
		if (m_bdDataComponent != null)
		{
			if (isRole)
			{
				if (m_bdDataComponent.RoleBDGrooveList.Count > 0)
				{
					return m_bdDataComponent.RoleBDGrooveList.get_Item(0) == 0;
				}
			}
			else
			{
				for (int i = 0; i < m_bdDataComponent.BDGrooveList.Count; i++)
				{
					if (m_bdDataComponent.BDGrooveList.get_Item(i) == 0)
					{
						return true;
					}
				}
				if (8 > m_bdDataComponent.BDGrooveList.Count)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void SendRefreshMsg()
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<ReqStoreRefreshC2SReliableMsg>.Index) is ReqStoreRefreshC2SReliableMsg reqStoreRefreshC2SReliableMsg)
		{
			Entity entity = PawnUtil.LocalPlayerEntity(m_world);
			if (entity != null)
			{
				reqStoreRefreshC2SReliableMsg.playerId = entity.ID;
				ReliableEventUtil.ClientSendReliableEvent(m_world, reqStoreRefreshC2SReliableMsg);
			}
		}
		ModelFacade4Battle.GetModel<ModelBattleStore>().SelectGoods(InGameGoodsType.None, 0);
	}

	private void SendPurchaseMsg(int slotIndex)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (ReliableMsgManager.Alloc(ReliableEventIndex<ReqStorePurchaseC2SReliableMsg>.Index) is ReqStorePurchaseC2SReliableMsg reqStorePurchaseC2SReliableMsg)
		{
			Entity entity = PawnUtil.LocalPlayerEntity(world);
			if (entity != null)
			{
				m_modelStore.InPurchase = true;
				reqStorePurchaseC2SReliableMsg.playerId = entity.ID;
				reqStorePurchaseC2SReliableMsg.goodsIndex = cur_targetGoodsIndex;
				reqStorePurchaseC2SReliableMsg.goodsId = cur_targetGoods.goodsId;
				reqStorePurchaseC2SReliableMsg.realId = cur_targetGoods.actuaId;
				reqStorePurchaseC2SReliableMsg.slotIndex = slotIndex;
				reqStorePurchaseC2SReliableMsg.purchaseType = ePurchaseType.Preorder;
				ReliableEventUtil.ClientSendReliableEvent(world, reqStorePurchaseC2SReliableMsg);
			}
		}
		OnClickChooseCancel();
	}

	private void SendStoreStateChangeMsg(bool isOpen)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (ReliableMsgManager.Alloc(ReliableEventIndex<StoreStateChangeC2SReliableMsg>.Index) is StoreStateChangeC2SReliableMsg storeStateChangeC2SReliableMsg)
		{
			Entity entity = PawnUtil.LocalPlayerEntity(world);
			if (entity != null)
			{
				storeStateChangeC2SReliableMsg.playerId = entity.ID;
				storeStateChangeC2SReliableMsg.isOpen = isOpen;
				ReliableEventUtil.ClientSendReliableEvent(world, storeStateChangeC2SReliableMsg);
			}
		}
	}

	private void onConnectionSuccess(bool isSuccess)
	{
		if (isSuccess && !m_world.IsOBMode)
		{
			RemoveCompListener();
			m_world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			m_playerEntity = PawnUtil.LocalPlayerEntity(m_world);
			if (m_playerEntity != null)
			{
				m_storeComponent = m_playerEntity.GetComponent<PlayerStoreComponent, Game>();
				m_bdDataComponent = m_playerEntity.GetComponent<PlayerBDDataComponent, Game>();
			}
			AddCompListener();
			RefreshRefreshTimes();
		}
	}

	private void OnItemEnterBackPack(FEnterBackPackInfo info)
	{
		if (info.itemID == CurrencyId && m_playerEntity != null && info.targetEntityId == m_playerEntity.ID)
		{
			int newNum = info.newNum;
			UpdateCurrency(newNum);
		}
	}

	private void OnPlayerDead()
	{
		CloseRequest(this);
	}

	private void onRoleBDGrooveRefresh(VersionList<int> oldvalue, VersionList<int> newvalue)
	{
		RefreshRoleBDSlot(isNew: true);
		m_roleSlotEnough = !HaveEmptySlot(isRole: true);
		for (int i = 0; i < m_listRoleBDGoods.Count; i++)
		{
			m_listRoleBDGoods.get_Item(i).SetBtnState(m_roleSlotEnough);
		}
	}

	private void onBDGrooveRefresh(VersionList<int> oldvalue, VersionList<int> newvalue)
	{
		RefreshNormalBDSlot(isNew: true);
		m_normalSlotEnough = !HaveEmptySlot(isRole: false);
		for (int i = 0; i < m_listNormalBDGoods.Count; i++)
		{
			BattleStoreGoodsItem_NormalBD battleStoreGoodsItem_NormalBD = m_listNormalBDGoods.get_Item(i);
			battleStoreGoodsItem_NormalBD.SetTagState(m_modelStore.HasSuitTagFunc);
			battleStoreGoodsItem_NormalBD.SetBtnState(m_normalSlotEnough);
		}
	}

	private void OnStoreRefresh(bool isRefresh)
	{
		RefreshRefreshTimes();
		DrawStorePanel(isRefresh);
		if (isRefresh)
		{
			ani_storePanel.Stop();
			ani_storePanel.get_Item("Ani_BattleStoreMainWindowController_Refresh").time = 0f;
			ani_storePanel.Play();
		}
	}

	private void OnGoodsRefresh(int goodsIndex, GoodsInfo goodsInfo, bool isPreorder)
	{
		int itemNum = BackPackUtils.GetItemNum(m_world, m_playerEntity.ID, CurrencyId);
		switch (goodsInfo.goodsType)
		{
		case InGameGoodsType.SpBD:
		{
			if (goodsIndex > m_listRoleBDGoods.Count)
			{
				Log.Error($"[Store] 索引异常,{goodsInfo.goodsType}--{goodsIndex}");
				break;
			}
			bool disable2 = m_storeComponent.remainRoleBdBuyTimes <= 0;
			m_listRoleBDGoods.get_Item(goodsIndex).ShowItemView(goodsIndex, m_storeComponent.roleBDGoodsList.get_Item(goodsIndex), BaseRoleId, m_roleSlotEnough, isPreorder);
			m_listRoleBDGoods.get_Item(goodsIndex).CheckCurrencyEnough(itemNum);
			m_listRoleBDGoods.get_Item(goodsIndex).DoRefreshAni();
			m_listRoleBDGoods.get_Item(goodsIndex).SetDisable(disable2);
			DrawRecommandTag(InGameGoodsType.SpBD);
			break;
		}
		case InGameGoodsType.NmlBD:
		{
			if (goodsIndex > m_listNormalBDGoods.Count)
			{
				Log.Error($"[Store] 索引异常,{goodsInfo.goodsType}--{goodsIndex}");
				break;
			}
			bool disable = m_storeComponent.remainNormalBdBuyTimes <= 0;
			m_listNormalBDGoods.get_Item(goodsIndex).ShowItemView(goodsIndex, m_storeComponent.normalBDGoodsList.get_Item(goodsIndex), BaseRoleId, m_normalSlotEnough, isPreorder, m_modelStore.HasSuitTagFunc);
			m_listNormalBDGoods.get_Item(goodsIndex).CheckCurrencyEnough(itemNum);
			m_listNormalBDGoods.get_Item(goodsIndex).DoRefreshAni();
			m_listNormalBDGoods.get_Item(goodsIndex).SetDisable(disable);
			DrawRecommandTag(InGameGoodsType.NmlBD);
			break;
		}
		}
		CheckSelect();
	}

	private void OnBuyTimesChange()
	{
	}

	private void OnPreorderInfoChange(IngameStorePreorderInfo oldValue, IngameStorePreorderInfo newValue)
	{
		if (oldValue.preorderType == InGameGoodsType.NmlBD)
		{
			if (oldValue.preorderSlotIdx >= 0 && oldValue.preorderSlotIdx < m_listNormalBDSlots.Count)
			{
				m_listNormalBDSlots.get_Item(oldValue.preorderSlotIdx).SetPreorderTag(isPreorder: false);
			}
			if (oldValue.preorderIdx >= 0 && oldValue.preorderIdx < m_listNormalBDGoods.Count)
			{
				m_listNormalBDGoods.get_Item(oldValue.preorderIdx).SetBtnState(m_normalSlotEnough, isPreorder: false);
			}
		}
		else if (oldValue.preorderType == InGameGoodsType.SpBD && oldValue.preorderIdx >= 0 && oldValue.preorderIdx < m_listRoleBDGoods.Count)
		{
			m_listRoleBDGoods.get_Item(oldValue.preorderIdx).SetBtnState(m_roleSlotEnough, isPreorder: false);
		}
		int key = 0;
		int num = 0;
		if (newValue.preorderType == InGameGoodsType.NmlBD)
		{
			if (m_bdDataComponent.BDGrooveList.Count > newValue.preorderSlotIdx)
			{
				num = m_bdDataComponent.BDGrooveList.get_Item(newValue.preorderSlotIdx);
			}
			if (newValue.preorderSlotIdx >= 0 && newValue.preorderSlotIdx < m_listNormalBDSlots.Count)
			{
				m_listNormalBDSlots.get_Item(newValue.preorderSlotIdx).SetPreorderTag(isPreorder: true);
			}
			if (newValue.preorderIdx >= 0 && newValue.preorderIdx < m_listNormalBDGoods.Count)
			{
				m_listNormalBDGoods.get_Item(newValue.preorderIdx).SetBtnState(m_normalSlotEnough, isPreorder: true);
				key = m_storeComponent.normalBDGoodsList.get_Item(newValue.preorderIdx).actuaId;
			}
		}
		else if (newValue.preorderType == InGameGoodsType.SpBD)
		{
			if (m_bdDataComponent.RoleBDGrooveList.Count > 0)
			{
				num = m_bdDataComponent.RoleBDGrooveList.get_Item(0);
			}
			if (newValue.preorderIdx >= 0 && newValue.preorderIdx < m_listRoleBDGoods.Count)
			{
				m_listRoleBDGoods.get_Item(newValue.preorderIdx).SetBtnState(m_roleSlotEnough, isPreorder: true);
				key = m_storeComponent.roleBDGoodsList.get_Item(newValue.preorderIdx).actuaId;
			}
		}
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(key);
		if (passiveSkillGroup == null)
		{
			return;
		}
		ulong num2 = (ulong)((!passiveSkillGroup.SkillGroupName.ContainsKey(BaseRoleId)) ? passiveSkillGroup.SkillGroupName.get_Item(0) : passiveSkillGroup.SkillGroupName.get_Item(BaseRoleId));
		if (num2 == 0)
		{
			return;
		}
		LocalizationManager.Instance.TryGetLanguage(num2, out var value);
		value = UIUtils.SetColorText(value, UIUtils.GetQualityColor((EItemQuality)passiveSkillGroup.GradeLevel));
		ulong num3 = 0uL;
		PassiveSkillGroup passiveSkillGroup2 = null;
		if (num > 0)
		{
			passiveSkillGroup2 = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(num);
			if (passiveSkillGroup2 != null)
			{
				num3 = (ulong)((!passiveSkillGroup.SkillGroupName.ContainsKey(BaseRoleId)) ? passiveSkillGroup.SkillGroupName.get_Item(0) : passiveSkillGroup.SkillGroupName.get_Item(BaseRoleId));
			}
		}
		if (num3 != 0)
		{
			LocalizationManager.Instance.TryGetLanguage(num3, out var value2);
			value2 = UIUtils.SetColorText(value2, UIUtils.GetQualityColor((EItemQuality)passiveSkillGroup2.GradeLevel));
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(13107uL, value, value2);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(12068uL, value);
		}
	}

	private void OnExpChange(int oldExp, int newExp, int newLevel)
	{
		RefreshStoreLevel(oldExp, newExp, playAni: true);
	}

	private void OnSelectGoods()
	{
		cur_selectBDId = 0;
		switch (m_modelStore.GoodsType)
		{
		case InGameGoodsType.SpBD:
			cur_selectBDId = m_storeComponent.roleBDGoodsList.get_Item(m_modelStore.GoodsIndex).actuaId;
			cur_showSuit = false;
			ChangeSelect(isGoods: true, isRole: true, m_modelStore.GoodsIndex);
			break;
		case InGameGoodsType.NmlBD:
			cur_selectBDId = m_storeComponent.normalBDGoodsList.get_Item(m_modelStore.GoodsIndex).actuaId;
			cur_showSuit = true;
			ChangeSelect(isGoods: true, isRole: false, m_modelStore.GoodsIndex);
			break;
		default:
			cur_selectBDId = 0;
			cur_showSuit = false;
			CancelLastSelect();
			break;
		}
		DrawDetailPanel();
	}

	private void OpenChoosePanel(int index, GoodsInfo targerGoods)
	{
		m_modelStore.SelectGoods(InGameGoodsType.None, 0);
		cur_selectBDId = 0;
		cur_showSuit = false;
		CancelLastSelect();
		UIUtils.SetActive(_monoData.transSwitchSelectAni.gameObject, flag: false);
		replaceAniPlayFrame = m_world.CommandFrame + (uint)(m_world.CommandFrameRate * ReplaceAniDelayTime / 1000);
		showSwitchPanel = true;
		UIUtils.SetActive(_monoData.contentTop.gameObject, flag: false);
		UIUtils.SetActive(_monoData.contentReplaceTip.gameObject, flag: true);
		ani_switchPanel.Play("Ani_BattleStoreMainPanelController_Switch_In");
		ani_replacePanel.Play();
		if (_audioChoosePanel != 0)
		{
			AudioManager.Instance.StopPlayingID(_audioChoosePanel);
		}
		_audioChoosePanel = AudioManager.Instance.PostVFXEvent("play_ui_bd_switchdialog_open");
		DrawReplacePanel(index, targerGoods);
		DrawDetailPanel();
	}

	private void OnClickHelpBtn()
	{
	}

	private void OnClickReturnBtn()
	{
		CloseRequest(this);
	}

	private void OnClickRefreshBtn()
	{
		if (CheckBtnProcess())
		{
			SendRefreshMsg();
		}
	}

	private void OnClickRoleBDSlot()
	{
		int num = 0;
		if (m_bdDataComponent.RoleBDGrooveList.Count > 0)
		{
			num = m_bdDataComponent.RoleBDGrooveList.get_Item(0);
		}
		if (num != 0)
		{
			m_modelStore.SelectGoods(InGameGoodsType.None, 0);
			cur_selectBDId = num;
			cur_showSuit = false;
			ChangeSelect(isGoods: false, isRole: true, 0);
			DrawDetailPanel();
		}
	}

	private void OnClickNormalBDSlot(int index, int bdId)
	{
		if (bdId != 0)
		{
			m_modelStore.SelectGoods(InGameGoodsType.None, 0);
			cur_selectBDId = bdId;
			cur_showSuit = false;
			ChangeSelect(isGoods: false, isRole: false, index);
			DrawDetailPanel();
		}
	}

	private void OnClickChooseBD()
	{
		cur_selectBDId = cur_targetGoods.actuaId;
		cur_showSuit = true;
		ChangeSelect(isGoods: true, isRole: false, cur_targetGoodsIndex);
		DrawDetailPanel();
	}

	private void OnClickChooseCancel()
	{
		ChooseCancel();
		if (_audioChoosePanel != 0)
		{
			AudioManager.Instance.StopPlayingID(_audioChoosePanel);
		}
		_audioChoosePanel = AudioManager.Instance.PostVFXEvent("play_ui_bd_switchdialog_close");
	}

	private void ChooseCancel()
	{
		m_modelStore.SelectGoods(InGameGoodsType.None, 0);
		showSwitchPanel = false;
		ani_switchPanel.Play("Ani_BattleStoreMainPanelController_Switch_Out");
		UIUtils.SetActive(_monoData.contentTop.gameObject, !showSwitchPanel);
		UIUtils.SetActive(_monoData.contentReplaceTip.gameObject, showSwitchPanel);
		DrawTopPanel();
		DrawGroovyPanel();
		DrawStorePanel(isRefresh: true);
		DrawDetailPanel();
		replaceAniPlayFrame = 0u;
	}

	private void OnQuickBuySwitch()
	{
		bool activeSelf = _monoData.goClose.activeSelf;
		if (activeSelf && MonoSingleton<GameSettingManager>.Instance.s_BDStoreRecommandEnabled == 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageBox(12064uL, 711uL, 0, ConfirmQuickBuy, CancelQuickBuy, CancelQuickBuy, null, 0uL);
			return;
		}
		MonoSingleton<GameSettingManager>.Instance.s_BDStoreQuickBuyEnabled = (activeSelf ? 1 : 0);
		_monoData.goOpen.SetActive(activeSelf);
		_monoData.goClose.SetActive(!activeSelf);
	}

	private void OnQuickBuyHelp()
	{
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ItemDetailsTipsPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemDetailsTipsPanelController", new ItemTipsParam(_monoData.transTips));
		}
		Signals.Get<ShowSimpleTipsSignal>().Dispatch(104uL, 12064uL);
	}

	private void ConfirmQuickBuy()
	{
		MonoSingleton<GameSettingManager>.Instance.s_BDStoreRecommandEnabled = 1;
		MonoSingleton<GameSettingManager>.Instance.s_BDStoreQuickBuyEnabled = 1;
		_monoData.goOpen.SetActive(value: true);
		_monoData.goClose.SetActive(value: false);
	}

	private void CancelQuickBuy()
	{
		UIUtils.SetActive(_monoData.goOpen, flag: false);
		UIUtils.SetActive(_monoData.goClose, flag: true);
	}

	private bool CheckBtnProcess()
	{
		if (_lastProcessFrame + 15 < m_world.CommandFrame)
		{
			_lastProcessFrame = m_world.CommandFrame;
			return true;
		}
		return false;
	}

	private void ChangeSelect(bool isGoods, bool isRole, int slotIndex)
	{
		CancelLastSelect();
		selectIsRole = isRole;
		if (isGoods)
		{
			cur_selectGoodsSlot = slotIndex;
		}
		else
		{
			cur_selectBDSlot = slotIndex;
		}
		SetItemSelect(isGoods, isRole, slotIndex, isSelect: true);
	}

	private void CancelLastSelect()
	{
		bool flag = cur_selectGoodsSlot > -1;
		int num;
		if (flag)
		{
			num = cur_selectGoodsSlot;
			cur_selectGoodsSlot = -1;
		}
		else
		{
			num = cur_selectBDSlot;
			cur_selectBDSlot = -1;
		}
		if (num >= 0)
		{
			SetItemSelect(flag, selectIsRole, num, isSelect: false);
		}
	}

	private void CheckSelect()
	{
		bool flag = true;
		int num = 0;
		if (cur_selectBDSlot > -1)
		{
			if (selectIsRole)
			{
				if (m_bdDataComponent.RoleBDGrooveList.Count > 0)
				{
					num = m_bdDataComponent.RoleBDGrooveList.get_Item(0);
				}
			}
			else if (m_bdDataComponent.BDGrooveList.Count > cur_selectBDSlot)
			{
				num = m_bdDataComponent.BDGrooveList.get_Item(cur_selectBDSlot);
			}
			flag = num == cur_selectBDId;
		}
		else if (cur_selectGoodsSlot > -1)
		{
			if (selectIsRole)
			{
				if (m_storeComponent.roleBDGoodsList.Count > cur_selectGoodsSlot)
				{
					num = m_storeComponent.roleBDGoodsList.get_Item(cur_selectGoodsSlot).actuaId;
				}
			}
			else if (m_storeComponent.normalBDGoodsList.Count > cur_selectGoodsSlot)
			{
				num = m_storeComponent.normalBDGoodsList.get_Item(cur_selectGoodsSlot).actuaId;
			}
			flag = num == cur_selectBDId;
			if (flag)
			{
				SetItemSelect(isGoods: true, selectIsRole, cur_selectGoodsSlot, isSelect: true);
			}
			else
			{
				ModelFacade4Battle.GetModel<ModelBattleStore>().SelectGoods(InGameGoodsType.None, -1);
			}
		}
		if (!flag)
		{
			cur_selectBDId = 0;
			CancelLastSelect();
			DrawDetailPanel();
		}
	}

	private void SetItemSelect(bool isGoods, bool isRole, int slotIndex, bool isSelect)
	{
		if (showSwitchPanel)
		{
			if (!isGoods)
			{
				m_listSwitchBDSlots.get_Item(slotIndex).SetSelected(isSelect);
			}
		}
		else if (isGoods)
		{
			if (isRole)
			{
				m_listRoleBDGoods.get_Item(slotIndex).SetSelected(isSelect);
			}
			else
			{
				m_listNormalBDGoods.get_Item(slotIndex).SetSelected(isSelect);
			}
		}
		else if (isRole)
		{
			UIUtils.SetActive(_monoData.goRoleBDSlot, isSelect);
		}
		else
		{
			m_listNormalBDSlots.get_Item(slotIndex).SetSelected(isSelect);
		}
	}

	protected override void AddMonoData()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoBattleStoreMainPanelController>();
			m_SwitchNormalGoods = _monoData.goReplaceCard.GetComponent<BDNormalCardItem>();
			ani_roleBDSlot = _monoData.btnRoleBdSlot.GetComponent<Animation>();
			ani_storePanel = _monoData.Root.GetComponent<Animation>();
			ani_switchPanel = _monoData.grpDown.GetComponent<Animation>();
			ani_replacePanel = _monoData.contentReplace.GetComponent<Animation>();
			ani_roleBDRecommand = _monoData.aniRoleRecommand.GetComponent<Animation>();
			go_nmlBDRecommand = new GameObject[3] { _monoData.goNmlRecommand1, _monoData.goNmlRecommand2, _monoData.goNmlRecommand3 };
			ani_nmlBDRecommand = new Animation[3]
			{
				_monoData.goNmlRecommand1.GetComponentInChildren<Animation>(),
				_monoData.goNmlRecommand2.GetComponentInChildren<Animation>(),
				_monoData.goNmlRecommand3.GetComponentInChildren<Animation>()
			};
			ani_replaceSelect = _monoData.transSwitchSelectAni.GetComponent<Animation>();
		}
		_onClickHelpBtn = OnClickHelpBtn;
		_onClickReturnBtn = OnClickReturnBtn;
		_onClickRefreshBtn = OnClickRefreshBtn;
		_onClickRoleBDSlot = OnClickRoleBDSlot;
		_onClickChooseBD = OnClickChooseBD;
		_onClickChooseCancel = OnClickChooseCancel;
		_onQuickBuySwitch = OnQuickBuySwitch;
		_onQuickBuyHelp = OnQuickBuyHelp;
	}

	protected override void AddListeners()
	{
		_monoData.btnClick.onClick.AddListener(_onClickReturnBtn);
		_monoData.btnRefresh.onClick.AddListener(_onClickRefreshBtn);
		_monoData.btnRoleBdSlot.onClick.AddListener(_onClickRoleBDSlot);
		_monoData.btnCancelReplace.onClick.AddListener(_onClickChooseCancel);
		_monoData.btnQuickBuy.onClick.AddListener(_onQuickBuySwitch);
		_monoData.btnInfo.onClick.AddListener(_onQuickBuyHelp);
	}

	protected override void RemoveListeners()
	{
		_monoData.btnClick.onClick.RemoveListener(_onClickReturnBtn);
		_monoData.btnRefresh.onClick.RemoveListener(_onClickRefreshBtn);
		_monoData.btnRoleBdSlot.onClick.RemoveListener(_onClickRoleBDSlot);
		_monoData.btnCancelReplace.onClick.RemoveListener(_onClickChooseCancel);
		_monoData.btnQuickBuy.onClick.RemoveListener(_onQuickBuySwitch);
		_monoData.btnInfo.onClick.RemoveListener(_onQuickBuyHelp);
	}

	protected override void OnInit()
	{
		base.OnInit();
		InitGroovyPanel();
		_onConnectionSuccess = onConnectionSuccess;
		_OnStoreRefresh = OnStoreRefresh;
		_OnGoodsRefresh = OnGoodsRefresh;
		_OnPreorderInfoChange = OnPreorderInfoChange;
		_OnExpChange = OnExpChange;
		_OnSelectGoods = OnSelectGoods;
		_OpenChoosePanel = OpenChoosePanel;
		_OnPlayerDead = OnPlayerDead;
		_OnItemEnterBackPack = OnItemEnterBackPack;
		_onRoleBDGrooveRefresh = onRoleBDGrooveRefresh;
		_onBDGrooveRefresh = onBDGrooveRefresh;
	}

	private void SetQualityImg(Image padd, int quality)
	{
		Sprite sprite = AssetFacadeAdapter.LoadSprite(quality switch
		{
			5 => "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Item5.png", 
			4 => "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Item4.png", 
			3 => "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Item3.png", 
			_ => "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Item2.png", 
		});
		if (sprite != null)
		{
			padd.sprite = sprite;
		}
	}
}
