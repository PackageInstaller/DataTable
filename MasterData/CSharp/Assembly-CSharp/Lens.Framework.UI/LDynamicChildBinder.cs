using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LDynamicChild))]
public class LDynamicChildBinder : BinderBase
{
	public enum AttributeType
	{
		title = 10005,
		spriteName = 20005,
		outAnim = 30005,
		onClick = 40100,
		onDisable = 50100,
		spriteColor = 60007,
		assetName = 70005
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		if (!(mono == null))
		{
			LDynamicChild lDynamicChild = mono as LDynamicChild;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.title:
				lDynamicChild.SetTitle(value);
				break;
			case AttributeType.spriteName:
				lDynamicChild.SetIcon(value);
				break;
			case AttributeType.outAnim:
				lDynamicChild.m_AnimOut = value;
				break;
			case AttributeType.assetName:
				lDynamicChild.SetPrefab(value);
				break;
			}
		}
	}

	public override void SetColor(Object mono, int linkerType, Color value)
	{
		base.SetColor(mono, linkerType, value);
		if (!(mono == null))
		{
			LDynamicChild lDynamicChild = mono as LDynamicChild;
			if (linkerType == 60007)
			{
				lDynamicChild.SetSpriteColor(value);
			}
		}
	}

	public override void SetAction(Object mono, int linkerType, UnityAction action)
	{
		base.SetAction(mono, linkerType, action);
		if (!(mono == null))
		{
			LDynamicChild lDynamicChild = mono as LDynamicChild;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onClick:
				lDynamicChild.AddClickListener(action);
				break;
			case AttributeType.onDisable:
				lDynamicChild.AddDisableListener(action);
				break;
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as LDynamicChild).ClearListener();
		}
	}
}
