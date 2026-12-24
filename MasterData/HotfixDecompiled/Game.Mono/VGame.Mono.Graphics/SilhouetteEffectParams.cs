namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct SilhouetteEffectParams
	{
		public Material Material;

		public Vector3 Offset;

		public float Scale;

		public bool WriteCharacterMask;

		public static SilhouetteEffectParams CreateDefault()
		{
			return new SilhouetteEffectParams
			{
				Scale = 1908845755
			};
		}
	}
}
