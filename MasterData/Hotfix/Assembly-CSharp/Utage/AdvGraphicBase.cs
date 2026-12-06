using System;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

public abstract class AdvGraphicBase : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public UguiTransition transition;

		public Action onComplete;

		public _003C_003Ec__DisplayClass25_0()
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
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public UguiTransition transition;

		public Action onComplete;

		public _003C_003Ec__DisplayClass26_0()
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

	internal AdvGraphicObject ParentObject { get; set; }

	internal virtual RectTransform RectTransform { get; }

	internal AdvGraphicLayer Layer => ParentObject.Layer;

	internal AdvEngine Engine => Layer.Manager.Engine;

	protected float PixelsToUnits => Layer.Manager.PixelsToUnits;

	protected AdvGraphicInfo LastResource => ParentObject.LastResource;

	public virtual void Init(AdvGraphicObject parentObject)
	{
		ParentObject = parentObject;
	}

	internal abstract bool CheckFailedCrossFade(AdvGraphicInfo graphic);

	internal abstract void ChangeResourceOnDraw(AdvGraphicInfo graphic, float fadeTime, float delay, Action onComplete, EaseType easeType);

	internal virtual void SetCommandArg(AdvCommand command, Action onComplete)
	{
		onComplete?.Invoke();
	}

	internal virtual void ChangeAnimationState(string animationState, float fadeTime, float delay)
	{
	}

	internal abstract void Scale(AdvGraphicInfo graphic, bool force = false);

	internal abstract void Alignment(Alignment alignment, AdvGraphicInfo graphic);

	internal virtual void Flip(bool flipX, bool flipY)
	{
		if (flipX || flipY)
		{
			UguiFlip component = GetComponent<UguiFlip>();
			if (component != null)
			{
				LHNGKALMHLN.OPLINAHOOBD(component);
			}
			component = gameObject.AddComponent<UguiFlip>();
			component.FlipX = flipX;
			component.FlipY = flipY;
		}
	}

	internal virtual void OnEffectColorsChange(AdvEffectColor color)
	{
		Graphic component = GetComponent<Graphic>();
		if (component != null)
		{
			component.material.SetColor("_Color", color.MulColor);
		}
	}

	public virtual void ChangePattern(string pattern)
	{
	}

	public virtual void RuleFadeIn(AdvEngine engine, AdvTransitionArgs data, Action onComplete)
	{
		_003C_003Ec__DisplayClass25_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass25_0();
		CS_0024_003C_003E8__locals7.onComplete = onComplete;
		CS_0024_003C_003E8__locals7.transition = gameObject.AddComponent<UguiTransition>();
		CS_0024_003C_003E8__locals7.transition.UnscaledTime = Engine.Time.Unscaled;
		CS_0024_003C_003E8__locals7.transition.RuleFadeIn(engine.EffectManager.FindRuleTexture(data.TextureName), data.Vague, isPremultipliedAlpha: false, data.GetSkippedTime(engine), () =>
		{
			LHNGKALMHLN.OPLINAHOOBD(CS_0024_003C_003E8__locals7.transition, EGJMJPGDGIL: false);
			if (CS_0024_003C_003E8__locals7.onComplete != null)
			{
				CS_0024_003C_003E8__locals7.onComplete();
			}
		});
	}

	public virtual void RuleFadeOut(AdvEngine engine, AdvTransitionArgs data, Action onComplete)
	{
		_003C_003Ec__DisplayClass26_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass26_0();
		CS_0024_003C_003E8__locals7.onComplete = onComplete;
		CS_0024_003C_003E8__locals7.transition = gameObject.AddComponent<UguiTransition>();
		CS_0024_003C_003E8__locals7.transition.UnscaledTime = Engine.Time.Unscaled;
		CS_0024_003C_003E8__locals7.transition.RuleFadeOut(engine.EffectManager.FindRuleTexture(data.TextureName), data.Vague, isPremultipliedAlpha: false, data.GetSkippedTime(engine), () =>
		{
			LHNGKALMHLN.OPLINAHOOBD(CS_0024_003C_003E8__locals7.transition, EGJMJPGDGIL: false);
			if (CS_0024_003C_003E8__locals7.onComplete != null)
			{
				CS_0024_003C_003E8__locals7.onComplete();
			}
		});
	}

	public virtual void SkipRuleFade()
	{
		UguiTransition component = gameObject.GetComponent<UguiTransition>();
		if (component == null)
		{
			Debug.LogError("Not found UguiTransition on SkipRuleFade");
		}
		else
		{
			component.SKipRuleFade();
		}
	}

	public virtual void Read(BinaryReader reader)
	{
	}

	public virtual void Write(BinaryWriter writer)
	{
	}

	protected AdvGraphicBase()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
