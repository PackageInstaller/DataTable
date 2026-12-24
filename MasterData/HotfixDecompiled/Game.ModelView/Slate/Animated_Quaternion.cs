namespace Slate
{
	[Decorator(typeof(Quaternion))]
	public struct Animated_Quaternion : IAnimatedParameterModel
	{
		private Action<object, Quaternion> setter;

		public bool ForceStepMode()
		{
			return (byte)(0) != 0;
		}

		public int RequiredCurvesCount()
		{
			return ExprUtility.Add((2018297415), (-2018297411));
		}

		public object ConvertToObject(params float[] floats)
		{
			return new Quaternion(floats[0], floats[ExprUtility.Xor((-2097817526), (-2097817525))], floats[2], floats[3]);
		}

		public float[] ConvertToFloats(object value)
		{
			Quaternion quaternion = (Quaternion)value;
			float[] array = new float[ExprUtility.Add((2018297415), (-2018297411))];
			array[0] = quaternion.x;
			array[1] = quaternion.y;
			array[2] = quaternion.z;
			array[3] = quaternion.w;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			object[] array = new object[4];
			array[0] = floats[ExprUtility.Multiply((-1691519837), (0))].ToString("0");
			array[1] = floats[1].ToString("0");
			array[2] = floats[2].ToString("0");
			array[3] = floats[3].ToString("0");
			return string.Format("({0},{1},{2},{3})", array);
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_341_default;
			__obf_state_341_0:
				setter = Slate.ReflectionTools.GetFieldOrPropSetter<object, Quaternion>((MemberInfo)(info));
				goto IL_0022;
			__obf_state_341_default:
				if (setter == null)
				{
					goto __obf_state_341_0;
				}
				goto IL_0022;
			__obf_state_341_1:
				{
					setter(target, new Quaternion(floats[0], floats[1], floats[2], floats[3]));
					return;
				}
			IL_0022:
				goto __obf_state_341_1;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			Quaternion quaternion = (Quaternion)Slate.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			float[] array = new float[ExprUtility.Add((2018297415), (-2018297411))];
			array[0] = quaternion.x;
			array[1] = quaternion.y;
			array[2] = quaternion.z;
			array[3] = quaternion.w;
			return array;
		}
	}
}
