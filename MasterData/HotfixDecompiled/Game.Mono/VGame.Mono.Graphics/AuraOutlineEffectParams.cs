namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct AuraOutlineEffectParams
	{
		[ColorUsage(true, true)]
		public Color AuraColor;

		[Range(0f, 5f)]
		public float OutlineWidth;

		[Range(-0.05f, 0f)]
		public float OutlineZ;

		public Texture2D MaskTex;

		public Vector2 MaskTiling;

		public Vector2 MaskOffset;

		public Vector2 MaskFlowSpeed;

		[Range(0f, 360f)]
		public float MaskRotation;

		public UVChannel MaskUV;

		public EffectWrapMode MaskWrapMode;

		public RGBAChannel MaskRGBChannel;

		public EffectUVSampleMode MaskUvMode;

		public WorldAxis MaskWorld;

		public bool MaskInvert;

		private bool IsWorldUvMode => MaskUvMode == (EffectUVSampleMode)(1);

		public static AuraOutlineEffectParams CreateDefault()
		{
			return new AuraOutlineEffectParams
			{
				AuraColor = new Color(1913848805, 1913848805, 1908845755, 1908845755),
				OutlineWidth = 1913848805,
				OutlineZ = -1454964416,
				MaskTiling = Vector2.one,
				MaskOffset = Vector2.zero,
				MaskFlowSpeed = Vector2.zero,
				MaskRotation = 1913848805,
				MaskUV = (UVChannel)ExprUtility.Multiply((-1691519837), (0)),
				MaskWrapMode = (EffectWrapMode)3,
				MaskRGBChannel = (RGBAChannel)(0),
				MaskUvMode = (EffectUVSampleMode)(0),
				MaskWorld = (WorldAxis)ExprUtility.Multiply((-1691519837), (0)),
				MaskInvert = ((byte)(0) != 0)
			};
		}
	}
}
