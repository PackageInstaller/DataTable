namespace Slate
{
	[Decorator(typeof(Vector3))]
	public struct Animated_Vector3 : IAnimatedParameterModel
	{
		private Action<object, Vector3> setter;

		public bool ForceStepMode()
		{
			return (byte)(0) != 0;
		}

		public int RequiredCurvesCount()
		{
			return 3;
		}

		public object ConvertToObject(params float[] floats)
		{
			return new Vector3(floats[ExprUtility.Multiply((-1691519837), (0))], floats[ExprUtility.Xor((-2097817526), (-2097817525))], floats[2]);
		}

		public float[] ConvertToFloats(object value)
		{
			Vector3 vector = (Vector3)value;
			float[] array = new float[3];
			array[ExprUtility.Multiply((-1691519837), (0))] = vector.x;
			array[1] = vector.y;
			array[2] = vector.z;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			return string.Format("({0},{1},{2})", floats[0].ToString("0"), floats[1].ToString("0"), floats[2].ToString("0"));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_338_default;
			__obf_state_338_default:
				if (setter == null)
				{
					goto __obf_state_338_0;
				}
				goto IL_0034;
			__obf_state_338_0:
				setter = Slate.ReflectionTools.GetFieldOrPropSetter<object, Vector3>((MemberInfo)(info));
				goto IL_0034;
			__obf_state_338_2:
				{
					setter(target, new Vector3(floats[0], floats[1], floats[2]));
					return;
				}
			IL_0034:
				goto __obf_state_338_2;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			Vector3 vector = (Vector3)Slate.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			float[] array = new float[3];
			array[ExprUtility.Multiply((-1691519837), (0))] = vector.x;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = vector.y;
			array[2] = vector.z;
			return array;
		}
	}
}
