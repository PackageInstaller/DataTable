using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/GraphicObject/AdvGraphicObjectCustom2DBg")]
public class AdvGraphicObjectCustom2DBg : AdvGraphicObjectUguiBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public AdvBgTransition transition;

		public Action onComplete;

		public _003C_003Ec__DisplayClass12_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CRuleFadeIn_003Eb__0()
		{
			LHNGKALMHLN.OPLINAHOOBD(transition, EGJMJPGDGIL: false);
			if (onComplete != null)
			{
				onComplete();
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public AdvBgTransition transition;

		public Action onComplete;

		public _003C_003Ec__DisplayClass13_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CRuleFadeOut_003Eb__0()
		{
			LHNGKALMHLN.OPLINAHOOBD(transition, EGJMJPGDGIL: false);
			if (onComplete != null)
			{
				onComplete();
			}
		}
	}

	private GameObject currentObject;

	private CanvasGroup canvasGroup;

	private Material fadeInMaterial;

	private Material fadeOutMaterial;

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
			currentObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(grapic.File.Path);
			foreach (Transform item in currentObject.transform)
			{
				switch (GameRoot.Instance.AdapterPlatform)
				{
				case JNPNBDMGFKB.JEJPLLIPMBJ.Mobile:
					if (item.name.EndsWith("PC"))
					{
						item.gameObject.SetActive(value: false);
					}
					if (item.name.EndsWith("Mobile"))
					{
						item.gameObject.SetActive(value: true);
					}
					break;
				case JNPNBDMGFKB.JEJPLLIPMBJ.PC:
					if (item.name.EndsWith("Mobile"))
					{
						item.gameObject.SetActive(value: false);
					}
					if (item.name.EndsWith("PC"))
					{
						item.gameObject.SetActive(value: true);
					}
					break;
				}
			}
			Vector3 localPosition = currentObject.transform.localPosition;
			Vector3 localEulerAngles = currentObject.transform.localEulerAngles;
			Vector3 localScale = currentObject.transform.localScale;
			currentObject.transform.SetParent(transform);
			currentObject.transform.localPosition = localPosition;
			currentObject.transform.localScale = localScale;
			currentObject.transform.localEulerAngles = localEulerAngles;
			LHNGKALMHLN.LBANOHBGCPI(currentObject, gameObject.layer);
			canvasGroup = currentObject.GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				canvasGroup = currentObject.AddComponent<CanvasGroup>();
			}
			if (transform.parent.GetComponent<AdvGraphicObject>() != null)
			{
				currentObject.GetComponent<RectTransform>().sizeDelta = Engine.GraphicManager.BgManager.DefaultLayer.GetComponent<RectTransform>().sizeDelta;
			}
			Image componentInChildren = GetComponentInChildren<Image>();
			if ((bool)componentInChildren)
			{
				Material = UnityEngine.Object.Instantiate(componentInChildren.material);
				componentInChildren.material = Material;
			}
			canvasGroup.alpha = 0f;
		}
		if (LastResource == null)
		{
			ParentObject.FadeIn(fadeTime, delay, () =>
			{
				canvasGroup.alpha = 1f;
			}, onComplete, easeType);
		}
		else
		{
			onComplete?.Invoke();
		}
	}

	internal override void OnEffectColorsChange(AdvEffectColor color)
	{
		Material.SetColor("_Color", color.MulColor);
	}

	public override void RuleFadeIn(AdvEngine engine, AdvTransitionArgs data, Action onComplete)
	{
		_003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass12_0();
		CS_0024_003C_003E8__locals7.onComplete = onComplete;
		CS_0024_003C_003E8__locals7.transition = gameObject.AddComponent<AdvBgTransition>();
		CS_0024_003C_003E8__locals7.transition.DHHDKOGNDKF = Engine.Time.Unscaled;
		if (!string.IsNullOrEmpty(data.TextureName))
		{
			fadeInMaterial = Singleton<JIHMNDGPNMF>.Instance.FIBNLCPAECP(data.TextureName);
		}
		CS_0024_003C_003E8__locals7.transition.FFHIKPPMJHA(fadeInMaterial, data.TargetVar, data.GetSkippedTime(engine), data.Delay, data.Multi, () =>
		{
			LHNGKALMHLN.OPLINAHOOBD(CS_0024_003C_003E8__locals7.transition, EGJMJPGDGIL: false);
			if (CS_0024_003C_003E8__locals7.onComplete != null)
			{
				CS_0024_003C_003E8__locals7.onComplete();
			}
		});
	}

	public override void RuleFadeOut(AdvEngine engine, AdvTransitionArgs data, Action onComplete)
	{
		_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass13_0();
		CS_0024_003C_003E8__locals7.onComplete = onComplete;
		CS_0024_003C_003E8__locals7.transition = gameObject.AddComponent<AdvBgTransition>();
		CS_0024_003C_003E8__locals7.transition.DHHDKOGNDKF = Engine.Time.Unscaled;
		if (!string.IsNullOrEmpty(data.TextureName))
		{
			fadeOutMaterial = Singleton<JIHMNDGPNMF>.Instance.FIBNLCPAECP(data.TextureName);
		}
		CS_0024_003C_003E8__locals7.transition.COLHMLNDJJL(fadeOutMaterial, data.TargetVar, data.GetSkippedTime(engine), data.Delay, data.Multi, () =>
		{
			LHNGKALMHLN.OPLINAHOOBD(CS_0024_003C_003E8__locals7.transition, EGJMJPGDGIL: false);
			if (CS_0024_003C_003E8__locals7.onComplete != null)
			{
				CS_0024_003C_003E8__locals7.onComplete();
			}
		});
	}

	public override void SkipRuleFade()
	{
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0003: Invalid comparison between Unknown and Obj
		//IL_000b: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			object obj = ((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
			if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0005: Stack underflow*/) > Unsafe.As<object, UIntPtr>(ref obj))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0010: Stack underflow*/ >= 7)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0012: Stack underflow*/ <= /*Error near IL_0012: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0017: Stack underflow*/ <= /*Error near IL_0017: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0017: Unknown opcode: 0xBF*/;
		}
		if (/*Error near IL_001f: Stack underflow*/ < /*Error near IL_001f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0025: Stack underflow*/ < 8)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0027: Stack underflow*/ > /*Error near IL_0027: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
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

	private void OnDestroy()
	{
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(fadeInMaterial);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(fadeOutMaterial);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(currentObject);
	}

	public unsafe AdvGraphicObjectCustom2DBg()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
	}
}
