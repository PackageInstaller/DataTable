using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LTextNumAnim))]
public class LTextNumAnimBinder : BinderBase
{
	public enum AttributeType
	{
		from = 10004,
		to = 20004,
		fromUseCurrentText = 30003,
		animFinishedCallback = 40100,
		fixedPadZerosNum = 50004,
		enableAnim = 60003
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LTextNumAnim lTextNumAnim = mono as LTextNumAnim;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.fromUseCurrentText:
				lTextNumAnim.fromUseCurrentText = value;
				break;
			case AttributeType.enableAnim:
				lTextNumAnim.enableAnim = value;
				break;
			}
		}
	}

	public override void SetAction(Object mono, int linkerType, UnityAction action)
	{
		base.SetAction(mono, linkerType, action);
		if (!(mono == null))
		{
			LTextNumAnim lTextNumAnim = mono as LTextNumAnim;
			if (linkerType == 40100)
			{
				lTextNumAnim.animFinishedCallback = action;
			}
		}
	}

	public override void RemoveAction(Object mono, int linkerType, UnityAction action)
	{
		if (!(mono == null))
		{
			LTextNumAnim lTextNumAnim = mono as LTextNumAnim;
			if (!(lTextNumAnim == null) && linkerType == 40100)
			{
				lTextNumAnim.animFinishedCallback = null;
			}
		}
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LTextNumAnim lTextNumAnim = mono as LTextNumAnim;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.to:
				lTextNumAnim.to = value;
				break;
			case AttributeType.from:
				lTextNumAnim.from = value;
				break;
			case AttributeType.fixedPadZerosNum:
				lTextNumAnim.fixedPadZerosNum = value;
				break;
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as LTextNumAnim).animFinishedCallback = null;
		}
	}
}
