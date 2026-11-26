using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.RenderPipeline;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class SceneEffectHelper : BasePlay
{
	public struct SCameraPPsFilterParam
	{
		public bool useFilterPreset;

		public TimelinePhotoFilterController.PreFilter preFilter;

		public float preFilterIntensity;

		public float temperature;

		public float whitebalancetint;

		public void Apply2Controller(TimelinePhotoFilterController ctr)
		{
			ctr.useFilterPreset = useFilterPreset;
			ctr.preFilter = preFilter;
			ctr.preFilterIntensity = preFilterIntensity;
			ctr.temperature = temperature;
			ctr.whitebalancetint = whitebalancetint;
		}

		public SCameraPPsFilterParam GetDefault()
		{
			return new SCameraPPsFilterParam
			{
				useFilterPreset = true,
				preFilter = TimelinePhotoFilterController.PreFilter.YellowingPaper,
				preFilterIntensity = 1f,
				temperature = 0f,
				whitebalancetint = 0f
			};
		}
	}

	public struct SCameraPPsMaskParam
	{
		public bool useVignettePreset;

		public int vignettePreset;

		public float vignetteIntensity;

		public float vignetteSmoothness;

		public float vignetteThreshold;

		public TimelinePhotoFilterController.FilterColor vignetteColor;

		public void Apply2Controller(TimelinePhotoFilterController ctr)
		{
			ctr.useVignettePreset = useVignettePreset;
			ctr.vignettePreset = vignettePreset;
			ctr.vignetteIntensity = vignetteIntensity;
			ctr.vignetteSmoothness = vignetteSmoothness;
			ctr.vignetteThreshold = vignetteThreshold;
			ctr.vignetteColor = vignetteColor;
		}

		public SCameraPPsMaskParam GetDefault()
		{
			return new SCameraPPsMaskParam
			{
				useVignettePreset = true,
				vignettePreset = 0,
				vignetteIntensity = 0f,
				vignetteSmoothness = 0.5f,
				vignetteThreshold = 0.5f,
				vignetteColor = TimelinePhotoFilterController.FilterColor.Black
			};
		}
	}

	public struct SCameraPPsNoiseParam
	{
		public bool useScratchPreset;

		public int scratchPreset;

		public TimelinePhotoFilterController.FilterColor scratchColor;

		public float lineDensity;

		public float lineRotation;

		public float pointDensity;

		public float size;

		public float speed;

		public float strength;

		public void Apply2Controller(TimelinePhotoFilterController ctr)
		{
			ctr.useScratchPreset = useScratchPreset;
			ctr.scratchPreset = scratchPreset;
			ctr.scratchColor = scratchColor;
			ctr.lineDensity = lineDensity;
			ctr.lineRotation = lineRotation;
			ctr.pointDensity = pointDensity;
			ctr.size = size;
			ctr.speed = speed;
			ctr.strength = strength;
		}

		public SCameraPPsNoiseParam GetDefault()
		{
			return new SCameraPPsNoiseParam
			{
				useScratchPreset = false,
				scratchPreset = 0,
				scratchColor = TimelinePhotoFilterController.FilterColor.Black,
				lineDensity = 0.07f,
				lineRotation = 0f,
				pointDensity = 0.01f,
				size = 0.01f,
				speed = 1.5f,
				strength = 0.7f
			};
		}
	}

	public enum ESingleletonEffect
	{
		SceneBlack,
		CameraPPsFilter,
		CameraPPsNoise,
		CameraPPsMask
	}

	public enum SceneBlackEffectHideReason
	{
		None,
		SceneUI
	}

	private Dictionary<ESingleletonEffect, Action> m_DestroyHandle = new Dictionary<ESingleletonEffect, Action>();

	private const string SCENE_BLACK_EFFECT_MEDIA_PACK_NAME = "pre_scene_yaan";

	private static EffectPool.EffectHandleRef s_SceneBlackEffect;

	private static int s_SceneBlackEffectCloseTimer;

	private static bool s_isSceneBlackEffectShow;

	private const string CAMERAPPS_EFFECT_MEDIA_PACK_NAME = "pre_timeline_photofilter";

	private static TimelinePhotoFilterController m_CameraPPsController;

	private static EffectPool.EffectHandleRef m_CameraPPsEffect;

	public static void ShowEffect(ESingleletonEffect type, bool show)
	{
		if (type == ESingleletonEffect.SceneBlack)
		{
			ShowSceneBlackEffect(show);
		}
	}

	protected override void OnCreate()
	{
		m_DestroyHandle.set_Item(ESingleletonEffect.SceneBlack, (Action)DestroySceneBlackEffect);
		m_DestroyHandle.set_Item(ESingleletonEffect.CameraPPsFilter, (Action)DestroyCameraPPsController);
		m_DestroyHandle.set_Item(ESingleletonEffect.CameraPPsNoise, (Action)DestroyCameraPPsController);
		m_DestroyHandle.set_Item(ESingleletonEffect.CameraPPsMask, (Action)DestroyCameraPPsController);
	}

	protected override void OnDispose()
	{
		foreach (Action value in m_DestroyHandle.Values)
		{
			value();
		}
		m_DestroyHandle.Clear();
	}

	public static void ShowSceneBlackEffect(bool show, SceneBlackEffectHideReason handleReason = SceneBlackEffectHideReason.None)
	{
		if (handleReason != SceneBlackEffectHideReason.None)
		{
			if (s_SceneBlackEffect.IsValid() && s_SceneBlackEffect.IsValid() && s_SceneBlackEffect.effectHandle.IsDone)
			{
				s_SceneBlackEffect.effectHandle.effectGo.transform.ActiveTrans(s_isSceneBlackEffectShow & show);
				if (show)
				{
					s_SceneBlackEffect.effectHandle.effectGo.Play();
				}
			}
		}
		else if (show)
		{
			DestroySceneBlackEffect();
			if (TDMediaPackTable.TryGetVfxPrefab("pre_scene_yaan", out var vfxPrefab))
			{
				s_SceneBlackEffect = EffectManager.GetEffectHandleRef(vfxPrefab, isAsync: false, (IEffect effect, EffectPool.EffectHandleRef effectRef) =>
				{
					effect.ReBindParent(null);
					effect.transform.position = CameraManager.mainCamera.transform.position;
					effect.Play();
				});
				s_isSceneBlackEffectShow = true;
			}
		}
		else
		{
			if (s_SceneBlackEffect.IsValid() && s_SceneBlackEffect.effectHandle.IsDone)
			{
				s_SceneBlackEffect.effectHandle.effectGo.gameObject.GetComponent<Animator>()?.SetBool("End", value: true);
			}
			TimerMgr.instance.Stop(s_SceneBlackEffectCloseTimer);
			s_SceneBlackEffectCloseTimer = TimerMgr.instance.Once((float d) =>
			{
				DestroySceneBlackEffect();
			}, 5f);
			s_isSceneBlackEffectShow = false;
		}
	}

	public static void DestroySceneBlackEffect()
	{
		TimerMgr.instance.Stop(s_SceneBlackEffectCloseTimer);
		s_SceneBlackEffectCloseTimer = 0;
		EffectManager.FreeEffectHandleRef(s_SceneBlackEffect);
		s_SceneBlackEffect = default;
	}

	private static bool TryCreateController()
	{
		if (Application.isPlaying)
		{
			if (!m_CameraPPsEffect.IsValid())
			{
				if (!TDMediaPackTable.TryGetVfxPrefab("pre_timeline_photofilter", out var vfxPrefab))
				{
					return false;
				}
				m_CameraPPsEffect = EffectManager.GetEffectHandleRef(vfxPrefab, isAsync: false, (IEffect go, EffectPool.EffectHandleRef effectRef) =>
				{
					go.ReBindParent(null);
					m_CameraPPsController = go.gameObject.GetComponent<TimelinePhotoFilterController>();
				});
			}
			return true;
		}
		return true;
	}

	private static void DestroyCameraPPsController()
	{
		if (Application.isPlaying)
		{
			EffectManager.FreeEffectHandleRef(m_CameraPPsEffect);
			m_CameraPPsEffect = default;
			m_CameraPPsController = null;
		}
		else if (m_CameraPPsController != null)
		{
			UnityEngine.Object.DestroyImmediate(m_CameraPPsController.gameObject);
			m_CameraPPsController = null;
		}
	}

	public static void ShowCameraPPsFilter(bool show, SCameraPPsFilterParam param)
	{
		if (TryCreateController())
		{
			if (!show)
			{
				m_CameraPPsController.filterEnable = false;
				return;
			}
			m_CameraPPsController.filterEnable = true;
			param.Apply2Controller(m_CameraPPsController);
		}
	}

	public static void ShowCameraPPsMask(bool show, SCameraPPsMaskParam param)
	{
		if (TryCreateController())
		{
			if (!show)
			{
				m_CameraPPsController.vignetteEnable = false;
				return;
			}
			m_CameraPPsController.vignetteEnable = true;
			param.Apply2Controller(m_CameraPPsController);
		}
	}

	public static void ShowCameraPPsNoise(bool show, SCameraPPsNoiseParam param)
	{
		if (TryCreateController())
		{
			if (!show)
			{
				m_CameraPPsController.scratchEnable = false;
				return;
			}
			m_CameraPPsController.scratchEnable = true;
			param.Apply2Controller(m_CameraPPsController);
		}
	}

	public static void SetPreFilterIntensity(float intensity)
	{
		if (TryCreateController())
		{
			m_CameraPPsController.preFilterIntensity = intensity;
		}
	}

	public static void SetVignetteIntensity(float intensity)
	{
		if (TryCreateController())
		{
			m_CameraPPsController.vignetteIntensity = intensity;
		}
	}

	public static void SetStrength(float intensity)
	{
		if (TryCreateController())
		{
			m_CameraPPsController.strength = intensity;
		}
	}
}
