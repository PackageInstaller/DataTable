using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/GraphicObject/AdvGraphicObjectRawImage")]
public class AdvGraphicObjectRawImage : AdvGraphicObjectUguiBase, IAdvCrossFadeImageObject
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public AdvGraphicObjectRawImage _003C_003E4__this;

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

		internal void _003CRestartCrossFade_003Eb__0()
		{
			_003C_003E4__this.ReleaseCrossFadeReference();
			onComplete();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass28_0
	{
		public AdvBgTransition transition;

		public Action onComplete;

		public _003C_003Ec__DisplayClass28_0()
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
	private sealed class _003C_003Ec__DisplayClass29_0
	{
		public AdvBgTransition transition;

		public Action onComplete;

		public _003C_003Ec__DisplayClass29_0()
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

	private Material _material;

	private Material fadeInMaterial;

	private Material fadeOutMaterial;

	private UguiCrossFadeRawImage crossFade;

	private AssetFileReference crossFadeReference;

	private CanvasGroup canvasGroup;

	internal override RectTransform RectTransform => transform as RectTransform;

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

	private RawImage RawImage { get; set; }

	public bool IsCrossFading
	{
		get
		{
			if (crossFade == null)
			{
				return false;
			}
			return true;
		}
	}

	private void ReleaseCrossFadeReference()
	{
		if (crossFadeReference != null)
		{
			UnityEngine.Object.DestroyImmediate(crossFadeReference);
			crossFadeReference = null;
		}
		if (crossFade != null)
		{
			LHNGKALMHLN.OPLINAHOOBD(crossFade);
			crossFade = null;
		}
	}

	protected override void AddGraphicComponentOnInit()
	{
		RawImage = LHNGKALMHLN.FPDNHHIDDEA<RawImage>(this);
		canvasGroup = LHNGKALMHLN.FPDNHHIDDEA<CanvasGroup>(this);
	}

	internal override bool CheckFailedCrossFade(AdvGraphicInfo graphic)
	{
		return !EnableCrossFade(graphic);
	}

	internal override void ChangeResourceOnDraw(AdvGraphicInfo graphic, float fadeTime, float delay, Action onComplete, EaseType easeType)
	{
		if (string.IsNullOrEmpty(graphic.SubFileName))
		{
			Material = graphic.RenderTextureSetting.GetRenderMaterialIfEnable(Material);
		}
		else
		{
			_material = Singleton<JIHMNDGPNMF>.Instance.FIBNLCPAECP(graphic.SubFileName);
			Material = new Material(_material);
		}
		bool flag = TryCreateCrossFadeImage(fadeTime, graphic);
		if (!flag)
		{
			ReleaseCrossFadeReference();
		}
		RawImage.texture = graphic.File.Texture;
		RawImage.SetNativeSize();
		if (!flag)
		{
			canvasGroup.alpha = 0f;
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

	internal override void Scale(AdvGraphicInfo graphic, bool force = false)
	{
		RectTransform rectTransform = transform as RectTransform;
		if (force)
		{
			float a = (float)Screen.width / LHNGKALMHLN.IJDGAKAGOLI(rectTransform) * graphic.Scale.x / (float)Screen.height * LHNGKALMHLN.LMMECNLGAOD(rectTransform);
			float b = (float)Screen.height / LHNGKALMHLN.LMMECNLGAOD(rectTransform) * graphic.Scale.x / (float)Screen.width * LHNGKALMHLN.IJDGAKAGOLI(rectTransform);
			rectTransform.localScale = Vector3.one * Mathf.Max(a, b);
		}
		else if (Layer.LayerType == AdvLayerSettingData.LayerType.Bg && graphic.Scale.x * LHNGKALMHLN.IJDGAKAGOLI(rectTransform) < ParentObject.rectTransform.rect.width && graphic.Scale.y * LHNGKALMHLN.LMMECNLGAOD(rectTransform) > ParentObject.rectTransform.rect.height)
		{
			rectTransform.localScale = Vector3.one * ParentObject.rectTransform.rect.width / LHNGKALMHLN.IJDGAKAGOLI(rectTransform) * graphic.Scale.x / ParentObject.rectTransform.rect.height * LHNGKALMHLN.LMMECNLGAOD(rectTransform);
		}
		else
		{
			rectTransform.localScale = graphic.Scale;
		}
	}

	protected bool TryCreateCrossFadeImage(float fadeTime, AdvGraphicInfo graphic)
	{
		if (LastResource == null)
		{
			return false;
		}
		if (EnableCrossFade(graphic))
		{
			StartCrossFadeImage(fadeTime);
			return true;
		}
		return false;
	}

	protected bool EnableCrossFade(AdvGraphicInfo graphic)
	{
		Texture texture = graphic.File.Texture;
		if (texture == null)
		{
			return false;
		}
		if (RawImage.texture == null)
		{
			return false;
		}
		if (RawImage.rectTransform.pivot == graphic.Pivot && RawImage.texture.width == texture.width)
		{
			return RawImage.texture.height == texture.height;
		}
		return false;
	}

	internal void StartCrossFadeImage(float time)
	{
		Texture texture = LastResource.File.Texture;
		ReleaseCrossFadeReference();
		crossFadeReference = gameObject.AddComponent<AssetFileReference>();
		crossFadeReference.Init(LastResource.File);
		crossFade = gameObject.AddComponent<UguiCrossFadeRawImage>();
		crossFade.Timer.Unscaled = Engine.Time.Unscaled;
		crossFade.CrossFade(texture, time, () =>
		{
			ReleaseCrossFadeReference();
		});
	}

	internal void CaptureCamera(Camera camera)
	{
		RawImage.enabled = false;
		CaptureCamera captureCamera = camera.gameObject.AddComponent<CaptureCamera>();
		captureCamera.enabled = true;
		captureCamera.OnCaptured.AddListener(OnCaptured);
	}

	private void OnCaptured(CaptureCamera captureCamera)
	{
		RawImage.enabled = true;
		RawImage.texture = captureCamera.CaptureImage;
		LetterBoxCamera component = captureCamera.GetComponent<LetterBoxCamera>();
		if (component != null)
		{
			LHNGKALMHLN.FHOHKHLGAMM(RawImage.rectTransform, component.CurrentSize);
			if (component.Zoom2D != 1f)
			{
				int num = 1 << gameObject.layer;
				if ((component.CachedCamera.cullingMask & num) != 0)
				{
					Vector2 zoom2DCenter = component.Zoom2DCenter;
					zoom2DCenter.x /= component.CurrentSize.x;
					zoom2DCenter.y /= component.CurrentSize.y;
					zoom2DCenter = -zoom2DCenter + Vector2.one * 0.5f;
					RawImage.rectTransform.pivot = zoom2DCenter;
					RawImage.rectTransform.localScale = Vector3.one / component.Zoom2D;
				}
			}
		}
		else
		{
			LHNGKALMHLN.FHOHKHLGAMM(RawImage.rectTransform, Screen.width, Screen.height);
		}
		captureCamera.OnCaptured.RemoveListener(OnCaptured);
		UnityEngine.Object.Destroy(captureCamera);
	}

	public void RestartCrossFade(float fadeTime, Action onComplete)
	{
		_003C_003Ec__DisplayClass27_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass27_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.onComplete = onComplete;
		if (crossFade == null)
		{
			Debug.LogError("CrossFadeComponent is not found", this);
			return;
		}
		crossFade.Restart(fadeTime, () =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.ReleaseCrossFadeReference();
			CS_0024_003C_003E8__locals4.onComplete();
		});
	}

	public override void RuleFadeIn(AdvEngine engine, AdvTransitionArgs data, Action onComplete)
	{
		_003C_003Ec__DisplayClass28_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass28_0();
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
		_003C_003Ec__DisplayClass29_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass29_0();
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

	public void SkipCrossFade()
	{
		if (crossFade == null)
		{
			Debug.LogError("CrossFadeComponent is not found", this);
		}
		else
		{
			crossFade.Timer.SkipToEnd();
		}
	}

	private void OnDestroy()
	{
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(fadeInMaterial);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(fadeOutMaterial);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(_material);
	}

	public unsafe AdvGraphicObjectRawImage()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
	}
}
