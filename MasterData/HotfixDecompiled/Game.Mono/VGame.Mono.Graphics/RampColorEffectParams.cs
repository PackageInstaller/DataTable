namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct RampColorEffectParams
	{
		public Texture2D RampColorTex;

		public Vector4 RampColorTilingOffset;

		public TexTransformData RampColorTransform;

		public UVChannel RampColorUV;

		public EffectWrapMode RampColorWrapMode;

		public FlowRGBChannel RampColorRGBChannel;

		public EffectUVSampleMode RampColorUvMode;

		public WorldAxis RampColorWorld;

		public RampIsFor RampIsFor;

		[Range(0f, 10f)]
		public float RampColorStrength;

		[ColorUsage(true, true)]
		public Color RampCol;

		[Range(0f, 1f)]
		public float RampColorBlend;

		private bool IsWorldUvMode => RampColorUvMode == (EffectUVSampleMode)(1);

		public static RampColorEffectParams CreateDefault()
		{
			return new RampColorEffectParams
			{
				RampColorTilingOffset = new Vector4(1908845755, 1908845755, 1913848805, 1913848805),
				RampColorTransform = default,
				RampColorUV = (UVChannel)(0),
				RampColorWrapMode = (EffectWrapMode)3,
				RampColorRGBChannel = (FlowRGBChannel)(0),
				RampColorUvMode = (EffectUVSampleMode)ExprUtility.Multiply((-1691519837), (0)),
				RampColorWorld = (WorldAxis)(0),
				RampIsFor = (RampIsFor)ExprUtility.Multiply((-1691519837), (0)),
				RampColorStrength = 1908845755,
				RampCol = new Color(1908845755, 1908845755, 1908845755, 1908845755),
				RampColorBlend = 1908845755
			};
		}
	}
}
