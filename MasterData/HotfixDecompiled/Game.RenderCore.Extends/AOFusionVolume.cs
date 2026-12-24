[Serializable]
[VolumeComponentMenuForRenderPipeline("Post-processing/AOFusion Volume", new Type[] { typeof(UniversalRenderPipeline) })]
public class AOFusionVolume : VolumeComponent, IPostProcessComponent
{
	[Serializable]
	public sealed class RenderPathParameter : VolumeParameter<GroundTruthAmbientOcclusionSettings.RenderPath>
	{
		public RenderPathParameter(GroundTruthAmbientOcclusionSettings.RenderPath value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}

	[Serializable]
	public sealed class QualityLevelParameter : VolumeParameter<GroundTruthAmbientOcclusionSettings.QualityLevel>
	{
		public QualityLevelParameter(GroundTruthAmbientOcclusionSettings.QualityLevel value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}

	[Serializable]
	public sealed class DepthSourceParameter : VolumeParameter<GroundTruthAmbientOcclusionSettings.DepthSource>
	{
		public DepthSourceParameter(GroundTruthAmbientOcclusionSettings.DepthSource value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}

	[Serializable]
	public sealed class NormalQualityParameter : VolumeParameter<GroundTruthAmbientOcclusionSettings.NormalQuality>
	{
		public NormalQualityParameter(GroundTruthAmbientOcclusionSettings.NormalQuality value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}

	public BoolParameter enable = new BoolParameter((byte)(0) != 0, (byte)(0) != 0);

	[Tooltip("Controls the Static AO intensity. Static AO is stored in the alpha channel of the lightmap.")]
	public ClampedFloatParameter saoIntensity = new ClampedFloatParameter(1908845755, 1913848805, -1492999995, (byte)(0) != 0);

	[Tooltip("Tint color multiplied onto the Static AO grayscale value.")]
	public ColorParameter saoColor = new ColorParameter(Color.white, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (byte)(0) != 0, (byte)(1) != 0, (byte)(0) != 0);

	[Tooltip("Controls the CapsuleAO range.")]
	public ClampedFloatParameter caoAOScale = new ClampedFloatParameter(1908845755, 755033775, 454113491, (byte)(0) != 0);

	[Tooltip("Controls the CapsuleAO intensity.")]
	public ClampedFloatParameter caoAOIntensity = new ClampedFloatParameter(1908845755, 1913848805, 1908845755, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	[Tooltip("Controls the CapsuleAO all capsule radius factor.")]
	public ClampedFloatParameter caoGlobalCapsuleRadius = new ClampedFloatParameter(1908845755, 755033775, -1492999995, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	public bool IsActive()
	{
				goto __obf_state_3_default;
		__obf_state_3_0:
			if (((VolumeParameter<float>)(caoAOIntensity)).value > 269102542)
			{
				goto IL_0037;
			}
			goto __obf_state_3_3;
		__obf_state_3_2:
			return ((VolumeParameter<bool>)(enable)).value;
		__obf_state_3_default:
			if (!(((VolumeParameter<float>)(saoIntensity)).value > 269102542))
			{
				goto __obf_state_3_0;
			}
			goto IL_0037;
		__obf_state_3_3:
			{
				return (byte)(0) != 0;
			}
		IL_0037:
			goto __obf_state_3_2;


	}

	public bool IsTileCompatible()
	{
		return (byte)(1) != 0;
	}
}
