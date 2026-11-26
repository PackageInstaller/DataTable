using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModulePetTrainInfo : UIModule
{
	protected const string TABLE_COST = "table_cost";

	protected const string IS_SHOW_GO_COST_TIPS = "isShow_GoCostTips";

	protected const string BTN_TRAIN = "btn_train";

	protected const string IS_SHOW_TRAIN_BTN = "isShowTrainBtn";

	protected const string IS_SHOW_REWARD_INFO = "isShowRewardInfo";

	protected const string GO_COST_TIPS = "go_costTips";

	protected const string BTN_INTERACT = "btn_interact";

	protected const string ACTIVE_REWARD = "active_reward";

	protected const string GO_BTN_DISABLED = "go_btnDisabled";

	protected const string BTN_TRAIN_DISABLED = "BtnTrain_Disabled";

	protected const string GO_TRAIN_REDDOT = "go_trainReddot";

	protected LTableViewBinderWrapTable m_tableCost;

	protected GameObjectBinderWrapBool m_isShowGoCostTips;

	protected LButtonBinderWrap<UnityAction> m_btnTrain;

	protected GameObjectBinderWrapBool m_isShowTrainBtn;

	protected GameObjectBinderWrapBool m_isShowRewardInfo;

	protected LTextMeshProUGUIBinderWrap<string> m_goCostTips;

	protected LButtonBinderWrapBool m_btnInteract;

	protected GameObjectBinderWrapBool m_activeReward;

	protected GameObjectBinderWrapBool m_goBtnDisabled;

	protected LButtonBinderWrap<UnityAction> m_btnTrainDisabled;

	protected GameObjectBinderWrapBool m_goTrainReddot;

	private UnityAction<GameObject, int, bool, CellBasicItem> m_table_cost_CellBasicItem_action;

	private TableComponent<CellBasicItem> m_table_costCellBasicItemTable;

	protected const string MODULE_TRAIN_CARD_RT = "moduleTrainCardRT";

	protected RectTransform m_moduleTrainCardRT;

	private PetData m_partnerPet;

	private PetData m_trainPet;

	private ModulePetTrainCard m_trainCard;

	private ModulePetTrainPlanSelect m_trainPlanSelect;

	private bool m_planChangedRegistered;

	private bool m_hasAvailablePartner;

	private bool m_selectedPartnerWasUnread;

	private readonly List<RewardData> m_costData = new List<RewardData>();

	private readonly Dictionary<uint, int> m_savedComprehensionValues = new Dictionary<uint, int>();

	private readonly Dictionary<uint, int> m_savedComprehensionLevels = new Dictionary<uint, int>();

	private Action<ulong, ulong> m_onBeforeTrain;

	private Action<bool, uint, int, int, int, Rewards> m_onTrainResult;

	private Action<uint> m_onSelectedAttrChanged;

	private Action m_onPartnerCleared;

	private ModulePetTrainPlanSelect TrainPlanSelect
	{
		get
		{
			if (m_trainPlanSelect == null && m_trainCard != null)
			{
				m_trainPlanSelect = m_trainCard.GetTrainPlanSelect();
				if (m_trainPlanSelect != null && !m_planChangedRegistered)
				{
					m_trainPlanSelect.SetOnPlanChanged(OnTrainPlanChanged);
					m_planChangedRegistered = true;
				}
			}
			return m_trainPlanSelect;
		}
	}

	private void AddtableCostAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellBasicItem1")
		{
			CellBasicItem arg = m_table_costCellBasicItemTable.Spawn(go, index);
			m_table_cost_CellBasicItem_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleTrainCardRT = bind.GetComponent<RectTransform>("moduleTrainCardRT");
		m_tableCost = new LTableViewBinderWrapTable("table_cost", bind);
		m_isShowGoCostTips = new GameObjectBinderWrapBool("isShow_GoCostTips", bind);
		m_btnTrain = new LButtonBinderWrap<UnityAction>("btn_train", bind);
		m_isShowTrainBtn = new GameObjectBinderWrapBool("isShowTrainBtn", bind);
		m_isShowRewardInfo = new GameObjectBinderWrapBool("isShowRewardInfo", bind);
		m_goCostTips = new LTextMeshProUGUIBinderWrap<string>("go_costTips", bind);
		m_btnInteract = new LButtonBinderWrapBool("btn_interact", bind);
		m_activeReward = new GameObjectBinderWrapBool("active_reward", bind);
		m_goBtnDisabled = new GameObjectBinderWrapBool("go_btnDisabled", bind);
		m_btnTrainDisabled = new LButtonBinderWrap<UnityAction>("BtnTrain_Disabled", bind);
		m_goTrainReddot = new GameObjectBinderWrapBool("go_trainReddot", bind);
		m_table_costCellBasicItemTable = AddComponent<TableComponent<CellBasicItem>>();
		m_tableCost.SetOnAddAction(AddtableCostAction);
	}

	public override void Created()
	{
		m_trainCard = AddModule<ModulePetTrainCard, GameObject>(this, m_moduleTrainCardRT.gameObject);
		m_table_cost_CellBasicItem_action = OnCostCellAdd;
		m_btnTrain.Add = OnBtnTrainClick;
		m_btnTrainDisabled.Add = OnBtnDisableClick;
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, OnBagChange);
		m_goCostTips.Value = TDWordsTable.GetValue("ui_pet_train_text_pet_select_notice_2");
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshCostOwnedInfo();
	}

	public override void Destroy()
	{
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, OnBagChange);
		ClearSharedAttrInfo();
		base.Destroy();
	}

	public void SetSharedAttrInfo(LuaTable sharedAttrInfo)
	{
		ClearTrainPlanSelect();
		m_trainCard.SetSharedAttrInfo(sharedAttrInfo);
	}

	public void ClearSharedAttrInfo()
	{
		ClearTrainPlanSelect();
		m_trainCard?.ClearSharedAttrInfo();
	}

	private void ClearTrainPlanSelect()
	{
		if (m_trainPlanSelect != null && m_planChangedRegistered)
		{
			m_trainPlanSelect.SetOnPlanChanged(null);
		}
		m_trainPlanSelect = null;
		m_planChangedRegistered = false;
	}

	public void SetOnBeforeTrain(Action<ulong, ulong> callback)
	{
		m_onBeforeTrain = callback;
	}

	public void SetOnTrainResult(Action<bool, uint, int, int, int, Rewards> callback)
	{
		m_onTrainResult = callback;
	}

	public void SetOnSelectedAttrChanged(Action<uint> callback)
	{
		m_onSelectedAttrChanged = callback;
	}

	public void SetOnPartnerCleared(Action callback)
	{
		m_onPartnerCleared = callback;
	}

	private void OnTrainPlanChanged()
	{
		ModulePetTrainPlanSelect trainPlanSelect = TrainPlanSelect;
		if (m_partnerPet != null && trainPlanSelect != null)
		{
			m_partnerPet = null;
			m_selectedPartnerWasUnread = false;
			m_trainCard.SetPartnerPet(null);
			trainPlanSelect.ClearPartnerPetState();
			m_onPartnerCleared?.Invoke();
		}
		RefreshTrainPreview();
		RefreshCostInfo();
		NotifySelectedAttrChanged();
	}

	private void NotifySelectedAttrChanged()
	{
		uint obj = ((TrainPlanSelect != null) ? TrainPlanSelect.SelectedAttrId : 0u);
		m_onSelectedAttrChanged?.Invoke(obj);
	}

	public void SetTrainPet(PetData petData)
	{
		m_trainPet = petData;
		m_partnerPet = null;
		m_selectedPartnerWasUnread = false;
		m_trainCard.SetTrainPet(petData);
		m_trainCard.SetPartnerPet(null);
		TrainPlanSelect?.SetTrainPet(petData);
		RefreshCostInfo();
		NotifySelectedAttrChanged();
	}

	public void RefreshTrainPetDisplay()
	{
		if (m_trainPet != null)
		{
			m_trainCard.SetTrainPet(m_trainPet);
		}
	}

	public void SetPartnerPet(PetData petData)
	{
		m_partnerPet = petData;
		m_selectedPartnerWasUnread = false;
		if (m_trainPet != null && petData != null)
		{
			string t = StringTool.Format("PetTrainPartnerClicked_{0}_{1}", m_trainPet.guid, petData.guid);
			m_selectedPartnerWasUnread = !LuaShitManager.L_ReddotManager.DoFunc<string, bool>("haveNew", t);
		}
		m_trainCard.SetPartnerPet(petData);
		if (petData == null)
		{
			TrainPlanSelect?.ClearPartnerPetState();
			RefreshTrainPreview(playTransition: false);
			RefreshCostInfo();
			NotifySelectedAttrChanged();
		}
		else
		{
			TrainPlanSelect?.SetPets(m_trainPet, petData);
			RefreshTrainPreview();
			RefreshCostInfo();
			NotifySelectedAttrChanged();
			RefreshTrainBtnInteractStatus();
		}
	}

	public void ResetTrainState()
	{
		m_partnerPet = null;
		m_selectedPartnerWasUnread = false;
		m_trainPet = null;
		m_trainCard.SetPartnerPet(null);
		ModulePetTrainPlanSelect trainPlanSelect = TrainPlanSelect;
		trainPlanSelect?.ClearSelection();
		trainPlanSelect?.SetTrainPet(null);
		m_trainCard.SetPreviewDeltaMap(null);
		m_costData.Clear();
		m_tableCost.Count = 0;
		m_hasAvailablePartner = false;
		RefreshTrainBtnInteractStatus();
	}

	public void ClearTrainSelection()
	{
		m_partnerPet = null;
		m_selectedPartnerWasUnread = false;
		m_trainCard.SetPartnerPet(null);
		ModulePetTrainPlanSelect trainPlanSelect = TrainPlanSelect;
		trainPlanSelect?.ClearPartnerPetState();
		if (trainPlanSelect != null && trainPlanSelect.SelectedAttrId != 0)
		{
			trainPlanSelect.ClearSelection();
			return;
		}
		RefreshTrainPreview();
		RefreshCostInfo();
		NotifySelectedAttrChanged();
	}

	private void RefreshTrainPreview(bool playTransition = true)
	{
		if (m_trainPet == null || m_partnerPet == null)
		{
			m_trainCard.SetPreviewDeltaMap(null, playTransition);
			return;
		}
		LuaTable petTrainPreviewPropertyDeltaMap = StoreManager.GetStore<PetStore>().GetPetTrainPreviewPropertyDeltaMap(m_trainPet.guid, m_partnerPet.guid);
		if (petTrainPreviewPropertyDeltaMap == null)
		{
			m_trainCard.SetPreviewDeltaMap(null, playTransition);
			return;
		}
		if (((TrainPlanSelect != null) ? TrainPlanSelect.SelectedAttrIndex : (-1)) < 0)
		{
			m_trainCard.SetPreviewDeltaMap(null, playTransition);
			return;
		}
		uint num = ((TrainPlanSelect != null) ? TrainPlanSelect.SelectedAttrId : 0u);
		if (num != 0)
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			LuaTable luaTable2 = petTrainPreviewPropertyDeltaMap.Get<uint, LuaTable>(num);
			if (luaTable2 != null)
			{
				luaTable.Set(num, luaTable2);
			}
			m_trainCard.SetPreviewDeltaMap(luaTable, playTransition);
			luaTable.Dispose();
		}
		else
		{
			m_trainCard.SetPreviewDeltaMap(null, playTransition);
		}
	}

	private void RefreshCostInfo()
	{
		m_costData.Clear();
		ModulePetTrainPlanSelect trainPlanSelect = TrainPlanSelect;
		int num = trainPlanSelect?.SelectedAttrIndex ?? (-1);
		uint num2 = trainPlanSelect?.SelectedAttrId ?? 0;
		bool flag = m_trainPet != null && num >= 0 && num2 != 0;
		m_isShowGoCostTips.Value = !flag;
		m_isShowRewardInfo.Value = flag;
		m_isShowTrainBtn.Value = flag;
		if (flag)
		{
			int petrare = TDBaseTable<TDPetTable, TDPet, int>.GetData(m_trainPet.configId).petrare;
			CollectAttributeCost(petrare);
		}
		m_tableCost.Count = m_costData.Count;
		RefreshTrainBtnInteractStatus();
	}

	private void CollectAttributeCost(int petRare)
	{
		uint num = ((TrainPlanSelect != null) ? TrainPlanSelect.SelectedAttrId : 0u);
		if (num != 0 && TDBaseTable<TDPetTrainCostTable, TDPetTrainCost, int>.GetInstance().HasKey(petRare))
		{
			bool flag = m_trainCard.IsRecommendAttr(num);
			TDPetTrainCost data = TDBaseTable<TDPetTrainCostTable, TDPetTrainCost, int>.GetData(petRare);
			List<RewardData> list = DataUtil.ParseRewardConfig(flag ? data.recommendAttributeCost : data.notRecommendAttributeCost);
			if (list != null)
			{
				m_costData.AddRange(list);
			}
		}
	}

	private void OnCostCellAdd(GameObject go, int index, bool isAn, CellBasicItem cell)
	{
		if (index >= 0 && index < m_costData.Count)
		{
			RewardData rewardData = m_costData.get_Item(index);
			CellBasicItemParams data = new CellBasicItemParams
			{
				itemType = rewardData.itemType,
				itemId = rewardData.itemId,
				itemNum = rewardData.itemNum
			};
			cell.SetDataContent(data, index);
			int itemNum = AzurWorld.ItemMgr.GetItemNum(rewardData.itemType, rewardData.itemId);
			string numString = DataNumUtil.GetNumString(rewardData.itemNum);
			string text = DataNumUtil.GetNumString(itemNum);
			if (itemNum < rewardData.itemNum)
			{
				text = GameUtil.FillColor(text, "#ff7070");
			}
			cell.SetNumInfo(text + "/" + numString);
		}
	}

	private void OnBagChange(EBagEvent eventId, VarList args)
	{
		if (eventId == EBagEvent.BagChange)
		{
			RefreshCostOwnedInfo();
		}
	}

	private void RefreshCostOwnedInfo()
	{
		if (m_costData.Count != 0)
		{
			m_tableCost.Count = m_costData.Count;
			RefreshTrainBtnInteractStatus();
		}
	}

	private bool CheckCostEnough()
	{
		for (int i = 0; i < m_costData.Count; i++)
		{
			RewardData rewardData = m_costData.get_Item(i);
			if (AzurWorld.ItemMgr.GetItemNum(rewardData.itemType, rewardData.itemId) < rewardData.itemNum)
			{
				return false;
			}
		}
		return true;
	}

	private void OnBtnDisableClick()
	{
		if (m_partnerPet == null)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_pet_train_tips_2"));
			return;
		}
		ModulePetTrainPlanSelect trainPlanSelect = TrainPlanSelect;
		if (trainPlanSelect == null || trainPlanSelect.SelectedAttrIndex < 0 || !trainPlanSelect.IsSelectedAttrTrainable)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_pet_train_tips_1"));
		}
		else if (!CheckCostEnough())
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_pet_train_tips_3"));
		}
	}

	private bool CheckTrainBlockedByBattle()
	{
		if (!LuaShitManager.BattleDataManager.DoFunc<bool>("checkPlayerBattle"))
		{
			return false;
		}
		AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", LuaShitManager.BattleDataManager.DoFunc<int, string>("getBattleBlockTips", 1032));
		return true;
	}

	private void OnBtnTrainClick()
	{
		if (!CheckTrainBlockedByBattle() && m_trainPet != null)
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set(1, m_partnerPet.guid);
			luaOptions.Set("pets", luaTable);
			luaTable.Dispose();
			luaOptions.Set("skipRelease", val: true);
			luaOptions.Set("quickRelease", val: true);
			luaOptions.Set("title", TDWordsTable.GetValue("ui_text_title_pet_train_01"));
			luaOptions.Set("releaseTip", TDWordsTable.GetValue("ui_pet_train_uinotice_1"));
			luaOptions.Set<string, Action>("confirmCallback", SendTrainReq);
			UIManager.Open("pagePetReleaseConfirm", luaOptions);
		}
	}

	private void SendTrainReq()
	{
		if (CheckTrainBlockedByBattle() || m_trainPet == null || m_partnerPet == null)
		{
			return;
		}
		uint attrId = ((TrainPlanSelect != null) ? TrainPlanSelect.SelectedAttrId : 0u);
		if (attrId == 0)
		{
			return;
		}
		CSPetTrainReq cSPetTrainReq = ProtoFactory.Get<CSPetTrainReq>();
		cSPetTrainReq.type = 2u;
		cSPetTrainReq.chooseType = attrId;
		cSPetTrainReq.trainPet = m_trainPet.guid;
		cSPetTrainReq.partnerTrainPet = m_partnerPet.guid;
		SaveComprehensionSnapshot();
		m_onBeforeTrain?.Invoke(m_trainPet.guid, m_partnerPet.guid);
		NetManager.SendMessage(CSProtoIDType.CSProtoKiboTrain, cSPetTrainReq, (int errCode, object rspData) =>
		{
			if (errCode <= 0 && rspData is SCPetTrainRsp sCPetTrainRsp)
			{
				uint attrId2 = 0u;
				int delta = 0;
				int previousLevel = 0;
				int currentLevel = 0;
				if (sCPetTrainRsp.isSuccess)
				{
					CalcComprehensionDelta(attrId, out attrId2, out delta, out previousLevel, out currentLevel);
				}
				m_onTrainResult?.Invoke(sCPetTrainRsp.isSuccess, attrId2, delta, previousLevel, currentLevel, sCPetTrainRsp.reward);
			}
		});
	}

	private LuaTable GetTrainDisplayProperty()
	{
		LuaTable l_PetStore = LuaShitManager.L_PetStore;
		using LuaFunction luaFunction = l_PetStore.Get<LuaFunction>("getPetItem");
		using LuaTable a = luaFunction.Func<LuaTable, ulong, LuaTable>(l_PetStore, m_trainPet.guid);
		string key = ((m_trainPet.GetIsTrial() || m_trainPet.heroId != 0L) ? "getPetProperty" : "getPetOriginalProperty");
		using LuaFunction luaFunction2 = l_PetStore.Get<LuaFunction>(key);
		return luaFunction2.Func<LuaTable, LuaTable, LuaTable>(l_PetStore, a);
	}

	private int GetTrainDisplayAttrValue(LuaTable property, uint attrId)
	{
		LuaTable l_PetStore = LuaShitManager.L_PetStore;
		if (m_trainPet.GetIsTrial())
		{
			using (LuaFunction luaFunction = l_PetStore.Get<LuaFunction>("getPetAttSplitValue"))
			{
				object[] array = luaFunction.Call(l_PetStore, property, attrId, m_trainPet.guid);
				return (int)Math.Floor(Convert.ToDouble(array[0]) + Convert.ToDouble(array[1]) + 0.5);
			}
		}
		using LuaFunction luaFunction2 = l_PetStore.Get<LuaFunction>("getPetAttFinalValue");
		return luaFunction2.Func<LuaTable, LuaTable, uint, ulong, int>(l_PetStore, property, attrId, m_trainPet.guid);
	}

	private void SaveComprehensionSnapshot()
	{
		m_savedComprehensionValues.Clear();
		m_savedComprehensionLevels.Clear();
		if (m_trainPet == null)
		{
			return;
		}
		using LuaTable property = GetTrainDisplayProperty();
		for (int i = 0; i < m_trainPet.comprehension.Count; i++)
		{
			Comprehension comprehension = m_trainPet.comprehension.get_Item(i);
			m_savedComprehensionValues.set_Item(comprehension.attrId, GetTrainDisplayAttrValue(property, comprehension.attrId));
			m_savedComprehensionLevels.set_Item(comprehension.attrId, (int)comprehension.level);
		}
	}

	private void CalcComprehensionDelta(uint trainedAttrId, out uint attrId, out int delta, out int previousLevel, out int currentLevel)
	{
		attrId = 0u;
		delta = 0;
		previousLevel = 0;
		currentLevel = 0;
		if (m_trainPet == null)
		{
			return;
		}
		using LuaTable property = GetTrainDisplayProperty();
		for (int i = 0; i < m_trainPet.comprehension.Count; i++)
		{
			Comprehension comprehension = m_trainPet.comprehension.get_Item(i);
			if (comprehension.attrId == trainedAttrId)
			{
				int trainDisplayAttrValue = GetTrainDisplayAttrValue(property, comprehension.attrId);
				int num = (m_savedComprehensionValues.TryGetValue(comprehension.attrId, out var value) ? value : trainDisplayAttrValue);
				int num2 = trainDisplayAttrValue - num;
				if (num2 > 0)
				{
					attrId = comprehension.attrId;
					delta = num2;
					previousLevel = (m_savedComprehensionLevels.TryGetValue(comprehension.attrId, out var value2) ? value2 : ((int)comprehension.level));
					currentLevel = (int)comprehension.level;
					break;
				}
			}
		}
	}

	public void SetTrainBtnInteractStatus(bool status)
	{
		m_hasAvailablePartner = status;
		RefreshTrainBtnInteractStatus();
	}

	public void SetTrainBtnReddotActive(bool active)
	{
		m_goTrainReddot.Value = active;
	}

	private void RefreshTrainBtnInteractStatus()
	{
		m_activeReward.Value = m_hasAvailablePartner;
		bool flag = m_hasAvailablePartner && m_partnerPet != null && CheckCostEnough();
		m_btnInteract.Value = flag;
		m_goBtnDisabled.Value = !flag;
		SetTrainBtnReddotActive(flag && m_selectedPartnerWasUnread);
		RefreshTrainShortcut(flag);
	}

	private void RefreshTrainShortcut(bool isYellow)
	{
		LuaShitManager.ShortCutManager.DoAction("removeShortKeyFlag", (object)this, "GamepadUI/GamepadUI_West", LuaCallMode.Self);
		if (isYellow)
		{
			Component component = m_btnTrain.bindData.obj as Component;
			if (!(component == null))
			{
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "GamepadUI/GamepadUI_West", 8, component.transform as RectTransform, new Vector3(-228.3f, 71.4f, 0f), 1f, LuaCallMode.Self);
			}
		}
	}
}
