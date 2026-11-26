using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.RenderPipeline;

[ExecuteAlways]
public class EffectBlurDarken : SubEffectBase
{
	public bool trigger;

	public Volume volume;

	public float duration = 0.5f;

	public bool useDarken;

	public AnimationCurve darkenIntensityCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public bool useDesaturate = true;

	public AnimationCurve desaturateCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public bool useBlur = true;

	public AnimationCurve IntensityCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public AnimationCurve blurCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public AnimationCurve radialBlurCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	private static readonly int IsSidestepDesaturateId = Shader.PropertyToID("_IsSidestepDesaturate");

	private static readonly int SidestepDesaturateId = Shader.PropertyToID("_SidestepDesaturate");

	private static readonly int DarkenIntensityId = Shader.PropertyToID("_DarkenIntensity");

	private RadialBlur profile;

	private float time;

	private int _defaultLayer = -1;

	private Renderer[] renderers;

	private int defaultLayer
	{
		get
		{
			if (_defaultLayer < 0)
			{
				_defaultLayer = LayerMask.NameToLayer("Default");
			}
			return _defaultLayer;
		}
	}

	private void Start()
	{
		SetLayerToDefault();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (volume == null)
		{
			volume = GetComponent<Volume>();
		}
		if ((bool)profile)
		{
			profile.isEnabled.value = true;
		}
		time = 0f;
		trigger = true;
		renderers = GetComponentsInChildren<Renderer>();
		if ((bool)volume && (bool)volume.sharedProfile)
		{
			volume.sharedProfile.TryGet<RadialBlur>(out profile);
			_ = (bool)profile;
		}
	}

	private void OnDisable()
	{
		ChangeShaderParameter(0f, useDesaturate: false, 0f);
		if ((bool)profile)
		{
			profile.isEnabled.value = false;
		}
		renderers = null;
		volume = null;
		profile = null;
		trigger = false;
	}

	private void Update()
	{
		if (gameObject.layer != defaultLayer)
		{
			SetLayerToDefault();
		}
		if (trigger && !(profile == null))
		{
			time += Time.deltaTime;
			float t = Mathf.Clamp01(time / duration);
			if (useBlur)
			{
				profile.isEnabled.value = true;
				profile.Intensity.value = IntensityCurve.Evaluate(t);
				profile.BlurScale.value = blurCurve.Evaluate(t);
				profile.RadialBlurScale.value = radialBlurCurve.Evaluate(t);
			}
			else
			{
				profile.isEnabled.value = false;
				profile.Intensity.value = 0f;
				profile.BlurScale.value = 0f;
				profile.RadialBlurScale.value = 0f;
			}
			float desaturateValue = (useDesaturate ? desaturateCurve.Evaluate(t) : 0f);
			ChangeShaderParameter(1f, useDesaturate, desaturateValue);
			SetMaterialProperty(t, desaturateValue);
			if (time >= duration)
			{
				Stop();
				time = 0f;
				trigger = false;
				ChangeShaderParameter(0f, useDesaturate: false, 0f);
			}
		}
	}

	public new void Stop()
	{
		if ((bool)profile)
		{
			profile.isEnabled.value = false;
		}
	}

	private void ChangeShaderParameter(float value, bool useDesaturate, float desaturateValue)
	{
		if (useDesaturate)
		{
			Shader.SetGlobalFloat(IsSidestepDesaturateId, value);
			Shader.SetGlobalFloat(SidestepDesaturateId, desaturateValue);
		}
		else
		{
			Shader.SetGlobalFloat(IsSidestepDesaturateId, 0f);
			Shader.SetGlobalFloat(SidestepDesaturateId, 0f);
		}
	}

	private void SetMaterialProperty(float t, float desaturateValue)
	{
		if (renderers == null)
		{
			return;
		}
		float value = (useDarken ? darkenIntensityCurve.Evaluate(t) : 0f);
		Renderer[] array = renderers;
		foreach (Renderer renderer in array)
		{
			if ((bool)renderer)
			{
				Material sharedMaterial = renderer.sharedMaterial;
				if ((bool)sharedMaterial)
				{
					sharedMaterial.SetFloat(DarkenIntensityId, value);
					sharedMaterial.SetFloat(SidestepDesaturateId, desaturateValue);
				}
			}
		}
	}

	private void SetLayerToDefault()
	{
		gameObject.layer = defaultLayer;
	}
}
