using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Guide;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.UI;

public class ModuleWishTrace : UIModule, IGamepadTaskHUDFocus
{
	private const string Active_Self = "Active_Self";

	private const string Txt_Name = "Txt_Name";

	private const string List_Trace = "List_Trace";

	private const string OnClick_Self = "OnClick_Self";

	private const string BTN_TXT_ITEM_NAME = "btn_txtItemName";

	private const string RECT_TXT_TITLE = "rect_txt_title";

	protected LButton m_btnTxtItemName;

	protected RectTransform m_rectTxtTitle;

	private HomeModule_Wish.WishItem wishItem;

	private TableComponent<CellWishTraceItem> tableWishTraceItem;

	private bool m_newChallengeTargetShowing;

	private bool isSelfActive;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnTxtItemName = bind.GetComponent<LButton>("btn_txtItemName");
		m_rectTxtTitle = bind.GetComponent<RectTransform>("rect_txt_title");
	}

	public override void Created()
	{
		bind.Get<LList>("List_Trace").onAddHandler = OnAddMaterialItem;
		tableWishTraceItem = AddComponent<TableComponent<CellWishTraceItem>>();
		bind.SetAction("OnClick_Self", OnClickSelf);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.WishListChange, OnWishListChange);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESyncBagInfo, OnWishListChange);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnWishListChange);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.AccessoryPartChange, onEventRefreshAccessoryList);
		AzurWorld.ChallengeMgr.RegisterEvent(EChallengeEvent.ChallengeRefresh, OnEventSyncChallengeData);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnChallengeTargetOpen, OnChallengeStart);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnChallengeTargetCloseDone, OnChallengeStop);
		int anchorType = LuaShitManager.LuaConst.Get<LuaTable>("AnchorType")?.Get<int>("Right") ?? 0;
		AzurWorld.LeftHudFocusMgr?.InitFocusKey(this, anchorType, m_rectTxtTitle, default, 0.75f);
		AzurWorld.LeftHudFocusMgr?.InitSubmitKey(this, anchorType, m_btnTxtItemName.transform as RectTransform);
		if (m_btnTxtItemName != null)
		{
			m_btnTxtItemName.onClick.AddListener(OnClickOnlyGamepad);
			m_btnTxtItemName.onSelected.AddListener(OnSelected);
			m_btnTxtItemName.onDeselected.AddListener(OnDeselected);
		}
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.Active, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.DeActive, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.OnFocus, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.OnUnFocus, OnUpdateFocusState);
		SetWishModuleActiveByChallengeData();
	}

	public override void Destroy()
	{
		base.Destroy();
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.WishListChange, OnWishListChange);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESyncBagInfo, OnWishListChange);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnWishListChange);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.AccessoryPartChange, onEventRefreshAccessoryList);
		AzurWorld.ChallengeMgr.UnregisterEvent(EChallengeEvent.ChallengeRefresh, OnEventSyncChallengeData);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnChallengeTargetOpen, OnChallengeStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnChallengeTargetCloseDone, OnChallengeStop);
		if (m_btnTxtItemName != null)
		{
			m_btnTxtItemName.onClick.RemoveListener(OnClickOnlyGamepad);
			m_btnTxtItemName.onSelected.RemoveListener(OnSelected);
			m_btnTxtItemName.onDeselected.RemoveListener(OnDeselected);
		}
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.Active, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.DeActive, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.OnFocus, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.OnUnFocus, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.ClearAllKey(this);
	}

	private void OnClickSelf()
	{
		UIManager.Open<PageWishlist>();
	}

	private void onEventRefreshAccessoryList(EBagEvent events, VarList varList)
	{
		SetWishModuleActiveByChallengeData();
	}

	private void OnWishListChange(EPlayerEvent id, VarList args)
	{
		SetWishModuleActiveByChallengeData();
	}

	private void OnWishListChange(EHomeEvents id, VarList args)
	{
		SetWishModuleActiveByChallengeData();
	}

	private void Refresh()
	{
		LList lList = bind.Get<LList>("List_Trace");
		if (AzurWorld.HomeMgr.WishModule.TryGetCurTraceItem(out var wishItem))
		{
			this.wishItem = wishItem;
			SetSelfActive(active: true);
			bind.SetString("Txt_Name", wishItem.GetName());
			lList.totalCount = wishItem.material.Count;
			lList.ReloadData();
		}
		else
		{
			SetSelfActive(active: false);
		}
	}

	private void OnAddMaterialItem(GameObject go, int index, bool _)
	{
		if (index >= 0 && index < wishItem.material.Count)
		{
			CellWishTraceItem cellWishTraceItem = tableWishTraceItem.Spawn(go, index);
			HomeModule_Wish.ProductMaterial productMaterial = wishItem.material.get_Item(index);
			string name = AzurWorld.ItemMgr.getItemConfig(productMaterial.type, productMaterial.id).name;
			uint itemNum = (uint)AzurWorld.ItemMgr.GetItemNum(productMaterial.type, productMaterial.id);
			uint num = wishItem.count * (uint)productMaterial.num;
			cellWishTraceItem.SetSuccess(itemNum >= num);
			cellWishTraceItem.SetText(name + " " + DataNumUtil.GetNumString(itemNum) + "/" + DataNumUtil.GetNumString(num));
		}
	}

	private void OnEventSyncChallengeData(EChallengeEvent id, VarList args)
	{
		SetWishModuleActiveByChallengeData();
	}

	private void OnChallengeStart(EWorldEvent id, VarList args)
	{
		m_newChallengeTargetShowing = !IsInDungeonTaskHudFilterScene() || HasActiveChallengeContent();
		SetWishModuleActiveByChallengeData();
	}

	private void OnChallengeStop(EWorldEvent id, VarList args)
	{
		m_newChallengeTargetShowing = false;
		SetWishModuleActiveByChallengeData();
	}

	private void SetWishModuleActiveByChallengeData()
	{
		bool flag = IsInDungeonTaskHudFilterScene();
		bool flag2 = HasActiveChallengeContent();
		bool flag3 = AzurWorld.ChallengeMgr != null && AzurWorld.ChallengeMgr.CheckChallengeTargetUIOpened();
		bool flag4 = flag2 && (m_newChallengeTargetShowing | flag3);
		bool flag5;
		if (flag)
		{
			flag5 = !flag4;
		}
		else
		{
			IReadOnlyList<ChallengeItemDungeon> readOnlyList = AzurWorld.ChallengeMgr?.GetCurrentDungeonItems();
			flag5 = (readOnlyList == null || readOnlyList.Count == 0) && !m_newChallengeTargetShowing;
		}
		if (!flag5)
		{
			SetSelfActive(active: false);
		}
		else
		{
			Refresh();
		}
		if (isSelfActive)
		{
			AzurWorld.LeftHudFocusMgr?.TryActivateFocusTaskUI(EGamepadFocusTaskUI.Wish);
		}
		else
		{
			AzurWorld.LeftHudFocusMgr?.DeactivateFocusTaskUI(EGamepadFocusTaskUI.Wish);
		}
	}

	private static bool IsInDungeonTaskHudFilterScene()
	{
		if (AzurWorld.DungeonMgr != null)
		{
			return AzurWorld.DungeonMgr.IsInDungeonTaskHudFilterScene();
		}
		return false;
	}

	private static bool HasActiveChallengeContent()
	{
		if (AzurWorld.ChallengeMgr != null)
		{
			return AzurWorld.ChallengeMgr.HasActiveChallengeContent();
		}
		return false;
	}

	public void GetNavigationSelectable(out List<LSelectable> selectables)
	{
		selectables = new List<LSelectable> { m_btnTxtItemName };
	}

	public bool CanGamepadFocus()
	{
		return isSelfActive;
	}

	private void SetGamepadFocusKey(bool isShow)
	{
		isShow = isShow && InputManager.IsEnableGamePad;
		if (GuideConst.InputKey2ActionMap.TryGetValue(EInputKeyType.EMainInputFocusTaskHUD, out var value))
		{
			LuaShitManager.ShortCutManager.DoAction("setShortKeyActive", (object)this, value, isShow, LuaCallMode.Self);
		}
	}

	private void OnClickOnlyGamepad()
	{
		if (InputManager.IsEnableGamePad)
		{
			AzurWorld.LeftHudFocusMgr?.UnFocusTaskHUD();
			OnClickSelf();
		}
	}

	private void OnSelected()
	{
		AzurWorld.LeftHudFocusMgr?.SetSubmitKey(this, show: true);
	}

	private void OnDeselected()
	{
		AzurWorld.LeftHudFocusMgr?.SetSubmitKey(this, show: false);
	}

	private void SetSelfActive(bool active)
	{
		isSelfActive = active;
		bind.SetBool("Active_Self", active);
	}

	private void OnUpdateFocusState(EMainCityLeftHudFocusEvent focusEvent, VarList args)
	{
		if (args != null && args.count != 0 && args.GetInt(0) == 3)
		{
			bool show;
			switch (focusEvent)
			{
			case EMainCityLeftHudFocusEvent.OnUnFocus:
			case EMainCityLeftHudFocusEvent.Active:
				show = true;
				break;
			default:
				show = false;
				break;
			}
			AzurWorld.LeftHudFocusMgr?.SetFocusKey(this, show);
		}
	}
}
