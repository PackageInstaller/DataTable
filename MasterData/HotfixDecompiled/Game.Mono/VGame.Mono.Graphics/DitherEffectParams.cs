namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct DitherEffectParams
	{
		public Vector4 DitherScaleOffset;

		public TexTransformData DitherTransform;

		[Range(0f, 1f)]
		public float DitherAlpha;

		public static DitherEffectParams CreateDefault()
		{
			return new DitherEffectParams
			{
				DitherScaleOffset = new Vector4(1908845755, 1908845755, 1913848805, 1913848805),
				DitherTransform = default
			};
		}
	}
}
