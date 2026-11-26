using Azur.Gameplay.Modules;
using Lens.Framework.Managers;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.UI;

public class ModuleBagTip : UILuaModule
{
	private LuaFunction m_LuaSetData;

	public override void SetUiName()
	{
		uiName = "moduleBagTip";
	}

	public override void Initialize(GameObject go)
	{
		base.Initialize(go);
		m_LuaSetData = scriptObject.Get<LuaFunction>("setData");
	}

	public void Hide()
	{
		SetActive(active: false);
	}

	public void SetActive(bool active)
	{
		gameObject.SetActive(active);
	}

	public void SetData(EBagTag type, ulong guid)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("hideFuncBtn", value: true);
		luaTable.Set("hideCollectBtn", value: true);
		m_LuaSetData.Action(scriptObject, (int)type, guid, luaTable);
	}

	public void SetDataByItemType(EItemType itemType, int itemId, ulong guid)
	{
		EBagTag type = ToBagTag(itemType, itemId);
		switch (itemType)
		{
		case EItemType.CommonItem:
			SetData(type, (ulong)itemId);
			break;
		case EItemType.PetEgg:
			SetData(type, guid);
			break;
		case EItemType.Accessory:
			SetData(type, guid);
			break;
		case EItemType.TaskItem:
			SetData(type, (ulong)itemId);
			break;
		}
	}

	public static EBagTag ToBagTag(EItemType itemType, int itemId)
	{
		return itemType switch
		{
			EItemType.CommonItem => EBagTag.Develop, 
			EItemType.PetEgg => EBagTag.PetEgg, 
			EItemType.Accessory => EBagTag.Accessory, 
			EItemType.TaskItem => EBagTag.TaskProp, 
			_ => EBagTag.Develop, 
		};
	}
}
