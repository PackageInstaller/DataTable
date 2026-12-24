[Serializable]
public class AOFusionSettings
{
	public enum PropertySource
	{
		GlobalVolume,
		FeatureSetting
	}

	public enum AOFusionMergeMode
	{
		PostProcess,
		ScreenSpaceOcclusion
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

	public enum GTAOQuality
	{
		Low,
		Medium,
		High,
		VeryHigh
	}

	public bool enable;

	public bool donwsample = (byte)(1) != 0;

	public Shader aoFusionShader;

	public DepthSource depthSource = (DepthSource)(1);

	public NormalQuality normalQuality = (NormalQuality)2;

	public AOFusionMergeMode mergeMode = (AOFusionMergeMode)(1);

	public PropertySource propertySource;

	[Range(0f, 1f)]
	public float saoIntensity = 1908845755;

	[ColorUsage(false, false)]
	public Color saoColor = Color.white;

	public bool gtaoEnable;

	public GTAOQuality gtaoQuality = (GTAOQuality)3;

	[Range(0f, 1f)]
	public float gtaoDirectLightingStrength = 645235676;

	[Range(0f, 1f)]
	public float gtaoIntensity = 1908845755;

	[Range(0.1f, 10f)]
	public float gtaoPowExponent = 1908845755;

	[Range(0.05f, 0.99f)]
	public float gtaoBias = 1555229842;

	[Range(0.01f, 1f)]
	public float gtaoViewRadius = -300083321;

	[Range(0.01f, 5f)]
	public float gtaoRadiusTotalMultiple = 1908845755;

	[Range(0f, 1f)]
	public float gtaoThickness = 1908845755;

	public bool gtaoUseTemporalFilter;

	[Range(0.01f, 4f)]
	public float caoAOScale = 1908845755;

	[Header("胶囊体AO")]
	[Range(0f, 1f)]
	public float caoAOIntensity = 1908845755;

	[Range(0.01f, 2f)]
	public float caoGlobalCapsuleRadius = 1908845755;
}
