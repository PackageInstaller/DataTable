namespace VGame.ModelView.UniScript.Timeline
{
	[Decorator(typeof(Rect))]
	public struct Animated_Rect : IAnimatedParameterModel
	{
		private Action<object, Rect> setter;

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
			return new Rect(floats[ExprUtility.Multiply((-1691519837), (0))], floats[1], floats[2], floats[3]);
		}

		public unsafe float[] ConvertToFloats(object value)
		{
			Rect rect = (Rect)value;
			float[] array = new float[4];
			array[0] = ((Rect*)((nint)(&rect)))->x;
			array[1] = ((Rect*)((nint)(&rect)))->y;
			array[2] = ((Rect*)((nint)(&rect)))->width;
			array[3] = ((Rect*)((nint)(&rect)))->height;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			return ZString.Format((string)("({0},{1},{2},{3})"), (string)(floats[ExprUtility.Multiply((-1691519837), (0))].ToString("0")), (string)(floats[1].ToString("0")), (string)(floats[2].ToString("0")), (string)(floats[3].ToString("0")));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_1110_default;
			__obf_state_1110_1:
				setter = Game.Base.UniScript.CanvasCore.ReflectionTools.GetFieldOrPropSetter<object, Rect>((MemberInfo)(info));
				goto IL_001a;
			__obf_state_1110_default:
				if (setter == null)
				{
					goto __obf_state_1110_1;
				}
				goto IL_001a;
			__obf_state_1110_2:
				{
					setter(target, new Rect(floats[0], floats[ExprUtility.Xor((-2097817526), (-2097817525))], floats[2], floats[3]));
					return;
				}
			IL_001a:
				goto __obf_state_1110_2;


		}

		public unsafe float[] GetDirect(object target, MemberInfo info)
		{
			Rect rect = (Rect)Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			float[] array = new float[4];
			array[0] = ((Rect*)((nint)(&rect)))->x;
			array[1] = ((Rect*)((nint)(&rect)))->y;
			array[2] = ((Rect*)((nint)(&rect)))->width;
			array[3] = ((Rect*)((nint)(&rect)))->height;
			return array;
		}
	}
}
