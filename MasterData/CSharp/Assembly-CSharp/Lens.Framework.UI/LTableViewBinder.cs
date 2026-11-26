using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Framework.UI;

[Binder(typeof(LTableView))]
public class LTableViewBinder : BinderBase
{
	public enum AttributeType
	{
		bindTable = 10201,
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
		focusItemIndex = 160004,
		setOffset = 170004,
		onCellUse = 180103,
		onCellUnuse = 190103,
		startSnapOffsetIndex = 200004,
		endSnapOffsetIndex = 210004
	}

	private readonly Dictionary<Action<GameObject, int, bool, string>, Action<LTableViewCell, bool, bool>> m_listOnAddHandlerMap = new Dictionary<Action<GameObject, int, bool, string>, Action<LTableViewCell, bool, bool>>();

	public override void SetInt32(UnityEngine.Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (mono == null)
		{
			return;
		}
		LTableView lTableView = mono as LTableView;
		switch ((AttributeType)linkerType)
		{
		case AttributeType.totalCount:
			lTableView.totalCount = value;
			break;
		case AttributeType.focusItemIndex:
			if (value > 0)
			{
				lTableView.FocusItemIndex(value - 1);
			}
			break;
		case AttributeType.setOffset:
			lTableView.ReloadData(value);
			break;
		case AttributeType.startSnapOffsetIndex:
			lTableView.m_StartSnapOffsetIndex = value;
			break;
		case AttributeType.endSnapOffsetIndex:
			lTableView.m_EndSnapOffsetIndex = value;
			break;
		}
	}

	public override void SetBoolean(UnityEngine.Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LTableView lTableView = mono as LTableView;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.reverseDirection:
				lTableView.reverseDirection = value;
				break;
			case AttributeType.inertia:
				lTableView.inertia = value;
				break;
			case AttributeType.snap:
				lTableView.snap = value;
				break;
			case AttributeType.enabled:
				lTableView.enabled = value;
				break;
			}
		}
	}

	public override void SetSingle(UnityEngine.Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LTableView lTableView = mono as LTableView;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.rubberScale:
				lTableView.rubberScale = value;
				break;
			case AttributeType.elasticity:
				lTableView.elasticity = value;
				break;
			case AttributeType.decelerationRate:
				lTableView.decelerationRate = value;
				break;
			case AttributeType.scrollSensitivity:
				lTableView.scrollSensitivity = value;
				break;
			case AttributeType.horizontalNormalizedPosition:
				lTableView.horizontalNormalizedPosition = value;
				break;
			case AttributeType.verticalNormalizedPosition:
				lTableView.verticalNormalizedPosition = value;
				break;
			}
		}
	}

	public override void SetActionVector2(UnityEngine.Object mono, int linkerType, UnityAction<Vector2> action)
	{
		base.SetActionVector2(mono, linkerType, action);
		if (!(mono == null))
		{
			LTableView lTableView = mono as LTableView;
			if (linkerType == 100105)
			{
				lTableView.onValueChanged.AddListener(action);
			}
		}
	}

	public override void RemoveActionVector2(UnityEngine.Object mono, int linkerType, UnityAction<Vector2> action)
	{
		if (!(mono == null))
		{
			LTableView lTableView = mono as LTableView;
			if (linkerType == 100105)
			{
				lTableView.onValueChanged.RemoveListener(action);
			}
		}
	}

	public override void SetActionInt32(UnityEngine.Object mono, int linkerType, UnityAction<int> action)
	{
		base.SetActionInt32(mono, linkerType, action);
		if (!(mono == null))
		{
			LTableView lTableView = mono as LTableView;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onCellUse:
				lTableView.onCellUse.AddListener(action);
				break;
			case AttributeType.onCellUnuse:
				lTableView.onCellUnuse.AddListener(action);
				break;
			}
		}
	}

	public override void RemoveActionInt32(UnityEngine.Object mono, int linkerType, UnityAction<int> action)
	{
		if (!(mono == null))
		{
			LTableView lTableView = mono as LTableView;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onCellUse:
				lTableView.onCellUse.RemoveListener(action);
				break;
			case AttributeType.onCellUnuse:
				lTableView.onCellUnuse.RemoveListener(action);
				break;
			}
		}
	}

	public override void SetVector2(UnityEngine.Object mono, int linkerType, Vector2 value)
	{
		base.SetVector2(mono, linkerType, value);
		if (!(mono == null))
		{
			LTableView lTableView = mono as LTableView;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.velocity:
				lTableView.velocity = value;
				break;
			case AttributeType.normalizedPosition:
				lTableView.normalizedPosition = value;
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
		LTableView lTableView = mono as LTableView;
		LuaTable luaTable = value as LuaTable;
		if (object.Equals(lTableView.luaTable, luaTable))
		{
			if (lTableView.luaTable != null)
			{
				LuaFunction luaFunction = lTableView.luaTable.Get<LuaFunction>("getMapLength");
				lTableView.totalCount = (int)luaFunction.Func<LuaTable, int, float>(lTableView.luaTable, 0);
				if (!ignoreRefresh)
				{
					lTableView.ReloadData();
				}
			}
			return;
		}
		lTableView.luaTable = luaTable;
		if (lTableView.luaTable != null)
		{
			LuaFunction luaFunction2 = lTableView.luaTable.Get<LuaFunction>("getMapLength");
			lTableView.totalCount = (int)luaFunction2.Func<LuaTable, int, float>(lTableView.luaTable, 0);
			if (!ignoreRefresh)
			{
				lTableView.ReloadData();
			}
		}
		else
		{
			lTableView.totalCount = 0;
			if (!ignoreRefresh)
			{
				lTableView.ReloadData();
			}
		}
	}

	public override void RemoveAllAction(UnityEngine.Object mono)
	{
		if (!(mono == null))
		{
			LTableView obj = mono as LTableView;
			obj.onValueChanged.RemoveAllListeners();
			obj.onCellUse.RemoveAllListeners();
			obj.onCellUnuse.RemoveAllListeners();
		}
	}

	public override int GetListCount(UnityEngine.Object mono, int linkerType)
	{
		if (mono == null)
		{
			return 0;
		}
		LTableView lTableView = mono as LTableView;
		if (lTableView == null)
		{
			return 0;
		}
		if (linkerType == 10201)
		{
			return lTableView.totalCount;
		}
		return 0;
	}

	public override void SetListCount(UnityEngine.Object mono, int linkerType, int value)
	{
		if (!(mono == null))
		{
			LTableView lTableView = mono as LTableView;
			if (!(lTableView == null) && linkerType == 10201)
			{
				lTableView.totalCount = value;
				lTableView.ReloadData();
			}
		}
	}
}
