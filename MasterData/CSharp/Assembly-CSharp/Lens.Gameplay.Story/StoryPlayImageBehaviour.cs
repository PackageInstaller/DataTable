using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryPlayImageBehaviour : PlayableBehaviour, IStoryFragmentLifecycle
{
	public int atlasType;

	public int atlasId;

	public int bgType;

	public Story2DRenderOrder imageType;

	public bool isLast;

	public string imagePath;

	public float fadeInTime = 0.25f;

	public float fadeOutTime = 0.25f;

	public AnimationCurve fadeInCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public AnimationCurve fadeOutCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

	public bool isVignette;

	public Color vignetteColor = Color.white;

	public const string VignetteMatPath = "Assets/Arts/UI_FX/AAACommon/Materials/mat_ui_postProcessImage.mat";

	[NonSerialized]
	private AssetOperation m_VignetteMatOperation;

	[NonSerialized]
	private LImage m_ImageObj;

	[NonSerialized]
	private List<LImage> m_FadeImages = new List<LImage>();

	[NonSerialized]
	private Transform m_Parent;

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
		AzurWorld.StoryMgr.Section?.CurrentFragment?.RegisterLifecycle(this);
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		m_FadeImages.Clear();
		bool flag = false;
		flag = !Application.isPlaying || AzurWorld.StoryMgr.IsMale;
		m_ImageObj = info.output.GetUserData() as LImage;
		if (m_ImageObj == null)
		{
			Debug.LogError("2D Image Track Not Bound");
			return;
		}
		Transform imageRoot = GetImageRoot();
		m_Parent = imageRoot.parent;
		imageRoot.gameObject.SetActive(value: true);
		_ = Application.isPlaying;
		if (Application.isPlaying)
		{
			StoryManager.SetStory2DParent(imageRoot, imageType);
		}
		if (isVignette)
		{
			Material asset = StoryRuntimeHelper.GetAsset<Material>("Assets/Arts/UI_FX/AAACommon/Materials/mat_ui_postProcessImage.mat", out m_VignetteMatOperation);
			if (asset != null)
			{
				m_ImageObj.useMaterialInstance = true;
				m_ImageObj.material = asset;
				m_ImageObj.material.SetColor(Shader.PropertyToID("_VignetteColor"), vignetteColor);
			}
		}
		switch (imageType)
		{
		case Story2DRenderOrder.kIcon:
		{
			UpdateSprite(imagePath);
			Transform transform = imageRoot.Find("mask_bg");
			if (transform != null)
			{
				LImage component = transform.GetComponent<LImage>();
				if (component != null)
				{
					m_FadeImages.Add(component);
				}
			}
			break;
		}
		case Story2DRenderOrder.kSmallPic:
			UpdateSprite(imagePath);
			break;
		case Story2DRenderOrder.kFullPic:
		{
			StoryManager.StoryScreenMaskOn();
			string realHeroPath = StoryRuntimeHelper.GetRealHeroPath(imagePath, flag, out var _);
			UpdateSprite(realHeroPath);
			m_ImageObj.SetNativeSize();
			StoryRuntimeHelper.SetFullScreen(m_ImageObj.GetComponent<RectTransform>());
			break;
		}
		case Story2DRenderOrder.kBackground:
			StoryManager.StoryScreenMaskOn();
			UpdateSprite(imagePath);
			StoryRuntimeHelper.SetFullScreen(m_ImageObj.GetComponent<RectTransform>());
			switch (bgType)
			{
			case 0:
				m_ImageObj.color = Color.black;
				break;
			case 1:
				m_ImageObj.color = Color.white;
				break;
			}
			break;
		}
		StoryRuntimeHelper.SetFullScreen(imageRoot.GetComponent<RectTransform>());
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		if (!(m_ImageObj == null) && imageType == Story2DRenderOrder.kIcon)
		{
			ProcessImageListFade(playable);
		}
	}

	private void ProcessImageListFade(Playable playable)
	{
		if (m_FadeImages == null || m_FadeImages.Count == 0)
		{
			return;
		}
		foreach (LImage fadeImage in m_FadeImages)
		{
			ProcessImageFade(playable, fadeImage);
		}
	}

	private void ProcessImageFade(Playable playable, LImage image)
	{
		if (!(image == null))
		{
			float num = (float)playable.GetDuration();
			float num2 = (float)playable.GetTime();
			float a = 1f;
			if (fadeInTime > 0f && num2 < fadeInTime)
			{
				float time = num2 / fadeInTime;
				a = fadeInCurve.Evaluate(time);
			}
			else if (fadeOutTime > 0f && num2 > num - fadeOutTime)
			{
				float num3 = (num - num2) / fadeOutTime;
				a = fadeOutCurve.Evaluate(1f - num3);
			}
			Color color = image.color;
			color.a = a;
			image.color = color;
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (m_VignetteMatOperation.IsValid)
		{
			m_VignetteMatOperation.Dispose();
		}
		PlayableDirector playableDirector = playable.GetGraph().GetResolver() as PlayableDirector;
		StorySection storySection = AzurWorld.StoryMgr?.Section;
		if (Application.isPlaying && storySection != null && storySection.controlDirector != null && playableDirector == storySection.controlDirector)
		{
			double time = playable.GetTime();
			double duration = playable.GetDuration();
			if (duration > 0.0 && time < duration - 0.001)
			{
				return;
			}
		}
		if (!isLast)
		{
			Transform imageRoot = GetImageRoot();
			if (imageRoot != null)
			{
				imageRoot.gameObject.SetActive(value: false);
			}
			if (Application.isPlaying && (bool)m_Parent && (bool)imageRoot && imageRoot.parent != m_Parent)
			{
				imageRoot.parent = m_Parent;
				StoryManager.StoryScreenMaskOff();
			}
		}
	}

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
		if (!Application.isPlaying && isLast)
		{
			Transform imageRoot = GetImageRoot();
			if (imageRoot != null)
			{
				imageRoot.gameObject.SetActive(value: false);
			}
		}
	}

	void IStoryFragmentLifecycle.OnFragmentEnd(StoryFragment fragment)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		Transform imageRoot = GetImageRoot();
		if (imageRoot != null)
		{
			imageRoot.gameObject.SetActive(value: false);
			if ((bool)m_Parent && imageRoot.parent != m_Parent)
			{
				imageRoot.parent = m_Parent;
				StoryManager.StoryScreenMaskOff();
			}
		}
	}

	private Transform GetImageRoot()
	{
		if (m_ImageObj == null)
		{
			return null;
		}
		if (m_ImageObj.transform.name == "Image")
		{
			return m_ImageObj.transform.parent;
		}
		return m_ImageObj.transform;
	}

	private void UpdateSprite(string imgPath)
	{
		if (m_ImageObj == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(imgPath))
		{
			m_ImageObj.sprite = null;
		}
		else if (!imgPath.StartsWith("Assets/"))
		{
			m_ImageObj.LoadSprite(imgPath, isAtlas: false, ELImageLoadType.ForceSync);
		}
		else
		{
			if (!imgPath.StartsWith("Assets/ResourcesLang/"))
			{
				return;
			}
			string text = imgPath.Substring("Assets/ResourcesLang/".Length);
			int num = text.IndexOf("/");
			if (num != -1)
			{
				string key = text.Substring(0, num);
				if (I18NConst.LanguageTag2Enum.ContainsKey(key))
				{
					text = "Assets/ResourcesLang/" + I18NManager.CurLanguageTag + text.Substring(num);
					m_ImageObj.LoadSprite(text, isAtlas: false, ELImageLoadType.ForceSync);
				}
				else
				{
					MJLog.LogError("UpdateSprite 不是本地化文件 {0}", imgPath);
				}
			}
		}
	}
}
