using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.UI;

public class ModuleSortFilterOption : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "cellSortFilterOption";
	}

	public void InitNestSettingMode(string name, Action action, int groupId)
	{
		scriptObject.DoAction("setSettingMode", name, action, groupId);
	}

	public bool GetIsOn()
	{
		return scriptObject.DoFunc<bool>("getIsOn");
	}

	public void SetActive(bool isActive)
	{
		scriptObject.DoAction("setActive", isActive, LuaCallMode.Self);
	}
}
