namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct MaterialVFXColorValue
	{
		public bool Animated;

		public Color ConstantValue;

		[GradientUsage(true)]
		public Gradient Gradient;

		public Color Evaluate(float normalizedTime)
		{
						goto __obf_state_251_default;
			__obf_state_251_0:
				if (Gradient == null)
				{
					goto IL_0041;
				}
				goto __obf_state_251_3;
			__obf_state_251_default:
				if (Animated)
				{
					goto __obf_state_251_0;
				}
				goto IL_0041;
			__obf_state_251_1:
				return ConstantValue;
			__obf_state_251_3:
				{
					return ((Gradient)(Gradient)).Evaluate((normalizedTime));
				}
			IL_0041:
				goto __obf_state_251_1;


		}

		public MaterialVFXColorValue Clone()
		{
			return new MaterialVFXColorValue
			{
				Animated = Animated,
				ConstantValue = ConstantValue,
				Gradient = MaterialVFXColorValue.CloneGradient((Gradient)(Gradient))
			};
		}

		public static Gradient CloneGradient(Gradient source)
		{
			if (source == null)
			{
				return null;
			}
			switch (0)
			{
			default:
			{
				Gradient gradient = new Gradient();
				((Gradient)(gradient)).SetKeys((((Gradient)(source)).colorKeys), (((Gradient)(source)).alphaKeys));
				((Gradient)(gradient)).mode = (GradientMode)((int)((Gradient)(source)).mode);
				return gradient;
			}
			}
		}
	}
}
