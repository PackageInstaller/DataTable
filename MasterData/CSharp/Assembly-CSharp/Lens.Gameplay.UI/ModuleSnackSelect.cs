using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleSnackSelect : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string LIST_ACCESS = "list_access";

	protected const string ACTIVE_DESC_MAIN = "active_descMain";

	protected const string ACTIVE_DESC_SUB = "active_descSub";

	protected const string TXT_DESC_SUB = "txt_descSub";

	protected const string ACTIVE_ACCESS = "active_access";

	protected const string ACTIVE_CONTENT_TOGGLE_MODULE = "active_contentToggleModule";

	protected const string CONTENT_TOGGLE_MODULE = "content_ToggleModule";

	protected const string BTN_PUSH = "btn_push";

	protected const string BTN_CLOSE = "btn_close";

	protected const string RECT_SELF = "rect_self";

	protected const string RECT_MODULE_SELECT_NUM = "rectModuleSelectNum";

	protected const string RECT_MODULE_SELECT_NUM_MOBILE = "rectModuleSelectNumMobile";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LListBinderModuleWrap<CellItemAccess> m_listAccess;

	protected GameObjectBinderWrapBool m_activeDescMain;

	protected GameObjectBinderWrapBool m_activeDescSub;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDescSub;

	protected GameObjectBinderWrapBool m_activeAccess;

	protected GameObjectBinderWrapBool m_activeContentToggleModule;

	protected LButtonBinderWrap<UnityAction> m_btnPush;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected const string SCROLL_VIEW_CONTENT = "scrollView_content";

	protected LScrollView m_scrollViewContent;

	private const string KEY_MODULE_FOOD_TIP = "ModuleFoodTipEle";

	private const string PATH_MODULE_FOOD_TIP = "UI/CommonModules/CommonTip/ModuleFoodTipEle_ForSnackBag";

	private int m_itemId;

	private int m_maxNum = 1;

	private const int MIN_NUM = 1;

	private int MAX_NUM = 999;

	private RectTransform m_rectSelf;

	private LDynamicModule m_contentDynamic;

	private ModuleSelectNum m_moduleSelectNum;

	private readonly List<int> m_accessJumpIds = new List<int>();

	private readonly List<string> m_accessTexts = new List<string>();

	private Action<int, int> m_confirmCallback;

	private Action m_closeCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_scrollViewContent = bind.GetComponent<LScrollView>("scrollView_content");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_listAccess = new LListBinderModuleWrap<CellItemAccess>("list_access", bind, this);
		m_activeDescMain = new GameObjectBinderWrapBool("active_descMain", bind);
		m_activeDescSub = new GameObjectBinderWrapBool("active_descSub", bind);
		m_txtDescSub = new LTextMeshProUGUIBinderWrap<string>("txt_descSub", bind);
		m_activeAccess = new GameObjectBinderWrapBool("active_access", bind);
		m_activeContentToggleModule = new GameObjectBinderWrapBool("active_contentToggleModule", bind);
		m_btnPush = new LButtonBinderWrap<UnityAction>("btn_push", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listAccess.Dispose();
	}

	public override void Created()
	{
		m_rectSelf = bind.Get<RectTransform>("rect_self");
		m_contentDynamic = bind.Get<LDynamicModule>("content_ToggleModule");
		m_contentDynamic.AddToggleModuleDef("ModuleFoodTipEle", "UI/CommonModules/CommonTip/ModuleFoodTipEle_ForSnackBag");
		MAX_NUM = TDGameTable.QueryInt(ConstType.SNACKBAG_SLOT_FOOD_MAX_LIMIT);
		RectTransform rectTransform = bind.Get<RectTransform>("rectModuleSelectNum");
		RectTransform rectTransform2 = bind.Get<RectTransform>("rectModuleSelectNumMobile");
		rectTransform2.gameObject.SetActive(value: true);
		rectTransform.gameObject.SetActive(value: true);
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			m_moduleSelectNum = AddModule<ModuleSelectNum, GameObject>(this, rectTransform.gameObject);
			rectTransform2.gameObject.SetActive(value: false);
		}
		else
		{
			m_moduleSelectNum = AddModule<ModuleSelectNum, GameObject>(this, rectTransform2.gameObject);
			rectTransform.gameObject.SetActive(value: false);
		}
		m_listAccess.SetOnAddAction(OnAccessListCellAdd);
		m_btnPush.Add = OnClickPush;
		m_btnClose.Add = _OnClickClose;
	}

	public override void OnClose()
	{
		m_listAccess.SetOnAddAction(null);
		m_btnPush.Remove = OnClickPush;
		m_btnClose.Remove = _OnClickClose;
		m_confirmCallback = null;
		m_closeCallback = null;
		base.OnClose();
	}

	public void InitModule(int itemId, Action<int, int> confirmCallback, Action closeCallback = null)
	{
		m_itemId = itemId;
		m_confirmCallback = confirmCallback;
		m_closeCallback = closeCallback;
		m_maxNum = Math.Max(1, Math.Min(MAX_NUM, AzurWorld.BagMgr.getItemNumByItemId(itemId)));
		m_moduleSelectNum.initModule(null, null, m_maxNum, 1, m_maxNum);
		RefreshView();
	}

	private void RefreshView()
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_itemId);
		if (data.id != 0)
		{
			m_txtName.Value = data.name.value;
			bool flag = data.specialDesc.value != null && data.specialDesc.value.Length > 0;
			m_activeDescSub.Value = flag;
			m_txtDescSub.Value = (flag ? data.specialDesc.value : string.Empty);
			RefreshAccess(data);
			RefreshFoodTipModule();
		}
	}

	private void RefreshAccess(TDCommonItem commonTpl)
	{
		m_accessJumpIds.Clear();
		m_accessTexts.Clear();
		m_listAccess.Count = 0;
		m_activeAccess.Value = false;
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(71))
		{
			return;
		}
		List<int> wayList = commonTpl.GetWayList();
		List<LangString> wayDescList = commonTpl.GetWayDescList();
		if (wayList == null || wayList.Count <= 0)
		{
			return;
		}
		m_activeAccess.Value = true;
		for (int i = 0; i < wayList.Count; i++)
		{
			m_accessJumpIds.Add(wayList.get_Item(i));
			string item = string.Empty;
			if (wayDescList != null && i < wayDescList.Count)
			{
				item = wayDescList.get_Item(i).value ?? string.Empty;
			}
			m_accessTexts.Add(item);
		}
		m_listAccess.Count = m_accessJumpIds.Count;
	}

	private void RefreshFoodTipModule()
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_itemId);
		if (data.id != 0 && data.type == 355)
		{
			m_activeContentToggleModule.Value = true;
			m_contentDynamic.SetCurrentModuleByKey(this, "ModuleFoodTipEle", ELPrefabLoadType.ForceSync, (ModuleFoodTipEle module) =>
			{
				module?.InitModule(3, m_itemId);
			});
		}
		else
		{
			ClearContentSubModule();
		}
	}

	private void ClearContentSubModule()
	{
		m_activeContentToggleModule.Value = false;
		m_contentDynamic?.SetCurrentModule(null);
	}

	private void OnClickPush()
	{
		m_confirmCallback?.Invoke(m_itemId, m_moduleSelectNum.Num);
		SetActive(isActive: false).Forget();
	}

	private void _OnClickClose()
	{
		m_closeCallback?.Invoke();
		SetActive(isActive: false).Forget();
	}

	public void SetPositionByTarget(GameObject targetGo, float yOffset = 50f)
	{
		if (!(m_rectSelf == null) && !(targetGo == null))
		{
			RectTransform rectTransform = m_rectSelf.parent as RectTransform;
			if (!(rectTransform == null))
			{
				Vector3 position = targetGo.transform.position;
				Vector3 vector = rectTransform.InverseTransformPoint(position);
				m_rectSelf.anchoredPosition = new Vector2(vector.x, vector.y + yOffset);
			}
		}
	}

	private void OnAccessListCellAdd(GameObject go, int index, bool isAnim, CellItemAccess cell)
	{
		if (cell != null && index >= 0 && index < m_accessJumpIds.Count)
		{
			cell.Refresh(m_accessJumpIds.get_Item(index), m_accessTexts.get_Item(index), (uint)m_itemId, 0, 3);
		}
	}
}
