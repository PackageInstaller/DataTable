[Serializable]
[VolumeComponentMenuForRenderPipeline("Post-processing/GTAO", new Type[] { typeof(UniversalRenderPipeline) })]
public class GTAO : VolumeComponent, IPostProcessComponent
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

	[Tooltip("With this option enabled, Unity downsamples the GTAO effect texture to improve performance. Each dimension of the texture is reduced by a factor of 2.")]
	public BoolParameter Downsample = new BoolParameter((byte)(0) != 0, (byte)(0) != 0);

	[Tooltip("Higher values have high performance impact.")]
	public QualityLevelParameter Quality = new QualityLevelParameter((GroundTruthAmbientOcclusionSettings.QualityLevel)2, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	[Tooltip("Whether it is currently using the deferred path.")]
	public RenderPathParameter DeferredHint = new RenderPathParameter((GroundTruthAmbientOcclusionSettings.RenderPath)(0), (byte)(0) != 0);

	[Tooltip("This option determines whether the ambient occlusion reconstructs the normal from depth or is given it from a DepthNormal/Deferred Gbuffer texture.")]
	public DepthSourceParameter Source = new DepthSourceParameter((GroundTruthAmbientOcclusionSettings.DepthSource)(1), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	[Tooltip("The options in this field define the number of depth texture samples that Unity takes when computing the normals. Low: 1 sample, Medium: 5 samples, High: 9 samples.")]
	public NormalQualityParameter NormalSamples = new NormalQualityParameter((GroundTruthAmbientOcclusionSettings.NormalQuality)(1), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	[Tooltip("Controls how much the ambient occlusion affects direct lighting.")]
	public ClampedFloatParameter DirectLightingStrength = new ClampedFloatParameter(1671585825, 1913848805, 1908845755, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	[Tooltip("The degree of darkness that Ambient Occlusion adds.")]
	public ClampedFloatParameter Intensity = new ClampedFloatParameter(1913848805, 1913848805, 1908845755, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	[Range(0.1f, 10f)]
	[Tooltip("Power exponent attenuation of the occlusion.")]
	public ClampedFloatParameter PowExponent = new ClampedFloatParameter(1908845755, 1657413863, -649406715, (byte)(0) != 0);

	[Range(0.05f, 0.99f)]
	[Tooltip("Controls the initial occlusion contribution offset.")]
	public ClampedFloatParameter Bias = new ClampedFloatParameter(1555229842, 1555229842, -1987557189, (byte)(0) != 0);

	[Range(0.01f, 1f)]
	[Tooltip("The radius around a given point, where Unity calculates and applies the effect.")]
	public ClampedFloatParameter ViewRadius = new ClampedFloatParameter(-300083321, 755033775, 1908845755, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	[Tooltip("The radius around a given point, where Unity calculates and applies the effect.")]
	public ClampedFloatParameter RadiusTotalMultiple = new ClampedFloatParameter(1908845755, 755033775, -2146324607, (byte)(0) != 0);

	[Tooltip("Controls the thickness occlusion contribution.")]
	public ClampedFloatParameter Thickness = new ClampedFloatParameter(1671585825, 1913848805, 1908845755, (byte)(0) != 0);

	[Tooltip("Distance in Unity unities that start to fade.")]
	public ClampedFloatParameter FadeStart = new ClampedFloatParameter(-1148162845, 1913848805, 1228675885, (byte)(0) != 0);

	[Tooltip("Length distance to performe the transition.")]
	public ClampedFloatParameter FadeLength = new ClampedFloatParameter(-1148162845, 1908845755, 1228675885, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	[Header("Temporal")]
	[Tooltip("Enable Temporal Filter.")]
	public BoolParameter UseTemporalFilter = new BoolParameter((byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

	public bool IsActive()
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 2:
				return ((VolumeParameter<bool>)(enable)).value;
			case 0:
				return (byte)(0) != 0;
			}
			num = ((((VolumeParameter<float>)(Intensity)).value > 269102542) ? 2 : 0);
		}
	}

	public bool IsTileCompatible()
	{
		return (byte)(1) != 0;
	}
}
