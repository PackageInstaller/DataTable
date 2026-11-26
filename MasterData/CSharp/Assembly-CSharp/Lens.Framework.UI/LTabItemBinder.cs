using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LTabItem))]
public class LTabItemBinder : BinderBase
{
	public enum AttributeType
	{
		itemId = 10004,
		enabled = 20003,
		interactable = 30003,
		onClick = 40100
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LTabItem lTabItem = mono as LTabItem;
			if (linkerType == 10004)
			{
				lTabItem.id = value;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LTabItem lTabItem = mono as LTabItem;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.enabled:
				lTabItem.enabled = value;
				break;
			case AttributeType.interactable:
				lTabItem.interactable = value;
				break;
			}
		}
	}

	public override void SetAction(Object mono, int linkerType, UnityAction action)
	{
		base.SetAction(mono, linkerType, action);
		if (!(mono == null))
		{
			LTabItem lTabItem = mono as LTabItem;
			if (linkerType == 40100)
			{
				lTabItem.onClick.AddListener(action);
			}
		}
	}

	public override void RemoveAction(Object mono, int linkerType, UnityAction action)
	{
		if (!(mono == null))
		{
			LTabItem lTabItem = mono as LTabItem;
			if (linkerType == 40100)
			{
				lTabItem.onClick.RemoveListener(action);
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as LTabItem).onClick.RemoveAllListeners();
		}
	}
}
