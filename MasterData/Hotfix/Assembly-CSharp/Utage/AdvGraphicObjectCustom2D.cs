using System;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/GraphicObject/AdvGraphicObjectCustom2D")]
public class AdvGraphicObjectCustom2D : AdvGraphicObjectUguiBase
{
	private GameObject currentObject;

	protected override Material Material { get; set; }

	protected override void AddGraphicComponentOnInit()
	{
	}

	internal override bool CheckFailedCrossFade(AdvGraphicInfo grapic)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Unknown opcode: 0xC7*/;
	}

	internal override void ChangeResourceOnDraw(AdvGraphicInfo grapic, float fadeTime, float delay, Action onComplete, EaseType easeType)
	{
		if (LastResource != grapic)
		{
			currentObject = UnityEngine.Object.Instantiate(grapic.File.UnityObject) as GameObject;
			Vector3 localPosition = currentObject.transform.localPosition;
			Vector3 localEulerAngles = currentObject.transform.localEulerAngles;
			Vector3 localScale = currentObject.transform.localScale;
			currentObject.transform.SetParent(transform);
			currentObject.transform.localPosition = localPosition;
			currentObject.transform.localScale = localScale;
			currentObject.transform.localEulerAngles = localEulerAngles;
			LHNGKALMHLN.LBANOHBGCPI(currentObject, gameObject.layer);
			ChangeResourceOnDrawSub(grapic);
			currentObject.gameObject.SetActive(value: false);
		}
		if (LastResource == null)
		{
			ParentObject.FadeIn(fadeTime, delay, () =>
			{
				currentObject.gameObject.SetActive(value: true);
			}, onComplete, easeType);
		}
		else
		{
			onComplete?.Invoke();
		}
	}

	internal virtual void ChangeResourceOnDrawSub(AdvGraphicInfo graphic)
	{
		IAdvGraphicObjectCustom[] componentsInChildren = GetComponentsInChildren<IAdvGraphicObjectCustom>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].ChangeResourceOnDrawSub(graphic);
		}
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

	internal unsafe override void SetCommandArg(AdvCommand command, Action onComplete)
	{
		//IL_0020: Invalid comparison between Unknown and I8
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a->IL0027: Incompatible stack heights: 0 vs 1
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ == /*Error near IL_0004: Stack underflow*/)
		{
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				_ = *(sbyte*)(nint)/*Error near IL_000b: Stack underflow*/;
				/*Error near IL_000b: Invalid branch target*/;
			}
		}
		else
		{
			if (/*Error near IL_001f: Stack underflow*/ != /*Error near IL_001f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0025: Stack underflow*/ >= (long)(ulong)/*Error near IL_0020: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			IAdvGraphicObjectCustomCommand[] array = (IAdvGraphicObjectCustomCommand[])/*Error near IL_0026: Stack underflow*/;
			checked
			{
				_ = /*Error near IL_0027: Stack underflow*/- /*Error near IL_0027: Stack underflow*/;
			}
		}
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public unsafe AdvGraphicObjectCustom2D()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
	}
}
