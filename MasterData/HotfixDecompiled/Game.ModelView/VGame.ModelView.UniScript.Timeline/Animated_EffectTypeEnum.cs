namespace VGame.ModelView.UniScript.Timeline
{
	[Decorator(typeof(EffectTypeEnum))]
	public struct Animated_EffectTypeEnum : IAnimatedParameterModel
	{
		private Action<object, EffectTypeEnum> setter;

		public bool ForceStepMode()
		{
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public int RequiredCurvesCount()
		{
			return 1;
		}

		public object ConvertToObject(params float[] floats)
		{
			return (EffectTypeEnum)floats[ExprUtility.Multiply((-1691519837), (0))];
		}

		public float[] ConvertToFloats(object value)
		{
			float[] array = new float[1];
			array[0] = (int)value;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			return ZString.Format((string)("({0})"), (EffectTypeEnum)((int)floats[ExprUtility.Multiply((-1691519837), (0))]));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_1098_default;
			__obf_state_1098_default:
				if (setter == null)
				{
					goto __obf_state_1098_1;
				}
				goto IL_0037;
			__obf_state_1098_1:
				setter = Game.Base.UniScript.CanvasCore.ReflectionTools.GetFieldOrPropSetter<object, EffectTypeEnum>((MemberInfo)(info));
				goto IL_0037;
			__obf_state_1098_2:
				{
					setter(target, (EffectTypeEnum)floats[0]);
					return;
				}
			IL_0037:
				goto __obf_state_1098_2;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			float[] array = new float[1];
			array[0] = (int)Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			return array;
		}
	}
}
