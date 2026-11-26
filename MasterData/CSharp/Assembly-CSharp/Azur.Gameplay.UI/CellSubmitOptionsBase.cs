using System;
using Azur.Gameplay.Modules;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using XLua;

namespace Azur.Gameplay.UI;

public class CellSubmitOptionsBase : UIOptions
{
	public EItemType itemType;

	public int itemId;

	public int itemNum;

	public bool activeMask;

	public int quality;

	public int curCount;

	public Action<LuaTable> clickCallback;

	public Action<LuaTable> longPressCallback;

	public Action<LuaTable> clickRemoveCallback;

	public ESubmitItemShowType itemShowType;

	public int itemSubType;

	public ulong guid;

	public int bagType;

	public int decomposes;

	public int needCount;

	public int showInfoTipsEntrance = -1;

	public override void OnReset()
	{
		base.OnReset();
		itemType = (EItemType)0;
		itemId = 0;
		itemNum = 0;
		activeMask = false;
		quality = 0;
		curCount = 0;
		clickCallback = null;
		longPressCallback = null;
		clickRemoveCallback = null;
		itemShowType = (ESubmitItemShowType)0;
		itemSubType = 0;
		guid = 0uL;
		bagType = 0;
		decomposes = 0;
		needCount = 0;
		showInfoTipsEntrance = -1;
	}

	public LuaTable ToLuaTable()
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemType", (int)itemType);
		luaTable.Set("itemId", itemId);
		luaTable.Set("itemNum", itemNum);
		luaTable.Set("activeMask", activeMask);
		luaTable.Set("quality", quality);
		luaTable.Set("curCount", curCount);
		luaTable.Set("clickCallback", clickCallback);
		luaTable.Set("longPressCallback", longPressCallback);
		luaTable.Set("clickRemoveHandle", clickRemoveCallback);
		luaTable.Set("itemShowType", (int)itemShowType);
		luaTable.Set("itemSubType", itemSubType);
		luaTable.Set("guid", guid);
		luaTable.Set("bagType", bagType);
		luaTable.Set("decomposes", decomposes);
		luaTable.Set("needCount", needCount);
		luaTable.Set("showInfoTipsEntranceType", showInfoTipsEntrance);
		return luaTable;
	}

	public static int CompareOptions(CellSubmitOptionsBase a, CellSubmitOptionsBase b)
	{
		if (a.activeMask != b.activeMask)
		{
			if (!a.activeMask)
			{
				return -1;
			}
			return 1;
		}
		if (a.quality != b.quality)
		{
			return a.quality - b.quality;
		}
		if (a.itemId != b.itemId)
		{
			return a.itemId - b.itemId;
		}
		if (a.itemType == EItemType.Pet && b.itemType == EItemType.Pet)
		{
			PetData petItem = AzurWorld.petMgr.GetPetItem(a.guid);
			PetData petItem2 = AzurWorld.petMgr.GetPetItem(b.guid);
			if (petItem != null && petItem2 != null && petItem.grade != petItem2.grade)
			{
				return (int)(petItem2.grade - petItem.grade);
			}
		}
		if (a.guid <= b.guid)
		{
			return -1;
		}
		return 1;
	}
}
