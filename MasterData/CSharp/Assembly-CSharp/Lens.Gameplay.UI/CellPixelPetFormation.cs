using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellPixelPetFormation : UILuaModule
{
	private LuaFunction m_LuaSetPosIndex;

	private LuaFunction m_LuaSetSelect;

	private LuaFunction m_LuaRefreshView;

	private ulong m_guid;

	public ulong Guid => m_guid;

	public override void Initialize(GameObject go)
	{
		base.Initialize(go);
		m_LuaSetPosIndex = scriptObject.SafeGet<LuaFunction>("setPosIndex");
		m_LuaSetSelect = scriptObject.SafeGet<LuaFunction>("setSelect");
		m_LuaRefreshView = scriptObject.SafeGet<LuaFunction>("refreshView");
	}

	public override void SetUiName()
	{
		uiName = "cellPixelPetFormation";
	}

	public void SyncBindData(int itemType, int itemId, ulong guid, Action<LuaTable> callback = null, Action<LuaTable> callback_Empty = null, bool notSelectGray = false, bool showGameplayStatus = true)
	{
		LuaTable luaTable = scriptObject.SafeGet<LuaTable>("bind");
		if (luaTable != null)
		{
			luaTable.Set("itemType", itemType);
			luaTable.Set("itemId", itemId);
			luaTable.Set("guid", guid);
			luaTable.Set("callback", callback);
			luaTable.Set("callback_Empty", callback_Empty);
			luaTable.Set("notSelectGray", notSelectGray);
			luaTable.Set("showGameplayStatus", showGameplayStatus);
			m_guid = guid;
		}
	}

	public void SetPageType(int pageType)
	{
		scriptObject.SafeGet<LuaTable>("bind")?.Set("pageType", pageType);
	}

	public void SetDungeonPetData(PetData petData)
	{
		using LuaTable luaTable = scriptObject.SafeGet<LuaTable>("bind");
		luaTable?.Set("dungeonPetData", petData);
	}

	public void SetOnTeamShow(bool isOnTeam, int index = -1)
	{
		scriptObject.DoAction("setOnTeamShow", isOnTeam, index);
	}

	public void SetSelected(bool isSelected)
	{
		scriptObject.DoAction("setSelectSimple", isSelected, LuaCallMode.Self);
	}

	public void RefreshShowNameReplaceLevel(bool showNameReplaceLevel)
	{
		scriptObject.DoAction("refreshShowNameReplaceLevel", showNameReplaceLevel, LuaCallMode.Self);
	}

	public bool GetSelected()
	{
		return scriptObject.DoFunc<bool>("getSelectSimple");
	}

	public void PerformClick()
	{
		scriptObject.DoAction("performClick");
	}

	public void RefreshView()
	{
		m_LuaRefreshView?.Action(scriptObject);
	}

	public void ReleasePetHeadTexture()
	{
		scriptObject.DoAction("releaseHeadTexture");
	}
}
