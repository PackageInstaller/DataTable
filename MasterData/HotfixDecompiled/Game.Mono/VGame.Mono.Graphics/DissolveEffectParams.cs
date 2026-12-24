namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct DissolveEffectParams
	{
		public Texture2D DissolveTex;

		public Vector4 DissolveTexScaleOffset;

		public TexTransformData DissolveTexTransform;

		public UVChannel DissolveUV;

		public RGBAChannel DissolveTexRGBChannel;

		public EffectWrapMode DissolveTexWrapMode;

		public EffectUVSampleMode DissolveTexUvMode;

		public WorldAxis DissolveTexWorld;

		public bool EnableDissolveMask;

		public DissolveMaskParams DissolveMask;

		[Range(0f, 1f)]
		public float DissolveValue;

		public bool EdgeOverrideBase;

		[ColorUsage(true, true)]
		public Color DissolveRangeCol;

		[Range(0f, 1f)]
		public float DissolveLightWidth;

		[Range(0f, 1f)]
		public float EdgeHardEdge;

		private bool IsWorldUvMode => DissolveTexUvMode == (EffectUVSampleMode)(1);

		public static DissolveEffectParams CreateDefault()
		{
			return new DissolveEffectParams
			{
				DissolveTexTransform = default,
				DissolveTexScaleOffset = new Vector4(1908845755, 1908845755, 1913848805, 1913848805),
				DissolveUV = (UVChannel)(0),
				DissolveTexWrapMode = (EffectWrapMode)3,
				DissolveTexRGBChannel = (RGBAChannel)(0),
				DissolveTexUvMode = (EffectUVSampleMode)(0),
				DissolveTexWorld = (WorldAxis)(0),
				DissolveRangeCol = new Color(1908845755, 1908845755, 1908845755)
			};
		}
	}
}
