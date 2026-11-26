using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LTabGroup))]
public class LTabGroupBinder : BinderBase
{
	public enum AttributeType
	{
		selectedItemId = 10004,
		onSelectTabId = 20103
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LTabGroup lTabGroup = mono as LTabGroup;
			if (linkerType == 10004)
			{
				lTabGroup.SelectItemById(value);
			}
		}
	}

	public override void SetActionInt32(Object mono, int linkerType, UnityAction<int> action)
	{
		base.SetActionInt32(mono, linkerType, action);
		if (!(mono == null))
		{
			LTabGroup lTabGroup = mono as LTabGroup;
			if (linkerType == 20103)
			{
				lTabGroup.onSelectTabId.AddListener(action);
			}
		}
	}

	public override void RemoveActionInt32(Object mono, int linkerType, UnityAction<int> action)
	{
		if (!(mono == null))
		{
			LTabGroup lTabGroup = mono as LTabGroup;
			if (linkerType == 20103)
			{
				lTabGroup.onSelectTabId.RemoveListener(action);
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as LTabGroup).onSelectTabId.RemoveAllListeners();
		}
	}
}
