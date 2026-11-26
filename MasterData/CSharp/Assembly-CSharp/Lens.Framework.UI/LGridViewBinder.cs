using System;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Framework.UI;

[Binder(typeof(LGridView))]
public class LGridViewBinder : BinderBase
{
	public enum AttributeType
	{
		bindGrid = 10201,
		totalCount = 20004,
		reverseDirection = 30003,
		rubberScale = 40006,
		elasticity = 50006,
		inertia = 60003,
		snap = 70003,
		decelerationRate = 80006,
		scrollSensitivity = 90006,
		onValueChanged = 100105,
		velocity = 110000,
		normalizedPosition = 120000,
		horizontalNormalizedPosition = 130006,
		verticalNormalizedPosition = 140006,
		enabled = 150003,
		contentAnchoredPosition = 160000,
		setOffset = 170004,
		onCellUse = 180103,
		onCellUnuse = 190103,
		focusItemIndex = 1160004,
		onBgClick = 1170100
	}

	public override void SetInt32(UnityEngine.Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (mono == null)
		{
			return;
		}
		LGridView lGridView = mono as LGridView;
		switch ((AttributeType)linkerType)
		{
		case AttributeType.totalCount:
			lGridView.totalCount = value;
			break;
		case AttributeType.focusItemIndex:
			if (value > 0)
			{
				lGridView.FocusItemIndex(value - 1);
			}
			break;
		case AttributeType.setOffset:
			lGridView.ReloadData(value);
			break;
		}
	}

	public override void SetBoolean(UnityEngine.Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LGridView lGridView = mono as LGridView;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.reverseDirection:
				lGridView.reverseDirection = value;
				break;
			case AttributeType.inertia:
				lGridView.inertia = value;
				break;
			case AttributeType.snap:
				lGridView.snap = value;
				break;
			case AttributeType.enabled:
				lGridView.enabled = value;
				break;
			}
		}
	}

	public override void SetSingle(UnityEngine.Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LGridView lGridView = mono as LGridView;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.rubberScale:
				lGridView.rubberScale = value;
				break;
			case AttributeType.elasticity:
				lGridView.elasticity = value;
				break;
			case AttributeType.decelerationRate:
				lGridView.decelerationRate = value;
				break;
			case AttributeType.scrollSensitivity:
				lGridView.scrollSensitivity = value;
				break;
			case AttributeType.horizontalNormalizedPosition:
				lGridView.horizontalNormalizedPosition = value;
				break;
			case AttributeType.verticalNormalizedPosition:
				lGridView.verticalNormalizedPosition = value;
				break;
			}
		}
	}

	public override void SetActionVector2(UnityEngine.Object mono, int linkerType, UnityAction<Vector2> action)
	{
		base.SetActionVector2(mono, linkerType, action);
		if (!(mono == null))
		{
			LGridView lGridView = mono as LGridView;
			if (linkerType == 100105)
			{
				lGridView.onValueChanged.AddListener(action);
			}
		}
	}

	public override void RemoveActionVector2(UnityEngine.Object mono, int linkerType, UnityAction<Vector2> action)
	{
		if (!(mono == null))
		{
			LGridView lGridView = mono as LGridView;
			if (linkerType == 100105)
			{
				lGridView.onValueChanged.RemoveListener(action);
			}
		}
	}

	public override void SetActionInt32(UnityEngine.Object mono, int linkerType, UnityAction<int> action)
	{
		base.SetActionInt32(mono, linkerType, action);
		if (!(mono == null))
		{
			LGridView lGridView = mono as LGridView;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onCellUse:
				lGridView.onCellUse.AddListener(action);
				break;
			case AttributeType.onCellUnuse:
				lGridView.onCellUnuse.AddListener(action);
				break;
			}
		}
	}

	public override void RemoveActionInt32(UnityEngine.Object mono, int linkerType, UnityAction<int> action)
	{
		if (!(mono == null))
		{
			LGridView lGridView = mono as LGridView;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onCellUse:
				lGridView.onCellUse.RemoveListener(action);
				break;
			case AttributeType.onCellUnuse:
				lGridView.onCellUnuse.RemoveListener(action);
				break;
			}
		}
	}

	public override void SetVector2(UnityEngine.Object mono, int linkerType, Vector2 value)
	{
		base.SetVector2(mono, linkerType, value);
		if (!(mono == null))
		{
			LGridView lGridView = mono as LGridView;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.velocity:
				lGridView.velocity = value;
				break;
			case AttributeType.normalizedPosition:
				lGridView.normalizedPosition = value;
				break;
			case AttributeType.contentAnchoredPosition:
				lGridView.contentAnchoredPosition = value;
				break;
			}
		}
	}

	public override void SetSystemObject(UnityEngine.Object mono, int linkerType, object value, bool ignoreRefresh = false)
	{
		base.SetSystemObject(mono, linkerType, value, ignoreRefresh);
		if (mono == null)
		{
			return;
		}
		LGridView lGridView = mono as LGridView;
		LuaTable luaTable = value as LuaTable;
		if (object.Equals(lGridView.luaTable, luaTable))
		{
			if (lGridView.luaTable != null)
			{
				LuaFunction luaFunction = lGridView.luaTable.Get<LuaFunction>("getMapLength");
				lGridView.totalCount = (int)luaFunction.Func<LuaTable, int, float>(lGridView.luaTable, 0);
				lGridView.ReloadData();
				luaFunction?.Dispose();
			}
			return;
		}
		lGridView.luaTable = luaTable;
		if (lGridView.luaTable != null)
		{
			LuaFunction luaFunction2 = lGridView.luaTable.Get<LuaFunction>("getMapLength");
			lGridView.totalCount = (int)luaFunction2.Func<LuaTable, int, float>(lGridView.luaTable, 0);
			lGridView.ReloadData();
			luaFunction2?.Dispose();
		}
		else
		{
			lGridView.totalCount = 0;
			lGridView.ReloadData();
		}
	}

	public override void SetAction(UnityEngine.Object mono, int linkerType, UnityAction action)
	{
		base.SetAction(mono, linkerType, action);
		LGridView lGridView = mono as LGridView;
		if (linkerType == 1170100)
		{
			lGridView.rectOnClick.AddListener(action);
		}
	}

	public override void RemoveAction(UnityEngine.Object mono, int linkerType, UnityAction action)
	{
		base.RemoveAction(mono, linkerType, action);
		LGridView lGridView = mono as LGridView;
		if (linkerType == 1170100)
		{
			lGridView.rectOnClick.RemoveListener(action);
		}
	}

	public override void RemoveAllAction(UnityEngine.Object mono)
	{
		if (!(mono == null))
		{
			LGridView lGridView = mono as LGridView;
			if (!(lGridView == null))
			{
				lGridView.onValueChanged.RemoveAllListeners();
				lGridView.onCellUse.RemoveAllListeners();
				lGridView.onCellUnuse.RemoveAllListeners();
				lGridView.rectOnClick.RemoveAllListeners();
				lGridView.cellOnUseDelegate = null;
				lGridView.cellOnUnuseDelegate = null;
			}
		}
	}

	public override void SetListOnAddAction(UnityEngine.Object mono, int linkerType, Action<GameObject, int, bool> action)
	{
		if (mono == null || action == null)
		{
			return;
		}
		LGridView lGridView = mono as LGridView;
		if (lGridView == null || linkerType != 10201)
		{
			return;
		}
		CellOnUseDelegate b = (LTableViewCell cell, bool isStart, bool isReload) =>
		{
			if (!(cell == null))
			{
				action(cell.gameObject, cell.id, isStart);
			}
		};
		lGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(lGridView.cellOnUseDelegate, b);
	}

	public override void SetListOnDeleteAction(UnityEngine.Object mono, int linkerType, Action<GameObject, int, bool> action)
	{
		if (mono == null || action == null)
		{
			return;
		}
		LGridView lGridView = mono as LGridView;
		if (lGridView == null || linkerType != 10201)
		{
			return;
		}
		CellOnUnUseDelegate b = (LTableViewCell cell) =>
		{
			if (!(cell == null))
			{
				action(cell.gameObject, cell.id, arg3: false);
			}
		};
		lGridView.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(lGridView.cellOnUnuseDelegate, b);
	}

	public override void SetListItemModule(UnityEngine.Object mono, int linkerType, bool isAdd, int index, UIModule module)
	{
		if (!(mono == null))
		{
			LGridView lGridView = mono as LGridView;
			if (!(lGridView == null) && linkerType == 10201)
			{
				lGridView.SetTableComponent(isAdd, index, module);
			}
		}
	}

	public override int GetListCount(UnityEngine.Object mono, int linkerType)
	{
		if (mono == null)
		{
			return 0;
		}
		LGridView lGridView = mono as LGridView;
		if (lGridView == null)
		{
			return 0;
		}
		if (linkerType == 10201)
		{
			return lGridView.totalCount;
		}
		return 0;
	}

	public override void SetListCount(UnityEngine.Object mono, int linkerType, int value)
	{
		if (!(mono == null))
		{
			LGridView lGridView = mono as LGridView;
			if (!(lGridView == null) && linkerType == 10201)
			{
				lGridView.totalCount = value;
				lGridView.ReloadData();
			}
		}
	}
}
