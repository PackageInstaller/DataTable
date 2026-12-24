namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct MaterialVFXFloatValue
	{
		public bool Animated;

		public float ConstantValue;

		public AnimationCurve Curve;

		public float Evaluate(float normalizedTime)
		{
						goto __obf_state_250_default;
			__obf_state_250_default:
				if (Animated)
				{
					goto __obf_state_250_4;
				}
				goto IL_0032;
			__obf_state_250_2:
				if (((AnimationCurve)(Curve)).length > 0)
				{
					goto __obf_state_250_0;
				}
				goto IL_0032;
			__obf_state_250_3:
				return ConstantValue;
			__obf_state_250_4:
				if (Curve != null)
				{
					goto __obf_state_250_2;
				}
				goto IL_0032;
			__obf_state_250_0:
				{
					return ((AnimationCurve)(Curve)).Evaluate((normalizedTime));
				}
			IL_0032:
				goto __obf_state_250_3;


		}

		public MaterialVFXFloatValue Clone()
		{
			return new MaterialVFXFloatValue
			{
				Animated = Animated,
				ConstantValue = ConstantValue,
				Curve = MaterialVFXFloatValue.CloneCurve((AnimationCurve)(Curve))
			};
		}

		public static AnimationCurve CloneCurve(AnimationCurve source)
		{
			if (source == null)
			{
				return null;
			}
			switch (0)
			{
			default:
			{
				AnimationCurve animationCurve = new AnimationCurve(((AnimationCurve)(source)).keys);
				((AnimationCurve)(animationCurve)).preWrapMode = (WrapMode)((int)((AnimationCurve)(source)).preWrapMode);
				((AnimationCurve)(animationCurve)).postWrapMode = (WrapMode)((int)((AnimationCurve)(source)).postWrapMode);
				return animationCurve;
			}
			}
		}
	}
}
