using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ShinySSRR;

[VolumeComponentMenu("Kronnect/Shiny SSRR")]
[ExecuteInEditMode]
public class ShinyScreenSpaceRaytracedReflections : VolumeComponent, IPostProcessComponent
{
	[Serializable]
	public sealed class ReflectionsWorkflowParameter : VolumeParameter<HKNMMLBEFLE>
	{
	}

	[Serializable]
	public sealed class OutputModeParameter : VolumeParameter<NGOBGFLOOHF>
	{
	}

	[Serializable]
	public sealed class CompareFunctionParameter : VolumeParameter<CompareFunction>
	{
	}

	[Tooltip("Reflection multiplier")]
	[Header("General Settings")]
	public ClampedFloatParameter reflectionsMultiplier = new ClampedFloatParameter(0f, 0f, 2f);

	[Tooltip("Show reflections in SceneView window")]
	public BoolParameter showInSceneView = new BoolParameter(value: true);

	[Tooltip("The 'Smoothness Only' workflow only takes into account a single value for both reflections intensity and roughness. The 'Metallic And Smoothness' workflow uses full physically based material properties where the metallic property defines the intensity of the reflection and the smoothness property its roughness.")]
	public ReflectionsWorkflowParameter reflectionsWorkflow = new ReflectionsWorkflowParameter
	{
		value = HKNMMLBEFLE.SmoothnessOnly
	};

	[Tooltip("Downsampling multiplier applied to the final blurred reflections")]
	public ClampedIntParameter downsampling = new ClampedIntParameter(1, 1, 8);

	[Tooltip("Bias applied to depth checking. Increase if reflections desappear at the distance")]
	public FloatParameter depthBias = new FloatParameter(0.03f);

	[Tooltip("Enables temporal filter which reduces flickering")]
	public BoolParameter temporalFilter = new BoolParameter(value: false);

	[Tooltip("Temporal filter response speed determines how fast the history buffer is discarded")]
	public FloatParameter temporalFilterResponseSpeed = new FloatParameter(1f);

	[Tooltip("Max number of samples used during the raymarch loop")]
	public ClampedIntParameter sampleCount = new ClampedIntParameter(16, 4, 128);

	[Tooltip("Maximum reflection distance")]
	public FloatParameter maxRayLength = new FloatParameter(24f);

	[Tooltip("Assumed thickness of geometry in the depth buffer before binary search")]
	public FloatParameter thickness = new FloatParameter(0.3f);

	[Tooltip("Number of refinements steps when a reflection hit is found")]
	public ClampedIntParameter binarySearchIterations = new ClampedIntParameter(6, 0, 16);

	[Tooltip("Increase accuracy of reflection hit after binary search by discarding points further than a reduced thickness.")]
	public BoolParameter refineThickness = new BoolParameter(value: false);

	[Tooltip("Assumed thickness of geometry in the depth buffer after binary search")]
	public ClampedFloatParameter thicknessFine = new ClampedFloatParameter(0.05f, 0.005f, 1f);

	[Tooltip("Jitter helps smoothing edges")]
	public ClampedFloatParameter jitter = new ClampedFloatParameter(0.3f, 0f, 1f);

	[Tooltip("Animates jitter every frame")]
	public BoolParameter animatedJitter = new BoolParameter(value: false);

	[Tooltip("Minimum smoothness to receive reflections")]
	public ClampedFloatParameter smoothnessThreshold = new ClampedFloatParameter(0f, 0f, 1f);

	[Tooltip("Reflection min intensity")]
	public ClampedFloatParameter reflectionsMinIntensity = new ClampedFloatParameter(0f, 0f, 1f);

	[Tooltip("Reflection max intensity")]
	public ClampedFloatParameter reflectionsMaxIntensity = new ClampedFloatParameter(1f, 0f, 1f);

	[Tooltip("Reflection intensity mapping curve.")]
	public AnimationCurveParameter reflectionsIntensityCurve = new AnimationCurveParameter(AnimationCurve.Linear(0f, 0f, 1f, 1f));

	[Tooltip("Reflection smooothness mapping curve.")]
	public AnimationCurveParameter reflectionsSmoothnessCurve = new AnimationCurveParameter(new AnimationCurve(new Keyframe(0f, 0f, 0f, 0.166666f), new Keyframe(0.5f, 0.25f, 0.833333f, 1.166666f), new Keyframe(1f, 1f, 1.833333f, 0f)));

	[Tooltip("Reduces reflection based on view angle")]
	public ClampedFloatParameter fresnel = new ClampedFloatParameter(0.75f, 0f, 1f);

	[Tooltip("Reflection decay with distance to reflective point")]
	public FloatParameter decay = new FloatParameter(2f);

	[Tooltip("Reduces intensity of specular reflections")]
	public BoolParameter specularControl = new BoolParameter(value: true);

	[Min(0f)]
	[Tooltip("Power of the specular filter")]
	public FloatParameter specularSoftenPower = new FloatParameter(15f);

	[Tooltip("Controls the attenuation range of effect on screen borders")]
	public ClampedFloatParameter vignetteSize = new ClampedFloatParameter(1.1f, 0.5f, 2f);

	[Tooltip("Controls the attenuation gradient of effect on screen borders")]
	public ClampedFloatParameter vignettePower = new ClampedFloatParameter(1.5f, 0.1f, 10f);

	[Tooltip("Ray dispersion with distance")]
	[Header("Reflection Sharpness")]
	public FloatParameter fuzzyness = new FloatParameter(0f);

	[Tooltip("Makes sharpen reflections near objects")]
	public FloatParameter contactHardening = new FloatParameter(0f);

	[Tooltip("Minimum blur to be applied")]
	public ClampedFloatParameter minimumBlur = new ClampedFloatParameter(0.25f, 0f, 4f);

	[Tooltip("Downsampling multiplier applied to the blur")]
	public ClampedIntParameter blurDownsampling = new ClampedIntParameter(1, 1, 8);

	[Tooltip("Custom directional blur strength")]
	public Vector2Parameter blurStrength = new Vector2Parameter(Vector2.one);

	[Header("Advanced Options")]
	[Tooltip("Show final result / debug view or compare view")]
	public OutputModeParameter outputMode = new OutputModeParameter
	{
		value = NGOBGFLOOHF.Final
	};

	[Tooltip("Position of the dividing line")]
	public ClampedFloatParameter separationPos = new ClampedFloatParameter(0.5f, -0.01f, 1.01f);

	[Tooltip("HDR reflections")]
	public BoolParameter lowPrecision = new BoolParameter(value: false);

	[Tooltip("Prevents out of range colors when composing reflections in the destination buffer. This operation performs a ping-pong copy of the frame buffer which can be expensive. Use only if required.")]
	public BoolParameter stopNaN = new BoolParameter(value: false);

	[Tooltip("Enables stencil check during GI composition. This option let you exclude GI over certain objects that also use stencil buffer.")]
	public BoolParameter stencilCheck = new BoolParameter(value: false);

	public IntParameter stencilValue = new IntParameter(1);

	public CompareFunctionParameter stencilCompareFunction = new CompareFunctionParameter
	{
		value = CompareFunction.NotEqual
	};

	[Tooltip("Uses any reflection script when rendering in deferred rendering path. Usually, when rendering in deferred, you don't need to add Reflections scripts to gameobjects to get reflections. However, some effects can be achieved on transparent objects like puddles by adding a Reflections script on them.")]
	public BoolParameter useReflectionsScripts = new BoolParameter(value: false);

	[Tooltip("In deferred, skips full screen deferred pass. This way you can just compute reflections on surfaces with Reflections scripts.")]
	public BoolParameter skipDeferredPass = new BoolParameter(value: false);

	public static float metallicGradientCachedId;

	public static float smoothnessGradientCachedId;

	public bool IsTileCompatible()
	{
		return true;
	}

	public void MCIFOFGCJKH(JPCIKGINNHJ AIHIBIFENJL)
	{
		switch (AIHIBIFENJL)
		{
		case JPCIKGINNHJ.Fast:
			sampleCount.Override(16);
			maxRayLength.Override(6f);
			binarySearchIterations.Override(4);
			downsampling.Override(3);
			thickness.Override(0.5f);
			refineThickness.Override(x: false);
			jitter.Override(0.3f);
			temporalFilter.Override(x: false);
			break;
		case JPCIKGINNHJ.Medium:
			sampleCount.Override(24);
			maxRayLength.Override(12f);
			binarySearchIterations.Override(5);
			downsampling.Override(2);
			refineThickness.Override(x: false);
			temporalFilter.Override(x: false);
			break;
		case JPCIKGINNHJ.High:
			sampleCount.Override(48);
			maxRayLength.Override(24f);
			binarySearchIterations.Override(6);
			downsampling.Override(1);
			refineThickness.Override(x: false);
			thicknessFine.Override(0.05f);
			temporalFilter.Override(x: false);
			break;
		case JPCIKGINNHJ.Superb:
			sampleCount.Override(88);
			maxRayLength.Override(48f);
			binarySearchIterations.Override(7);
			downsampling.Override(1);
			refineThickness.Override(x: true);
			thicknessFine.Override(0.02f);
			temporalFilter.Override(x: true);
			break;
		case JPCIKGINNHJ.Ultra:
			sampleCount.Override(128);
			maxRayLength.Override(64f);
			binarySearchIterations.Override(8);
			downsampling.Override(1);
			refineThickness.Override(x: true);
			thicknessFine.Override(0.02f);
			temporalFilter.Override(x: true);
			break;
		}
		ShinyReflections.needUpdateMaterials = true;
	}

	private void GNLOAAOOBNM()
	{
		decay.value = Mathf.Max(1f, decay.value);
		maxRayLength.value = Mathf.Max(0.1f, maxRayLength.value);
		fuzzyness.value = Mathf.Max(0f, fuzzyness.value);
		thickness.value = Mathf.Max(0.01f, thickness.value);
		thicknessFine.value = Mathf.Max(0.01f, thicknessFine.value);
		contactHardening.value = Mathf.Max(0f, contactHardening.value);
		reflectionsMaxIntensity.value = Mathf.Max(reflectionsMinIntensity.value, reflectionsMaxIntensity.value);
		Vector2 value = blurStrength.value;
		value.x = Mathf.Max(value.x, 0f);
		value.y = Mathf.Max(value.y, 0f);
		blurStrength.value = value;
		temporalFilterResponseSpeed.value = Mathf.Max(0f, temporalFilterResponseSpeed.value);
		metallicGradientCachedId = (smoothnessGradientCachedId = -1f);
	}

	public bool IsActive()
	{
		if (reflectionsMultiplier.value > 0f)
		{
			return reflectionsMaxIntensity.value > 0f;
		}
		return false;
	}
}
