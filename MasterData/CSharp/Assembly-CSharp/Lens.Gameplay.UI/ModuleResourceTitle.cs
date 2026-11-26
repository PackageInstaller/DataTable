using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleResourceTitle : UIModule
{
	private const string TXT_NUM = "txt_num";

	private const string IMG_ICON = "img_icon";

	private const string BTN_ADD = "btn_add";

	private const string BTN_ICON = "btn_icon";

	private const string GO_BTNADD = "go_btn_add";

	private const string BTN_HOVER_ICON = "btn_hover_icon";

	private const string GO_IMG_ICON = "go_img_icon";

	private const string GO_TXT_NAME = "go_txt_name";

	private const string TXT_NAME = "txt_name";

	private const string GO_BTN_HOT_AREA = "go_btn_hot_area";

	private const string BTN_HOT_AREA_PAD = "btn_hotAreaPad";

	public LTextMeshProUGUIBinderWrap<string> m_txt_num;

	public LImageBinderWrap<string> m_imgSpriteName;

	public LButtonBinderWrap<UnityAction> m_btn_add;

	public LButtonBinderWrap<UnityAction> m_btn_Icon;

	public GameObjectBinderWrapBool m_go_btnAdd;

	public LButtonBinderWrap<UnityAction> m_hover_icon;

	public GameObjectBinderWrapBool m_go_img_icon;

	public GameObjectBinderWrapBool m_go_txt_name;

	public LTextMeshProUGUIBinderWrap<string> m_txt_name;

	public GameObjectBinderWrapBool m_go_btn_hot_area;

	public LButtonBinderWrap<UnityAction> m_btnHotAreaPad;

	private const string IMG_ICON_Trans = "img_icon_trans";

	private const string LAYOUT_ELEMENT = "layoutElement";

	public Transform img_iconTrans;

	public LayoutElement layoutElement;

	private int m_id;

	private int m_num;

	private bool m_isRogueInside;

	private int m_resId;

	private bool m_isNumString;

	private const float leMinWidthNoBtn = 211.01f;

	private const float leMinWidthHasBtn = 231.02f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txt_num = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_imgSpriteName = new LImageBinderWrap<string>("img_icon", bind);
		m_btn_add = new LButtonBinderWrap<UnityAction>("btn_add", bind);
		m_btn_Icon = new LButtonBinderWrap<UnityAction>("btn_icon", bind);
		m_go_btnAdd = new GameObjectBinderWrapBool("go_btn_add", bind);
		m_hover_icon = new LButtonBinderWrap<UnityAction>("btn_hover_icon", bind);
		img_iconTrans = bind.GetComponent<Transform>("img_icon_trans");
		layoutElement = bind.GetComponent<LayoutElement>("layoutElement");
		m_go_img_icon = new GameObjectBinderWrapBool("go_img_icon", bind);
		m_go_txt_name = new GameObjectBinderWrapBool("go_txt_name", bind);
		m_txt_name = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_go_btn_hot_area = new GameObjectBinderWrapBool("go_btn_hot_area", bind);
		m_btnHotAreaPad = new LButtonBinderWrap<UnityAction>("btn_hotAreaPad", bind);
	}

	public override void Created()
	{
		BindComponent();
		m_btn_Icon.Add = OnClickIcon;
		m_btn_add.Add = OnClickAdd;
		m_hover_icon.Add = OnHoverIcon;
		m_btnHotAreaPad.Add = OnClickIconForGamepad;
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void SetCurrency(int id, int num, bool isRogueInside = false)
	{
		m_id = id;
		m_num = num;
		m_isRogueInside = isRogueInside;
		TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(id);
		if (data != null)
		{
			m_imgSpriteName.Value = data.iconSmall[0];
		}
		m_txt_num.Value = num.ToString();
		m_go_btnAdd.Value = false;
		if (layoutElement != null)
		{
			layoutElement.minWidth = 211.01f;
		}
	}

	public void RefreshData(int resId, bool isNumString = false)
	{
		m_resId = resId;
		m_isNumString = isNumString;
		TDResourceBarItem data = TDBaseTable<TDResourceBarItemTable, TDResourceBarItem, int>.GetData(resId);
		int resourceType = data.resourceType;
		int resourceID = data.resourceID;
		RefreshNum();
		bool flag = true;
		if (resourceType == 10 && resourceID == 104)
		{
			flag = false;
			m_txt_name.Value = TDWordsTable.GetValue("ui_dungeon_weekly_times_limit");
		}
		m_go_img_icon.Value = flag;
		m_go_txt_name.Value = !flag;
		m_go_btn_hot_area.Value = flag;
		if (flag)
		{
			if (resourceID == TDGameTable.GetDataByDefaultInt("ELEMENT_CURRENCY_BASE", 0))
			{
				m_imgSpriteName.Value = "UI/Icon/Currency/tex_icon_currency_particle_base.png";
			}
			else if (resourceType == 3)
			{
				LuaTable luaTable = LuaShitManager.GetTable("L_ItemTplManager").DoFunc<int, int, LuaTable>("getItemConfig", resourceType, resourceID);
				if (luaTable != null)
				{
					m_imgSpriteName.Value = luaTable.Get<string>("icon");
				}
			}
			else
			{
				TDCurrency data2 = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(resourceID);
				if (data2 != null)
				{
					m_imgSpriteName.Value = data2.iconSmall[0];
				}
			}
		}
		m_go_btnAdd.Value = data.isAddSign == 1;
		if (layoutElement != null)
		{
			layoutElement.minWidth = ((data.isAddSign == 1) ? 231.02f : 211.01f);
		}
	}

	public void RefreshNum()
	{
		TDResourceBarItem data = TDBaseTable<TDResourceBarItemTable, TDResourceBarItem, int>.GetData(m_resId);
		int resourceType = data.resourceType;
		int resourceID = data.resourceID;
		int numType = data.numType;
		int num = GetNum(resourceType, resourceID);
		string value = "";
		switch (numType)
		{
		case 1:
			if (m_isNumString)
			{
				value = DataNumUtil.GetNumString(num);
			}
			else if (num < 1000000)
			{
				value = num.ToString();
			}
			else if (num < 1000000000)
			{
				num = (int)Mathf.Floor(num / 100000) / 10;
				value = num + "m";
			}
			else
			{
				num = (int)Mathf.Floor(num / 100000000) / 10;
				value = num + "b";
			}
			break;
		case 2:
		{
			int limitNum = GetLimitNum(resourceType, resourceID);
			value = $"{num}/{limitNum}";
			break;
		}
		}
		m_txt_num.Value = value;
	}

	private bool CanHandleInput()
	{
		if (parent is ModuleCommonTopBar moduleCommonTopBar)
		{
			return moduleCommonTopBar.IsInteractable();
		}
		return true;
	}

	public void OnClickAdd()
	{
		if (CanHandleInput())
		{
			TDResourceBarItem data = TDBaseTable<TDResourceBarItemTable, TDResourceBarItem, int>.GetData(m_resId);
			if (data == null)
			{
				MJLog.LogError("在resourcebaritem中不存在该ID的配置{0}", m_resId);
				return;
			}
			int system = data.system;
			LuaShitManager.GetTable("L_SystemBreakManager").DoAction("jumpTo", system);
		}
	}

	private void OnClickIconForGamepad()
	{
		if (AppConfigManager.IsMobilePlatformForUI && m_resId == TDGameTable.QueryInt(ConstType.ELEMENT_CURRENCY_BASE))
		{
			OnHoverIcon();
		}
		else
		{
			OnClickIcon();
		}
	}

	public void OnClickIcon()
	{
		if (!CanHandleInput())
		{
			return;
		}
		if (m_resId == TDGameTable.QueryInt(ConstType.ELEMENT_CURRENCY_BASE))
		{
			if (!AppConfigManager.IsMobilePlatformForUI && !(img_iconTrans == null))
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.table.Set("pos", img_iconTrans.position);
				UIManager.Open("PageTipElement", luaOptions);
			}
		}
		else
		{
			LuaUIOptions luaUIOptions = (AzurWorld.IntegrateMgr.TopBarModule.GetParentPage() as LuaPage)?.luaOption;
			bool flag = luaUIOptions?.Get<bool>("notShowAccess") ?? false;
			bool flag2 = luaUIOptions?.Get<bool>("failure_jump") ?? false;
			TDResourceBarItem data = TDBaseTable<TDResourceBarItemTable, TDResourceBarItem, int>.GetData(m_resId);
			int resourceType = data.resourceType;
			int resourceID = data.resourceID;
			LuaShitManager.GetTable("L_ItemTplManager").DoAction<int, int, ulong, LuaTable, bool>("showInfoTip", resourceType, resourceID, 0uL, null, flag | flag2);
		}
	}

	public void OnHoverIcon()
	{
		if (CanHandleInput() && m_resId == TDGameTable.QueryInt(ConstType.ELEMENT_CURRENCY_BASE) && !AppConfigManager.IsPcPlatformForUI && !(img_iconTrans == null))
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("pos", img_iconTrans.position);
			UIManager.Open("PageTipElement", luaOptions);
		}
	}

	public int GetNum(int resType, int id)
	{
		switch (resType)
		{
		case 10:
		{
			LuaTable table = LuaShitManager.GetTable("L_PlayerStore");
			if (id == TDGameTable.GetDataByDefaultInt("ELEMENT_CURRENCY_BASE", 0))
			{
				return table.DoFunc<int>("getCurrencyElementTotalNum");
			}
			return table.DoFunc<int, int>("getCurrencyNum", id);
		}
		case 3:
			return AzurWorld.BagMgr.getItemNumByItemId(id);
		default:
			return 0;
		}
	}

	public int GetLimitNum(int resType, int id)
	{
		if (id == 3 && resType == 10)
		{
			TDPlayerLevel data = TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetData(AzurWorld.playerMgr.myPlayerData.baseInfoData.level);
			if (data != null)
			{
				return data.stamina;
			}
		}
		else if (id == 411 && resType == 10)
		{
			IReadOnlyList<int> readOnlyList = TDGameTable.QueryList(ConstType.DUNGEON_ADMISSION_FEE_LIMIT);
			if (readOnlyList != null && readOnlyList.Count > 1)
			{
				return readOnlyList.get_Item(1);
			}
		}
		else if (id == 412 && resType == 10)
		{
			IReadOnlyList<int> readOnlyList2 = TDGameTable.QueryList(ConstType.SPECIAL_DUNGEON_ADMISSION_FEE_LIMIT);
			if (readOnlyList2 != null && readOnlyList2.Count > 1)
			{
				return readOnlyList2.get_Item(1);
			}
		}
		else if (id == 104 && resType == 10)
		{
			return TDGameTable.QueryInt(ConstType.Weeklychallengetimes);
		}
		return 0;
	}
}
