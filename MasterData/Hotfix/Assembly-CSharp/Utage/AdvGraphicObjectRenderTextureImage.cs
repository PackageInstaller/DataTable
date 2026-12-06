using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/GraphicObject/AdvGraphicObjectRenderTextureImage")]
public class AdvGraphicObjectRenderTextureImage : AdvGraphicObjectUguiBase, IAdvCrossFadeImageObject
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public AdvUguiTransition transition;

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
	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public AdvUguiTransition transition;

		public Action onComplete;

		public _003C_003Ec__DisplayClass27_0()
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public AdvGraphicObjectRenderTextureImage _003C_003E4__this;

		public Action onComplete;

		public _003C_003Ec__DisplayClass32_0()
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

		internal void _003CRestartCrossFade_003Eb__0()
		{
			_003C_003E4__this.ReleaseTemporary();
			onComplete();
		}
	}

	private RenderTexture copyTemporary;

	protected override Material Material
	{
		get
		{
			return RawImage.material;
		}
		set
		{
			RawImage.material = value;
		}
	}

	public AdvRenderTextureSpace RenderTextureSpace { get; private set; }

	private UguiCrossFadeRawImage CrossFade { get; set; }

	public RawImage RawImage { get; private set; }

	public CanvasGroup CanvasGroup { get; private set; }

	public bool IsCrossFading
	{
		get
		{
			if (CrossFade == null)
			{
				return false;
			}
			return true;
		}
	}

	private void ReleaseTemporary()
	{
		if (copyTemporary != null)
		{
			RenderTexture.ReleaseTemporary(copyTemporary);
			copyTemporary = null;
		}
		if (CrossFade != null)
		{
			LHNGKALMHLN.OPLINAHOOBD(CrossFade);
			CrossFade = null;
		}
	}

	private void OnDestroy()
	{
		if (copyTemporary != null)
		{
			RenderTexture.ReleaseTemporary(copyTemporary);
			copyTemporary = null;
		}
	}

	protected override void AddGraphicComponentOnInit()
	{
	}

	internal void Init(AdvRenderTextureSpace renderTextureSpace)
	{
		RenderTextureSpace = renderTextureSpace;
		RawImage = LHNGKALMHLN.FPDNHHIDDEA<RawImage>(gameObject);
		CanvasGroup = LHNGKALMHLN.FPDNHHIDDEA<CanvasGroup>(gameObject);
		switch (renderTextureSpace.RenderTextureType)
		{
		case AdvRenderTextureMode.Image:
			Material = new Material(ShaderManager.DrawByRenderTexture);
			break;
		case AdvRenderTextureMode.Custom:
			Material = new Material(ShaderManager.RenderTextureExt);
			break;
		}
		RawImage.texture = RenderTextureSpace.RenderTexture;
		RawImage.SetNativeSize();
		RawImage.rectTransform.localScale = Vector3.one;
	}

	internal override bool CheckFailedCrossFade(AdvGraphicInfo graphic)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	internal override void ChangeResourceOnDraw(AdvGraphicInfo graphic, float fadeTime, float delay, Action onComplete, EaseType easeType)
	{
		bool flag = TryCreateCrossFadeImage(fadeTime, graphic);
		if (!flag)
		{
			ReleaseTemporary();
		}
		RawImage.texture = RenderTextureSpace.RenderTexture;
		AdvRenderTextureSetting setting = RenderTextureSpace.Setting;
		LHNGKALMHLN.PNKHBCMAHLG(RawImage.rectTransform, setting.RenderTextureSize.x / setting.RenderTextureScale);
		LHNGKALMHLN.BACAOAGGCMG(RawImage.rectTransform, setting.RenderTextureSize.y / setting.RenderTextureScale);
		if (!flag && LastResource == null)
		{
			if (delay > 0f)
			{
				CanvasGroup.alpha = 0f;
			}
			ParentObject.FadeIn(fadeTime, delay, () =>
			{
				CanvasGroup.alpha = 1f;
			}, onComplete, easeType);
		}
		else
		{
			onComplete?.Invoke();
		}
	}

	public override void RuleFadeIn(AdvEngine engine, AdvTransitionArgs data, Action onComplete)
	{
		_003C_003Ec__DisplayClass26_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass26_0();
		CS_0024_003C_003E8__locals7.onComplete = onComplete;
		CS_0024_003C_003E8__locals7.transition = gameObject.AddComponent<AdvUguiTransition>();
		CS_0024_003C_003E8__locals7.transition.DHHDKOGNDKF = Engine.Time.Unscaled;
		CS_0024_003C_003E8__locals7.transition.FFHIKPPMJHA(null, data.TargetVar, data.GetSkippedTime(engine), data.Delay, data.Multi, () =>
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
		_003C_003Ec__DisplayClass27_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass27_0();
		CS_0024_003C_003E8__locals7.onComplete = onComplete;
		CS_0024_003C_003E8__locals7.transition = gameObject.AddComponent<AdvUguiTransition>();
		CS_0024_003C_003E8__locals7.transition.DHHDKOGNDKF = Engine.Time.Unscaled;
		CS_0024_003C_003E8__locals7.transition.COLHMLNDJJL(null, data.TargetVar, data.GetSkippedTime(engine), data.Delay, data.Multi, () =>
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
		AdvUguiTransition component = gameObject.GetComponent<AdvUguiTransition>();
		if (component == null)
		{
			Debug.LogError("Not found UguiTransition on SkipRuleFade");
		}
		else
		{
			component.EIMPFKIJNNH();
		}
	}

	protected bool TryCreateCrossFadeImage(float time, AdvGraphicInfo graphic)
	{
		if (LastResource == null)
		{
			return false;
		}
		if (RawImage.texture == null)
		{
			return false;
		}
		ReleaseTemporary();
		Material material = Material;
		copyTemporary = LHNGKALMHLN.KOLNPNAFANO(RenderTextureSpace.RenderTexture, 0);
		CrossFade = gameObject.AddComponent<UguiCrossFadeRawImage>();
		CrossFade.Timer.Unscaled = Engine.Time.Unscaled;
		CrossFade.Material = material;
		CrossFade.CrossFade(copyTemporary, time, () =>
		{
			ReleaseTemporary();
		});
		return true;
	}

	public void RestartCrossFade(float fadeTime, Action onComplete)
	{
		_003C_003Ec__DisplayClass32_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass32_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.onComplete = onComplete;
		if (CrossFade == null)
		{
			Debug.LogError("CrossFadeComponent is not found", this);
			return;
		}
		CrossFade.Restart(fadeTime, () =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.ReleaseTemporary();
			CS_0024_003C_003E8__locals4.onComplete();
		});
	}

	public void SkipCrossFade()
	{
		if (CrossFade == null)
		{
			Debug.LogError("CrossFadeComponent is not found", this);
		}
		else
		{
			CrossFade.Timer.SkipToEnd();
		}
	}

	public unsafe AdvGraphicObjectRenderTextureImage()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
	}
}
