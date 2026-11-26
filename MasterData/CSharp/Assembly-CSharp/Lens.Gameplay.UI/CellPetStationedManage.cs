using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellPetStationedManage : UILuaModule
{
	private const string TEXT_LOCKED_DESC = "text_lockedDesc";

	private const string TAB_STATIONED = "tab_stationed";

	private const string ACTIVE_IMG_DESIGNATED = "active_img_designated";

	private const string ON_CLICK_REMOVE_PET = "onClick_remove_pet";

	private const string MODULES_PET_SHOW = "modulesPetShow";

	private const string TOGGLE_PET_SHOW = "togglePetShow";

	private const string BTN_ON_POINT_ENTER = "btn_onPointEnter";

	private const string BTN_ON_POINT_EXIT = "btn_onPointExit";

	private const string ON_CLICK_REMOVE_PET1 = "onClick_remove_pet1";

	private LTextMeshProUGUIBinderWrap<string> m_textLockedDesc;

	private LTabGroupBinderWrapInt m_tabStationed;

	private GameObjectBinderWrapBool m_activeImgDesignated;

	private LButtonBinderWrap<UnityAction> m_onClickRemovePet;

	private LDynamicModuleBinderWrap<string> m_togglePetShow;

	private LButtonBinderWrap<UnityAction> m_btnOnPointEnter;

	private LButtonBinderWrap<UnityAction> m_btnOnPointExit;

	private LButtonBinderWrap<UnityAction> m_onClickRemovePet1;

	public Action<ulong> onClickPet;

	public Action<ulong> onPointEnter;

	public Action<ulong> onPointExit;

	private int m_FilterType;

	public ulong m_Guid { get; private set; }

	public bool m_Showing { get; private set; }

	public int m_Index { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_textLockedDesc = new LTextMeshProUGUIBinderWrap<string>("text_lockedDesc", bind);
		m_tabStationed = new LTabGroupBinderWrapInt("tab_stationed", bind);
		m_activeImgDesignated = new GameObjectBinderWrapBool("active_img_designated", bind);
		m_onClickRemovePet = new LButtonBinderWrap<UnityAction>("onClick_remove_pet", bind);
		m_togglePetShow = new LDynamicModuleBinderWrap<string>("togglePetShow", bind);
		m_btnOnPointEnter = new LButtonBinderWrap<UnityAction>("btn_onPointEnter", bind);
		m_btnOnPointExit = new LButtonBinderWrap<UnityAction>("btn_onPointExit", bind);
		m_onClickRemovePet1 = new LButtonBinderWrap<UnityAction>("onClick_remove_pet1", bind);
	}

	public override void Created()
	{
		base.Created();
		m_Index = -1;
	}

	private void OnClickPet()
	{
		onClickPet?.Invoke(m_Guid);
	}

	public override void SetUiName()
	{
		uiName = "cellPetStationedManage";
	}

	public void SetHide()
	{
		m_Showing = false;
		m_Index = -1;
	}

	public void SetBind<T>(string key, T val)
	{
		scriptObject.Get<LuaTable>("bind").Set(key, val);
	}

	public void RefreshUI(ulong guid, int index, bool isUnlock, int filterType, out bool refreshed)
	{
		m_Showing = true;
		m_Index = index;
		refreshed = false;
		if (m_Guid == 0L || m_Guid != guid || filterType != m_FilterType)
		{
			m_FilterType = filterType;
			m_Guid = guid;
			LuaTable luaTable = scriptObject.Get<LuaTable>("bind");
			luaTable.Set("petGuid", guid);
			luaTable.Set("index", index + 1);
			luaTable.Set("isUnlock", value: true);
			luaTable.Set("onClickPet", onClickPet);
			luaTable.Set("filterType", filterType);
			scriptObject.DoAction("refresh");
			refreshed = true;
		}
	}
}
