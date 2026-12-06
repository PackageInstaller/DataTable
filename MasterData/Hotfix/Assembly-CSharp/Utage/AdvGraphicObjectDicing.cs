using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/GraphicObject/AdvGraphicObjectDicing")]
public class AdvGraphicObjectDicing : AdvGraphicObjectUguiBase, IAdvCrossFadeImageObject
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public AdvGraphicObjectDicing _003C_003E4__this;

		public Action onComplete;

		public _003C_003Ec__DisplayClass33_0()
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

	protected UguiCrossFadeDicing crossFade;

	protected AssetFileReference crossFadeReference;

	protected DicingImage Dicing { get; set; }

	protected EyeBlinkDicing EyeBlink { get; set; }

	protected LipSynchDicing LipSynch { get; set; }

	protected AdvAnimationPlayer Animation { get; set; }

	protected override Material Material
	{
		get
		{
			return Dicing.material;
		}
		set
		{
			Dicing.material = value;
		}
	}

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

	protected virtual void ReleaseCrossFadeReference()
	{
		if (crossFadeReference != null)
		{
			LHNGKALMHLN.OPLINAHOOBD(crossFadeReference);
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
		Dicing = gameObject.AddComponent<DicingImage>();
		EyeBlink = gameObject.AddComponent<EyeBlinkDicing>();
		EyeBlink.UnscaledTime = Engine.Time.Unscaled;
		LipSynch = gameObject.AddComponent<LipSynchDicing>();
		LipSynch.UnscaledTime = Engine.Time.Unscaled;
		Animation = gameObject.AddComponent<AdvAnimationPlayer>();
	}

	internal override bool CheckFailedCrossFade(AdvGraphicInfo graphic)
	{
		return !EnableCrossFade(graphic);
	}

	internal override void ChangeResourceOnDraw(AdvGraphicInfo graphic, float fadeTime, float delay, Action onComplete, EaseType easeType)
	{
		Dicing.material = graphic.RenderTextureSetting.GetRenderMaterialIfEnable(Dicing.material);
		bool flag = TryCreateCrossFadeImage(fadeTime, graphic);
		if (!flag)
		{
			ReleaseCrossFadeReference();
		}
		DicingTextures dicingData = graphic.File.UnityObject as DicingTextures;
		string subFileName = graphic.SubFileName;
		Dicing.DicingData = dicingData;
		Dicing.ChangePattern(subFileName);
		Dicing.SetNativeSize();
		SetEyeBlinkSync(graphic.EyeBlinkData);
		SetLipSynch(graphic.LipSynchData);
		SetAnimation(graphic.AnimationData);
		if (!flag)
		{
			ParentObject.FadeIn(fadeTime, delay);
		}
	}

	public override void ChangePattern(string pattern)
	{
		Dicing.ChangePattern(pattern);
	}

	protected void SetAnimation(AdvAnimationData data)
	{
		Animation.Cancel();
		if (data != null)
		{
			Animation.Play(data.Clip, Engine.Page.SkippedSpeed);
		}
	}

	protected void SetEyeBlinkSync(AdvEyeBlinkData data)
	{
		if (data == null)
		{
			EyeBlink.AnimationData = new MiniAnimationData();
			return;
		}
		EyeBlink.IntervalTime.Min = data.IntervalMin;
		EyeBlink.IntervalTime.Max = data.IntervalMax;
		EyeBlink.RandomDoubleEyeBlink = data.RandomDoubleEyeBlink;
		EyeBlink.EyeTag = data.Tag;
		EyeBlink.AnimationData = data.AnimationData;
	}

	protected void SetLipSynch(AdvLipSynchData data)
	{
		LipSynch.Cancel();
		if (data == null)
		{
			LipSynch.AnimationData = new MiniAnimationData();
			return;
		}
		LipSynch.Type = data.Type;
		LipSynch.Interval = data.Interval;
		LipSynch.ScaleVoiceVolume = data.ScaleVoiceVolume;
		LipSynch.LipTag = data.Tag;
		LipSynch.AnimationData = data.AnimationData;
		LipSynch.Play();
	}

	protected virtual bool TryCreateCrossFadeImage(float time, AdvGraphicInfo graphic)
	{
		if (LastResource == null)
		{
			return false;
		}
		if (EnableCrossFade(graphic))
		{
			ReleaseCrossFadeReference();
			crossFadeReference = gameObject.AddComponent<AssetFileReference>();
			crossFadeReference.Init(LastResource.File);
			crossFade = gameObject.AddComponent<UguiCrossFadeDicing>();
			crossFade.Timer.Unscaled = Engine.Time.Unscaled;
			crossFade.CrossFade(Dicing.PatternData, Dicing.mainTexture, time, () =>
			{
				ReleaseCrossFadeReference();
			});
			return true;
		}
		return false;
	}

	protected virtual bool EnableCrossFade(AdvGraphicInfo graphic)
	{
		DicingTextures dicingTextures = graphic.File.UnityObject as DicingTextures;
		string subFileName = graphic.SubFileName;
		DicingTextureData textureData = Dicing.DicingData.GetTextureData(subFileName);
		if (textureData == null)
		{
			return false;
		}
		if (Dicing.DicingData == dicingTextures && Dicing.rectTransform.pivot == graphic.Pivot && Dicing.PatternData.Width == textureData.Width)
		{
			return Dicing.PatternData.Height == textureData.Height;
		}
		return false;
	}

	public void RestartCrossFade(float fadeTime, Action onComplete)
	{
		_003C_003Ec__DisplayClass33_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass33_0();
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

	public unsafe AdvGraphicObjectDicing()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
	}
}
