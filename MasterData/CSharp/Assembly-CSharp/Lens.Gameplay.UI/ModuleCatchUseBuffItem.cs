using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public abstract class ModuleCatchUseBuffItem : UIModule, IUpdateSystem
{
	private const string BIND_ACTIVE_UNSELECT = "activeUnSelect";

	private const string BIND_ACTIVE_SELECT = "activeSelect";

	private const string BIND_IMG_ICON = "imgIcon";

	private const string BIND_TXT_NUM = "txtNum";

	private const string BIND_TXT_NAME = "txtName";

	private const string BIND_ACTIVE_BG = "activeBg";

	private const string BIND_ACTIVE_NAME = "activeName";

	private const string BIND_ACTIVE_DESC = "activeDesc";

	private const string BIND_ICON_CG_ALPHA = "iconCGAlpha";

	private const string BIND_ACTIVE_SCAN_LIST = "active_ScanList";

	private const string BIND_ACTIVE_ARROWS = "active_arrows";

	private const string BIND_ACTIVE_ICON_ROOT = "active_iconRoot";

	private const string BIND_LIST_SCAN = "list_scan";

	private const string BIND_FILL_AMOUNT_LONG_PRESS = "fillAmount_longpress";

	private const string BIND_ACTIVE_LONG_PROCESS = "active_longProess";

	private const string BIND_ON_BTN_USE = "onBtnUse";

	private const string BIND_ON_BTN_OPEN_SCAN_LIST = "onBtnOpenScanList";

	private const string BIND_ON_BTN_USE_SCAN = "onBtnUseScan";

	private const string BIND_COMPONENT_SHORT_CUT_TRAN = "shortCutTran";

	private const int RES_TYPE_COMMON_ITEM = 3;

	private const int MAX_NUM_DISPLAY = 9999;

	private const float SCAN_LONG_PRESS_PREPARE_TIME = 0.1f;

	private const float SCAN_LONG_PRESS_FILL_TIME = 1f;

	private const int SHORTCUT_ANCHOR_MIDDLE = 5;

	public static readonly int[] LensItemIds = new int[3] { 1800001, 1800002, 1800003 };

	private LList m_scanList;

	private TableComponent<CellCatchScanItem> m_scanTable;

	private readonly List<BattleCatchScanItemData> m_scanItemDatas = new List<BattleCatchScanItemData>();

	private int m_itemId;

	private int m_itemType;

	private int m_buffId;

	private bool m_isScan;

	private bool m_isHasItemBuff;

	private bool m_isPetCatching;

	private bool m_isLimitScan;

	private bool m_isOpenScanList;

	private bool m_isUseScan;

	private int m_curSelectScanId;

	private int m_curSelectKeyId;

	private EInputKeyType? m_shortCutKey;

	private string m_shortCutKeyFlag;

	private bool m_scanSecondKeyCode;

	private float m_longPressFillAmount;

	private Tween m_prepareLongPressTween;

	private Tween m_longPressFillTween;

	private string m_itemName = string.Empty;

	private float m_buffRefreshTimer;

	private RectTransform m_shortCutTran;

	public Action onModuleDataChanged;

	public Action onModuleUseScan;

	private Animation anim;

	public override void BindComponent()
	{
		base.BindComponent();
		m_scanList = bind.Get<LList>("list_scan");
		m_shortCutTran = bind.GetComponent<RectTransform>("shortCutTran");
		bind.SetAction("onBtnUse", OnBtnUseItem);
		bind.SetActionBool("onBtnOpenScanList", OnOpenScanList);
		bind.SetAction("onBtnUseScan", OnBtnUseScan);
	}

	public override void Created()
	{
		m_scanTable = AddComponent<TableComponent<CellCatchScanItem>>();
		if (m_scanList != null)
		{
			m_scanList.onAddHandler = OnAddScanItem;
			m_scanList.onDeleteHandler = OnDeleteScanItem;
		}
		anim = bind.GetComponent<Animation>("anim");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_isPetCatching = false;
		m_isLimitScan = false;
		m_isOpenScanList = false;
		m_isUseScan = false;
		m_buffRefreshTimer = 0f;
		m_scanSecondKeyCode = false;
		SetLongPressFillAmount(0f);
		EventAdapter<EBagEvent>.instance.Listen(EBagEvent.BagChange, OnBagRefresh);
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshPetCatchHistoryInfos, OnPetCatchHistoryInfoRefresh);
		LuaShitManager.GetTable("L_BuffStore")?.DoStoreListenCallFunc("buffRefresh", OnBuffRefresh);
		LuaShitManager.GetTable("L_PetStore")?.DoStoreListenCallFunc("refreshPetCatchFoodBuff", OnPetCatchFoodBuffRefresh);
		RegisterShortcutFlag();
		Refresh(isInit: false);
	}

	public override void OnClose()
	{
		EventAdapter<EBagEvent>.instance.Cancel(EBagEvent.BagChange, OnBagRefresh);
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshPetCatchHistoryInfos, OnPetCatchHistoryInfoRefresh);
		LuaShitManager.GetTable("L_BuffStore")?.DoStoreUnListenCallFunc("buffRefresh", OnBuffRefresh);
		LuaShitManager.GetTable("L_PetStore")?.DoStoreUnListenCallFunc("refreshPetCatchFoodBuff", OnPetCatchFoodBuffRefresh);
		if (m_isScan)
		{
			InputManager.RemoveKeyListener(EInputKeyType.EMainPetCatchUseBuffItem4, OnOpenScanList);
		}
		StopLongPressTweens(resetFill: true);
		m_scanSecondKeyCode = false;
		UnregisterShortcutFlag();
		UnregisterShortcut();
		base.OnClose();
	}

	public void OnUpdate(float deltaTime)
	{
		if (!m_isScan)
		{
			m_buffRefreshTimer += deltaTime;
			if (m_buffRefreshTimer >= 0.5f)
			{
				m_buffRefreshTimer = 0f;
				RefreshWorldBuff();
			}
		}
	}

	public bool CheckOpenScanList()
	{
		return m_isOpenScanList;
	}

	public void SetBuffItemData(int itemId, int itemType, int buffId = 0, bool isScan = false)
	{
		m_itemId = itemId;
		m_itemType = itemType;
		m_isScan = isScan;
		m_buffId = buffId;
		if (!m_isScan && m_buffId <= 0)
		{
			m_buffId = TDBaseTable<TDFoodTable, TDFood, int>.GetData(itemId).buffId;
		}
		if (m_isScan)
		{
			m_curSelectScanId = m_itemId;
			InputManager.AddKeyListener(EInputKeyType.EMainPetCatchUseBuffItem4, OnOpenScanList);
		}
		Refresh(isInit: true);
	}

	public void BindShortCutData(EInputKeyType key, string keyFlag)
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_shortCutKey = key;
			m_shortCutKeyFlag = keyFlag;
			RegisterShortcut();
			RegisterShortcutFlag();
		}
	}

	public void OnKeyUseBuffItem()
	{
		OnBtnUseItem();
	}

	public void OnLimitScanPet()
	{
		m_isLimitScan = true;
		HideSelectEffect();
	}

	public void OnStartCatch()
	{
		m_isPetCatching = true;
		HideSelectEffect();
	}

	private void RegisterShortcut()
	{
		UnregisterShortcut();
		if (m_shortCutKey.HasValue)
		{
			InputManager.AddKeyListener(m_shortCutKey.Value, OnShortcutPressed);
		}
	}

	private void UnregisterShortcut()
	{
		if (m_shortCutKey.HasValue)
		{
			InputManager.RemoveKeyListener(m_shortCutKey.Value, OnShortcutPressed);
		}
	}

	private void RegisterShortcutFlag()
	{
		if (AppConfigManager.IsPcPlatformForUI && !string.IsNullOrEmpty(m_shortCutKeyFlag) && !(m_shortCutTran == null))
		{
			LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, m_shortCutKeyFlag, 5, m_shortCutTran, LuaCallMode.Self);
		}
	}

	private void UnregisterShortcutFlag()
	{
		if (!string.IsNullOrEmpty(m_shortCutKeyFlag))
		{
			LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		}
	}

	private void OnShortcutPressed(bool isPress)
	{
		if (isPress)
		{
			OnBtnUseItem();
		}
	}

	private void OnBtnUseItem()
	{
		if (m_itemId > 0 && m_itemType > 0 && !m_isPetCatching && !m_isScan && !(parent is PageBattlePetCatch { bBlockHand: not false }))
		{
			if (AzurWorld.BagMgr.getItemNumByItemId(m_itemId) <= 0)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_lack_star_link_meal"));
				LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", m_itemType, m_itemId);
			}
			else if (CheckHasActiveBuffRealTime())
			{
				PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
				pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_star_link_buff_already_exist");
				pageCommonTipParams.confirmCallback = UseBuffItem;
				GameUtil.ShowCommonTip(pageCommonTipParams);
			}
			else
			{
				UseBuffItem();
			}
		}
	}

	private void UseBuffItem()
	{
		AzurWorld.BagMgr?.ReqUseItem(m_itemId, 1u, null, (Rewards _) =>
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_bag_useSuccess"));
			PlayAnim("anim_buffitem_on");
			AudioManager.Play("Play_SFX_System_UI_CatchLens_Food");
			m_isHasItemBuff = true;
			Refresh(isInit: false);
			onModuleDataChanged?.Invoke();
		}, dontShowReward: true);
	}

	private void OnBtnUseScan()
	{
		if (m_isScan)
		{
			SendScanPetInfo();
		}
	}

	private void OnOpenScanList(bool isPress)
	{
		if (m_isScan && !m_isLimitScan)
		{
			if (isPress)
			{
				OnScanPress();
			}
			else
			{
				OnScanRelease();
			}
		}
	}

	private void OnScanPress()
	{
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			OpenScanList();
		}
		else
		{
			if (m_isOpenScanList)
			{
				return;
			}
			StopLongPressTweens(resetFill: true);
			m_scanSecondKeyCode = false;
			m_prepareLongPressTween = DOTween.To(() => 0f, (float _) =>
			{
			}, 1f, 0.1f).OnComplete(() =>
			{
				m_prepareLongPressTween = null;
				m_scanSecondKeyCode = true;
				m_longPressFillTween = DOTween.To(() => m_longPressFillAmount, SetLongPressFillAmount, 1f, 1f).OnComplete(() =>
				{
					m_longPressFillTween = null;
					m_isOpenScanList = true;
					OpenScanList();
				});
			});
		}
	}

	private void OnScanRelease()
	{
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			CloseScanListAndApplySelected();
			return;
		}
		bool scanSecondKeyCode = m_scanSecondKeyCode;
		StopLongPressTweens(resetFill: true);
		if (scanSecondKeyCode)
		{
			if (m_isOpenScanList)
			{
				CloseScanListAndApplySelected();
			}
		}
		else
		{
			SendScanPetInfo();
		}
		m_scanSecondKeyCode = false;
	}

	private void OpenScanList()
	{
		m_isOpenScanList = true;
		AudioManager.Play("Play_SFX_System_UI_CatchLens_Open");
		bind.SetBool("active_arrows", val: false);
		bind.SetBool("active_iconRoot", val: false);
		bind.SetBool("active_ScanList", val: true);
		BuildScanListData();
		if (m_scanList != null)
		{
			m_scanList.totalCount = m_scanItemDatas.Count;
			m_scanList.ReloadData();
		}
		SyncScanSelectionByConfigId((m_curSelectScanId > 0) ? m_curSelectScanId : LensItemIds[0]);
		if (parent is PageBattlePetCatch pageBattlePetCatch)
		{
			pageBattlePetCatch.OnSetScanSelectState(OnScanSelectByScaleKey);
			pageBattlePetCatch.onSetScanScalePos(m_curSelectKeyId);
		}
	}

	private void CloseScanListAndApplySelected()
	{
		if (m_isOpenScanList)
		{
			m_isOpenScanList = false;
			bind.SetBool("active_arrows", val: true);
			bind.SetBool("active_iconRoot", val: true);
			bind.SetBool("active_ScanList", val: false);
			EquipScanItemIfNeeded(m_curSelectScanId);
		}
	}

	private void BuildScanListData()
	{
		m_scanItemDatas.Clear();
		for (int i = 0; i < LensItemIds.Length; i++)
		{
			int num = LensItemIds[i];
			int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(num);
			m_scanItemDatas.Add(new BattleCatchScanItemData
			{
				itemId = num,
				itemCount = itemNumByItemId,
				isEquipped = AzurWorld.BagMgr.checkScanUsingItem(num)
			});
			if (AzurWorld.BagMgr.checkScanUsingItem(num))
			{
				m_curSelectScanId = num;
			}
		}
	}

	private void OnAddScanItem(GameObject go, int index, bool isAnim)
	{
		if (!(go == null) && index >= 0 && index < m_scanItemDatas.Count)
		{
			CellCatchScanItem cellCatchScanItem = m_scanTable.Spawn(go, index);
			if (cellCatchScanItem != null)
			{
				cellCatchScanItem.onSelect = OnScanItemSelected;
				cellCatchScanItem.SetData(m_scanItemDatas.get_Item(index), index);
			}
		}
	}

	private void OnDeleteScanItem(GameObject go, int index, bool isAnim)
	{
		m_scanTable.Despawn(index);
	}

	private void OnScanItemSelected(int itemId)
	{
		if (itemId > 0)
		{
			if (m_curSelectScanId > 0 && m_curSelectScanId != itemId)
			{
				AudioManager.Play("Play_SFX_System_UI_CatchLens_Switch");
			}
			m_curSelectScanId = itemId;
			SyncScanSelectionByConfigId(itemId);
			CloseScanListAndApplySelected();
		}
	}

	private void OnScanSelectByScaleKey(int keyId)
	{
		int num = -1;
		for (int i = 0; i < m_scanItemDatas.Count; i++)
		{
			if (m_scanTable.TryGetCell(i, out var cell) && cell != null)
			{
				int num2 = cell.OnShowSelectByKeyId(keyId);
				if (num2 > 0)
				{
					num = num2;
				}
			}
		}
		if (num > 0)
		{
			m_curSelectScanId = num;
			m_curSelectKeyId = keyId;
		}
	}

	private void SyncScanSelectionByConfigId(int configId)
	{
		m_curSelectScanId = configId;
		for (int i = 0; i < m_scanItemDatas.Count; i++)
		{
			if (m_scanTable.TryGetCell(i, out var cell) && cell != null)
			{
				int num = cell.OnShowSelectByConfigId(configId);
				if (num >= 0)
				{
					m_curSelectKeyId = num;
				}
			}
		}
	}

	private void EquipScanItemIfNeeded(int itemId)
	{
		if (itemId <= 0)
		{
			return;
		}
		if (AzurWorld.BagMgr.getItemNumByItemId(itemId) <= 0)
		{
			SetBuffItemData(itemId, 3, 0, isScan: true);
		}
		else if (!AzurWorld.BagMgr.checkScanUsingItem(itemId))
		{
			RequestMovePetLens(itemId, () =>
			{
				m_isUseScan = true;
				SetBuffItemData(itemId, 3, 0, isScan: true);
				onModuleDataChanged?.Invoke();
			});
		}
		else
		{
			SetBuffItemData(itemId, 3, 0, isScan: true);
		}
	}

	public void EnsureScanItemEquipped(int itemId)
	{
		if (m_isScan && itemId > 0 && AzurWorld.BagMgr.getItemNumByItemId(itemId) > 0)
		{
			RequestMovePetLens(itemId, null);
		}
	}

	private void RequestMovePetLens(int itemId, Action onSuccess)
	{
		int lastScanId = AzurWorld.BagMgr.getScanUsingItemId();
		CSMovePetLenReq cSMovePetLenReq = ProtoFactory.Get<CSMovePetLenReq>();
		cSMovePetLenReq.itemId = (uint)itemId;
		NetManager.SendMessage(CSProtoIDType.CSProtoMovePetLen, cSMovePetLenReq, (int errCode, object msgData) =>
		{
			if (errCode == 0)
			{
				AzurWorld.BagMgr.setScanUsingItemId(itemId);
				EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.BagScanChange, VarList.Get().AddInt(lastScanId).AddInt(itemId)
					.AddBool(itemId != 0));
				onSuccess?.Invoke();
			}
		});
	}

	public void SendScanPetInfo(int itemId = 0)
	{
		if (!m_isScan || m_isLimitScan)
		{
			return;
		}
		int num = ((itemId > 0) ? itemId : m_curSelectScanId);
		if (num <= 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_lens_num_zero"));
			return;
		}
		PetCatchManager petCatchManagerMgr = AzurWorld.PetCatchManagerMgr;
		if (petCatchManagerMgr == null)
		{
			return;
		}
		int catchCurSelectIndex = petCatchManagerMgr.GetCatchCurSelectIndex();
		List<EntityHandle> selectMonsterList = petCatchManagerMgr.GetSelectMonsterList();
		if (selectMonsterList == null || catchCurSelectIndex < 0 || catchCurSelectIndex >= selectMonsterList.Count)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_lens_no_kibo_target"));
			return;
		}
		if (AzurWorld.BagMgr.getItemNumByItemId(num) <= 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_lens_num_zero"));
			return;
		}
		EntityHandle entityHandle = selectMonsterList.get_Item(catchCurSelectIndex);
		PetStore petStore = AzurWorld.HomeMgr?.GetPetStore();
		MonsterEntity monsterEntity = entityHandle.entity as MonsterEntity;
		CatchPetInfo catchPetInfo = petStore?.GetTargetMonsterEntityHistoryCatchPetInfo(monsterEntity.data.UUID);
		if (catchPetInfo == null)
		{
			return;
		}
		if ((uint)num <= catchPetInfo.petLenId)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_lens_already_use"));
			return;
		}
		int num2 = Array.IndexOf(LensItemIds, num) + 1;
		if (num2 >= 1 && num2 <= LensItemIds.Length)
		{
			AudioManager.Play($"Play_SFX_System_UI_CatchLens_Use_{num2:00}");
		}
		CSGetCatchPetInfo cSGetCatchPetInfo = ProtoFactory.Get<CSGetCatchPetInfo>();
		cSGetCatchPetInfo.tarIds = new ulong[1] { monsterEntity.data.UUID };
		cSGetCatchPetInfo.dayWeather = (uint)GameTime.GetServerPeriod();
		cSGetCatchPetInfo.reason = 1u;
		cSGetCatchPetInfo.petLenId = (uint)num;
		if (monsterEntity.data?.BelongGroup != null && monsterEntity.data.BelongUnit != null)
		{
			AzurWorld.ScanMgr?.OnAddScanEntity(monsterEntity.data.BelongGroup.ObjID, monsterEntity.data.level, monsterEntity.data.BelongUnit.ObjIndex);
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoGetCatchPetInfo, cSGetCatchPetInfo);
		PlayAnim("anim_buffitem_sp_use");
		onModuleDataChanged?.Invoke();
		onModuleUseScan?.Invoke();
	}

	private void OnBagRefresh(EBagEvent eventId, VarList args)
	{
		if (eventId == EBagEvent.BagChange && m_itemId > 0)
		{
			int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(m_itemId);
			RefreshNum(itemNumByItemId);
		}
	}

	private void OnPetCatchHistoryInfoRefresh(EPetStoreEvent eventId, VarList args)
	{
		if (eventId == EPetStoreEvent.refreshPetCatchHistoryInfos && m_isScan && m_isUseScan)
		{
			int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(m_itemId);
			RefreshNum(itemNumByItemId - 1);
			m_isUseScan = false;
		}
	}

	private void OnBuffRefresh()
	{
		RefreshWorldBuff();
		onModuleDataChanged?.Invoke();
	}

	private void OnPetCatchFoodBuffRefresh()
	{
		onModuleDataChanged?.Invoke();
	}

	private void Refresh(bool isInit)
	{
		if (m_itemId <= 0 || m_itemType <= 0)
		{
			return;
		}
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_itemId);
		if (!(data == null))
		{
			m_itemName = data.name.value;
			string val = ((data.icon != null && data.icon.Length != 0) ? data.icon[0] : string.Empty);
			int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(m_itemId);
			bind.SetString("imgIcon", val);
			bind.SetBool("active_ScanList", val: false);
			bind.SetBool("activeSelect", val: true);
			bind.SetBool("activeUnSelect", val: true);
			bind.SetBool("activeBg", val: true);
			bind.SetBool("activeName", val: true);
			bind.SetBool("activeDesc", val: true);
			bind.SetBool("active_longProess", m_isScan && !AppConfigManager.IsMobilePlatformForUI);
			if (m_isScan)
			{
				m_curSelectScanId = m_itemId;
				m_isHasItemBuff = false;
				bind.SetString("txtName", data.name.value);
			}
			else
			{
				RefreshWorldBuff();
			}
			RefreshNum(itemNumByItemId);
			if (isInit && !m_isScan)
			{
				PlayAnim(m_isHasItemBuff ? "anim_buffitem_on" : "anim_buffitem_off_init");
			}
		}
	}

	private void RefreshWorldBuff()
	{
		if (!m_isScan && m_buffId > 0)
		{
			LuaTable table = LuaShitManager.GetTable("L_BuffStore");
			LuaTable luaTable = ((table != null) ? table.DoFunc<int, LuaTable>("getBuffData", m_buffId) : null);
			bool isHasItemBuff = m_isHasItemBuff;
			m_isHasItemBuff = luaTable != null && GetBuffRemainTime(luaTable) > 0;
			RefreshBuffTime(luaTable);
			if (!isHasItemBuff && m_isHasItemBuff)
			{
				PlayAnim("anim_buffitem_on");
			}
			else if (isHasItemBuff && !m_isHasItemBuff)
			{
				PlayAnim("anim_buffitem_off");
			}
		}
	}

	private void RefreshBuffTime(LuaTable buff)
	{
		int buffRemainTime = GetBuffRemainTime(buff);
		bind.SetString("txtName", TDWordsTable.Get("ui_star_link_buff_remain_time", m_itemName, buffRemainTime));
	}

	private int GetBuffRemainTime(LuaTable buff)
	{
		if (buff == null)
		{
			return 0;
		}
		return Math.Max(0, buff.Get<int>("remain_time"));
	}

	private bool CheckHasActiveBuffRealTime()
	{
		if (m_isScan || m_buffId <= 0)
		{
			return false;
		}
		LuaTable table = LuaShitManager.GetTable("L_BuffStore");
		LuaTable luaTable = ((table != null) ? table.DoFunc<int, LuaTable>("getBuffData", m_buffId) : null);
		if (luaTable != null)
		{
			return GetBuffRemainTime(luaTable) > 0;
		}
		return false;
	}

	private void RefreshNum(int num)
	{
		int num2 = Mathf.Clamp(num, 0, 9999);
		bind.SetString("txtNum", num2.ToString());
		bind.SetFloat("iconCGAlpha", (num > 0) ? 1f : 0.5f);
	}

	private void HideSelectEffect()
	{
		bind.SetBool("activeSelect", val: false);
	}

	private void PlayAnim(string animName)
	{
		if (!(anim == null) && !string.IsNullOrEmpty(animName))
		{
			anim.Stop();
			anim.Play(animName);
		}
	}

	private void StopLongPressTweens(bool resetFill)
	{
		if (m_prepareLongPressTween != null)
		{
			m_prepareLongPressTween.Kill();
			m_prepareLongPressTween = null;
		}
		if (m_longPressFillTween != null)
		{
			m_longPressFillTween.Kill();
			m_longPressFillTween = null;
		}
		if (resetFill)
		{
			SetLongPressFillAmount(0f);
		}
	}

	private void SetLongPressFillAmount(float value)
	{
		m_longPressFillAmount = Mathf.Clamp01(value);
		bind.SetFloat("fillAmount_longpress", m_longPressFillAmount);
	}
}
