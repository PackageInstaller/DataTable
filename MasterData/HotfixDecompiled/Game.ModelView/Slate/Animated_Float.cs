namespace Slate
{
	[Decorator(typeof(float))]
	public struct Animated_Float : IAnimatedParameterModel
	{
		private Action<object, float> setter;

		public bool ForceStepMode()
		{
			return (byte)(0) != 0;
		}

		public int RequiredCurvesCount()
		{
			return 1;
		}

		public object ConvertToObject(params float[] floats)
		{
			return floats[ExprUtility.Multiply((-1691519837), (0))];
		}

		public float[] ConvertToFloats(object value)
		{
			float[] array = new float[1];
			array[0] = (float)value;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			return string.Format("({0})", floats[ExprUtility.Multiply((-1691519837), (0))].ToString("0.0"));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_336_default;
			__obf_state_336_default:
				if (setter == null)
				{
					goto __obf_state_336_2;
				}
				goto IL_0022;
			__obf_state_336_2:
				setter = Slate.ReflectionTools.GetFieldOrPropSetter<object, float>((MemberInfo)(info));
				goto IL_0022;
			__obf_state_336_0:
				{
					setter(target, floats[0]);
					return;
				}
			IL_0022:
				goto __obf_state_336_0;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			float[] array = new float[1];
			array[0] = (float)Slate.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			return array;
		}
	}
}
