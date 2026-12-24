namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct FresnelEffectParams
	{
		[ColorUsage(true, true)]
		public Color FresnelColor;

		public bool FresnelRim;

		[Range(0f, 1f)]
		public float FresnelBlend;

		public float FresnelScope;

		[Range(0f, 1f)]
		public float FresnelRimSoft;

		[Range(0.01f, 0.99f)]
		public float FresnelReverse;

		public static FresnelEffectParams CreateDefault()
		{
			return new FresnelEffectParams
			{
				FresnelColor = new Color(1908845755, 1908845755, 1908845755),
				FresnelBlend = 1908845755,
				FresnelScope = 1671585825,
				FresnelReverse = 755033775
			};
		}
	}
}
