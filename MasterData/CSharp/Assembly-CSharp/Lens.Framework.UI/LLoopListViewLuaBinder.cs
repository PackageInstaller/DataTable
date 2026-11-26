using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Framework.UI;

[Binder(typeof(LLoopListViewLua))]
public class LLoopListViewLuaBinder : BinderBase
{
	public enum AttributeType
	{
		dataSource = 10011,
		moveToItemIndex = 20004,
		normalizedPosition = 30000,
		horizontalNormalizedPosition = 40006,
		verticalNormalizedPosition = 50006,
		snapToItemIndex = 60004,
		isDragging = 70003,
		enabled = 90003,
		onScrollToPosition = 100102,
		onSnapItemFinished = 110103,
		onSnapNearestChanged = 120103
	}

	public override void SetSystemObject(Object mono, int linkerType, object value, bool ignoreRefresh = false)
	{
		base.SetSystemObject(mono, linkerType, value, ignoreRefresh);
		if (!(mono == null))
		{
			LLoopListViewLua lLoopListViewLua = mono as LLoopListViewLua;
			if (linkerType == 10011)
			{
				LuaTable dataSource = value as LuaTable;
				lLoopListViewLua.SetDataSourceLua(dataSource, refresh: true);
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LLoopListViewLua lLoopListViewLua = mono as LLoopListViewLua;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.enabled:
				lLoopListViewLua.enabled = value;
				break;
			case AttributeType.isDragging:
				lLoopListViewLua.IsDraging = value;
				break;
			}
		}
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LLoopListViewLua lLoopListViewLua = mono as LLoopListViewLua;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.moveToItemIndex:
				lLoopListViewLua.MovePanelToItemIndex(value, 0f);
				break;
			case AttributeType.snapToItemIndex:
				lLoopListViewLua.SetSnapTargetItemIndex(value);
				break;
			}
		}
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LLoopListViewLua lLoopListViewLua = mono as LLoopListViewLua;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.horizontalNormalizedPosition:
				lLoopListViewLua.ScrollRect.horizontalNormalizedPosition = value;
				break;
			case AttributeType.verticalNormalizedPosition:
				lLoopListViewLua.ScrollRect.verticalNormalizedPosition = value;
				break;
			}
		}
	}

	public override void SetVector2(Object mono, int linkerType, Vector2 value)
	{
		base.SetVector2(mono, linkerType, value);
		if (!(mono == null))
		{
			LLoopListViewLua lLoopListViewLua = mono as LLoopListViewLua;
			if (linkerType == 30000)
			{
				lLoopListViewLua.ScrollRect.normalizedPosition = value;
			}
		}
	}

	public override void SetActionInt32(Object mono, int linkerType, UnityAction<int> action)
	{
		base.SetActionInt32(mono, linkerType, action);
		if (!(mono == null))
		{
			LLoopListViewLua lLoopListViewLua = mono as LLoopListViewLua;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onSnapItemFinished:
				lLoopListViewLua.OnSnapItemFinished.AddListener(action);
				break;
			case AttributeType.onSnapNearestChanged:
				lLoopListViewLua.OnSnapNearestChanged.AddListener(action);
				break;
			}
		}
	}

	public override void RemoveActionInt32(Object mono, int linkerType, UnityAction<int> action)
	{
		if (!(mono == null))
		{
			LLoopListViewLua lLoopListViewLua = mono as LLoopListViewLua;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onSnapItemFinished:
				lLoopListViewLua.OnSnapItemFinished.RemoveListener(action);
				break;
			case AttributeType.onSnapNearestChanged:
				lLoopListViewLua.OnSnapNearestChanged.RemoveListener(action);
				break;
			}
		}
	}

	public override void SetActionSingle(Object mono, int linkerType, UnityAction<float> action)
	{
		base.SetActionSingle(mono, linkerType, action);
		if (!(mono == null))
		{
			LLoopListViewLua lLoopListViewLua = mono as LLoopListViewLua;
			if (linkerType == 100102)
			{
				lLoopListViewLua.OnScroll.AddListener(action);
			}
		}
	}

	public override void RemoveActionSingle(Object mono, int linkerType, UnityAction<float> action)
	{
		if (!(mono == null))
		{
			LLoopListViewLua lLoopListViewLua = mono as LLoopListViewLua;
			if (linkerType == 100102)
			{
				lLoopListViewLua.OnScroll.RemoveListener(action);
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			LLoopListViewLua obj = mono as LLoopListViewLua;
			obj.OnScroll.RemoveAllListeners();
			obj.OnSnapItemFinished.RemoveAllListeners();
			obj.OnSnapNearestChanged.RemoveAllListeners();
		}
	}
}
