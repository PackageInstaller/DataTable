using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleAccessorySoulEssenceBaseInfo : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string MODULE_ACCESSORY_TIP_ELE = "module_accessory_tip_ele";

	protected const string TXT_DESC_SUB = "txt_desc_sub";

	protected const string LIST_ACCESS = "list_access";

	protected const string ACTIVE_ACCESSORY_INFO = "active_accessory_info";

	protected const string ACTIVE_SOULESSENCE_INFO = "active_soulessence_info";

	protected const string MODULE_ACCESSORY_INFO = "module_accessory_info";

	protected const string ACTIVE_SOULESSENCE_TIP = "active_soulessence_tip";

	protected const string ACTIVE_ACCESSORY_TIP = "active_accessory_tip";

	protected const string MODULE_SOULESSENCE_INFO = "module_soulessence_info";

	protected const string ACTIVE_LIST_ACCESS = "active_list_access";

	protected const string MODULE_SOULESSENCE_TIP_ELE = "module_soulessence_tip_ele";

	protected const string ACTIVE_INFO = "active_info";

	protected const string ACTIVE_EMPTY_INFO = "active_empty_info";

	protected const string TOOGLE_LOCK = "toogle_lock";

	protected const string ON_CLICK_LOCK = "on_click_lock";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected UIBindingBinderWrap<ModuleAccessoryTipEle> m_moduleAccessoryTipEle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDescSub;

	protected LListBinderModuleWrap<CellItemAccess> m_listAccess;

	protected GameObjectBinderWrapBool m_activeAccessoryInfo;

	protected GameObjectBinderWrapBool m_activeSoulessenceInfo;

	protected UIBindingBinderWrap<ModuleAccessoryBaseTopInfo> m_moduleAccessoryInfo;

	protected GameObjectBinderWrapBool m_activeSoulessenceTip;

	protected GameObjectBinderWrapBool m_activeAccessoryTip;

	protected UIBindingBinderWrap<ModuleSoulEssenceBaseTopInfo> m_moduleSoulessenceInfo;

	protected GameObjectBinderWrapBool m_activeListAccess;

	protected UIBindingBinderWrap<ModuleSoulEssenceTipEle> m_moduleSoulessenceTipEle;

	protected GameObjectBinderWrapBool m_activeInfo;

	protected GameObjectBinderWrapBool m_activeEmptyInfo;

	protected LToggleBinderWrapBool m_toogleLock;

	protected LButtonBinderWrap<UnityAction> m_onClickLock;

	protected const string RECT_PROPERTY_SCROLL = "rect_propertyScroll";

	protected RectTransform m_rectPropertyScroll;

	private ModuleAccessorySoulEssenceTipsNewParams m_data;

	protected LScrollView m_propertyScrollView;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectPropertyScroll = bind.GetComponent<RectTransform>("rect_propertyScroll");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_moduleAccessoryTipEle = new UIBindingBinderWrap<ModuleAccessoryTipEle>("module_accessory_tip_ele", bind, this);
		m_txtDescSub = new LTextMeshProUGUIBinderWrap<string>("txt_desc_sub", bind);
		m_listAccess = new LListBinderModuleWrap<CellItemAccess>("list_access", bind, this);
		m_activeAccessoryInfo = new GameObjectBinderWrapBool("active_accessory_info", bind);
		m_activeSoulessenceInfo = new GameObjectBinderWrapBool("active_soulessence_info", bind);
		m_moduleAccessoryInfo = new UIBindingBinderWrap<ModuleAccessoryBaseTopInfo>("module_accessory_info", bind, this);
		m_activeSoulessenceTip = new GameObjectBinderWrapBool("active_soulessence_tip", bind);
		m_activeAccessoryTip = new GameObjectBinderWrapBool("active_accessory_tip", bind);
		m_moduleSoulessenceInfo = new UIBindingBinderWrap<ModuleSoulEssenceBaseTopInfo>("module_soulessence_info", bind, this);
		m_activeListAccess = new GameObjectBinderWrapBool("active_list_access", bind);
		m_moduleSoulessenceTipEle = new UIBindingBinderWrap<ModuleSoulEssenceTipEle>("module_soulessence_tip_ele", bind, this);
		m_activeInfo = new GameObjectBinderWrapBool("active_info", bind);
		m_activeEmptyInfo = new GameObjectBinderWrapBool("active_empty_info", bind);
		m_toogleLock = new LToggleBinderWrapBool("toogle_lock", bind);
		m_onClickLock = new LButtonBinderWrap<UnityAction>("on_click_lock", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleAccessoryTipEle.Dispose();
		m_listAccess.Dispose();
		m_moduleAccessoryInfo.Dispose();
		m_moduleSoulessenceInfo.Dispose();
		m_moduleSoulessenceTipEle.Dispose();
	}

	public override void Created()
	{
		m_listAccess.SetOnAddAction(_OnAccessWayAddCell);
		m_onClickLock.Add = _OnClickLock;
		m_propertyScrollView = m_rectPropertyScroll.GetComponent<LScrollView>();
	}

	public override void OnClose()
	{
		m_listAccess.SetOnAddAction(null);
		m_onClickLock.Remove = _OnClickLock;
	}

	public void InitData(ModuleAccessorySoulEssenceTipsNewParams data)
	{
		m_data = data;
		m_activeAccessoryInfo.Value = data.itemType == 15;
		m_activeSoulessenceInfo.Value = data.itemType == 9;
		m_activeAccessoryTip.Value = m_activeAccessoryInfo.Value;
		m_activeSoulessenceTip.Value = m_activeSoulessenceInfo.Value;
		m_activeInfo.Value = m_data.guid != 0;
		m_activeEmptyInfo.Value = m_data.guid == 0;
		if (m_data.guid != 0)
		{
			if (m_activeAccessoryInfo.Value)
			{
				_RefreshAccessoryInfo();
			}
			if (m_activeSoulessenceInfo.Value)
			{
				_RefreshSoulessenceInfo();
			}
		}
		m_activeListAccess.Value = m_activeAccessoryInfo.Value && m_data.guid != 0;
		if (data.itemType == 15)
		{
			m_rectPropertyScroll.offsetMax = new Vector2(m_rectPropertyScroll.offsetMax.x, -312f);
		}
		else if (data.itemType == 9)
		{
			m_rectPropertyScroll.offsetMax = new Vector2(m_rectPropertyScroll.offsetMax.x, -347f);
		}
		_ResetPropertyScrollPosition();
	}

	private void _ResetPropertyScrollPosition()
	{
		if (m_propertyScrollView == null)
		{
			return;
		}
		m_propertyScrollView.StopMovement();
		RectTransform content = m_propertyScrollView.content;
		if (!(content == null))
		{
			RectTransform rectTransform = ((m_propertyScrollView.viewport != null) ? m_propertyScrollView.viewport : (m_propertyScrollView.transform as RectTransform));
			if (content.parent != rectTransform || content.anchorMin.y != 1f || content.anchorMax.y != 1f || content.pivot.y != 1f || content.localScale.y != 1f || content.localRotation != Quaternion.identity)
			{
				m_propertyScrollView.verticalNormalizedPosition = 1f;
			}
			Vector2 anchoredPosition = content.anchoredPosition;
			anchoredPosition.y = 0f;
			content.anchoredPosition = anchoredPosition;
		}
	}

	private void _RefreshAccessoryInfo()
	{
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(m_data.itemId);
		AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(m_data.guid);
		if (!(data == null) && accessory != null)
		{
			m_txtName.Value = $"{data.name.value}<color=#3c749b>+{accessory.level}</color>";
			m_moduleAccessoryInfo.Value.InitData(m_data.itemId, m_data.guid, m_data.selectHero);
			m_moduleAccessoryTipEle.Value.InitModule(m_data.itemType, m_data.itemId, m_data.guid, isMatch: false, m_data.selectHero);
			m_txtDescSub.Value = data.desc.ToString();
			m_listAccess.Count = data.GetWayList().Count;
			m_toogleLock.Value = accessory.bLock;
		}
	}

	private void _RefreshSoulessenceInfo()
	{
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(m_data.itemId);
		SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_data.guid);
		if (!(data == null) && soulessenceItem != null)
		{
			m_txtName.Value = data.name.ToString();
			m_moduleSoulessenceInfo.Value.InitData(m_data.itemId, m_data.guid);
			m_moduleSoulessenceTipEle.Value.InitModule(m_data.itemType, m_data.itemId, m_data.guid, m_data.selectHero);
			m_txtDescSub.Value = data.desc.ToString();
			m_listAccess.Count = 0;
			m_toogleLock.Value = soulessenceItem.bLock;
		}
	}

	private void _OnClickLock()
	{
		bool lockTarget = !m_toogleLock.Value;
		if (m_data.itemType == 15)
		{
			AzurWorld.AccessoryMgr.req_setLockAccessory(m_data.guid, lockTarget, (int errorCode, object _) =>
			{
				OnLockRequestDone(errorCode, lockTarget);
			});
		}
		else
		{
			AzurWorld.SoulEssenceMgr.req_lockSoulEssence((uint)m_data.guid, lockTarget, (int errorCode, object _) =>
			{
				OnLockRequestDone(errorCode, lockTarget);
			});
		}
	}

	private static void OnLockRequestDone(int errorCode, bool lockTarget)
	{
		if (errorCode == 0)
		{
			AudioManager.Play(lockTarget ? "Play_SFX_System_UI_General_Lock" : "Play_SFX_System_UI_General_Unlock");
		}
	}

	private void _OnAccessWayAddCell(GameObject go, int index, bool isAnim, CellItemAccess cell)
	{
		if (m_data.itemType == 15)
		{
			TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(m_data.itemId);
			List<int> wayList = data.GetWayList();
			List<LangString> wayDescList = data.GetWayDescList();
			if (!(data == null) && index >= 0 && index < wayList.Count)
			{
				string desc = ((index < wayDescList.Count) ? wayDescList.get_Item(index).ToString() : string.Empty);
				cell.Refresh(wayList.get_Item(index), desc, (ulong)m_data.itemId, 0, m_data.itemType);
			}
		}
	}
}
