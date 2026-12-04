using System;
using System.Text;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using Main.Client;
using Model;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class InGameBtnStoreItemView : AUIItemView
{
	private const string AniAddNumName = "Ani_BtnHUDStore_GetGold";

	private const string AniAddNumName_High = "Ani_BtnHUDStore_GetGold_G";

	private const string Ani_QuickBuy_In = "Ani_QuickBuy_In";

	private const string Ani_QuickBuy_Loop = "Ani_QuickBuy_Loop";

	private const string AniQuality_Green = "Normal_Green";

	private const string AniQuality_Blue = "Normal_Blue";

	private const string AniQuality_Purlple = "Normal_Purple";

	private const string AniQuality_Gold = "Normal_Yellow";

	private MonoInGameBtnStoreItemView monoData;

	private Animation ani_addNum;

	private Animation ani_recommand;

	private Animation ani_goods;

	private const int CommonBDSlotNum = 8;

	private const int TipLifeTime = 20;

	private int _highAniLimit = 200;

	private bool isOpen;

	private ModelBattleStore m_model;

	private World m_world;

	private int m_currencyId;

	private int m_baseRoleId;

	private uint lastFrame;

	private bool aniPrepare;

	private int aniDelayTime;

	private uint aniPlayFrame;

	private uint openStoreFrame;

	private bool hasPreorder;

	private bool hasRecommand;

	private InGameGoodsType m_tarGoodsType;

	private int m_tarGoodsActId;

	private int m_tarGoodsIdx;

	private int m_tarSlotIdx;

	private int m_cost;

	private bool m_enough;

	private Action<bool> _onConnectionSuccess;

	private PlayerBDDataComponent_RoleBDGrooveList_OnRepNotify.ComponentFiled_RoleBDGrooveList_WillModify _onRoleBDGrooveRefresh;

	private PlayerBDDataComponent_BDGrooveList_OnRepNotify.ComponentFiled_BDGrooveList_WillModify _onBDGrooveRefresh;

	private bool hasOperation;

	private PlayerBDDataComponent m_bdDataComponent;

	private int BaseRoleId;

	private System.Random _random;

	protected override void OnInit()
	{
		base.OnInit();
		_onConnectionSuccess = onConnectionSuccess;
		_onRoleBDGrooveRefresh = onRoleBDGrooveRefresh;
		_onBDGrooveRefresh = onBDGrooveRefresh;
		if (monoData == null)
		{
			monoData = GetComponent<MonoInGameBtnStoreItemView>();
			ani_addNum = monoData.Root.GetComponent<Animation>();
			ani_recommand = monoData.goQuickBuy.GetComponent<Animation>();
			ani_goods = monoData.btnRecommand.GetComponent<Animation>();
		}
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(91008);
		if (gameConst != null)
		{
			aniDelayTime = gameConst.IntData;
		}
		GameConst gameConst2 = PbConfigManager.GetTables().TbGameConst.Get(60025);
		if (gameConst2 != null)
		{
			_highAniLimit = gameConst2.IntData;
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		if (!isOpen)
		{
			isOpen = true;
			m_world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			Signals.Get<BattleStorePreorderChangeSignal>().AddListener(OnPreorderInfoChange);
			Signals.Get<BattleStoreQuickBuySwitchSignal>().AddListener(OnQuickBuySwitchChange);
			Signals.Get<BattleStoreRefreshSignal>().AddListener(OnStoreRefresh);
			Signals.Get<BattleStoreRefreshSingleSignal>().AddListener(OnGoodsRefresh);
			m_world.GetService<IMessageSystem>("MessageService")?.AddListenerCB<FEnterBackPackInfo>(9006u, OnItemEnterBackPack);
			m_model = ModelFacade4Battle.GetModel<ModelBattleStore>();
			m_currencyId = m_model.CurrencyId;
			GetComponent<UIButton>().onClick.AddListener(OnBtnClick);
			monoData.btnRecommand.onClick.AddListener(SendPurchaseMsg);
			monoData.btnRefreshStore.onClick.AddListener(SendRefreshMsg);
			Signals.Get<ReconnectBattleSignal>().AddListener(_onConnectionSuccess);
			Entity entity = PawnUtil.LocalPlayerEntity(m_world);
			if (entity != null)
			{
				m_bdDataComponent = entity.GetComponent<PlayerBDDataComponent, Game>();
			}
			AddCompListener();
			aniPrepare = true;
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		isOpen = false;
		Signals.Get<BattleStorePreorderChangeSignal>().RemoveListener(OnPreorderInfoChange);
		Signals.Get<BattleStoreQuickBuySwitchSignal>().RemoveListener(OnQuickBuySwitchChange);
		Signals.Get<BattleStoreRefreshSignal>().RemoveListener(OnStoreRefresh);
		Signals.Get<BattleStoreRefreshSingleSignal>().RemoveListener(OnGoodsRefresh);
		m_world.GetService<IMessageSystem>("MessageService")?.RemoveListenerCB<FEnterBackPackInfo>(9006u, OnItemEnterBackPack);
		GetComponent<UIButton>().onClick.RemoveListener(OnBtnClick);
		Signals.Get<ReconnectBattleSignal>().RemoveListener(_onConnectionSuccess);
		RemoveCompListener();
	}

	protected override void OnShow()
	{
		base.OnShow();
		m_model = ModelFacade4Battle.GetModel<ModelBattleStore>();
		uint localRoleEntityId = m_world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		long num = BackPackUtils.GetItemNum(m_world, localRoleEntityId, m_currencyId);
		monoData.txtAddNum.text = string.Empty;
		if (num >= 0)
		{
			monoData.txtCurrency.text = num.ToString();
			CheckShowRedDot((int)num);
		}
		else
		{
			UIUtils.SetActive(monoData.goRedDot, flag: false);
		}
		aniPlayFrame = 0u;
		OnCheckRecommand();
		AddUpdate(15);
	}

	protected override void OnHide()
	{
		base.OnHide();
		RemoveUpdate();
		aniPlayFrame = 0u;
		UIUtils.SetActive(monoData.aniFxGlow02.gameObject, flag: false);
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (aniPrepare)
		{
			if (!hasRecommand)
			{
				UIUtils.SetActive(monoData.aniFxGlow02.gameObject, flag: true);
				monoData.aniFxGlow02.Play();
			}
			if (!LevelUtils.CheckMatchPhase(m_world, EGameMatchPhaseExtend.kMatchPhasePrepare) && !LevelUtils.CheckMatchPhase(m_world, EGameMatchPhaseExtend.kMatchPhaseRoundPrepare))
			{
				return;
			}
			if (hasOperation)
			{
				aniPrepare = false;
			}
			else if (openStoreFrame == 0)
			{
				if (m_model.AutoOpenStore == 0)
				{
					aniPrepare = false;
				}
				else if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
				{
					openStoreFrame = m_world.CommandFrame + (uint)(m_world.CommandFrameRate * m_model.AutoOpenStore);
				}
			}
			else if (m_world.CommandFrame > openStoreFrame)
			{
				OnBtnClick();
			}
		}
		else if (!hasRecommand && aniPlayFrame != 0 && m_world.CommandFrame > aniPlayFrame)
		{
			UIUtils.SetActive(monoData.aniFxGlow02.gameObject, flag: true);
			monoData.aniFxGlow02.Play();
		}
	}

	private void onConnectionSuccess(bool isSuccess)
	{
		if (isSuccess)
		{
			RemoveCompListener();
			m_world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			Entity entity = PawnUtil.LocalPlayerEntity(m_world);
			if (entity != null)
			{
				m_bdDataComponent = entity.GetComponent<PlayerBDDataComponent, Game>();
			}
			AddCompListener();
		}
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

	private void onRoleBDGrooveRefresh(VersionList<int> oldvalue, VersionList<int> newvalue)
	{
		for (int i = 0; i < newvalue.Count; i++)
		{
			int num = ((oldvalue.Count > i) ? oldvalue.get_Item(i) : 0);
			int num2 = newvalue.get_Item(i);
			if (num != num2)
			{
				ShowEquipTips(num, num2);
			}
		}
		m_model.InPurchase = false;
		OnCheckRecommand();
	}

	private void onBDGrooveRefresh(VersionList<int> oldvalue, VersionList<int> newvalue)
	{
		for (int i = 0; i < newvalue.Count; i++)
		{
			int num = ((oldvalue.Count > i) ? oldvalue.get_Item(i) : 0);
			int num2 = newvalue.get_Item(i);
			if (num != num2)
			{
				ShowEquipTips(num, num2);
			}
		}
		m_model.InPurchase = false;
		OnCheckRecommand();
	}

	private void ShowEquipTips(int oldBdId, int newBdId)
	{
		ulong num = 0uL;
		ulong num2 = 0uL;
		string value = null;
		if (oldBdId > 0)
		{
			PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(oldBdId);
			if (passiveSkillGroup != null)
			{
				num2 = (ulong)((!passiveSkillGroup.SkillGroupName.ContainsKey(BaseRoleId)) ? passiveSkillGroup.SkillGroupName.get_Item(0) : passiveSkillGroup.SkillGroupName.get_Item(BaseRoleId));
				LocalizationManager.Instance.TryGetLanguage(num2, out value);
				value = UIUtils.SetColorText(value, UIUtils.GetQualityColor((EItemQuality)passiveSkillGroup.GradeLevel));
			}
		}
		PassiveSkillGroup passiveSkillGroup2 = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(newBdId);
		if (passiveSkillGroup2 != null)
		{
			num = (ulong)((!passiveSkillGroup2.SkillGroupName.ContainsKey(BaseRoleId)) ? passiveSkillGroup2.SkillGroupName.get_Item(0) : passiveSkillGroup2.SkillGroupName.get_Item(BaseRoleId));
		}
		if (num != 0)
		{
			LocalizationManager.Instance.TryGetLanguage(num, out var value2);
			value2 = UIUtils.SetColorText(value2, UIUtils.GetQualityColor((EItemQuality)passiveSkillGroup2.GradeLevel));
			if (num2 == 0L)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(12075uL, value2);
			}
			else
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(12076uL, value, value2);
			}
		}
	}

	private void OnItemEnterBackPack(FEnterBackPackInfo info)
	{
		if (info.itemID != m_currencyId)
		{
			return;
		}
		Entity entity = PawnUtil.LocalPlayerEntity(m_world);
		if (entity == null)
		{
			return;
		}
		uint iD = entity.ID;
		if (info.targetEntityId != iD)
		{
			return;
		}
		if (info.newNum > 0)
		{
			monoData.txtCurrency.text = info.newNum.ToString();
		}
		else
		{
			monoData.txtCurrency.text = "0";
		}
		CheckRecommandPrice(info.newNum, force: true);
		int num = info.newNum - info.oldNum;
		if (num <= 0)
		{
			return;
		}
		if (ani_addNum != null)
		{
			if (num >= _highAniLimit)
			{
				ani_addNum.get_Item("Ani_BtnHUDStore_GetGold_G").time = 0f;
				ani_addNum.Play("Ani_BtnHUDStore_GetGold_G");
			}
			else
			{
				ani_addNum.get_Item("Ani_BtnHUDStore_GetGold_G").enabled = true;
				ani_addNum.get_Item("Ani_BtnHUDStore_GetGold_G").time = 0f;
				ani_addNum.Sample();
				ani_addNum.get_Item("Ani_BtnHUDStore_GetGold").time = 0f;
				ani_addNum.Play("Ani_BtnHUDStore_GetGold");
			}
		}
		monoData.txtAddNum.text = "+" + IntToStringCache.ToStringCached(num);
		m_model.SetEnterBackPackWayIcon(monoData.imgAddIcon, info.enterBackPackWay);
		lastFrame = m_world.CommandFrame;
		CheckShowRedDot(info.newNum);
	}

	private void CheckShowRedDot(int newNum)
	{
		int num = 0;
		int num2 = 0;
		if (m_model != null)
		{
			num = m_model.GetNextNotifyValue();
			num2 = m_model.GetCurMaxCost();
			if (num == 0)
			{
				Entity entity = PawnUtil.LocalPlayerEntity(m_world);
				if (entity == null)
				{
					return;
				}
				PlayerStoreComponent component = entity.GetComponent<PlayerStoreComponent, Game>();
				if (component == null)
				{
					return;
				}
				m_model.CheckNextShowValue(component, 0, clearCache: false);
				num = m_model.GetNextNotifyValue();
				num2 = m_model.GetCurMaxCost();
			}
		}
		if (!hasPreorder && !hasRecommand)
		{
			if (num > 0)
			{
				UIUtils.SetActive(monoData.goRedDot, newNum > num);
			}
			else
			{
				UIUtils.SetActive(monoData.goRedDot, flag: false);
			}
		}
		if (!aniPrepare)
		{
			if (newNum <= num2)
			{
				aniPlayFrame = 0u;
				UIUtils.SetActive(monoData.aniFxGlow02.gameObject, flag: false);
			}
			else if (!monoData.aniFxGlow02.gameObject.activeSelf && aniPlayFrame == 0)
			{
				int num3 = aniDelayTime * m_world.CommandFrameRate / 1000;
				aniPlayFrame = m_world.CommandFrame + (uint)num3;
			}
		}
	}

	private void OnPreorderInfoChange(IngameStorePreorderInfo oldValue, IngameStorePreorderInfo newValue)
	{
		hasPreorder = newValue.preorderType != InGameGoodsType.None;
		if (hasPreorder)
		{
			m_model.InPurchase = false;
		}
		UIUtils.SetActive(monoData.goPreorder, hasPreorder);
	}

	private void OnQuickBuySwitchChange()
	{
		OnCheckRecommand();
	}

	private void OnGoodsRefresh(int arg1, GoodsInfo arg2, bool arg3)
	{
		OnCheckRecommand();
	}

	private void OnStoreRefresh(bool obj)
	{
		OnCheckRecommand();
	}

	private void OnCheckRecommand()
	{
		if (m_model.InPurchase)
		{
			return;
		}
		if (!hasPreorder && CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_BDStoreQuickBuyEnabled == 1)
		{
			Entity entity = PawnUtil.LocalPlayerEntity(m_world);
			if (entity != null)
			{
				PlayerStoreComponent component = entity.GetComponent<PlayerStoreComponent, Game>();
				PlayerBDDataComponent component2 = entity.GetComponent<PlayerBDDataComponent, Game>();
				hasRecommand = CheckRecommand(component2, component);
				UIUtils.SetActive(monoData.goQuickBuy, hasRecommand);
			}
		}
		else
		{
			UIUtils.SetActive(monoData.goQuickBuy, flag: false);
		}
		if (hasPreorder || hasRecommand)
		{
			UIUtils.SetActive(monoData.goRedDot, flag: false);
		}
	}

	private void OnBtnClick()
	{
		hasOperation = true;
		aniPrepare = false;
		if (PawnUtil.LocalPlayerEntity(m_world) != null)
		{
			if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BattleStoreMainPanelController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleStoreMainPanelController");
			}
			else
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowScreen("BattleStoreMainPanelController");
			}
		}
	}

	private void SendPurchaseMsg()
	{
		hasOperation = true;
		Entity entity = PawnUtil.LocalPlayerEntity(m_world);
		if (entity != null)
		{
			PlayerStoreComponent component = entity.GetComponent<PlayerStoreComponent, Game>();
			GoodsInfo goodsInfo = ((m_tarGoodsType == InGameGoodsType.SpBD) ? component.roleBDGoodsList.get_Item(m_tarGoodsIdx) : component.normalBDGoodsList.get_Item(m_tarGoodsIdx));
			if (ReliableMsgManager.Alloc(ReliableEventIndex<ReqStorePurchaseC2SReliableMsg>.Index) is ReqStorePurchaseC2SReliableMsg reqStorePurchaseC2SReliableMsg)
			{
				m_model.InPurchase = true;
				reqStorePurchaseC2SReliableMsg.playerId = entity.ID;
				reqStorePurchaseC2SReliableMsg.goodsIndex = m_tarGoodsIdx;
				reqStorePurchaseC2SReliableMsg.goodsId = goodsInfo.goodsId;
				reqStorePurchaseC2SReliableMsg.realId = goodsInfo.actuaId;
				reqStorePurchaseC2SReliableMsg.slotIndex = m_tarSlotIdx;
				reqStorePurchaseC2SReliableMsg.purchaseType = ePurchaseType.Preorder | ePurchaseType.QuickBuy;
				ReliableEventUtil.ClientSendReliableEvent(m_world, reqStorePurchaseC2SReliableMsg);
			}
		}
	}

	private void SendRefreshMsg()
	{
		hasOperation = true;
		if (ReliableMsgManager.Alloc(ReliableEventIndex<ReqStoreRefreshC2SReliableMsg>.Index) is ReqStoreRefreshC2SReliableMsg reqStoreRefreshC2SReliableMsg)
		{
			Entity entity = PawnUtil.LocalPlayerEntity(m_world);
			if (entity != null)
			{
				reqStoreRefreshC2SReliableMsg.playerId = entity.ID;
				ReliableEventUtil.ClientSendReliableEvent(m_world, reqStoreRefreshC2SReliableMsg);
			}
		}
	}

	private bool CheckRecommand(PlayerBDDataComponent bdDataComp, PlayerStoreComponent storeComp)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_BDStoreQuickBuyEnabled == 1 && !hasPreorder)
		{
			bool flag = storeComp.remainNormalBdBuyTimes > 0;
			bool flag2 = storeComp.remainRoleBdBuyTimes > 0;
			if (!flag && !flag2)
			{
				return false;
			}
			bool flag3 = true;
			int tarSlotIdx = 0;
			int num = 5;
			bool flag4 = false;
			int recommandIdx = -1;
			bool flag5 = false;
			int recommandIdx2 = -1;
			if (flag)
			{
				if (bdDataComp.BDGrooveList.Count >= 8)
				{
					for (int i = 0; i < 8; i++)
					{
						if (bdDataComp.BDGrooveList.get_Item(i) == 0)
						{
							flag3 = false;
							break;
						}
						PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdDataComp.BDGrooveList.get_Item(i));
						if (passiveSkillGroup != null && passiveSkillGroup.GradeLevel < num)
						{
							tarSlotIdx = i;
							num = passiveSkillGroup.GradeLevel;
						}
					}
				}
				else
				{
					flag3 = false;
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("[InGame][Store] bdDataComp.BDGrooveList:");
					foreach (int bDGroove in bdDataComp.BDGrooveList)
					{
						stringBuilder.Append(bDGroove);
						stringBuilder.Append("-");
					}
				}
			}
			if (!flag3)
			{
				flag4 = m_model.GetNormalBDRecommand(storeComp, out recommandIdx);
				if (flag4)
				{
					GoodsInfo goodsInfo = storeComp.normalBDGoodsList.get_Item(recommandIdx);
					SetQuickData(recommandIdx, goodsInfo);
					return true;
				}
			}
			bool flag6 = true;
			if (flag2 && (bdDataComp.RoleBDGrooveList.Count == 0 || bdDataComp.RoleBDGrooveList.get_Item(0) == 0))
			{
				flag6 = false;
			}
			if (!flag6)
			{
				flag5 = m_model.GetRoleBDRecommand(storeComp, out recommandIdx2);
				if (flag5)
				{
					GoodsInfo goodsInfo2 = storeComp.roleBDGoodsList.get_Item(recommandIdx2);
					SetQuickData(recommandIdx2, goodsInfo2);
					return true;
				}
			}
			if (!flag3)
			{
				if (storeComp.refresh_times > 0)
				{
					SetQuickData();
					return true;
				}
				GoodsInfo goodsInfo3 = storeComp.normalBDGoodsList.get_Item(recommandIdx);
				SetQuickData(recommandIdx, goodsInfo3, tarSlotIdx);
				return true;
			}
			if (!flag6)
			{
				GoodsInfo goodsInfo4 = storeComp.roleBDGoodsList.get_Item(recommandIdx2);
				SetQuickData(recommandIdx2, goodsInfo4);
				return true;
			}
			if (num < 5)
			{
				if (recommandIdx < 0)
				{
					flag4 = m_model.GetNormalBDRecommand(storeComp, out recommandIdx);
				}
				if (flag4)
				{
					GoodsInfo goodsInfo5 = storeComp.normalBDGoodsList.get_Item(recommandIdx);
					if (PbConfigManager.GetTables().TbGameStore.Get(goodsInfo5.goodsId).Args > num)
					{
						SetQuickData(recommandIdx, goodsInfo5, tarSlotIdx);
						return true;
					}
				}
			}
			int num2 = 0;
			PassiveSkillGroup passiveSkillGroup2 = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdDataComp.RoleBDGrooveList.get_Item(0));
			if (passiveSkillGroup2 != null)
			{
				num2 = passiveSkillGroup2.GradeLevel;
			}
			if (num2 < 5)
			{
				if (recommandIdx2 < 0)
				{
					flag5 = m_model.GetRoleBDRecommand(storeComp, out recommandIdx2);
				}
				if (flag5)
				{
					GoodsInfo goodsInfo6 = storeComp.roleBDGoodsList.get_Item(recommandIdx2);
					if (PbConfigManager.GetTables().TbGameStore.Get(goodsInfo6.goodsId).Args > num2)
					{
						SetQuickData(recommandIdx2, goodsInfo6);
						return true;
					}
				}
			}
			if (num < 5 && num2 < 5 && storeComp.refresh_times > 0)
			{
				SetQuickData();
				return true;
			}
			if (num < 5)
			{
				GoodsInfo goodsInfo7 = storeComp.normalBDGoodsList.get_Item(recommandIdx);
				if (PbConfigManager.GetTables().TbGameStore.Get(goodsInfo7.goodsId).Args > num)
				{
					SetQuickData(recommandIdx, goodsInfo7, tarSlotIdx);
					return true;
				}
			}
			if (num2 < 5)
			{
				GoodsInfo goodsInfo8 = storeComp.roleBDGoodsList.get_Item(recommandIdx2);
				if (PbConfigManager.GetTables().TbGameStore.Get(goodsInfo8.goodsId).Args > num2)
				{
					SetQuickData(recommandIdx2, goodsInfo8);
					return true;
				}
			}
		}
		else
		{
			hasRecommand = false;
		}
		return false;
	}

	private void CheckRecommandPrice(int num, bool force = false)
	{
		bool flag = num >= m_cost;
		if (force || m_enough != flag)
		{
			m_enough = flag;
			monoData.txtRecommand.color = (m_enough ? Color.white : ((Color)UIUtils.Color_f4534d));
		}
	}

	private bool HasRefreshTimes(PlayerStoreComponent storeComp)
	{
		if (storeComp.refresh_times > 0)
		{
			return true;
		}
		if (m_model.RefreshTimes > 0 && storeComp.refresh_addFrame < m_world.CommandFrame)
		{
			storeComp.refresh_times++;
			if (storeComp.refresh_times < m_model.RefreshTimes)
			{
				storeComp.refresh_addFrame = m_world.CommandFrame + (uint)(m_model.RefreshInterval * m_world.CommandFrameRate);
			}
			else
			{
				storeComp.refresh_addFrame = 0u;
			}
		}
		return storeComp.refresh_times > 0;
	}

	private bool GetRandom()
	{
		if (_random == null)
		{
			_random = new System.Random();
		}
		if (_random.Next(0, 2) > 0)
		{
			return true;
		}
		return false;
	}

	private void SetQuickData()
	{
		UIUtils.SetActive(monoData.btnRefreshStore.gameObject, flag: true);
		UIUtils.SetActive(monoData.btnRecommand.gameObject, flag: false);
	}

	private void SetQuickData(int goodsIdx, GoodsInfo goodsInfo, int tarSlotIdx = 0)
	{
		if (goodsInfo.actuaId != m_tarGoodsActId)
		{
			m_tarGoodsActId = goodsInfo.actuaId;
			ani_recommand.Play("Ani_QuickBuy_In");
		}
		else
		{
			ani_recommand.Stop();
			ani_recommand.get_Item("Ani_QuickBuy_In").enabled = true;
			ani_recommand.get_Item("Ani_QuickBuy_In").normalizedTime = 1f;
			ani_recommand.Sample();
		}
		m_tarGoodsType = goodsInfo.goodsType;
		m_tarGoodsIdx = goodsIdx;
		m_tarSlotIdx = tarSlotIdx;
		Entity entity = PawnUtil.LocalPlayerEntity(m_world);
		if (m_baseRoleId == 0 && entity != null)
		{
			PlayerRoleConfigComponent component = entity.GetComponent<PlayerRoleConfigComponent, Game>();
			if (component != null)
			{
				m_baseRoleId = (int)component.RoleDatas.get_Item(0).RoleId;
			}
		}
		UIUtils.SetActive(monoData.btnRefreshStore.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnRecommand.gameObject, flag: true);
		GameStore gameStore = PbConfigManager.GetTables().TbGameStore.Get(goodsInfo.goodsId);
		monoData.txtRecommand.SetText(IntToStringCache.ToStringCached(gameStore.ItemPrice));
		monoData.layoutCost.RefreshLayout();
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(goodsInfo.actuaId);
		UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, monoData.imgRecommand);
		ulong text = (ulong)((!passiveSkillGroup.SkillGroupName.ContainsKey(m_baseRoleId)) ? passiveSkillGroup.SkillGroupName.get_Item(0) : passiveSkillGroup.SkillGroupName.get_Item(m_baseRoleId));
		monoData.txtName.SetText(text);
		if (goodsInfo.goodsType == InGameGoodsType.NmlBD)
		{
			UIUtils.SetActive(monoData.aniNormal.gameObject, flag: true);
			UIUtils.SetActive(monoData.aniSpecial.gameObject, flag: false);
			UIUtils.SetImageQuality(monoData.imgNormalQuality, passiveSkillGroup.GradeLevel);
			PlayQualityAni(passiveSkillGroup.GradeLevel, isRole: false);
		}
		else if (goodsInfo.goodsType == InGameGoodsType.SpBD)
		{
			UIUtils.SetActive(monoData.aniNormal.gameObject, flag: false);
			UIUtils.SetActive(monoData.aniSpecial.gameObject, flag: true);
			UIUtils.SetImageQuality(monoData.imgSpecialQuality, passiveSkillGroup.GradeLevel);
			PlayQualityAni(passiveSkillGroup.GradeLevel, isRole: true);
		}
		m_cost = gameStore.ItemPrice;
		int num = 0;
		if (entity != null)
		{
			num = BackPackUtils.GetItemNum(m_world, entity, m_currencyId);
		}
		CheckRecommandPrice(num, force: true);
	}

	private void PlayQualityAni(int quality, bool isRole)
	{
		switch (quality)
		{
		case 5:
			ani_goods.Play("Normal_Yellow");
			break;
		case 4:
			ani_goods.Play("Normal_Purple");
			break;
		case 3:
			ani_goods.Play("Normal_Blue");
			break;
		default:
			ani_goods.Play("Normal_Green");
			break;
		}
		if (!isRole)
		{
			monoData.aniNormal.Play();
		}
		else
		{
			monoData.aniSpecial.Play();
		}
	}
}
