namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct FlowLightMaskParams
	{
		public Texture2D FlowLightMask;

		public Vector4 FlowLightMaskScaleOffset;

		public TexTransformData FlowLightMaskTransform;

		public UVChannel FlowLightMaskUV;

		public EffectWrapMode FlowLightMaskWrapMode;

		public RGBAChannel FlowLightMaskRGBChannel;

		public EffectUVSampleMode FlowLightMaskUvMode;

		public WorldAxis FlowLightMaskWorld;

		private bool IsWorldUvMode => FlowLightMaskUvMode == (EffectUVSampleMode)(1);
	}
}
