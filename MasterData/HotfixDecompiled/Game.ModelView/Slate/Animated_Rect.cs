namespace Slate
{
	[Decorator(typeof(Rect))]
	public struct Animated_Rect : IAnimatedParameterModel
	{
		private Action<object, Rect> setter;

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
			return new Rect(floats[0], floats[1], floats[2], floats[3]);
		}

		public unsafe float[] ConvertToFloats(object value)
		{
			Rect rect = (Rect)value;
			float[] array = new float[ExprUtility.Add((2018297415), (-2018297411))];
			array[0] = ((Rect*)((nint)(&rect)))->x;
			array[1] = ((Rect*)((nint)(&rect)))->y;
			array[2] = ((Rect*)((nint)(&rect)))->width;
			array[3] = ((Rect*)((nint)(&rect)))->height;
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
						goto __obf_state_342_default;
			__obf_state_342_2:
				setter = Slate.ReflectionTools.GetFieldOrPropSetter<object, Rect>((MemberInfo)(info));
				goto IL_0047;
			__obf_state_342_default:
				if (setter == null)
				{
					goto __obf_state_342_2;
				}
				goto IL_0047;
			__obf_state_342_0:
				{
					setter(target, new Rect(floats[0], floats[ExprUtility.Xor((-2097817526), (-2097817525))], floats[2], floats[3]));
					return;
				}
			IL_0047:
				goto __obf_state_342_0;


		}

		public unsafe float[] GetDirect(object target, MemberInfo info)
		{
			Rect rect = (Rect)Slate.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			float[] array = new float[ExprUtility.Add((2018297415), (-2018297411))];
			array[0] = ((Rect*)((nint)(&rect)))->x;
			array[1] = ((Rect*)((nint)(&rect)))->y;
			array[2] = ((Rect*)((nint)(&rect)))->width;
			array[3] = ((Rect*)((nint)(&rect)))->height;
			return array;
		}
	}
}
