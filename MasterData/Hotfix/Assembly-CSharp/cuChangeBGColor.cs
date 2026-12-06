using System.Collections.Generic;
using DG.Tweening;
using Framework.Helper;
using GameData.Resources.Naninovel.CustomRes;
using Naninovel;
using UnityEngine;
using UnityEngine.Rendering;

public class cuChangeBGColor : Command
{
	private static readonly float _DEFAULT_BLUR_RADIUS = 1.49f;

	public IntegerParameter darkType;

	public BooleanParameter darkOpen;

	public DecimalParameter fadeTime = 0f;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if ((int)darkType == 1)
		{
			IBackgroundManager service = Engine.GetService<IBackgroundManager>();
			IBackgroundActor bgActor = service.GetActor("MainBackground");
			if (bgActor != null)
			{
				Color col = Color.white * (darkOpen ? 0.5f : 1f);
				col = col.Gamma();
				DOTween.To(() => bgActor.TintColor, (Color a) =>
				{
					bgActor.TintColor = a;
				}, col, fadeTime);
			}
		}
		else if ((int)darkType == 2)
		{
			if (MonoSingleton<CUDialogCustom>.Valid())
			{
				MonoSingleton<CUDialogCustom>.Get().SetMostFrontMask(darkOpen, fadeTime);
			}
		}
		else if ((int)darkType == 3 || (int)darkType == 4)
		{
			ICameraManager service2 = Engine.GetService<ICameraManager>();
			if (service2 != null && service2.Camera != null)
			{
				Camera cam = service2.Camera;
				if ((bool)darkOpen)
				{
					cam.SetRenderFeatureActive(ScenarioManager.POST_EFFECT_GAUSSIAN_BLUR, active: true);
					RFVolGaussianBlur blur = getPostEffect();
					if (blur != null)
					{
						blur.blurRadius = new FloatParameter(0f);
					}
					GameTimer.Create("cuChangeBGColor", fadeTime, (float pass, float delta) =>
					{
						if (blur != null && (float)fadeTime > 0f)
						{
							blur.blurRadius = new FloatParameter(Mathf.Lerp(0f, _DEFAULT_BLUR_RADIUS, Mathf.Clamp01(pass / (float)fadeTime)));
						}
					}, () =>
					{
						if (blur != null)
						{
							blur.blurRadius = new FloatParameter(_DEFAULT_BLUR_RADIUS);
						}
					});
				}
				else
				{
					RFVolGaussianBlur blur2 = getPostEffect();
					if (blur2 != null)
					{
						blur2.blurRadius = new FloatParameter(_DEFAULT_BLUR_RADIUS);
					}
					GameTimer.Create("cuChangeBGColor", fadeTime, (float pass, float delta) =>
					{
						if (blur2 != null && (float)fadeTime > 0f)
						{
							blur2.blurRadius = new FloatParameter(Mathf.Lerp(_DEFAULT_BLUR_RADIUS, 0f, Mathf.Clamp01(pass / (float)fadeTime)));
						}
					}, () =>
					{
						if (blur2 != null)
						{
							cam.SetRenderFeatureActive(ScenarioManager.POST_EFFECT_GAUSSIAN_BLUR, active: false);
						}
					});
				}
			}
			if ((int)darkType == 3)
			{
				List<CommonModel> list = new List<CommonModel>();
				if (MonoSingleton<ModelMgr>.Valid())
				{
					MonoSingleton<ModelMgr>.Get().QueryActiveModel(list);
					for (int num = 0; num < list.Count; num++)
					{
						if (list.get_Item(num) != null)
						{
							list.get_Item(num).enabled = !darkOpen;
						}
					}
				}
			}
		}
		return UniTask.CompletedTask;
	}

	private RFVolGaussianBlur getPostEffect()
	{
		RFVolGaussianBlur result = null;
		ICameraManager service = Engine.GetService<ICameraManager>();
		if (service != null && service.Camera != null)
		{
			PP_VolumnGeneric pP_VolumnGeneric = service.Camera.GetScriptableRendererFeature(ScenarioManager.POST_EFFECT_GAUSSIAN_BLUR) as PP_VolumnGeneric;
			if (pP_VolumnGeneric != null && pP_VolumnGeneric.profile != null && pP_VolumnGeneric.profile.components != null)
			{
				for (int i = 0; i < pP_VolumnGeneric.profile.components.Count; i++)
				{
					if (pP_VolumnGeneric.profile.components.get_Item(i) is RFVolGaussianBlur)
					{
						result = pP_VolumnGeneric.profile.components.get_Item(i) as RFVolGaussianBlur;
						break;
					}
				}
			}
		}
		return result;
	}
}
