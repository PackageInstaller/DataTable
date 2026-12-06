using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/GraphicObject/AdvGraphicObjectAvatar")]
public class AdvGraphicObjectAvatar : AdvGraphicObjectUguiBase
{
	protected class AvatarOptionInfo
	{
		public string paranName;

		public string optionName;

		public AvatarOptionInfo()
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
	}

	private List<AvatarOptionInfo> avatarOptionInfoList = new List<AvatarOptionInfo>();

	protected Timer FadeTimer { get; set; }

	protected AvatarImage Avatar { get; set; }

	protected EyeBlinkAvatar EyeBlink { get; set; }

	protected LipSynchAvatar LipSynch { get; set; }

	protected AdvAnimationPlayer Animation { get; set; }

	protected CanvasGroup Group { get; set; }

	protected List<AvatarOptionInfo> AvatarOptionInfoList => avatarOptionInfoList;

	protected override Material Material
	{
		get
		{
			return Avatar.Material;
		}
		set
		{
			Avatar.Material = value;
		}
	}

	protected override void AddGraphicComponentOnInit()
	{
		Avatar = gameObject.AddComponent<AvatarImage>();
		Avatar.OnPostRefresh.AddListener(OnPostRefresh);
		EyeBlink = gameObject.AddComponent<EyeBlinkAvatar>();
		EyeBlink.UnscaledTime = Engine.Time.Unscaled;
		LipSynch = gameObject.AddComponent<LipSynchAvatar>();
		LipSynch.UnscaledTime = Engine.Time.Unscaled;
		Animation = gameObject.AddComponent<AdvAnimationPlayer>();
		Group = gameObject.AddComponent<CanvasGroup>();
		FadeTimer = gameObject.AddComponent<Timer>();
		FadeTimer.AutoDestroy = false;
	}

	internal override void OnEffectColorsChange(AdvEffectColor color)
	{
		Graphic[] componentsInChildren = GetComponentsInChildren<Graphic>();
		foreach (Graphic graphic in componentsInChildren)
		{
			if (graphic != null)
			{
				graphic.color = color.MulColor;
			}
		}
	}

	protected virtual void OnPostRefresh()
	{
		if (!LastResource.RenderTextureSetting.EnableRenderTexture)
		{
			OnEffectColorsChange(ParentObject.EffectColor);
		}
	}

	internal override bool CheckFailedCrossFade(AdvGraphicInfo graphic)
	{
		AvatarData avatarData = graphic.File.UnityObject as AvatarData;
		return Avatar.AvatarData != avatarData;
	}

	internal override void ChangeResourceOnDraw(AdvGraphicInfo graphic, float fadeTime, float delay, Action onComplete, EaseType easeType)
	{
		Avatar.Material = graphic.RenderTextureSetting.GetRenderMaterialIfEnable(Avatar.Material);
		AvatarData avatarData = graphic.File.UnityObject as AvatarData;
		Avatar.AvatarData = avatarData;
		Avatar.CachedRectTransform.sizeDelta = avatarData.Size;
		Avatar.AvatarPattern.SetPattern(graphic.RowData);
		InitAvatarOptionInfoList(avatarData);
		SetEyeBlinkSync(graphic.EyeBlinkData);
		SetLipSynch(graphic.LipSynchData);
		SetAnimation(graphic.AnimationData);
		if (LastResource == null)
		{
			ParentObject.FadeIn(fadeTime, delay, null, null, easeType);
		}
	}

	internal override void Flip(bool flipX, bool flipY)
	{
		Avatar.Flip(flipX, flipY);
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

	protected virtual void Update()
	{
		UpdateAvatarOption();
	}

	protected virtual void InitAvatarOptionInfoList(AvatarData avatarData)
	{
		AvatarOptionInfoList.Clear();
		foreach (string allOptionPattern in avatarData.GetAllOptionPatterns())
		{
			string text = avatarData.name + "_" + allOptionPattern;
			if (Engine.Param.TryGetParameter(text, out var _))
			{
				AvatarOptionInfoList.Add(new AvatarOptionInfo
				{
					optionName = allOptionPattern,
					paranName = text
				});
			}
		}
	}

	protected virtual void UpdateAvatarOption()
	{
		foreach (AvatarOptionInfo avatarOptionInfo in AvatarOptionInfoList)
		{
			bool parameterBoolean = Engine.Param.GetParameterBoolean(avatarOptionInfo.paranName);
			Avatar.AvatarPattern.SetOptionEnable(avatarOptionInfo.optionName, parameterBoolean);
		}
	}
}
