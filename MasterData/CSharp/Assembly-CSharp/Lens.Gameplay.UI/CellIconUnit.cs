using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellIconUnit : UILuaModule
{
	private LuaFunction m_LuaSetPosIndex;

	private ulong m_guid;

	public ulong Guid => m_guid;

	public new void Initialize(GameObject go)
	{
		base.Initialize(go);
		m_LuaSetPosIndex = scriptObject.Get<LuaFunction>("setPosIndex");
	}

	public void SetHeroDataContent(ulong guid, LuaTable data)
	{
		if (data != null)
		{
			m_guid = guid;
			scriptObject.DoAction("setHeroDataContent", guid, data);
		}
	}

	public void SetBossDataContent(int configId, LuaTable data)
	{
		scriptObject.DoAction("setBossDataContent", configId, data);
	}

	public void ManulBindData(ulong guid)
	{
		m_guid = guid;
		scriptObject.DoAction("setData", guid);
	}

	public void SetOnTeamShow(bool isOnTeam, int index = -1)
	{
		scriptObject.DoAction("setOnTeamShow", isOnTeam, index);
	}

	public void ShowNameReplaceLevel(bool showNameReplaceLevel)
	{
		scriptObject.DoAction("refreshShowNameOrLevel", showNameReplaceLevel, LuaCallMode.Self);
	}

	public void SetSelectedShow(bool isSelected)
	{
		scriptObject.DoAction("setSelectShow", isSelected, LuaCallMode.Self);
	}

	public void SetMaskShow(bool isShow)
	{
		scriptObject.DoAction("setMaskShow", isShow, LuaCallMode.Self);
	}

	public override void SetUiName()
	{
		uiName = "cellIconUnit";
	}
}
