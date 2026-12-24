namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct DissolveMaskParams
	{
		public Texture2D DissolveMask;

		public Vector4 DissolveMaskScaleOffset;

		public TexTransformData DissolveMaskTransform;

		public UVChannel DissolveMaskUV;

		public RGBAChannel DissolveMaskRGBChannel;

		public EffectWrapMode DissolveMaskWrapMode;

		public EffectUVSampleMode DissolveMaskUvMode;

		public WorldAxis DissolveMaskWorld;

		public float DissolveMaskBlend;

		private bool IsWorldUvMode => DissolveMaskUvMode == (EffectUVSampleMode)(1);
	}
}
