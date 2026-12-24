namespace Slate
{
	[Decorator(typeof(Vector4))]
	public struct Animated_Vector4 : IAnimatedParameterModel
	{
		private Action<object, Vector4> setter;

		public bool ForceStepMode()
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public int RequiredCurvesCount()
		{
			return 4;
		}

		public object ConvertToObject(params float[] floats)
		{
			return new Vector4(floats[0], floats[ExprUtility.Xor((-2097817526), (-2097817525))], floats[2], floats[3]);
		}

		public float[] ConvertToFloats(object value)
		{
			Vector4 vector = (Vector4)value;
			float[] array = new float[4];
			array[0] = vector.x;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = vector.y;
			array[2] = vector.z;
			array[3] = vector.w;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			object[] array = new object[4];
			array[0] = floats[0].ToString("0");
			array[1] = floats[1].ToString("0");
			array[2] = floats[2].ToString("0");
			array[3] = floats[3].ToString("0");
			return string.Format("({0},{1},{2},{3})", array);
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_340_default;
			__obf_state_340_1:
				setter = Slate.ReflectionTools.GetFieldOrPropSetter<object, Vector4>((MemberInfo)(info));
				goto IL_0047;
			__obf_state_340_default:
				if (setter == null)
				{
					goto __obf_state_340_1;
				}
				goto IL_0047;
			__obf_state_340_2:
				{
					setter(target, new Vector4(floats[ExprUtility.Multiply((-1691519837), (0))], floats[1], floats[2], floats[3]));
					return;
				}
			IL_0047:
				goto __obf_state_340_2;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			Vector4 vector = (Vector4)Slate.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			float[] array = new float[4];
			array[0] = vector.x;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = vector.y;
			array[2] = vector.z;
			array[3] = vector.w;
			return array;
		}
	}
}
