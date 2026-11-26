using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellActivitySubmitItem : UIModule
{
	public const string module_cellIconBag = "module_cellIconBag";

	private RectTransform m_rectTransform;

	public CellIconBag m_cellIconBag;

	private uint _itemId;

	private uint _itemType;

	private const string _sColor = "#FF765F";

	private const string _normalColor = "#FFFFFF";

	public override void BindComponent()
	{
		base.BindComponent();
	}

	public override void Created()
	{
		m_cellIconBag = AddModule<CellIconBag, GameObject>(this, bind.GetComponent<RectTransform>("module_cellIconBag").gameObject);
	}

	public void Refresh(uint itemId, uint itemType, uint needNum, uint curNum, bool notShowAccess = false)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemNum", needNum);
		curNum = Math.Clamp(curNum, 0u, needNum);
		string arg = ((curNum >= needNum) ? "#FFFFFF" : "#FF765F");
		string arg2 = $"<color={arg}>{curNum.ToString()}</color>";
		luaTable.Set("itemNumTxt", $"{arg2}/{needNum}");
		if (notShowAccess)
		{
			luaTable.Set("notShowAccess", value: true);
		}
		m_cellIconBag.scriptObject.DoAction("setGeneralContent", itemType, itemId, luaTable);
	}
}
