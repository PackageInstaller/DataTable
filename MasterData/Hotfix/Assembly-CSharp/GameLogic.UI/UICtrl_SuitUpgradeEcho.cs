using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_SuitUpgradeEcho : MonoBehaviour
{
	private static readonly float STAR_OFFSET_X = 15f;

	private const string SuitEchoBgOrange = "pic_洗练橙";

	private const string SuitEchoBgRed = "pic_洗练红";

	private const string SuitEchoEffect = "pic_洗练特效";

	private const string SuitEchoLock = "icon_锁定";

	public UI2DSprite uiSprite_icon;

	public UI2DSprite uiSprite_bg;

	public UI2DSprite uiSprite_effect;

	public UI2DSprite uiSprite_lock;

	public UILabel uiLabel_name;

	public Transform uiTrans_starRoot;

	public Transform uiTrans_entryRoot;

	public GameObject uiObj_actionSingle;

	public GameObject uiObj_actionDouble;

	public UIEventTrigger uiEvent_actionSingle;

	public UIEventTrigger uiEvent_actionWashSmall;

	public UIEventTrigger uiEvent_actionSave;

	public UIEventTrigger uiEvent_consumeItem;

	public UIEventTrigger uiEvent_lockItem;

	public UIComponent_item uiComp_previewItem;

	public UI2DSprite uiSprite_consumeItem;

	public UI2DSprite uiSprite_lockItem;

	public UILabel uiLabel_consumeCount;

	public UILabel uiLabel_lockCount;

	public UILabel uiLabel_previewCount;

	public GameObject[] arrObj_stars = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	public UICtrl_SuitUpgradeEchoEntry[] arrCtrl_entries = new UICtrl_SuitUpgradeEchoEntry[3];

	public GameObject uiObj_effectReroll;

	public GameObject uiObj_effectRare4;

	public GameObject uiObj_effectRare5;

	public GameObject uiObj_effectRare6;

	private CompSuitData _currentSuit = CompSuitData.Default;

	private ProtoData_SuitEntry[] _previewEntries;

	private bool _isRequesting;

	public void RefreshSuit(CompSuitData compData)
	{
		bool flag = _currentSuit.Valid() && compData.Valid() && _currentSuit.Proto.itemId == compData.Proto.itemId;
		if (!flag)
		{
			ClearPreview();
		}
		_currentSuit = compData;
		BindEntryEvents();
		if (!compData.Valid())
		{
			RefreshBottomItemIcons();
			RefreshEntries(compData, keepLockState: false);
			GLMisc.SetActive(uiObj_effectRare4, in_enable: false);
			GLMisc.SetActive(uiObj_effectRare5, in_enable: false);
			GLMisc.SetActive(uiObj_effectRare6, in_enable: false);
			GLMisc.SetActive(uiObj_effectReroll, in_enable: false);
			return;
		}
		if (uiSprite_icon != null)
		{
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(compData.Item.icon);
		}
		if (uiSprite_bg != null)
		{
			string in_spriteName = ((compData.Rarity >= GlobalConfig.ITEM_RARITY_MAX) ? "pic_洗练红" : "pic_洗练橙");
			uiSprite_bg.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Suit.GetSprite(in_spriteName);
		}
		if (uiSprite_effect != null)
		{
			uiSprite_effect.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Suit.GetSprite("pic_洗练特效");
		}
		if (uiSprite_lock != null)
		{
			uiSprite_lock.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Suit.GetSprite("icon_锁定");
		}
		if (uiLabel_name != null)
		{
			uiLabel_name.text = compData.Item.name;
		}
		RefreshBottomItemIcons();
		for (int i = 0; i < arrObj_stars.Length; i++)
		{
			if (arrObj_stars[i] != null)
			{
				GLMisc.SetActive(arrObj_stars[i], i < compData.Rarity);
			}
		}
		if (uiTrans_starRoot != null)
		{
			Vector3 localPosition = uiTrans_starRoot.localPosition;
			localPosition.x = STAR_OFFSET_X * (float)(GlobalConfig.ITEM_RARITY_MAX - compData.Rarity);
			uiTrans_starRoot.localPosition = localPosition;
		}
		GLMisc.SetActive(uiObj_effectRare4, compData.Rarity == 4);
		GLMisc.SetActive(uiObj_effectRare5, compData.Rarity == 5);
		GLMisc.SetActive(uiObj_effectRare6, compData.Rarity == 6);
		RefreshEntries(compData, flag);
	}

	private void RefreshBottomItemIcons()
	{
		RefreshPreviewItem();
		RefreshItemIcon(uiSprite_consumeItem, GetCostItemIdByIndex(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_REROLL_COST, 1));
		RefreshItemIcon(uiSprite_lockItem, GetCostItemIdByIndex(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_LOCK_COST, 0));
		RefreshCostCounts();
	}

	private void RefreshCostCounts()
	{
		SetCostCountLabel(uiLabel_consumeCount, GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_REROLL_COST, 1);
		SetCostCountLabel(uiLabel_lockCount, GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_LOCK_COST, 0);
		SetCostCountLabel(uiLabel_previewCount, GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_REROLL_COST, 0);
	}

	private void SetCostCountLabel(UILabel label, string configKey, int index)
	{
		if (!(label == null))
		{
			int costItemIdByIndex = GetCostItemIdByIndex(configKey, index);
			if (costItemIdByIndex > 0)
			{
				int num = ((!(configKey == GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_LOCK_COST)) ? GetCostItemNeedNum(configKey, index) : (GetLockedEntryCount() * GetCostItemNeedNum(configKey, index)));
				int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(costItemIdByIndex);
				string text = ((itemNumber >= num) ? (itemNumber + "/" + num) : (CommonColor.WRed(itemNumber) + "/" + num));
				label.text = text;
			}
		}
	}

	private int GetCostItemNeedNum(string configKey, int index)
	{
		List<VecInt2> list = GLMisc.ParseConsumItemList(GlobalConfig.GetStr(configKey));
		if (index >= 0 && index < list.Count)
		{
			return list.get_Item(index).y;
		}
		return 0;
	}

	private int GetLockedEntryCount()
	{
		int num = 0;
		if (arrCtrl_entries != null)
		{
			for (int i = 0; i < arrCtrl_entries.Length; i++)
			{
				if (arrCtrl_entries[i] != null && arrCtrl_entries[i].GetIsLocked())
				{
					num++;
				}
			}
		}
		return num;
	}

	private void RefreshPreviewItem()
	{
		if (!(uiComp_previewItem == null))
		{
			int costItemIdByIndex = GetCostItemIdByIndex(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_REROLL_COST, 0);
			GameData_Item comData = ((costItemIdByIndex > 0) ? Singleton<DataHub>.Get().GetData<GameData_Item>(costItemIdByIndex) : null);
			uiComp_previewItem.RefreshData(comData, OnClickPreviewItem);
			uiComp_previewItem.HiddenThings();
			if (uiLabel_previewCount != null)
			{
				List<VecInt2> list = GLMisc.ParseConsumItemList(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_REROLL_COST));
				int num = ((list.Count > 0) ? list.get_Item(0).y : 0);
				int num2 = ((costItemIdByIndex > 0) ? Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(costItemIdByIndex) : 0);
				string text = ((num2 >= num) ? (num2 + "/" + num) : (CommonColor.WRed(num2) + "/" + num));
				uiLabel_previewCount.text = text;
			}
		}
	}

	private void OnClickPreviewItem(GameObject obj)
	{
		CB_PreviewItem();
	}

	private void RefreshItemIcon(UI2DSprite sprite, int itemId)
	{
		if (!(sprite == null))
		{
			sprite.sprite2D = Singleton<DataHub>.Get().GetData<GameData_Item>(itemId)?.Icon;
		}
	}

	public void RefreshEchoEntries(CompSuitData compData, bool keepLockState)
	{
		RefreshEntries(compData, keepLockState);
	}

	public void RefreshActionState(bool showPreviewResult)
	{
		GLMisc.SetActive(uiObj_actionSingle, !showPreviewResult);
		GLMisc.SetActive(uiObj_actionDouble, showPreviewResult);
	}

	public bool HasPendingSave()
	{
		return HasPreviewResult(_currentSuit);
	}

	public bool IsRequesting()
	{
		return _isRequesting;
	}

	public void CB_Wash()
	{
		if (CanRequest() && _currentSuit.Valid() && _currentSuit.Proto != null)
		{
			int[] lockEchoIndexList = GetLockEchoIndexList();
			int unlockedEchoCount = GetUnlockedEchoCount(_currentSuit);
			if (lockEchoIndexList.Length < unlockedEchoCount && CheckWashCost(lockEchoIndexList.Length))
			{
				_isRequesting = true;
				Singleton<EquipManager>.Get().RerollSuitEcho(_currentSuit.Proto.itemId, lockEchoIndexList, CallBack_RerollSuccess, CallBack_RequestFail);
			}
		}
	}

	public void CB_Save()
	{
		if (CanRequest() && _currentSuit.Valid() && _currentSuit.Proto != null && HasPreviewResult(_currentSuit))
		{
			_isRequesting = true;
			Singleton<EquipManager>.Get().SaveSuitEchoReroll(_currentSuit.Proto.itemId, CallBack_SaveSuccess, CallBack_RequestFail);
		}
	}

	public void CB_PreviewItem()
	{
		CommonUI.ShowItemTips(GetCostItemIdByIndex(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_REROLL_COST, 0));
	}

	public void CB_ConsumeItem()
	{
		CommonUI.ShowItemTips(GetCostItemIdByIndex(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_REROLL_COST, 1));
	}

	public void CB_LockItem()
	{
		CommonUI.ShowItemTips(GetCostItemIdByIndex(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_LOCK_COST, 0));
	}

	public void CB_EntryCostItem()
	{
		CommonUI.ShowItemTips(GetCostItemIdByIndex(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_ADD_COST, 0));
	}

	public void DiscardPreview()
	{
		if (_previewEntries != null)
		{
			ClearPreview();
			RefreshEntries(ReloadCurrentSuit(), keepLockState: true);
		}
	}

	private void RefreshEntries(CompSuitData compData, bool keepLockState)
	{
		if (arrCtrl_entries == null || arrCtrl_entries.Length == 0)
		{
			return;
		}
		bool flag = HasPreviewResult(compData);
		int echoEntryLimit = GetEchoEntryLimit(compData);
		int unlockedEchoCount = GetUnlockedEchoCount(compData);
		ProtoData_SuitEntry[] array = ((compData.Valid() && compData.Proto != null) ? compData.Proto.entrys_echo : null);
		for (int i = 0; i < arrCtrl_entries.Length; i++)
		{
			UICtrl_SuitUpgradeEchoEntry uICtrl_SuitUpgradeEchoEntry = arrCtrl_entries[i];
			if (!(uICtrl_SuitUpgradeEchoEntry == null))
			{
				bool flag2 = compData.Valid() && i < echoEntryLimit;
				bool isUnlocked = flag2 && unlockedEchoCount > i;
				ProtoData_SuitEntry current = ((array != null && i < array.Length) ? array[i] : null);
				ProtoData_SuitEntry preview = (flag ? GetPreviewEntry(i, uICtrl_SuitUpgradeEchoEntry, keepLockState) : null);
				uICtrl_SuitUpgradeEchoEntry.Refresh(i, flag2, isUnlocked, current, preview, keepLockState);
			}
		}
		float[] centeredPositions = GetCenteredPositions(echoEntryLimit);
		for (int j = 0; j < arrCtrl_entries.Length; j++)
		{
			Vector3 localPosition = arrCtrl_entries[j].transform.localPosition;
			localPosition.y = ((j < echoEntryLimit) ? centeredPositions[j] : ((float)j * -170f));
			arrCtrl_entries[j].transform.localPosition = localPosition;
		}
		if (flag)
		{
			for (int k = 0; k < arrCtrl_entries.Length; k++)
			{
				UICtrl_SuitUpgradeEchoEntry uICtrl_SuitUpgradeEchoEntry2 = arrCtrl_entries[k];
				if (uICtrl_SuitUpgradeEchoEntry2 != null)
				{
					uICtrl_SuitUpgradeEchoEntry2.PlayRerollEffect();
				}
			}
		}
		RefreshActionState(flag);
	}

	private float[] GetCenteredPositions(int limit)
	{
		float num = 200f;
		float num2 = 110f;
		float num3 = (640f - (float)limit * num) / (float)(limit + 1);
		float[] array = new float[limit];
		for (int i = 0; i < limit; i++)
		{
			array[i] = num2 + num * 0.5f - (float)(i + 1) * (num + num3);
		}
		return array;
	}

	private void BindEntryEvents()
	{
		if (arrCtrl_entries == null)
		{
			return;
		}
		for (int i = 0; i < arrCtrl_entries.Length; i++)
		{
			UICtrl_SuitUpgradeEchoEntry uICtrl_SuitUpgradeEchoEntry = arrCtrl_entries[i];
			if (uICtrl_SuitUpgradeEchoEntry != null)
			{
				uICtrl_SuitUpgradeEchoEntry.SetUnlockAction(CallBack_RequestUnlockEntry);
				uICtrl_SuitUpgradeEchoEntry.SetLockChangedAction(RefreshCostCounts);
				uICtrl_SuitUpgradeEchoEntry.SetRequestStateFunc(IsRequesting);
			}
		}
	}

	private bool CanRequest()
	{
		return !_isRequesting;
	}

	private void CallBack_RequestUnlockEntry(int entryIndex)
	{
		if (CanRequest() && _currentSuit.Valid() && _currentSuit.Proto != null && CanUnlockEntry(entryIndex) && CheckCostEnough(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_ADD_COST))
		{
			_isRequesting = true;
			Singleton<EquipManager>.Get().AddSuitEcho(_currentSuit.Proto.itemId, CallBack_AddSuccess, CallBack_RequestFail);
		}
	}

	private void CallBack_AddSuccess(ProtoData_Equip__EchoAddResult result)
	{
		_isRequesting = false;
		ClearPreview();
		RefreshSuit(ReloadCurrentSuit());
	}

	private void CallBack_RerollSuccess(ProtoData_Equip__EchoRerollResult result)
	{
		_isRequesting = false;
		_previewEntries = CloneEntries(result?.entrys_echo);
		RefreshEntries(ReloadCurrentSuit(), keepLockState: true);
		RefreshCostCounts();
		GLMisc.SetActive(uiObj_effectReroll, in_enable: false);
		GLMisc.SetActive(uiObj_effectReroll, in_enable: true);
	}

	private void CallBack_SaveSuccess(ProtoData_Equip__EchoRerollSaveResult result)
	{
		_isRequesting = false;
		ClearPreview();
		CompSuitData compData = ReloadCurrentSuit();
		RefreshEntries(compData, keepLockState: true);
		RefreshCostCounts();
		Singleton<SignalManager>.Get().Find<Signal_Flush_PageEquip_UpdateSuitInfo>()?.Invoke();
		if (compData.Valid())
		{
			List<VecInt2> suitExtraAttribute = Singleton<EquipManager>.Get().GetSuitExtraAttribute(compData.Proto.entrys, compData.Rarity, compData.Proto.level, 0);
			Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_UpdateExtraAttr>()?.Invoke(suitExtraAttribute, compData.Proto.entrys_echo, compData.Rarity);
		}
	}

	private void CallBack_RequestFail()
	{
		_isRequesting = false;
	}

	private CompSuitData ReloadCurrentSuit()
	{
		if (!_currentSuit.Valid() || _currentSuit.Proto == null)
		{
			_currentSuit = CompSuitData.Default;
			return _currentSuit;
		}
		ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(_currentSuit.Proto.itemId);
		_currentSuit = new CompSuitData(item);
		return _currentSuit;
	}

	private void ClearPreview()
	{
		_previewEntries = null;
	}

	private bool HasPreviewResult(CompSuitData compData)
	{
		if (!compData.Valid() || compData.Proto == null || _previewEntries == null || _previewEntries.Length == 0)
		{
			return false;
		}
		return !AreEntriesEqual(_previewEntries, compData.Proto.entrys_echo);
	}

	private bool AreEntriesEqual(ProtoData_SuitEntry[] left, ProtoData_SuitEntry[] right)
	{
		if (left == right)
		{
			return true;
		}
		int num = left?.Length ?? 0;
		int num2 = right?.Length ?? 0;
		if (num != num2)
		{
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			ProtoData_SuitEntry protoData_SuitEntry = left[i];
			ProtoData_SuitEntry protoData_SuitEntry2 = right[i];
			if (protoData_SuitEntry != protoData_SuitEntry2)
			{
				if (protoData_SuitEntry == null || protoData_SuitEntry2 == null)
				{
					return false;
				}
				if (protoData_SuitEntry.id != protoData_SuitEntry2.id || protoData_SuitEntry.value != protoData_SuitEntry2.value)
				{
					return false;
				}
			}
		}
		return true;
	}

	private ProtoData_SuitEntry[] CloneEntries(ProtoData_SuitEntry[] entries)
	{
		if (entries == null)
		{
			return null;
		}
		ProtoData_SuitEntry[] array = new ProtoData_SuitEntry[entries.Length];
		for (int i = 0; i < entries.Length; i++)
		{
			if (entries[i] != null)
			{
				array[i] = new ProtoData_SuitEntry(entries[i].id, entries[i].value);
			}
		}
		return array;
	}

	private ProtoData_SuitEntry GetPreviewEntry(int index, UICtrl_SuitUpgradeEchoEntry entryCtrl, bool keepLockState)
	{
		if (_previewEntries == null || index < 0 || index >= _previewEntries.Length)
		{
			return null;
		}
		if (keepLockState && entryCtrl != null && entryCtrl.GetIsLocked())
		{
			return null;
		}
		return _previewEntries[index];
	}

	private int[] GetLockEchoIndexList()
	{
		List<int> list = new List<int>();
		int unlockedEchoCount = GetUnlockedEchoCount(_currentSuit);
		int echoEntryLimit = GetEchoEntryLimit(_currentSuit);
		for (int i = 0; i < arrCtrl_entries.Length; i++)
		{
			if (i < echoEntryLimit && i < unlockedEchoCount)
			{
				UICtrl_SuitUpgradeEchoEntry uICtrl_SuitUpgradeEchoEntry = arrCtrl_entries[i];
				if (uICtrl_SuitUpgradeEchoEntry == null || uICtrl_SuitUpgradeEchoEntry.GetIsLocked())
				{
					list.Add(i);
				}
			}
		}
		return list.ToArray();
	}

	private bool CanUnlockEntry(int entryIndex)
	{
		if (entryIndex < 0)
		{
			return false;
		}
		int echoEntryLimit = GetEchoEntryLimit(_currentSuit);
		int unlockedEchoCount = GetUnlockedEchoCount(_currentSuit);
		if (unlockedEchoCount < echoEntryLimit)
		{
			return entryIndex == unlockedEchoCount;
		}
		return false;
	}

	private int GetUnlockedEchoCount(CompSuitData compData)
	{
		if (!compData.Valid() || compData.Proto == null)
		{
			return 0;
		}
		return Mathf.Max(0, compData.Proto.echo);
	}

	private int GetEchoEntryLimit(CompSuitData compData)
	{
		if (!compData.Valid())
		{
			return 0;
		}
		string str = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_NUM_LIMIT);
		if (string.IsNullOrEmpty(str))
		{
			return 0;
		}
		string[] array = str.Split('|');
		int num = compData.Rarity - 1;
		if (num < 0 || num >= array.Length)
		{
			return 0;
		}
		if (!int.TryParse(array[num], out var result))
		{
			return 0;
		}
		return Mathf.Clamp(result, 0, (arrCtrl_entries != null) ? arrCtrl_entries.Length : 0);
	}

	private int GetCostItemIdByIndex(string configKey, int index)
	{
		List<VecInt2> list = GLMisc.ParseConsumItemList(GlobalConfig.GetStr(configKey));
		if (index >= 0 && index < list.Count)
		{
			return list.get_Item(index).x;
		}
		return 0;
	}

	private bool CheckCostEnough(string configKey)
	{
		foreach (VecInt2 item in GLMisc.ParseConsumItemList(GlobalConfig.GetStr(configKey)))
		{
			if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(item.x) < item.y)
			{
				CommonUI.ShowFloatText(Localization.Get("Code_UI_FloatText__NotEnoughItem"));
				return false;
			}
		}
		return true;
	}

	private bool CheckWashCost(int lockedCount)
	{
		List<VecInt2> list = GLMisc.ParseConsumItemList(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_REROLL_COST));
		List<VecInt2> list2 = GLMisc.ParseConsumItemList(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_LOCK_COST));
		for (int i = 0; i < list.Count; i++)
		{
			int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(list.get_Item(i).x);
			int y = list.get_Item(i).y;
			if (itemNumber < y)
			{
				CommonUI.ShowFloatText(Localization.Get("Code_UI_FloatText__NotEnoughItem"));
				return false;
			}
		}
		for (int j = 0; j < list2.Count; j++)
		{
			int itemNumber2 = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(list2.get_Item(j).x);
			int num = list2.get_Item(j).y * lockedCount;
			if (itemNumber2 < num)
			{
				CommonUI.ShowFloatText(Localization.Get("Code_UI_FloatText__NotEnoughItem"));
				return false;
			}
		}
		return true;
	}
}
