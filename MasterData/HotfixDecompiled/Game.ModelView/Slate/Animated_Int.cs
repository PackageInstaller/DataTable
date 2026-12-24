namespace Slate
{
	[Decorator(typeof(int))]
	public struct Animated_Int : IAnimatedParameterModel
	{
		private Action<object, int> setter;

		public bool ForceStepMode()
		{
			return (byte)(1) != 0;
		}

		public int RequiredCurvesCount()
		{
			return 1;
		}

		public object ConvertToObject(params float[] floats)
		{
			return (int)floats[ExprUtility.Multiply((-1691519837), (0))];
		}

		public float[] ConvertToFloats(object value)
		{
			float[] array = new float[1];
			array[0] = (int)value;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			return string.Format("({0})", floats[ExprUtility.Multiply((-1691519837), (0))].ToString("0"));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_335_default;
			__obf_state_335_default:
				if (setter == null)
				{
					goto __obf_state_335_1;
				}
				goto IL_002c;
			__obf_state_335_1:
				setter = Slate.ReflectionTools.GetFieldOrPropSetter<object, int>((MemberInfo)(info));
				goto IL_002c;
			__obf_state_335_0:
				{
					setter(target, (int)floats[0]);
					return;
				}
			IL_002c:
				goto __obf_state_335_0;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			float[] array = new float[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = (int)Slate.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			return array;
		}
	}
}
