using System;
using CustomLive2d;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/GraphicObject/AdvGraphicObjectCustom")]
public class AdvGraphicObjectCustom : AdvGraphicObjectPrefabBase
{
	protected SpriteRenderer sprite;

	protected override void ChangeResourceOnDrawSub(AdvGraphicInfo graphic)
	{
		IAdvGraphicObjectCustom[] componentsInChildren = GetComponentsInChildren<IAdvGraphicObjectCustom>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].ChangeResourceOnDrawSub(graphic);
		}
	}

	internal override void ChangeResourceOnDraw(AdvGraphicInfo grapic, float fadeTime, float delay, Action onComplete, EaseType easeType)
	{
		base.ChangeResourceOnDraw(grapic, fadeTime, delay, onComplete, easeType);
		currentObject?.SetActive(value: true);
	}

	internal override void OnEffectColorsChange(AdvEffectColor color)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and F4
		//IL_0015: Invalid comparison between Unknown and F4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d->IL001d: Incompatible stack heights: 2 vs 0
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_000e: Stack underflow*/ < 0.18659686f)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_0017: Stack underflow*/ >= 4.1497636E-08f)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0019: Stack underflow*/ != /*Error near IL_0019: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001b: Stack underflow*/ > /*Error near IL_001b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_001c: Stack underflow*// /*Error near IL_001c: Stack underflow*/;
			/*Error near IL_001c: ldarg 3 (out-of-bounds)*/;
		}
		checked
		{
			_ = /*Error near IL_001e: Stack underflow*/* /*Error near IL_001e: Stack underflow*/;
			/*Error near IL_001e: Read out of bounds.*/;
		}
	}

	internal override void Scale(AdvGraphicInfo graphic, bool force = false)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ != checked((byte)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	protected override bool IsOnlyChangeAnimationState(AdvGraphicInfo grapic)
	{
		if (LastResource == null)
		{
			return false;
		}
		if (LastResource == grapic)
		{
			return true;
		}
		if (LastResource.File == grapic.File)
		{
			return true;
		}
		return false;
	}

	internal override void SetCommandArg(AdvCommand command, Action onComplete)
	{
		AdvEngineController.IMEHFOJFKKB.IGNNHHJGMAI(IDJOLHPECMD: true);
		IAdvGraphicObjectCustomCommand[] componentsInChildren = GetComponentsInChildren<IAdvGraphicObjectCustomCommand>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].SetCommandArg(command, onComplete);
		}
	}

	internal override void ChangeAnimationState(string animationStateName, float fadeTime, float delay)
	{
		CustomLive2dGraphicObject[] componentsInChildren = GetComponentsInChildren<CustomLive2dGraphicObject>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].GGDJNBLADFD(animationStateName);
		}
	}

	public AdvGraphicObjectCustom()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}
}
