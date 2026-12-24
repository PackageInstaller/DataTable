namespace Slate
{
	[Decorator(typeof(Bounds))]
	public struct Animated_Bounds : IAnimatedParameterModel
	{
		private Action<object, Bounds> setter;

		public bool ForceStepMode()
		{
			return (byte)(0) != 0;
		}

		public int RequiredCurvesCount()
		{
			return 6;
		}

		public object ConvertToObject(params float[] floats)
		{
			return new Bounds(new Vector3(floats[ExprUtility.Multiply((-1691519837), (0))], floats[1], floats[2]), new Vector3(floats[3], floats[4], floats[5]));
		}

		public unsafe float[] ConvertToFloats(object value)
		{
			Bounds bounds = (Bounds)value;
			float[] array = new float[6];
			array[0] = ((Bounds*)((nint)(&bounds)))->center.x;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((Bounds*)((nint)(&bounds)))->center.y;
			array[2] = ((Bounds*)((nint)(&bounds)))->center.z;
			array[3] = ((Bounds*)((nint)(&bounds)))->size.x;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ((Bounds*)((nint)(&bounds)))->size.y;
			array[5] = ((Bounds*)((nint)(&bounds)))->size.z;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			object[] array = new object[6];
			array[ExprUtility.Multiply((-1691519837), (0))] = floats[ExprUtility.Multiply((-1691519837), (0))].ToString("0");
			array[1] = floats[ExprUtility.Xor((-2097817526), (-2097817525))].ToString("0");
			array[2] = floats[2].ToString("0");
			array[3] = floats[3].ToString("0");
			array[4] = floats[4].ToString("0");
			array[5] = floats[5].ToString("0");
			return string.Format("({0},{1},{2},{3},{4},{5})", array);
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_343_default;
			__obf_state_343_default:
				if (setter == null)
				{
					goto __obf_state_343_1;
				}
				goto IL_001a;
			__obf_state_343_1:
				setter = Slate.ReflectionTools.GetFieldOrPropSetter<object, Bounds>((MemberInfo)(info));
				goto IL_001a;
			__obf_state_343_2:
				{
					setter(target, new Bounds(new Vector3(floats[ExprUtility.Multiply((-1691519837), (0))], floats[ExprUtility.Xor((-2097817526), (-2097817525))], floats[2]), new Vector3(floats[3], floats[4], floats[5])));
					return;
				}
			IL_001a:
				goto __obf_state_343_2;


		}

		public unsafe float[] GetDirect(object target, MemberInfo info)
		{
			Bounds bounds = (Bounds)Slate.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			float[] array = new float[6];
			array[0] = ((Bounds*)((nint)(&bounds)))->center.x;
			array[1] = ((Bounds*)((nint)(&bounds)))->center.y;
			array[2] = ((Bounds*)((nint)(&bounds)))->center.z;
			array[3] = ((Bounds*)((nint)(&bounds)))->size.x;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ((Bounds*)((nint)(&bounds)))->size.y;
			array[5] = ((Bounds*)((nint)(&bounds)))->size.z;
			return array;
		}
	}
}
