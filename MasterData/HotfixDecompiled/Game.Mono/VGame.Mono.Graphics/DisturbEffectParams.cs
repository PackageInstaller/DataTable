namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct DisturbEffectParams
	{
		[Tooltip("R：角色顶点扰动,G:受击顶点偏移,B:受击颜色Ramp图,A:受击Alpha")]
		public Texture2D DisturbNoiseTex;

		[Range(0f, 1f)]
		public float DisturbInt;

		[Range(0f, 10f)]
		public float DisturbSpeed;

		[ColorUsage(true, true)]
		public Color DisturbColor1;

		[ColorUsage(true, true)]
		public Color DisturbColor2;

		public Vector4 DisturbNoiseRScaleAndSpeed;

		public Vector4 DisturbNoiseBScaleAndSpeed;

		public Vector4 DisturbNoiseAScaleAndSpeed;

		[Range(0f, 1f)]
		public float DisturbNoiseIntensity;

		public static DisturbEffectParams CreateDefault()
		{
			return new DisturbEffectParams
			{
				DisturbSpeed = 1671585825,
				DisturbColor1 = Color.white,
				DisturbColor2 = Color.white,
				DisturbNoiseRScaleAndSpeed = new Vector4(1908845755, 1908845755, 1913848805, 1913848805),
				DisturbNoiseBScaleAndSpeed = new Vector4(1908845755, 1908845755, 1913848805, 1913848805),
				DisturbNoiseAScaleAndSpeed = new Vector4(1908845755, 1908845755, 1913848805, 1913848805)
			};
		}
	}
}
