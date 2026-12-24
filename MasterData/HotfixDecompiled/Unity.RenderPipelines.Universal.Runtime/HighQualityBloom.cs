[Serializable]
[VolumeComponentMenuForRenderPipeline("Post-processing/High Quality Bloom", new Type[] { typeof(UniversalRenderPipeline) })]
public class HighQualityBloom : VolumeComponent, IPostProcessComponent
{
	public enum Workflow
	{
		Threshold,
		Selective,
		Natural
	}

	public enum AntiFlickerMode
	{
		Balanced,
		Strong
	}

	public enum Quality
	{
		Ultra = 1,
		High = 2,
		Medium = 4,
		Low = 8,
		VeryLow = 12
	}

	public enum DebugView
	{
		None,
		RawBloom,
		RawLensFlare,
		RawGlare,
		Bloom,
		LensFlare,
		Glare,
		Composite
	}

	public enum RenderPriority
	{
		Quality,
		Balanced,
		Performance
	}

	public enum LensFlareStyle
	{
		Custom,
		Average,
		MultiAverage,
		Old,
		OldFocused,
		Distorted
	}

	public enum GlareStyle
	{
		Custom,
		Line,
		Tri,
		Cross,
		DistortedCross,
		Star,
		Flake
	}

	internal enum RenderPipeline
	{
		Legacy,
		SRP
	}

	[Serializable]
	public sealed class RenderPriorityParameter : VolumeParameter<RenderPriority>
	{
		public override void Interp(RenderPriority from, RenderPriority to, float t)
		{
			if (WrappersManagerImpl.IsPatched(89))
			{
				WrappersManagerImpl.GetPatch(89).__Gen_Wrap_16(this, from, to, t);
			}
			else
			{
				value = ((t > 0f) ? to : from);
			}
		}
	}

	[Serializable]
	public sealed class Texture2DParameter : VolumeParameter<Texture2D>
	{
		public override void Interp(Texture2D from, Texture2D to, float t)
		{
			if (WrappersManagerImpl.IsPatched(90))
			{
				WrappersManagerImpl.GetPatch(90).__Gen_Wrap_17(this, from, to, t);
			}
			else
			{
				value = ((t > 0f) ? to : from);
			}
		}
	}

	[Serializable]
	public sealed class DebugViewParameter : VolumeParameter<DebugView>
	{
		public override void Interp(DebugView from, DebugView to, float t)
		{
			if (WrappersManagerImpl.IsPatched(91))
			{
				WrappersManagerImpl.GetPatch(91).__Gen_Wrap_18(this, from, to, t);
			}
			else
			{
				value = ((t > 0f) ? to : from);
			}
		}
	}

	[Serializable]
	public sealed class QualityParameter : VolumeParameter<Quality>
	{
		public override void Interp(Quality from, Quality to, float t)
		{
			if (WrappersManagerImpl.IsPatched(92))
			{
				WrappersManagerImpl.GetPatch(92).__Gen_Wrap_19(this, from, to, t);
			}
			else
			{
				value = ((t > 0f) ? to : from);
			}
		}
	}

	[Serializable]
	public sealed class AntiFlickerModeParameter : VolumeParameter<AntiFlickerMode>
	{
		public override void Interp(AntiFlickerMode from, AntiFlickerMode to, float t)
		{
			if (WrappersManagerImpl.IsPatched(93))
			{
				WrappersManagerImpl.GetPatch(93).__Gen_Wrap_20(this, from, to, t);
			}
			else
			{
				value = ((t > 0f) ? to : from);
			}
		}
	}

	[Serializable]
	public sealed class WorkflowParameter : VolumeParameter<Workflow>
	{
		public override void Interp(Workflow from, Workflow to, float t)
		{
			if (WrappersManagerImpl.IsPatched(94))
			{
				WrappersManagerImpl.GetPatch(94).__Gen_Wrap_21(this, from, to, t);
			}
			else
			{
				value = ((t > 0f) ? to : from);
			}
		}
	}

	[Serializable]
	public sealed class LayerMaskParameter : VolumeParameter<LayerMask>
	{
		public override void Interp(LayerMask from, LayerMask to, float t)
		{
			if (WrappersManagerImpl.IsPatched(95))
			{
				WrappersManagerImpl.GetPatch(95).__Gen_Wrap_22(this, from, to, t);
			}
			else
			{
				value = ((t > 0f) ? to : from);
			}
		}
	}

	[Serializable]
	public sealed class MinMaxRangeParameter : VolumeParameter<MinMaxRange>
	{
		public override void Interp(MinMaxRange from, MinMaxRange to, float t)
		{
			if (WrappersManagerImpl.IsPatched(96))
			{
				WrappersManagerImpl.GetPatch(96).__Gen_Wrap_23(this, from, to, t);
				return;
			}
			m_Value.minValue = Mathf.Lerp(from.minValue, to.minValue, t);
			m_Value.maxValue = Mathf.Lerp(from.maxValue, to.maxValue, t);
		}
	}

	[Serializable]
	public sealed class GlareStyleParameter : VolumeParameter<GlareStyle>
	{
		public override void Interp(GlareStyle from, GlareStyle to, float t)
		{
			if (WrappersManagerImpl.IsPatched(97))
			{
				WrappersManagerImpl.GetPatch(97).__Gen_Wrap_24(this, from, to, t);
			}
			else
			{
				value = ((t > 0f) ? to : from);
			}
		}
	}

	[Serializable]
	public sealed class LensFlareStyleParameter : VolumeParameter<LensFlareStyle>
	{
		public override void Interp(LensFlareStyle from, LensFlareStyle to, float t)
		{
			if (WrappersManagerImpl.IsPatched(98))
			{
				WrappersManagerImpl.GetPatch(98).__Gen_Wrap_25(this, from, to, t);
			}
			else
			{
				value = ((t > 0f) ? to : from);
			}
		}
	}

	public static BoolParameter enable = new BoolParameter(value: true);

	public BoolParameter allowGeometryShaders = new BoolParameter(value: true);

	public BoolParameter allowComputeShaders = new BoolParameter(value: true);

	public static RenderPriorityParameter renderPriority = new RenderPriorityParameter
	{
		value = RenderPriority.Balanced
	};

	public DebugViewParameter debugView = new DebugViewParameter
	{
		value = DebugView.None
	};

	public static QualityParameter quality = new QualityParameter
	{
		value = Quality.High
	};

	public AntiFlickerModeParameter antiFlickerMode = new AntiFlickerModeParameter
	{
		value = AntiFlickerMode.Balanced
	};

	public WorkflowParameter workflow = new WorkflowParameter
	{
		value = Workflow.Threshold
	};

	public LayerMaskParameter selectiveRenderLayerMask = new LayerMaskParameter
	{
		value = -1
	};

	[Range(-1f, 1f)]
	public ClampedFloatParameter anamorphicRatio = new ClampedFloatParameter(0f, -1f, 1f);

	[Range(0f, 1f)]
	public ClampedFloatParameter lumaScale = new ClampedFloatParameter(0f, 0f, 1f);

	[Range(0f, 1f)]
	public ClampedFloatParameter blooming = new ClampedFloatParameter(0f, 0f, 1f);

	[Range(0f, 1f)]
	public ClampedFloatParameter bloomingChar = new ClampedFloatParameter(0.25f, 0f, 1f);

	[MinMaxRange(0f, 10f)]
	public MinMaxRangeParameter bloomThreshold = new MinMaxRangeParameter
	{
		value = new MinMaxRange(1.25f, 10f)
	};

	[Range(1f, 10f)]
	public ClampedFloatParameter bloomScattering = new ClampedFloatParameter(4f, 1f, 8f);

	public FloatParameter bloomIntensity = new FloatParameter(0f);

	public FloatParameter bloomIntensityChar = new FloatParameter(0f);

	public BoolParameter suppressCharacterOutlineBloom = new BoolParameter(value: false);

	public ColorParameter bloomTint = new ColorParameter(Color.white, hdr: false, showAlpha: false, showEyeDropper: true);

	[MinMaxRange(0f, 10f)]
	public MinMaxRangeParameter bloomThresholdChar = new MinMaxRangeParameter
	{
		value = new MinMaxRange(1.25f, 10f)
	};

	public FloatParameter bloomIntensityCharacterOnly = new FloatParameter(0f);

	public ColorParameter bloomTintCharacterOnly = new ColorParameter(Color.white, hdr: false, showAlpha: false, showEyeDropper: true);

	public FloatParameter bloomBrightnessCharacterOnly = new FloatParameter(1f);

	public BoolParameter allowLensSurface = new BoolParameter(value: false, overrideState: true);

	public Texture2DParameter lensSurfaceDirtTexture = new Texture2DParameter();

	public FloatParameter lensSurfaceDirtIntensity = new FloatParameter(0f);

	public Texture2DParameter lensSurfaceDiffractionTexture = new Texture2DParameter();

	public FloatParameter lensSurfaceDiffractionIntensity = new FloatParameter(0f);

	public BoolParameter allowLensFlare = new BoolParameter(value: false, overrideState: true);

	public LensFlareStyleParameter lensFlareStyle = new LensFlareStyleParameter
	{
		value = LensFlareStyle.Average
	};

	[Range(0f, 25f)]
	public ClampedFloatParameter lensFlareGhostFade = new ClampedFloatParameter(10f, 0f, 25f);

	public FloatParameter lensFlareGhostIntensity = new FloatParameter(0f);

	[MinMaxRange(0f, 10f)]
	public MinMaxRangeParameter lensFlareThreshold = new MinMaxRangeParameter
	{
		value = new MinMaxRange(1.3f, 10f)
	};

	[Range(0f, 8f)]
	public ClampedFloatParameter lensFlareScattering = new ClampedFloatParameter(5f, 0f, 8f);

	public Texture2DParameter lensFlareColorRamp = new Texture2DParameter();

	[Range(-100f, 100f)]
	public ClampedFloatParameter lensFlareChromaticAberration = new ClampedFloatParameter(53f, -100f, 100f);

	[Range(0f, 5f)]
	public ClampedIntParameter lensFlareGhostCount = new ClampedIntParameter(3, 0, 5);

	[Range(-1f, 1f)]
	public ClampedFloatParameter lensFlareGhostDispersal = new ClampedFloatParameter(0.6f, -1f, 1f);

	[Range(0f, 25f)]
	public ClampedFloatParameter lensFlareHaloFade = new ClampedFloatParameter(2f, 0f, 25f);

	public FloatParameter lensFlareHaloIntensity = new FloatParameter(2f);

	[Range(0f, 1f)]
	public ClampedFloatParameter lensFlareHaloSize = new ClampedFloatParameter(0.4f, 0f, 1f);

	public BoolParameter allowGlare = new BoolParameter(value: false, overrideState: true);

	[Range(0f, 1f)]
	public ClampedFloatParameter glareBlend = new ClampedFloatParameter(0.33f, 0f, 1f);

	public FloatParameter glareIntensity = new FloatParameter(1f);

	[Range(0f, 360f)]
	public ClampedFloatParameter glareAngle = new ClampedFloatParameter(0f, 0f, 360f);

	[MinMaxRange(0f, 10f)]
	public MinMaxRangeParameter glareThreshold = new MinMaxRangeParameter
	{
		value = new MinMaxRange(1.25f, 10f)
	};

	[Range(1f, 4f)]
	public ClampedIntParameter glareStreaks = new ClampedIntParameter(4, 1, 4);

	[Range(0f, 4f)]
	public ClampedFloatParameter glareScattering = new ClampedFloatParameter(2f, 0f, 4f);

	public GlareStyleParameter glareStyle = new GlareStyleParameter
	{
		value = GlareStyle.DistortedCross
	};

	[Range(0f, 10f)]
	public ClampedFloatParameter glareSample0Scattering = new ClampedFloatParameter(5f, 0f, 10f);

	[Range(0f, 360f)]
	public ClampedFloatParameter glareSample0Angle = new ClampedFloatParameter(0f, 0f, 360f);

	public FloatParameter glareSample0Intensity = new FloatParameter(0f);

	[Range(0f, 10f)]
	public ClampedFloatParameter glareSample0Offset = new ClampedFloatParameter(0f, 0f, 10f);

	[Range(0f, 10f)]
	public ClampedFloatParameter glareSample1Scattering = new ClampedFloatParameter(5f, 0f, 10f);

	[Range(0f, 360f)]
	public ClampedFloatParameter glareSample1Angle = new ClampedFloatParameter(45f, 0f, 360f);

	public FloatParameter glareSample1Intensity = new FloatParameter(0f);

	[Range(0f, 10f)]
	public ClampedFloatParameter glareSample1Offset = new ClampedFloatParameter(0f, 0f, 10f);

	[Range(0f, 10f)]
	public ClampedFloatParameter glareSample2Scattering = new ClampedFloatParameter(5f, 0f, 10f);

	[Range(0f, 360f)]
	public ClampedFloatParameter glareSample2Angle = new ClampedFloatParameter(90f, 0f, 360f);

	public FloatParameter glareSample2Intensity = new FloatParameter(0f);

	[Range(0f, 10f)]
	public ClampedFloatParameter glareSample2Offset = new ClampedFloatParameter(0f, 0f, 10f);

	[Range(0f, 10f)]
	public ClampedFloatParameter glareSample3Scattering = new ClampedFloatParameter(5f, 0f, 10f);

	[Range(0f, 360f)]
	public ClampedFloatParameter glareSample3Angle = new ClampedFloatParameter(135f, 0f, 360f);

	public FloatParameter glareSample3Intensity = new FloatParameter(0f);

	[Range(0f, 10f)]
	public ClampedFloatParameter glareSample3Offset = new ClampedFloatParameter(0f, 0f, 10f);

	public bool IsActive()
	{
		if (WrappersManagerImpl.IsPatched(1))
		{
			return WrappersManagerImpl.GetPatch(1).__Gen_Wrap_0(this);
		}
		if (enable.value)
		{
			if (!(bloomIntensity.value > 0f) && (!allowLensFlare.value || (!(lensFlareGhostIntensity.value > 0f) && !(lensFlareHaloIntensity.value > 0f))))
			{
				if (allowGlare.value && glareIntensity.value > 0f)
				{
					if (!(glareSample0Intensity.value > 0f) && !(glareSample1Intensity.value > 0f) && !(glareSample2Intensity.value > 0f))
					{
						return glareSample3Intensity.value > 0f;
					}
					return true;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		if (WrappersManagerImpl.IsPatched(6))
		{
			return WrappersManagerImpl.GetPatch(6).__Gen_Wrap_0(this);
		}
		return true;
	}

	public bool GetAllowGeometryShaders()
	{
		if (WrappersManagerImpl.IsPatched(7))
		{
			return WrappersManagerImpl.GetPatch(7).__Gen_Wrap_0(this);
		}
		return false;
	}

	public bool GetAllowComputeShaders()
	{
		if (WrappersManagerImpl.IsPatched(8))
		{
			return WrappersManagerImpl.GetPatch(8).__Gen_Wrap_0(this);
		}
		return false;
	}

	public DebugView GetDebugView()
	{
		if (WrappersManagerImpl.IsPatched(9))
		{
			return WrappersManagerImpl.GetPatch(9).__Gen_Wrap_3(this);
		}
		return debugView.value;
	}

	public AntiFlickerMode GetAntiFlickerMode()
	{
		if (WrappersManagerImpl.IsPatched(10))
		{
			return WrappersManagerImpl.GetPatch(10).__Gen_Wrap_4(this);
		}
		return antiFlickerMode.value;
	}

	public Workflow GetWorkflow()
	{
		if (WrappersManagerImpl.IsPatched(11))
		{
			return WrappersManagerImpl.GetPatch(11).__Gen_Wrap_5(this);
		}
		return workflow.value;
	}

	public LayerMask GetSelectiveRenderLayerMask()
	{
		if (WrappersManagerImpl.IsPatched(12))
		{
			return WrappersManagerImpl.GetPatch(12).__Gen_Wrap_6(this);
		}
		return selectiveRenderLayerMask.value;
	}

	public float GetAnamorphicRatio()
	{
		if (WrappersManagerImpl.IsPatched(13))
		{
			return WrappersManagerImpl.GetPatch(13).__Gen_Wrap_7(this);
		}
		return anamorphicRatio.value;
	}

	public float GetLumaScale()
	{
		if (WrappersManagerImpl.IsPatched(14))
		{
			return WrappersManagerImpl.GetPatch(14).__Gen_Wrap_7(this);
		}
		return lumaScale.value;
	}

	public float GetBlooming()
	{
		if (WrappersManagerImpl.IsPatched(15))
		{
			return WrappersManagerImpl.GetPatch(15).__Gen_Wrap_7(this);
		}
		return blooming.value;
	}

	public float GetBloomingChar()
	{
		if (WrappersManagerImpl.IsPatched(16))
		{
			return WrappersManagerImpl.GetPatch(16).__Gen_Wrap_7(this);
		}
		return bloomingChar.value;
	}

	public MinMaxRange GetBloomThreshold()
	{
		if (WrappersManagerImpl.IsPatched(17))
		{
			return WrappersManagerImpl.GetPatch(17).__Gen_Wrap_8(this);
		}
		return bloomThreshold.value;
	}

	public float GetBloomScattering()
	{
		if (WrappersManagerImpl.IsPatched(18))
		{
			return WrappersManagerImpl.GetPatch(18).__Gen_Wrap_7(this);
		}
		return bloomScattering.value;
	}

	public float GetBloomIntensity()
	{
		if (WrappersManagerImpl.IsPatched(19))
		{
			return WrappersManagerImpl.GetPatch(19).__Gen_Wrap_7(this);
		}
		return bloomIntensity.value;
	}

	public Color GetBloomTint()
	{
		if (WrappersManagerImpl.IsPatched(20))
		{
			return WrappersManagerImpl.GetPatch(20).__Gen_Wrap_9(this);
		}
		return bloomTint.value;
	}

	public MinMaxRange GetBloomThresholdChar()
	{
		if (WrappersManagerImpl.IsPatched(21))
		{
			return WrappersManagerImpl.GetPatch(21).__Gen_Wrap_8(this);
		}
		return bloomThresholdChar.value;
	}

	public float GetBloomBrightnessCharacterOnly()
	{
		if (WrappersManagerImpl.IsPatched(22))
		{
			return WrappersManagerImpl.GetPatch(22).__Gen_Wrap_7(this);
		}
		return bloomBrightnessCharacterOnly.value;
	}

	public float GetBloomIntensityChar()
	{
		if (WrappersManagerImpl.IsPatched(23))
		{
			return WrappersManagerImpl.GetPatch(23).__Gen_Wrap_7(this);
		}
		return bloomIntensityChar.value;
	}

	public Color GetBloomTintCharacterOnly()
	{
		if (WrappersManagerImpl.IsPatched(24))
		{
			return WrappersManagerImpl.GetPatch(24).__Gen_Wrap_9(this);
		}
		return bloomTintCharacterOnly.value;
	}

	public bool GetAllowLensSurface()
	{
		if (WrappersManagerImpl.IsPatched(25))
		{
			return WrappersManagerImpl.GetPatch(25).__Gen_Wrap_0(this);
		}
		return allowLensSurface.value;
	}

	public Texture2D GetLensSurfaceDirtTexture()
	{
		if (WrappersManagerImpl.IsPatched(26))
		{
			return WrappersManagerImpl.GetPatch(26).__Gen_Wrap_10(this);
		}
		return lensSurfaceDirtTexture.value;
	}

	public float GetLensSurfaceDirtIntensity()
	{
		if (WrappersManagerImpl.IsPatched(27))
		{
			return WrappersManagerImpl.GetPatch(27).__Gen_Wrap_7(this);
		}
		return lensSurfaceDirtIntensity.value;
	}

	public Texture2D GetLensSurfaceDiffractionTexture()
	{
		if (WrappersManagerImpl.IsPatched(28))
		{
			return WrappersManagerImpl.GetPatch(28).__Gen_Wrap_10(this);
		}
		return lensSurfaceDiffractionTexture.value;
	}

	public float GetLensSurfaceDiffractionIntensity()
	{
		if (WrappersManagerImpl.IsPatched(29))
		{
			return WrappersManagerImpl.GetPatch(29).__Gen_Wrap_7(this);
		}
		return lensSurfaceDiffractionIntensity.value;
	}

	public bool GetAllowLensFlare()
	{
		if (WrappersManagerImpl.IsPatched(30))
		{
			return WrappersManagerImpl.GetPatch(30).__Gen_Wrap_0(this);
		}
		return allowLensFlare.value;
	}

	public LensFlareStyle GetLensFlareStyle()
	{
		if (WrappersManagerImpl.IsPatched(31))
		{
			return WrappersManagerImpl.GetPatch(31).__Gen_Wrap_11(this);
		}
		return lensFlareStyle.value;
	}

	public float GetLensFlareGhostFade()
	{
		if (WrappersManagerImpl.IsPatched(32))
		{
			return WrappersManagerImpl.GetPatch(32).__Gen_Wrap_7(this);
		}
		return lensFlareGhostFade.value;
	}

	public float GetLensFlareGhostIntensity()
	{
		if (WrappersManagerImpl.IsPatched(33))
		{
			return WrappersManagerImpl.GetPatch(33).__Gen_Wrap_7(this);
		}
		return lensFlareGhostIntensity.value;
	}

	public MinMaxRange GetLensFlareThreshold()
	{
		if (WrappersManagerImpl.IsPatched(34))
		{
			return WrappersManagerImpl.GetPatch(34).__Gen_Wrap_8(this);
		}
		return lensFlareThreshold.value;
	}

	public float GetLensFlareScattering()
	{
		if (WrappersManagerImpl.IsPatched(35))
		{
			return WrappersManagerImpl.GetPatch(35).__Gen_Wrap_7(this);
		}
		return lensFlareScattering.value;
	}

	public Texture2D GetLensFlareColorRamp()
	{
		if (WrappersManagerImpl.IsPatched(36))
		{
			return WrappersManagerImpl.GetPatch(36).__Gen_Wrap_10(this);
		}
		return lensFlareColorRamp.value;
	}

	public float GetLensFlareChromaticAberration()
	{
		if (WrappersManagerImpl.IsPatched(37))
		{
			return WrappersManagerImpl.GetPatch(37).__Gen_Wrap_7(this);
		}
		return lensFlareChromaticAberration.value;
	}

	public int GetLensFlareGhostCount()
	{
		if (WrappersManagerImpl.IsPatched(38))
		{
			return WrappersManagerImpl.GetPatch(38).__Gen_Wrap_12(this);
		}
		return lensFlareGhostCount.value;
	}

	public float GetLensFlareGhostDispersal()
	{
		if (WrappersManagerImpl.IsPatched(39))
		{
			return WrappersManagerImpl.GetPatch(39).__Gen_Wrap_7(this);
		}
		return lensFlareGhostDispersal.value;
	}

	public float GetLensFlareHaloFade()
	{
		if (WrappersManagerImpl.IsPatched(40))
		{
			return WrappersManagerImpl.GetPatch(40).__Gen_Wrap_7(this);
		}
		return lensFlareHaloFade.value;
	}

	public float GetLensFlareHaloIntensity()
	{
		if (WrappersManagerImpl.IsPatched(41))
		{
			return WrappersManagerImpl.GetPatch(41).__Gen_Wrap_7(this);
		}
		return lensFlareHaloIntensity.value;
	}

	public float GetLensFlareHaloSize()
	{
		if (WrappersManagerImpl.IsPatched(42))
		{
			return WrappersManagerImpl.GetPatch(42).__Gen_Wrap_7(this);
		}
		return lensFlareHaloSize.value;
	}

	public void SetLensFlareGhostFade(float fade)
	{
		if (WrappersManagerImpl.IsPatched(43))
		{
			WrappersManagerImpl.GetPatch(43).__Gen_Wrap_13(this, fade);
		}
		else
		{
			lensFlareGhostFade.value = fade;
		}
	}

	public void SetLensFlareGhostCount(int count)
	{
		if (WrappersManagerImpl.IsPatched(44))
		{
			WrappersManagerImpl.GetPatch(44).__Gen_Wrap_14(this, count);
		}
		else
		{
			lensFlareGhostCount.value = count;
		}
	}

	public void SetLensFlareGhostDispersal(float dispersal)
	{
		if (WrappersManagerImpl.IsPatched(45))
		{
			WrappersManagerImpl.GetPatch(45).__Gen_Wrap_13(this, dispersal);
		}
		else
		{
			lensFlareGhostDispersal.value = dispersal;
		}
	}

	public void SetLensFlareHaloFade(float fade)
	{
		if (WrappersManagerImpl.IsPatched(46))
		{
			WrappersManagerImpl.GetPatch(46).__Gen_Wrap_13(this, fade);
		}
		else
		{
			lensFlareHaloFade.value = fade;
		}
	}

	public void SetLensFlareHaloSize(float size)
	{
		if (WrappersManagerImpl.IsPatched(47))
		{
			WrappersManagerImpl.GetPatch(47).__Gen_Wrap_13(this, size);
		}
		else
		{
			lensFlareHaloSize.value = size;
		}
	}

	public bool GetAllowGlare()
	{
		if (WrappersManagerImpl.IsPatched(48))
		{
			return WrappersManagerImpl.GetPatch(48).__Gen_Wrap_0(this);
		}
		return allowGlare.value;
	}

	public float GetGlareBlend()
	{
		if (WrappersManagerImpl.IsPatched(49))
		{
			return WrappersManagerImpl.GetPatch(49).__Gen_Wrap_7(this);
		}
		return glareBlend.value;
	}

	public float GetGlareIntensity()
	{
		if (WrappersManagerImpl.IsPatched(50))
		{
			return WrappersManagerImpl.GetPatch(50).__Gen_Wrap_7(this);
		}
		return glareIntensity.value;
	}

	public float GetGlareAngle()
	{
		if (WrappersManagerImpl.IsPatched(51))
		{
			return WrappersManagerImpl.GetPatch(51).__Gen_Wrap_7(this);
		}
		return glareAngle.value;
	}

	public MinMaxRange GetGlareThreshold()
	{
		if (WrappersManagerImpl.IsPatched(52))
		{
			return WrappersManagerImpl.GetPatch(52).__Gen_Wrap_8(this);
		}
		return glareThreshold.value;
	}

	public int GetGlareStreaks()
	{
		if (WrappersManagerImpl.IsPatched(53))
		{
			return WrappersManagerImpl.GetPatch(53).__Gen_Wrap_12(this);
		}
		return glareStreaks.value;
	}

	public void SetGlareStreaks(int count)
	{
		if (WrappersManagerImpl.IsPatched(54))
		{
			WrappersManagerImpl.GetPatch(54).__Gen_Wrap_14(this, count);
		}
		else
		{
			glareStreaks.value = count;
		}
	}

	public float GetGlareScattering()
	{
		if (WrappersManagerImpl.IsPatched(55))
		{
			return WrappersManagerImpl.GetPatch(55).__Gen_Wrap_7(this);
		}
		return glareScattering.value;
	}

	public GlareStyle GetGlareStyle()
	{
		if (WrappersManagerImpl.IsPatched(56))
		{
			return WrappersManagerImpl.GetPatch(56).__Gen_Wrap_15(this);
		}
		return glareStyle.value;
	}

	public float GetGlareSample0Scattering()
	{
		if (WrappersManagerImpl.IsPatched(57))
		{
			return WrappersManagerImpl.GetPatch(57).__Gen_Wrap_7(this);
		}
		return glareSample0Scattering.value;
	}

	public float GetGlareSample0Angle()
	{
		if (WrappersManagerImpl.IsPatched(58))
		{
			return WrappersManagerImpl.GetPatch(58).__Gen_Wrap_7(this);
		}
		return glareSample0Angle.value;
	}

	public float GetGlareSample0Intensity()
	{
		if (WrappersManagerImpl.IsPatched(59))
		{
			return WrappersManagerImpl.GetPatch(59).__Gen_Wrap_7(this);
		}
		return glareSample0Intensity.value;
	}

	public float GetGlareSample0Offset()
	{
		if (WrappersManagerImpl.IsPatched(60))
		{
			return WrappersManagerImpl.GetPatch(60).__Gen_Wrap_7(this);
		}
		return glareSample0Offset.value;
	}

	public void SetGlareSample0Scattering(float scattering)
	{
		if (WrappersManagerImpl.IsPatched(61))
		{
			WrappersManagerImpl.GetPatch(61).__Gen_Wrap_13(this, scattering);
		}
		else
		{
			glareSample0Scattering.value = scattering;
		}
	}

	public void SetGlareSample0Angle(float angle)
	{
		if (WrappersManagerImpl.IsPatched(62))
		{
			WrappersManagerImpl.GetPatch(62).__Gen_Wrap_13(this, angle);
		}
		else
		{
			glareSample0Angle.value = angle;
		}
	}

	public void SetGlareSample0Intensity(float intensity)
	{
		if (WrappersManagerImpl.IsPatched(63))
		{
			WrappersManagerImpl.GetPatch(63).__Gen_Wrap_13(this, intensity);
		}
		else
		{
			glareSample0Intensity.value = intensity;
		}
	}

	public void SetGlareSample0Offset(float offset)
	{
		if (WrappersManagerImpl.IsPatched(64))
		{
			WrappersManagerImpl.GetPatch(64).__Gen_Wrap_13(this, offset);
		}
		else
		{
			glareSample0Offset.value = offset;
		}
	}

	public float GetGlareSample1Scattering()
	{
		if (WrappersManagerImpl.IsPatched(65))
		{
			return WrappersManagerImpl.GetPatch(65).__Gen_Wrap_7(this);
		}
		return glareSample1Scattering.value;
	}

	public float GetGlareSample1Angle()
	{
		if (WrappersManagerImpl.IsPatched(66))
		{
			return WrappersManagerImpl.GetPatch(66).__Gen_Wrap_7(this);
		}
		return glareSample1Angle.value;
	}

	public float GetGlareSample1Intensity()
	{
		if (WrappersManagerImpl.IsPatched(67))
		{
			return WrappersManagerImpl.GetPatch(67).__Gen_Wrap_7(this);
		}
		return glareSample1Intensity.value;
	}

	public float GetGlareSample1Offset()
	{
		if (WrappersManagerImpl.IsPatched(68))
		{
			return WrappersManagerImpl.GetPatch(68).__Gen_Wrap_7(this);
		}
		return glareSample1Offset.value;
	}

	public void SetGlareSample1Scattering(float scattering)
	{
		if (WrappersManagerImpl.IsPatched(69))
		{
			WrappersManagerImpl.GetPatch(69).__Gen_Wrap_13(this, scattering);
		}
		else
		{
			glareSample1Scattering.value = scattering;
		}
	}

	public void SetGlareSample1Angle(float angle)
	{
		if (WrappersManagerImpl.IsPatched(70))
		{
			WrappersManagerImpl.GetPatch(70).__Gen_Wrap_13(this, angle);
		}
		else
		{
			glareSample1Angle.value = angle;
		}
	}

	public void SetGlareSample1Intensity(float intensity)
	{
		if (WrappersManagerImpl.IsPatched(71))
		{
			WrappersManagerImpl.GetPatch(71).__Gen_Wrap_13(this, intensity);
		}
		else
		{
			glareSample1Intensity.value = intensity;
		}
	}

	public void SetGlareSample1Offset(float offset)
	{
		if (WrappersManagerImpl.IsPatched(72))
		{
			WrappersManagerImpl.GetPatch(72).__Gen_Wrap_13(this, offset);
		}
		else
		{
			glareSample1Offset.value = offset;
		}
	}

	public float GetGlareSample2Scattering()
	{
		if (WrappersManagerImpl.IsPatched(73))
		{
			return WrappersManagerImpl.GetPatch(73).__Gen_Wrap_7(this);
		}
		return glareSample2Scattering.value;
	}

	public float GetGlareSample2Angle()
	{
		if (WrappersManagerImpl.IsPatched(74))
		{
			return WrappersManagerImpl.GetPatch(74).__Gen_Wrap_7(this);
		}
		return glareSample2Angle.value;
	}

	public float GetGlareSample2Intensity()
	{
		if (WrappersManagerImpl.IsPatched(75))
		{
			return WrappersManagerImpl.GetPatch(75).__Gen_Wrap_7(this);
		}
		return glareSample2Intensity.value;
	}

	public float GetGlareSample2Offset()
	{
		if (WrappersManagerImpl.IsPatched(76))
		{
			return WrappersManagerImpl.GetPatch(76).__Gen_Wrap_7(this);
		}
		return glareSample2Offset.value;
	}

	public void SetGlareSample2Scattering(float scattering)
	{
		if (WrappersManagerImpl.IsPatched(77))
		{
			WrappersManagerImpl.GetPatch(77).__Gen_Wrap_13(this, scattering);
		}
		else
		{
			glareSample2Scattering.value = scattering;
		}
	}

	public void SetGlareSample2Angle(float angle)
	{
		if (WrappersManagerImpl.IsPatched(78))
		{
			WrappersManagerImpl.GetPatch(78).__Gen_Wrap_13(this, angle);
		}
		else
		{
			glareSample2Angle.value = angle;
		}
	}

	public void SetGlareSample2Intensity(float intensity)
	{
		if (WrappersManagerImpl.IsPatched(79))
		{
			WrappersManagerImpl.GetPatch(79).__Gen_Wrap_13(this, intensity);
		}
		else
		{
			glareSample2Intensity.value = intensity;
		}
	}

	public void SetGlareSample2Offset(float offset)
	{
		if (WrappersManagerImpl.IsPatched(80))
		{
			WrappersManagerImpl.GetPatch(80).__Gen_Wrap_13(this, offset);
		}
		else
		{
			glareSample2Offset.value = offset;
		}
	}

	public float GetGlareSample3Scattering()
	{
		if (WrappersManagerImpl.IsPatched(81))
		{
			return WrappersManagerImpl.GetPatch(81).__Gen_Wrap_7(this);
		}
		return glareSample3Scattering.value;
	}

	public float GetGlareSample3Angle()
	{
		if (WrappersManagerImpl.IsPatched(82))
		{
			return WrappersManagerImpl.GetPatch(82).__Gen_Wrap_7(this);
		}
		return glareSample3Angle.value;
	}

	public float GetGlareSample3Intensity()
	{
		if (WrappersManagerImpl.IsPatched(83))
		{
			return WrappersManagerImpl.GetPatch(83).__Gen_Wrap_7(this);
		}
		return glareSample3Intensity.value;
	}

	public float GetGlareSample3Offset()
	{
		if (WrappersManagerImpl.IsPatched(84))
		{
			return WrappersManagerImpl.GetPatch(84).__Gen_Wrap_7(this);
		}
		return glareSample3Offset.value;
	}

	public void SetGlareSample3Scattering(float scattering)
	{
		if (WrappersManagerImpl.IsPatched(85))
		{
			WrappersManagerImpl.GetPatch(85).__Gen_Wrap_13(this, scattering);
		}
		else
		{
			glareSample3Scattering.value = scattering;
		}
	}

	public void SetGlareSample3Angle(float angle)
	{
		if (WrappersManagerImpl.IsPatched(86))
		{
			WrappersManagerImpl.GetPatch(86).__Gen_Wrap_13(this, angle);
		}
		else
		{
			glareSample3Angle.value = angle;
		}
	}

	public void SetGlareSample3Intensity(float intensity)
	{
		if (WrappersManagerImpl.IsPatched(87))
		{
			WrappersManagerImpl.GetPatch(87).__Gen_Wrap_13(this, intensity);
		}
		else
		{
			glareSample3Intensity.value = intensity;
		}
	}

	public void SetGlareSample3Offset(float offset)
	{
		if (WrappersManagerImpl.IsPatched(88))
		{
			WrappersManagerImpl.GetPatch(88).__Gen_Wrap_13(this, offset);
		}
		else
		{
			glareSample3Offset.value = offset;
		}
	}
}
