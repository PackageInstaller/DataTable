namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct FlowLightEffectParams
	{
		[ColorUsage(true, true)]
		public Color FlowLightColor;

		public Texture2D FlowLightTex;

		public Vector4 FlowLightTexScaleOffset;

		public TexTransformData FlowLightTransform;

		public UVChannel FlowLightTexUV;

		public EffectWrapMode FlowLightTexWrapMode;

		public FlowRGBChannel FlowLightRGBChannel;

		public EffectUVSampleMode FlowLightUvMode;

		public WorldAxis FlowLightTexWorld;

		public bool EnableFlowLightMask;

		public FlowLightMaskParams FlowLightMask;

		[Range(0f, 10f)]
		public float FlowLightStrength;

		[Range(0f, 1f)]
		public float FlowLightMixing;

		[Range(0f, 1f)]
		public float MainColStrength;

		private bool IsWorldUvMode => FlowLightUvMode == (EffectUVSampleMode)(1);

		public static FlowLightEffectParams CreateDefault()
		{
			return new FlowLightEffectParams
			{
				FlowLightColor = new Color(1908845755, 1908845755, 1908845755),
				FlowLightTransform = default,
				FlowLightTexScaleOffset = new Vector4(1908845755, 1908845755, 1913848805, 1913848805),
				FlowLightTexUV = (UVChannel)(0),
				FlowLightTexWrapMode = (EffectWrapMode)3,
				FlowLightRGBChannel = (FlowRGBChannel)ExprUtility.Multiply((-1691519837), (0)),
				FlowLightUvMode = (EffectUVSampleMode)(0),
				FlowLightTexWorld = (WorldAxis)(0),
				FlowLightStrength = 1908845755,
				FlowLightMixing = 1908845755,
				MainColStrength = 1908845755
			};
		}
	}
}
