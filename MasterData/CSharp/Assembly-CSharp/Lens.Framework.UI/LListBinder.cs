using System;
using Azur.Gameplay.UI;
using UnityEngine;
using XLua;

namespace Lens.Framework.UI;

[Binder(typeof(LList))]
public class LListBinder : BinderBase
{
	public enum AttributeType
	{
		bindList = 10201,
		totalCount = 20004,
		enabled = 30003,
		reloadCount = 40004
	}

	public override void SetInt32(UnityEngine.Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LList lList = mono as LList;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.totalCount:
				lList.totalCount = value;
				break;
			case AttributeType.reloadCount:
				lList.totalCount = value;
				lList.ReloadData();
				break;
			}
		}
	}

	public override void SetBoolean(UnityEngine.Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LList lList = mono as LList;
			if (linkerType == 30003)
			{
				lList.enabled = value;
			}
		}
	}

	public override void SetSystemObject(UnityEngine.Object mono, int linkerType, object value, bool ignoreRefresh = false)
	{
		base.SetSystemObject(mono, linkerType, value, ignoreRefresh);
		if (!(mono == null))
		{
			LList lList = mono as LList;
			LuaTable luaTable = value as LuaTable;
			lList.luaTable = luaTable;
			if (lList.luaTable != null)
			{
				LuaFunction luaFunction = lList.luaTable.Get<LuaFunction>("getMapLength");
				lList.totalCount = (int)luaFunction.Func<LuaTable, int, float>(lList.luaTable, 0);
				lList.ReloadData(isReload: true);
			}
			else
			{
				lList.totalCount = 0;
				lList.ReloadData(isReload: true);
			}
		}
	}

	public override void SetListOnAddAction(UnityEngine.Object mono, int linkerType, Action<GameObject, int, bool> action)
	{
		if (!(mono == null) && action != null)
		{
			LList lList = mono as LList;
			if (!(lList == null) && linkerType == 10201)
			{
				lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, action);
			}
		}
	}

	public override void SetListOnDeleteAction(UnityEngine.Object mono, int linkerType, Action<GameObject, int, bool> action)
	{
		if (!(mono == null) && action != null)
		{
			LList lList = mono as LList;
			if (!(lList == null) && linkerType == 10201)
			{
				lList.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onDeleteHandler, action);
			}
		}
	}

	public override int GetListCount(UnityEngine.Object mono, int linkerType)
	{
		if (mono == null)
		{
			return 0;
		}
		LList lList = mono as LList;
		if (lList == null)
		{
			return 0;
		}
		if (linkerType == 10201)
		{
			return lList.totalCount;
		}
		return 0;
	}

	public override void SetListCount(UnityEngine.Object mono, int linkerType, int value)
	{
		if (!(mono == null))
		{
			LList lList = mono as LList;
			if (!(lList == null) && linkerType == 10201)
			{
				lList.totalCount = value;
				lList.ReloadData();
			}
		}
	}

	public override void SetListItemModule(UnityEngine.Object mono, int linkerType, bool isAdd, int index, UIModule module)
	{
		if (!(mono == null))
		{
			LList lList = mono as LList;
			if (!(lList == null) && linkerType == 10201)
			{
				lList.SetTableComponent(isAdd, index, module);
			}
		}
	}

	public override void RemoveAllAction(UnityEngine.Object mono)
	{
		if (!(mono == null))
		{
			LList lList = mono as LList;
			if (!(lList == null))
			{
				lList.onAddHandler = null;
				lList.onDeleteHandler = null;
			}
		}
	}

	public override void Dispose()
	{
		base.Dispose();
	}
}
