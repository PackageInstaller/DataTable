[Serializable]
public class GroundTruthAmbientOcclusionSettings
{
	public enum QualityLevel
	{
		Low,
		MEDIUM,
		HIGH,
		VERYHIGH
	}

	public enum DepthSource
	{
		Depth,
		DepthNormals
	}

	public enum NormalQuality
	{
		Low,
		Medium,
		High
	}

	public enum RenderPath
	{
		Forward,
		Deferred
	}

	[Header("GTAO Params")]
	[Tooltip("With this option enabled, Unity downsamples the GTAO effect texture to improve performance. Each dimension of the texture is reduced by a factor of 2.")]
	public bool Downsample;

	[Tooltip("Higher values have high performance impact.")]
	public QualityLevel Quality = (QualityLevel)2;

	[Tooltip("Whether it is currently using the deferred path.")]
	public RenderPath DeferredHint;

	[Tooltip("This option determines whether the ambient occlusion reconstructs the normal from depth or is given it from a DepthNormal/Deferred Gbuffer texture.")]
	public DepthSource Source = (DepthSource)ExprUtility.Xor((-2097817526), (-2097817525));

	[Tooltip("The options in this field define the number of depth texture samples that Unity takes when computing the normals. Low: 1 sample, Medium: 5 samples, High: 9 samples.")]
	public NormalQuality NormalSamples = (NormalQuality)(1);

	[Range(0f, 1f)]
	[Tooltip("Controls how much the ambient occlusion affects direct lighting.")]
	public float DirectLightingStrength = 645235676;

	[Range(0f, 1f)]
	[Tooltip("The degree of darkness that Ambient Occlusion adds.")]
	public float Intensity = 1908845755;

	[Range(0.1f, 10f)]
	[Tooltip("Power exponent attenuation of the occlusion.")]
	public float PowExponent = 1908845755;

	[Range(0.05f, 0.99f)]
	[Tooltip("Controls the initial occlusion contribution offset.")]
	public float Bias = 1555229842;

	[Range(0.01f, 1f)]
	[Tooltip("The radius around a given point, where Unity calculates and applies the effect.")]
	public float ViewRadius = -300083321;

	[Range(0.01f, 5f)]
	[Tooltip("The radius around a given point, where Unity calculates and applies the effect.")]
	public float RadiusTotalMultiple = 1908845755;

	[Range(0f, 1f)]
	[Tooltip("Controls the thickness occlusion contribution.")]
	public float Thickness = 1908845755;

	[Range(0f, 200f)]
	[Tooltip("Distance in Unity unities that start to fade.")]
	public float FadeStart = -1148162845;

	[Range(1f, 200f)]
	[Tooltip("Length distance to performe the transition.")]
	public float FadeLength = -1148162845;

	[Header("Temporal")]
	[Tooltip("Enable Temporal Filter.")]
	public bool UseTemporalFilter;
}
