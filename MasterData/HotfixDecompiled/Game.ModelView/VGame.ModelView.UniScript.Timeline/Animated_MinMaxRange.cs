namespace VGame.ModelView.UniScript.Timeline
{
	[Decorator(typeof(MinMaxRange))]
	public struct Animated_MinMaxRange : IAnimatedParameterModel
	{
		private Action<object, MinMaxRange> setter;

		public bool ForceStepMode()
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public int RequiredCurvesCount()
		{
			return 2;
		}

		public object ConvertToObject(params float[] floats)
		{
			return new MinMaxRange(floats[0], floats[1]);
		}

		public float[] ConvertToFloats(object value)
		{
			MinMaxRange minMaxRange = (MinMaxRange)value;
			float[] array = new float[2];
			array[0] = minMaxRange.minValue;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = minMaxRange.maxValue;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			return ZString.Format((string)("({0},{1})"), (string)(floats[0].ToString("0.0")), (string)(floats[ExprUtility.Xor((-2097817526), (-2097817525))].ToString("0.0")));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_1111_default;
			__obf_state_1111_0:
				setter = Game.Base.UniScript.CanvasCore.ReflectionTools.GetFieldOrPropSetter<object, MinMaxRange>((MemberInfo)(info));
				goto IL_0047;
			__obf_state_1111_default:
				if (setter == null)
				{
					goto __obf_state_1111_0;
				}
				goto IL_0047;
			__obf_state_1111_2:
				{
					setter(target, new MinMaxRange(floats[ExprUtility.Multiply((-1691519837), (0))], floats[1]));
					return;
				}
			IL_0047:
				goto __obf_state_1111_2;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			MinMaxRange minMaxRange = (MinMaxRange)Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			float[] array = new float[2];
			array[0] = minMaxRange.minValue;
			array[1] = minMaxRange.maxValue;
			return array;
		}
	}
}
