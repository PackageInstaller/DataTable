using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(CanvasGroup))]
public class CanvasGroupBinder : BinderBase
{
	public enum AttributeType
	{
		alpha = 10006,
		interactable = 20003,
		blocksRaycasts = 30003,
		ignoreParentGroups = 40003
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			CanvasGroup canvasGroup = mono as CanvasGroup;
			if (linkerType == 10006)
			{
				canvasGroup.alpha = value;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			CanvasGroup canvasGroup = mono as CanvasGroup;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.interactable:
				canvasGroup.interactable = value;
				break;
			case AttributeType.blocksRaycasts:
				canvasGroup.blocksRaycasts = value;
				break;
			case AttributeType.ignoreParentGroups:
				canvasGroup.ignoreParentGroups = value;
				break;
			}
		}
	}
}
