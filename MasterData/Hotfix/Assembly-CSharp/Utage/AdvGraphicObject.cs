using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[RequireComponent(typeof(RectTransform))]
[AddComponentMenu("Utage/ADV/Internal/AdvGraphicObject")]
public class AdvGraphicObject : MonoBehaviour, IAdvFadeSkippable, IAdvFade
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass76_0
	{
		public Action onStart;

		public AdvGraphicObject _003C_003E4__this;

		public float begin;

		public float end;

		public EaseType easeType;

		public Action onComplete;

		public _003C_003Ec__DisplayClass76_0()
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

		internal void _003CFadeIn_003Eb__0(Timer x)
		{
			if (onStart != null)
			{
				onStart();
			}
		}

		internal void _003CFadeIn_003Eb__1(Timer x)
		{
			_003C_003E4__this.EffectColor.FadeAlpha = x.GetCurve(begin, end, easeType);
		}

		internal void _003CFadeIn_003Eb__2(Timer x)
		{
			_003C_003E4__this.EffectColor.FadeAlpha = end;
			if (onComplete != null)
			{
				onComplete();
			}
			_003C_003E4__this.IsFadingIn = false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass79_0
	{
		public Action onStart;

		public AdvGraphicObject _003C_003E4__this;

		public float begin;

		public float end;

		public Action onComplete;

		public _003C_003Ec__DisplayClass79_0()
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

		internal void _003CFadeOut_Internal_003Eb__0(Timer x)
		{
			if (onStart != null)
			{
				onStart();
			}
			if (_003C_003E4__this.TargetObject is AdvGraphicObjectCustom2DSoundOnly advGraphicObjectCustom2DSoundOnly)
			{
				advGraphicObjectCustom2DSoundOnly.GetComponentInChildren<Animator>().SetTrigger("FadeOut");
			}
		}

		internal void _003CFadeOut_Internal_003Eb__1(Timer x)
		{
			_003C_003E4__this.EffectColor.FadeAlpha = x.GetCurve(begin, end);
		}

		internal void _003CFadeOut_Internal_003Eb__2(Timer x)
		{
			_003C_003E4__this.EffectColor.FadeAlpha = end;
			_003C_003E4__this.Clear();
			if (onComplete != null)
			{
				onComplete();
			}
			_003C_003E4__this.IsFadingOut = false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass80_0
	{
		public Action onStart;

		public AdvGraphicObject _003C_003E4__this;

		public float begin;

		public float end;

		public Action onComplete;

		public _003C_003Ec__DisplayClass80_0()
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

		internal void _003CFadeOutCor_003Eb__0(Timer x)
		{
			if (onStart != null)
			{
				onStart();
			}
		}

		internal void _003CFadeOutCor_003Eb__1(Timer x)
		{
			_003C_003E4__this.EffectColor.FadeAlpha = x.GetCurve(begin, end);
		}

		internal void _003CFadeOutCor_003Eb__2(Timer x)
		{
			_003C_003E4__this.EffectColor.FadeAlpha = end;
			_003C_003E4__this.Clear();
			if (onComplete != null)
			{
				onComplete();
			}
			_003C_003E4__this.IsFadingOut = false;
		}
	}

	[CompilerGenerated]
	private sealed class _003CFadeOutCor_003Ed__80 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Action onStart;

		public AdvGraphicObject _003C_003E4__this;

		public Action onComplete;

		public float delay;

		public float time;

		private _003C_003Ec__DisplayClass80_0 _003C_003E8__1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Read out of bounds.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public _003CFadeOutCor_003Ed__80(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AdvGraphicObject advGraphicObject = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
			}
			else
			{
				_003C_003E1__state = -1;
				_003C_003E8__1 = new _003C_003Ec__DisplayClass80_0();
				_003C_003E8__1.onStart = onStart;
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.onComplete = onComplete;
				if (advGraphicObject.TargetObject == null)
				{
					if (_003C_003E8__1.onComplete != null)
					{
						_003C_003E8__1.onComplete();
					}
					return false;
				}
				_003C_003E8__1.begin = advGraphicObject.EffectColor.FadeAlpha;
				_003C_003E8__1.end = 0f;
				if (!(delay > advGraphicObject.FadeTimer.Duration))
				{
					advGraphicObject.FadeTimer.SkipToEnd();
					goto IL_0110;
				}
				delay -= advGraphicObject.FadeTimer.Duration;
			}
			if (advGraphicObject.FadeTimer.IsPlaying)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_0110;
			IL_0110:
			if (!advGraphicObject.gameObject.activeInHierarchy)
			{
				return false;
			}
			advGraphicObject.IsFadingOut = true;
			advGraphicObject.FadeTimer.StartTimer(time, advGraphicObject.Engine.Time.Unscaled, (Timer x) =>
			{
				if (_003C_003E8__1.onStart != null)
				{
					_003C_003E8__1.onStart();
				}
			}, (Timer x) =>
			{
				_003C_003E8__1._003C_003E4__this.EffectColor.FadeAlpha = x.GetCurve(_003C_003E8__1.begin, _003C_003E8__1.end);
			}, (Timer x) =>
			{
				_003C_003E8__1._003C_003E4__this.EffectColor.FadeAlpha = _003C_003E8__1.end;
				_003C_003E8__1._003C_003E4__this.Clear();
				if (_003C_003E8__1.onComplete != null)
				{
					_003C_003E8__1.onComplete();
				}
				_003C_003E8__1._003C_003E4__this.IsFadingOut = false;
			}, delay);
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass81_0
	{
		public Action onStart;

		public AdvGraphicObject _003C_003E4__this;

		public Vector3 begin;

		public Vector3 end;

		public Action onComplete;

		public _003C_003Ec__DisplayClass81_0()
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

		internal void _003CMoveToTarget_003Eb__0(Timer x)
		{
			onStart?.Invoke();
		}

		internal void _003CMoveToTarget_003Eb__1(Timer x)
		{
			_003C_003E4__this.rectTransform.localPosition = x.GetCurve(begin, end);
		}

		internal void _003CMoveToTarget_003Eb__2(Timer x)
		{
			_003C_003E4__this.rectTransform.localPosition = end;
			onComplete?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass82_0
	{
		public Action onStart;

		public Graphic graphic;

		public string target;

		public float from;

		public float to;

		public Action onComplete;

		public _003C_003Ec__DisplayClass82_0()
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

		internal void _003CSetShaderFloat_003Eb__0(Timer x)
		{
			onStart?.Invoke();
		}

		internal void _003CSetShaderFloat_003Eb__1(Timer x)
		{
			graphic?.material?.SetFloat(target, Mathf.Lerp(from, to, x.Time01));
		}

		internal void _003CSetShaderFloat_003Eb__2(Timer x)
		{
			graphic?.material?.SetFloat(target, to);
			onComplete?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass83_0
	{
		public Action onStart;

		public AdvGraphicObject _003C_003E4__this;

		public Color from;

		public Color to;

		public Action onComplete;

		public _003C_003Ec__DisplayClass83_0()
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

		internal void _003CSetShaderColor_003Eb__0(Timer x)
		{
			onStart?.Invoke();
		}

		internal void _003CSetShaderColor_003Eb__1(Timer x)
		{
			_003C_003E4__this.EffectColor.Custom2Color = Color.Lerp(from, to, x.Time01);
		}

		internal void _003CSetShaderColor_003Eb__2(Timer x)
		{
			_003C_003E4__this.EffectColor.Custom2Color = to;
			onComplete?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass90_0
	{
		public Action onComplete;

		public AdvTransitionArgs data;

		public AdvGraphicObject _003C_003E4__this;

		public _003C_003Ec__DisplayClass90_0()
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
			if (onComplete != null)
			{
				onComplete();
			}
			if (data.Clear)
			{
				_003C_003E4__this.Clear();
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass113_0
	{
		public AdvGraphicObject _003C_003E4__this;

		public AdvGraphicInfo graphic;

		public byte[] buffer;

		public _003C_003Ec__DisplayClass113_0()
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

		internal void _003CRead_003Eb__0()
		{
			_003C_003E4__this.TargetObject.gameObject.SetActive(value: true);
			_003C_003E4__this.SetGraphicOnSaveDataRead(graphic);
			BinaryUtil.BinaryRead(buffer, _003C_003E4__this.Read);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass117_0
	{
		public Action onComplete;

		public _003C_003Ec__DisplayClass117_0()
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

		internal void _003CAddPrefabEffect_003Eb__1(Timer t)
		{
			onComplete?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass117_1
	{
		public CanvasGroup canvasGroup;

		public _003C_003Ec__DisplayClass117_1()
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

		internal void _003CAddPrefabEffect_003Eb__0(Timer t)
		{
			canvasGroup.alpha = 1f;
		}
	}

	private AdvGraphicLoader loader;

	protected AdvGraphicLayer layer;

	private AdvEffectColor effectColor;

	private readonly List<AdvGraphicObject> swapFadeObjects = new List<AdvGraphicObject>();

	private Material matLight;

	private Material matLightAsset;

	private Material matDelight;

	private Material matDelightAsset;

	private List<Timer> timers;

	private int lastScreenWidth;

	private int lastScreenHeight;

	private RectTransform leftRectTransform;

	private RectTransform rightRectTransform;

	private const int Version = 2;

	private const int Version1 = 1;

	private const int Version0 = 0;

	public AdvGraphicLoader Loader => LHNGKALMHLN.EDMFCKNEDOJ(this, ref loader);

	public AdvGraphicLayer Layer
	{
		get
		{
			return layer;
		}
		internal set
		{
			layer = value;
		}
	}

	public AdvEngine Engine => Layer.Manager.Engine;

	public AdvGraphicInfo LastResource { get; private set; }

	public float PixelsToUnits => Layer.Manager.PixelsToUnits;

	public bool EnableRenderTexture
	{
		get
		{
			if (LastResource != null)
			{
				return LastResource.RenderTextureSetting.EnableRenderTexture;
			}
			return false;
		}
	}

	public AdvGraphicBase TargetObject { get; private set; }

	public AdvGraphicBase RenderObject { get; private set; }

	public AdvRenderTextureSpace RenderTextureSpace { get; private set; }

	public List<Timer> Timers => timers;

	public Timer FadeTimer { get; private set; }

	public Timer FadeOutTimer { get; private set; }

	public Timer ShaderTimer { get; private set; }

	public Timer EffectTimer { get; private set; }

	public AdvEffectColor EffectColor => LHNGKALMHLN.EDMFCKNEDOJ(this, ref effectColor);

	public RectTransform rectTransform { get; private set; }

	public bool IsFadingOut { get; protected set; }

	public bool IsFadingIn { get; protected set; }

	internal bool IsFading
	{
		get
		{
			if (TargetObject is IAdvCrossFadeImageObject { IsCrossFading: not false })
			{
				return true;
			}
			swapFadeObjects.RemoveAll((AdvGraphicObject x) =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < 99)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			});
			if (!FadeTimer.IsPlaying)
			{
				return swapFadeObjects.Count > 0;
			}
			return true;
		}
	}

	public bool CheckType(AdvGraphicObjectType type)
	{
		if (LastResource == null)
		{
			return false;
		}
		switch (type)
		{
		case AdvGraphicObjectType.All:
			return true;
		case AdvGraphicObjectType.Character:
			return LastResource.SettingData is AdvCharacterSettingData;
		case AdvGraphicObjectType.Bg:
			if (!(LastResource.SettingData is AdvTextureSettingData advTextureSettingData2))
			{
				return false;
			}
			if (advTextureSettingData2.TextureType != AdvTextureSettingData.Type.Bg)
			{
				return advTextureSettingData2.TextureType == AdvTextureSettingData.Type.Sprite;
			}
			return true;
		default:
			if (!(LastResource.SettingData is AdvTextureSettingData advTextureSettingData))
			{
				return false;
			}
			return advTextureSettingData.TextureType == AdvTextureSettingData.Type.Sprite;
		}
	}

	public virtual void Init(AdvGraphicLayer layer, AdvGraphicInfo graphic)
	{
		this.layer = layer;
		rectTransform = transform as RectTransform;
		LHNGKALMHLN.JNBLJPKPKDA(rectTransform);
		rectTransform.pivot = graphic.Pivot0;
		if (graphic.RenderTextureSetting.EnableRenderTexture)
		{
			InitRenderTextureImage(graphic);
		}
		else
		{
			if (graphic.IsOverridePrefab())
			{
				GameObject gameObject = LHNGKALMHLN.JHJLOGNEDBN(transform, graphic.File.UnityObject as GameObject);
				AdvGraphicBase targetObject = (RenderObject = gameObject.GetComponent<AdvGraphicBase>());
				TargetObject = targetObject;
			}
			else
			{
				GameObject gameObject2 = LHNGKALMHLN.NPABFKHHAAJ(transform, graphic.Key);
				AdvGraphicBase targetObject = (RenderObject = gameObject2.AddComponent(graphic.GetComponentType()) as AdvGraphicBase);
				TargetObject = targetObject;
			}
			TargetObject.Init(this);
		}
		LipSynchBase componentInChildren = TargetObject.GetComponentInChildren<LipSynchBase>();
		if (componentInChildren != null)
		{
			componentInChildren.CharacterLabel = base.gameObject.name;
			componentInChildren.OnCheckTextLipSync.AddListener((LipSynchBase x) =>
			{
				x.EnableTextLipSync = Engine.Page.CheckIsSpeaker(x.CharacterLabel) && Engine.Page.IsSendChar;
			});
			componentInChildren.OnCheckUpdateingText.AddListener((LipSynchBase x) =>
			{
				x.UpdatingText = Engine.Page.UpdatingText;
			});
		}
		timers = new List<Timer>();
		FadeTimer = base.gameObject.AddComponent<Timer>();
		timers.Add(FadeTimer);
		ShaderTimer = base.gameObject.AddComponent<Timer>();
		timers.Add(ShaderTimer);
		EffectTimer = base.gameObject.AddComponent<Timer>();
		timers.Add(EffectTimer);
		FadeOutTimer = base.gameObject.AddComponent<Timer>();
		timers.Add(FadeOutTimer);
		effectColor = LHNGKALMHLN.FPDNHHIDDEA<AdvEffectColor>(this);
		effectColor.OnValueChanged.AddListener(RenderObject.OnEffectColorsChange);
	}

	private void InitRenderTextureImage(AdvGraphicInfo graphic)
	{
		AdvGraphicManager manager = Layer.Manager;
		RenderTextureSpace = manager.RenderTextureManager.CreateSpace();
		RenderTextureSpace.Init(graphic, manager.PixelsToUnits);
		AdvGraphicObjectRenderTextureImage advGraphicObjectRenderTextureImage = (AdvGraphicObjectRenderTextureImage)(RenderObject = LHNGKALMHLN.NPABFKHHAAJ(transform, graphic.Key).AddComponent<AdvGraphicObjectRenderTextureImage>());
		advGraphicObjectRenderTextureImage.Init(RenderTextureSpace);
		advGraphicObjectRenderTextureImage.RawImage.material.SetFloat("_MaskHeight", graphic.MaskHeight);
		RenderObject.Init(this);
		if (graphic.IsOverridePrefab())
		{
			TargetObject = LHNGKALMHLN.JHJLOGNEDBN(RenderTextureSpace.RenderRoot.transform, graphic.File.UnityObject as GameObject).GetComponent<AdvGraphicBase>();
		}
		else
		{
			TargetObject = LHNGKALMHLN.NPABFKHHAAJ(RenderTextureSpace.RenderRoot.transform, graphic.Key).AddComponent(graphic.GetComponentType()) as AdvGraphicBase;
		}
		TargetObject.Init(this);
	}

	public virtual void Draw(AdvGraphicOperationArg arg, float fadeTime, float delay, Action onComplete, EaseType easeType, bool drawParent = true)
	{
		if ((arg.ParentGraphic != null) & drawParent)
		{
			DrawSub(arg.ParentGraphic, fadeTime, delay, onComplete, easeType);
		}
		else
		{
			DrawSub(arg.Graphic, fadeTime, delay, onComplete, easeType);
		}
	}

	private void DrawSub(AdvGraphicInfo graphic, float fadeTime, float delay, Action onComplete, EaseType easeType)
	{
		TargetObject.name = graphic.File.FileName;
		if (RenderObject != TargetObject)
		{
			TargetObject.ChangeResourceOnDraw(graphic, fadeTime, delay, null, easeType);
			RenderObject.ChangeResourceOnDraw(graphic, fadeTime, delay, onComplete, easeType);
			if (graphic.IsUguiComponentType)
			{
				RenderObject.Scale(graphic);
			}
		}
		else
		{
			TargetObject.ChangeResourceOnDraw(graphic, fadeTime, delay, onComplete, easeType);
			TargetObject.Scale(graphic);
		}
		RenderObject.Alignment(Layer.SettingData.Alignment, graphic);
		RenderObject.Flip(Layer.SettingData.FlipX, Layer.SettingData.FlipY);
		LastResource = graphic;
	}

	internal virtual void SetCommandPostion(AdvCommand command)
	{
		bool flag = false;
		Vector3 localPosition = transform.localPosition;
		if (command.TryParseCell<float>(AdvColumnName.Arg4, out var val))
		{
			localPosition.x = val;
			flag = true;
		}
		if (command.TryParseCell<float>(AdvColumnName.Arg5, out var val2))
		{
			localPosition.y = val2;
			flag = true;
		}
		if (flag)
		{
			transform.localPosition = localPosition;
		}
	}

	public virtual void ChangePattern(string pattern)
	{
		if (TargetObject != null)
		{
			TargetObject.ChangePattern(pattern);
		}
	}

	public virtual bool TryFadeIn(float time, float delay)
	{
		if (TargetObject != null)
		{
			FadeIn(time, delay);
			return true;
		}
		return false;
	}

	public void FadeIn(float fadeTime, float delay, Action onStart = null, Action onComplete = null, EaseType easeType = EaseType.Linear)
	{
		_003C_003Ec__DisplayClass76_0 CS_0024_003C_003E8__locals17 = new _003C_003Ec__DisplayClass76_0();
		CS_0024_003C_003E8__locals17.onStart = onStart;
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.easeType = easeType;
		CS_0024_003C_003E8__locals17.onComplete = onComplete;
		CS_0024_003C_003E8__locals17.begin = 0f;
		CS_0024_003C_003E8__locals17.end = 1f;
		if (FadeTimer.IsPlaying)
		{
			FadeTimer.SkipToEnd();
		}
		IsFadingIn = true;
		FadeTimer.StartTimer(fadeTime, Engine.Time.Unscaled, (Timer x) =>
		{
			if (CS_0024_003C_003E8__locals17.onStart != null)
			{
				CS_0024_003C_003E8__locals17.onStart();
			}
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals17._003C_003E4__this.EffectColor.FadeAlpha = x.GetCurve(CS_0024_003C_003E8__locals17.begin, CS_0024_003C_003E8__locals17.end, CS_0024_003C_003E8__locals17.easeType);
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals17._003C_003E4__this.EffectColor.FadeAlpha = CS_0024_003C_003E8__locals17.end;
			if (CS_0024_003C_003E8__locals17.onComplete != null)
			{
				CS_0024_003C_003E8__locals17.onComplete();
			}
			CS_0024_003C_003E8__locals17._003C_003E4__this.IsFadingIn = false;
		}, delay);
	}

	public virtual void FadeOut(float time, float delay, Action onComplete, EaseType easeType)
	{
		FadeOut_Internal(time, delay, null, onComplete, easeType);
	}

	public void FadeOut(float time, float delay, Action onStart, Action onComplete, EaseType easeType)
	{
		FadeOut_Internal(time, delay, onStart, onComplete, easeType);
	}

	protected virtual void FadeOut_Internal(float time, float delay, Action onStart, Action onComplete, EaseType easeType)
	{
		_003C_003Ec__DisplayClass79_0 CS_0024_003C_003E8__locals21 = new _003C_003Ec__DisplayClass79_0();
		CS_0024_003C_003E8__locals21.onStart = onStart;
		CS_0024_003C_003E8__locals21._003C_003E4__this = this;
		CS_0024_003C_003E8__locals21.onComplete = onComplete;
		if (TargetObject == null)
		{
			if (CS_0024_003C_003E8__locals21.onComplete != null)
			{
				CS_0024_003C_003E8__locals21.onComplete();
			}
			return;
		}
		CS_0024_003C_003E8__locals21.begin = EffectColor.FadeAlpha;
		CS_0024_003C_003E8__locals21.end = 0f;
		if (FadeOutTimer.IsPlaying)
		{
			FadeOutTimer.SkipToEnd();
		}
		IsFadingOut = true;
		if (!gameObject.activeInHierarchy)
		{
			if (CS_0024_003C_003E8__locals21.onComplete != null)
			{
				CS_0024_003C_003E8__locals21.onComplete();
			}
			return;
		}
		FadeOutTimer.StartTimer(time, Engine.Time.Unscaled, (Timer x) =>
		{
			if (CS_0024_003C_003E8__locals21.onStart != null)
			{
				CS_0024_003C_003E8__locals21.onStart();
			}
			if (CS_0024_003C_003E8__locals21._003C_003E4__this.TargetObject is AdvGraphicObjectCustom2DSoundOnly advGraphicObjectCustom2DSoundOnly)
			{
				advGraphicObjectCustom2DSoundOnly.GetComponentInChildren<Animator>().SetTrigger("FadeOut");
			}
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals21._003C_003E4__this.EffectColor.FadeAlpha = x.GetCurve(CS_0024_003C_003E8__locals21.begin, CS_0024_003C_003E8__locals21.end);
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals21._003C_003E4__this.EffectColor.FadeAlpha = CS_0024_003C_003E8__locals21.end;
			CS_0024_003C_003E8__locals21._003C_003E4__this.Clear();
			if (CS_0024_003C_003E8__locals21.onComplete != null)
			{
				CS_0024_003C_003E8__locals21.onComplete();
			}
			CS_0024_003C_003E8__locals21._003C_003E4__this.IsFadingOut = false;
		}, delay);
	}

	[IteratorStateMachine(typeof(_003CFadeOutCor_003Ed__80))]
	private IEnumerator FadeOutCor(float time, float delay, Action onStart, Action onComplete, EaseType easeType)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CFadeOutCor_003Ed__80(0)
		{
			_003C_003E4__this = this,
			time = time,
			delay = delay,
			onStart = onStart,
			onComplete = onComplete
		};
	}

	public void MoveToTarget(Vector2 target, float time, float delay, Action onStart, Action onComplete)
	{
		_003C_003Ec__DisplayClass81_0 CS_0024_003C_003E8__locals16 = new _003C_003Ec__DisplayClass81_0();
		CS_0024_003C_003E8__locals16.onStart = onStart;
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.onComplete = onComplete;
		if (TargetObject == null)
		{
			CS_0024_003C_003E8__locals16.onComplete?.Invoke();
			return;
		}
		CS_0024_003C_003E8__locals16.begin = transform.localPosition;
		CS_0024_003C_003E8__locals16.end = CS_0024_003C_003E8__locals16.begin;
		CS_0024_003C_003E8__locals16.end.x = target.x;
		CS_0024_003C_003E8__locals16.end.y = target.y;
		if (FadeTimer.IsPlaying)
		{
			FadeTimer.SkipToEnd();
		}
		FadeTimer.StartTimer(time, Engine.Time.Unscaled, (Timer x) =>
		{
			CS_0024_003C_003E8__locals16.onStart?.Invoke();
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals16._003C_003E4__this.rectTransform.localPosition = x.GetCurve(CS_0024_003C_003E8__locals16.begin, CS_0024_003C_003E8__locals16.end);
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals16._003C_003E4__this.rectTransform.localPosition = CS_0024_003C_003E8__locals16.end;
			CS_0024_003C_003E8__locals16.onComplete?.Invoke();
		}, delay);
	}

	public void SetShaderFloat(string target, float from, float to, float time, float delay, Action onStart, Action onComplete)
	{
		_003C_003Ec__DisplayClass82_0 CS_0024_003C_003E8__locals16 = new _003C_003Ec__DisplayClass82_0();
		CS_0024_003C_003E8__locals16.onStart = onStart;
		CS_0024_003C_003E8__locals16.target = target;
		CS_0024_003C_003E8__locals16.from = from;
		CS_0024_003C_003E8__locals16.to = to;
		CS_0024_003C_003E8__locals16.onComplete = onComplete;
		if (TargetObject == null)
		{
			CS_0024_003C_003E8__locals16.onComplete?.Invoke();
			return;
		}
		CS_0024_003C_003E8__locals16.graphic = GetComponentInChildren<Graphic>(includeInactive: true);
		if (ShaderTimer.IsPlaying)
		{
			ShaderTimer.SkipToEnd();
		}
		ShaderTimer.StartTimer(time, Engine.Time.Unscaled, (Timer x) =>
		{
			CS_0024_003C_003E8__locals16.onStart?.Invoke();
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals16.graphic?.material?.SetFloat(CS_0024_003C_003E8__locals16.target, Mathf.Lerp(CS_0024_003C_003E8__locals16.from, CS_0024_003C_003E8__locals16.to, x.Time01));
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals16.graphic?.material?.SetFloat(CS_0024_003C_003E8__locals16.target, CS_0024_003C_003E8__locals16.to);
			CS_0024_003C_003E8__locals16.onComplete?.Invoke();
		}, delay);
	}

	public void SetShaderColor(string target, Color from, Color to, float time, float delay, Action onStart, Action onComplete)
	{
		_003C_003Ec__DisplayClass83_0 CS_0024_003C_003E8__locals13 = new _003C_003Ec__DisplayClass83_0();
		CS_0024_003C_003E8__locals13.onStart = onStart;
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.from = from;
		CS_0024_003C_003E8__locals13.to = to;
		CS_0024_003C_003E8__locals13.onComplete = onComplete;
		if (TargetObject == null)
		{
			CS_0024_003C_003E8__locals13.onComplete?.Invoke();
			return;
		}
		GetComponentInChildren<Graphic>(includeInactive: true);
		if (ShaderTimer.IsPlaying)
		{
			ShaderTimer.SkipToEnd();
		}
		ShaderTimer.StartTimer(time, Engine.Time.Unscaled, (Timer x) =>
		{
			CS_0024_003C_003E8__locals13.onStart?.Invoke();
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals13._003C_003E4__this.EffectColor.Custom2Color = Color.Lerp(CS_0024_003C_003E8__locals13.from, CS_0024_003C_003E8__locals13.to, x.Time01);
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals13._003C_003E4__this.EffectColor.Custom2Color = CS_0024_003C_003E8__locals13.to;
			CS_0024_003C_003E8__locals13.onComplete?.Invoke();
		}, delay);
	}

	public void SkipFade()
	{
		if (TargetObject is IAdvCrossFadeImageObject { IsCrossFading: not false } advCrossFadeImageObject)
		{
			advCrossFadeImageObject.SkipCrossFade();
		}
		FadeTimer.SkipToEnd();
		foreach (AdvGraphicObject swapFadeObject in swapFadeObjects)
		{
			if (swapFadeObject != null)
			{
				swapFadeObject.Clear();
			}
		}
		swapFadeObjects.Clear();
	}

	public void SkipSetShader()
	{
		ShaderTimer.SkipToEnd();
	}

	public void SkipEffect()
	{
		EffectTimer.SkipToEnd();
	}

	public void RuleFadeIn(AdvEngine engine, AdvTransitionArgs data, Action onComplete)
	{
		if (TargetObject == null)
		{
			onComplete?.Invoke();
		}
		else
		{
			RenderObject.RuleFadeIn(engine, data, onComplete);
		}
	}

	public void RuleFadeOut(AdvEngine engine, AdvTransitionArgs data, Action onComplete)
	{
		_003C_003Ec__DisplayClass90_0 CS_0024_003C_003E8__locals11 = new _003C_003Ec__DisplayClass90_0();
		CS_0024_003C_003E8__locals11.onComplete = onComplete;
		CS_0024_003C_003E8__locals11.data = data;
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		if (TargetObject == null)
		{
			if (CS_0024_003C_003E8__locals11.onComplete != null)
			{
				CS_0024_003C_003E8__locals11.onComplete();
			}
			if (CS_0024_003C_003E8__locals11.data.Clear)
			{
				Clear();
			}
			return;
		}
		RenderObject.RuleFadeOut(engine, CS_0024_003C_003E8__locals11.data, () =>
		{
			if (CS_0024_003C_003E8__locals11.onComplete != null)
			{
				CS_0024_003C_003E8__locals11.onComplete();
			}
			if (CS_0024_003C_003E8__locals11.data.Clear)
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.Clear();
			}
		});
	}

	public void SkipRuleFade()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (byte)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: stloc 0 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}
		_ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
		if ((int)/*Error near IL_000b: Stack underflow*/ < (int)checked((sbyte)/*Error near IL_0009: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void Update()
	{
		if (LastResource != null && lastScreenWidth > 0 && lastScreenHeight > 0 && !Mathf.Approximately((float)lastScreenWidth * 1f / (float)lastScreenHeight, (float)Screen.width * 1f / (float)Screen.height))
		{
			if (RenderObject != TargetObject)
			{
				if (LastResource.IsUguiComponentType)
				{
					RenderObject.Scale(LastResource, force: true);
				}
			}
			else
			{
				TargetObject.Scale(LastResource, force: true);
				RefreshBlack();
			}
		}
		lastScreenWidth = Screen.width;
		lastScreenHeight = Screen.height;
	}

	public virtual void Clear()
	{
		RemoveFromLayer();
		gameObject.SetActive(value: false);
		UnityEngine.Object.Destroy(gameObject);
	}

	protected virtual void OnDestroy()
	{
		RemoveFromLayer();
		if ((bool)RenderTextureSpace)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(RenderTextureSpace.gameObject);
		}
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(matLightAsset);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(matDelightAsset);
	}

	public virtual void RemoveFromLayer()
	{
		swapFadeObjects.Clear();
		if ((bool)Layer)
		{
			Layer.Remove(this);
		}
	}

	private void RefreshBlack()
	{
		if (leftRectTransform != null)
		{
			leftRectTransform.localPosition = new Vector2((0f - TargetObject.RectTransform.sizeDelta.x) * TargetObject.RectTransform.localScale.x, 0f);
		}
		if (rightRectTransform != null)
		{
			rightRectTransform.localPosition = new Vector2(TargetObject.RectTransform.sizeDelta.x * TargetObject.RectTransform.localScale.x, 0f);
		}
	}

	public void AddSwapFadeObject(AdvGraphicObject swapFadeObject)
	{
		swapFadeObjects.Add(swapFadeObject);
	}

	internal void SetPivot(float pivotX, float pivotY, float offsetX, float offsetY, AdvGraphicObjectPivotType pivotType)
	{
		if (!(TargetObject == null))
		{
			if (pivotType == AdvGraphicObjectPivotType.Direct)
			{
				LHNGKALMHLN.IOCNKDMOECI(rectTransform, new Vector2(pivotX, pivotY));
				return;
			}
			Vector3 pivotTargetWorldPoint = GetPivotTargetWorldPoint(pivotX, pivotY, offsetX, offsetY, pivotType);
			Vector2 mOMKFFADDKH = LHNGKALMHLN.BNEPOAMGOOI(rectTransform, pivotTargetWorldPoint);
			LHNGKALMHLN.IOCNKDMOECI(rectTransform, mOMKFFADDKH);
		}
	}

	private Vector3 GetPivotTargetWorldPoint(float pivotX, float pivotY, float offsetX, float offsetY, AdvGraphicObjectPivotType pivotType)
	{
		if (pivotType == AdvGraphicObjectPivotType.WorldSpace)
		{
			return GetPivotTargetInWorldSpace(pivotX, pivotY, offsetX, offsetY);
		}
		return GetPivotTargetInSpriteSpace(pivotX, pivotY, offsetX, offsetY, pivotType);
	}

	private Vector3 GetPivotTargetInWorldSpace(float pivotX, float pivotY, float offsetX, float offsetY)
	{
		Camera camera = Engine.CameraManager.FindCameraByLayer(layer.Canvas.gameObject.layer);
		if (camera == null)
		{
			UnityEngine.Debug.LogError("Cant find camera");
			camera = Engine.CameraManager.FindCameraByLayer(0);
		}
		LetterBoxCamera component = camera.GetComponent<LetterBoxCamera>();
		Vector3 vector = new Vector3((pivotX - 0.5f) * (float)component.Width + offsetX, (pivotY - 0.5f) * (float)component.Height + offsetY, 0f);
		vector /= (float)component.PixelsToUnits;
		return camera.transform.position + vector;
	}

	private Vector3 GetPivotTargetInSpriteSpace(float pivotX, float pivotY, float offsetX, float offsetY, AdvGraphicObjectPivotType pivotType)
	{
		Transform transform = TargetObject.transform;
		RectTransform rectTransform = transform as RectTransform;
		if (rectTransform == null)
		{
			UnityEngine.Debug.LogError(gameObject.name + "is not RectTransform type");
			return Vector3.zero;
		}
		Vector3 iFGJNIKONIP = LHNGKALMHLN.FHLJGJDJKHG(rectTransform, new Vector2(pivotX, pivotY));
		switch (pivotType)
		{
		case AdvGraphicObjectPivotType.SpritePos:
		{
			Vector2 vector = rectTransform.localScale;
			if (Mathf.Approximately(0f, vector.x))
			{
				vector.x = 1f;
			}
			if (Mathf.Approximately(0f, vector.y))
			{
				vector.y = 1f;
			}
			iFGJNIKONIP.x += offsetX / vector.x;
			iFGJNIKONIP.y += offsetY / vector.y;
			break;
		}
		case AdvGraphicObjectPivotType.SpritePosLocal:
			iFGJNIKONIP.x += offsetX;
			iFGJNIKONIP.y += offsetY;
			break;
		default:
			UnityEngine.Debug.LogError(string.Concat(pivotType, " is Failed"));
			break;
		case AdvGraphicObjectPivotType.SpritePosNoSize:
			break;
		}
		Vector3 result = LHNGKALMHLN.LNFLCKGNCBL(transform, iFGJNIKONIP);
		if (pivotType == AdvGraphicObjectPivotType.SpritePosNoSize)
		{
			result.x += offsetX / Layer.Manager.PixelsToUnits;
			result.y += offsetY / Layer.Manager.PixelsToUnits;
		}
		return result;
	}

	public void ResetPivot()
	{
		if (LastResource != null)
		{
			LHNGKALMHLN.IOCNKDMOECI(rectTransform, LastResource.Pivot0);
		}
	}

	public virtual void ChangePatternAnimation(string paraString)
	{
		if (LastResource == null)
		{
			UnityEngine.Debug.LogError("ChangePatternAnimationError  LastResource is null");
			return;
		}
		if (!(LastResource.SettingData is AdvCharacterSettingData advCharacterSettingData))
		{
			UnityEngine.Debug.LogError("ChangePatternAnimationError  characterData is null");
			return;
		}
		string[] array = paraString.Split(',');
		float val = 0f;
		if (array.Length == 0)
		{
			UnityEngine.Debug.LogError("ChangePatternAnimationError  argString = " + paraString);
			return;
		}
		float val2;
		if (array.Length == 1)
		{
			val2 = 0f;
		}
		else
		{
			if (!WrapperUnityVersion.TryParseFloatGlobal(array[1], out val2))
			{
				UnityEngine.Debug.LogError("ChangePatternAnimationError  " + array[1] + " is not float string");
				return;
			}
			if (array.Length >= 3 && !WrapperUnityVersion.TryParseFloatGlobal(array[2], out val))
			{
				val = 0f;
			}
		}
		val2 = Mathf.Max(val2, 0.001f);
		string text = array[0];
		AdvCharacterSettingData characterData = Engine.DataManager.SettingDataManager.CharacterSetting.GetCharacterData(advCharacterSettingData.Name, text);
		if (characterData == null)
		{
			UnityEngine.Debug.LogError("ChangePatternAnimationError  pattern is not pattern name");
			return;
		}
		AdvGraphicInfo main = characterData.Graphic.Main;
		DrawSub(main, Engine.Page.ToSkippedTime(val2), val, null, EaseType.Linear);
		if (TargetObject is AdvGraphicObjectCustom)
		{
			TargetObject.ChangeAnimationState(text, val2, val);
		}
		else if (!string.IsNullOrEmpty(main.AnimationState))
		{
			TargetObject.ChangeAnimationState(main.AnimationState, val2, val);
		}
	}

	public virtual bool EnableSaveObject()
	{
		if (LastResource == null)
		{
			return false;
		}
		if (LastResource.DataType == "Capture")
		{
			return false;
		}
		AdvGraphicObjectParticle advGraphicObjectParticle = TargetObject as AdvGraphicObjectParticle;
		if (advGraphicObjectParticle != null)
		{
			return advGraphicObjectParticle.EnableSave();
		}
		return true;
	}

	public void Write(BinaryWriter writer)
	{
		writer.Write(2);
		writer.FEKDJHCCJDG(rectTransform);
		writer.DDMIGMGFADP(EffectColor.Write);
		writer.DDMIGMGFADP((BinaryWriter x) =>
		{
			AdvITweenPlayer.WriteSaveData(x, gameObject);
		});
		writer.DDMIGMGFADP((BinaryWriter x) =>
		{
			AdvAnimationPlayer.WriteSaveData(x, gameObject);
		});
		writer.DDMIGMGFADP((BinaryWriter x) =>
		{
			TargetObject.Write(x);
		});
	}

	public void Read(byte[] buffer, AdvGraphicInfo graphic)
	{
		_003C_003Ec__DisplayClass113_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass113_0();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.graphic = graphic;
		CS_0024_003C_003E8__locals9.buffer = buffer;
		TargetObject.gameObject.SetActive(value: false);
		Loader.LoadGraphic(CS_0024_003C_003E8__locals9.graphic, () =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.TargetObject.gameObject.SetActive(value: true);
			CS_0024_003C_003E8__locals9._003C_003E4__this.SetGraphicOnSaveDataRead(CS_0024_003C_003E8__locals9.graphic);
			BinaryUtil.BinaryRead(CS_0024_003C_003E8__locals9.buffer, CS_0024_003C_003E8__locals9._003C_003E4__this.Read);
		});
	}

	private void Read(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		switch (num)
		{
		default:
			UnityEngine.Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownVersion, num));
			return;
		case 0:
		case 1:
			reader.LIGABNLFMNB(transform);
			break;
		case 2:
			reader.NGNABNNGOAK(rectTransform);
			break;
		}
		reader.LLINGPAECFD(EffectColor.Read);
		reader.LLINGPAECFD((BinaryReader x) =>
		{
			AdvITweenPlayer.ReadSaveData(x, gameObject, isUnder2DSpace: true, PixelsToUnits, Engine.Time.Unscaled);
		});
		reader.LLINGPAECFD((BinaryReader x) =>
		{
			AdvAnimationPlayer.ReadSaveData(x, gameObject, Engine);
		});
		if (num > 0)
		{
			reader.LLINGPAECFD((BinaryReader x) =>
			{
				TargetObject.Read(x);
			});
		}
	}

	internal void InitCaptureImage(AdvGraphicInfo grapic, Camera cachedCamera)
	{
		LastResource = grapic;
		gameObject.GetComponentInChildren<AdvGraphicObjectRawImage>().CaptureCamera(cachedCamera);
	}

	private void SetGraphicOnSaveDataRead(AdvGraphicInfo graphic)
	{
		DrawSub(graphic, 0f, 0f, null, EaseType.Linear);
	}

	internal void AddPrefabEffect(AdvEngine engine, string pattern, AdvTransitionArgs transitionArgs, Action onComplete)
	{
		_003C_003Ec__DisplayClass117_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass117_0();
		CS_0024_003C_003E8__locals8.onComplete = onComplete;
		GameObject gameObject = null;
		RawImage[] componentsInChildren = GetComponentsInChildren<RawImage>(includeInactive: true);
		AdvEffectColor component = GetComponent<AdvEffectColor>();
		if (componentsInChildren.Length > 1)
		{
			gameObject = (componentsInChildren[1].gameObject.name.Contains("(Clone)") ? componentsInChildren[1].gameObject : componentsInChildren[0].gameObject);
		}
		if (!string.IsNullOrEmpty(transitionArgs.TextureName))
		{
			if (componentsInChildren.Length == 1)
			{
				gameObject = UnityEngine.Object.Instantiate(componentsInChildren[0].gameObject, transform);
			}
			component.ScriptColor = engine.gameObject.GetComponent<AdvCharacterGrayOutController>().commColor;
			if (gameObject != null)
			{
				_003C_003Ec__DisplayClass117_1 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass117_1();
				CS_0024_003C_003E8__locals7.canvasGroup = gameObject.GetComponent<CanvasGroup>();
				if (CS_0024_003C_003E8__locals7.canvasGroup == null)
				{
					CS_0024_003C_003E8__locals7.canvasGroup = gameObject.AddComponent<CanvasGroup>();
				}
				if (!gameObject.gameObject.activeSelf)
				{
					gameObject.gameObject.SetActive(value: true);
				}
				CS_0024_003C_003E8__locals7.canvasGroup.alpha = 0f;
				EffectTimer.StartTimer(transitionArgs.GetSkippedTime(engine), EffectTimer.Unscaled, (Timer t) =>
				{
					CS_0024_003C_003E8__locals7.canvasGroup.alpha = 1f;
				}, null, (Timer t) =>
				{
					CS_0024_003C_003E8__locals8.onComplete?.Invoke();
				}, transitionArgs.Delay);
				GetCharacterMeterial(gameObject.GetComponent<RawImage>(), transitionArgs.TextureName);
			}
		}
		else
		{
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject.gameObject);
				gameObject = null;
			}
			component.ScriptColor = Color.white;
		}
	}

	internal void CreateBlack()
	{
		RectTransform component = TargetObject.GetComponent<RectTransform>();
		if (component != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(TargetObject.gameObject, transform.parent);
			leftRectTransform = gameObject.GetComponent<RectTransform>();
			if ((bool)leftRectTransform)
			{
				leftRectTransform.anchorMax = Vector2.up / 2f;
				leftRectTransform.anchorMin = Vector2.up / 2f;
				leftRectTransform.localPosition = new Vector2((0f - component.sizeDelta.x) * component.localScale.x, 0f);
			}
			RawImage component2 = gameObject.GetComponent<RawImage>();
			if ((bool)component2)
			{
				component2.texture = null;
				component2.color = Color.black;
				component2.material = null;
			}
			GameObject gameObject2 = UnityEngine.Object.Instantiate(TargetObject.gameObject, transform.parent);
			rightRectTransform = gameObject2.GetComponent<RectTransform>();
			if ((bool)rightRectTransform)
			{
				rightRectTransform.anchorMax = Vector2.right + Vector2.up / 2f;
				rightRectTransform.anchorMin = Vector2.right + Vector2.up / 2f;
				rightRectTransform.localPosition = new Vector2(component.sizeDelta.x * component.localScale.x, 0f);
			}
			RawImage component3 = gameObject2.GetComponent<RawImage>();
			if ((bool)component3)
			{
				component3.texture = null;
				component3.color = Color.black;
				component3.material = null;
			}
		}
	}

	internal void GetCharacterMeterial(RawImage effect, string fileName, bool isGray = false)
	{
		if (matLight == null)
		{
			matLightAsset = Singleton<JIHMNDGPNMF>.Instance.FIBNLCPAECP(fileName);
			matLight = new Material(matLightAsset);
			matLight.SetColor("_MainColor", EGEKMMDHLGO.ODGCLPGNFJB);
		}
		if (matDelight == null)
		{
			matDelightAsset = Singleton<JIHMNDGPNMF>.Instance.FIBNLCPAECP(fileName);
			matDelight = new Material(matDelightAsset);
			matDelight.SetColor("_MainColor", EGEKMMDHLGO.HFKOIACCFIA);
		}
		effect.material = (isGray ? matDelight : matLight);
	}
}
