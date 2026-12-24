namespace VGame.ModelView.UniScript.Timeline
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
			return ExprUtility.Xor((-2097817526), (-2097817525));
		}

		public object ConvertToObject(params float[] floats)
		{
			return (int)floats[0];
		}

		public float[] ConvertToFloats(object value)
		{
			float[] array = new float[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = (int)value;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			return ZString.Format((string)("({0})"), (string)(floats[0].ToString("0")));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_1103_default;
			__obf_state_1103_default:
				if (setter == null)
				{
					goto __obf_state_1103_0;
				}
				goto IL_001a;
			__obf_state_1103_0:
				setter = Game.Base.UniScript.CanvasCore.ReflectionTools.GetFieldOrPropSetter<object, int>((MemberInfo)(info));
				goto IL_001a;
			__obf_state_1103_2:
				{
					setter(target, (int)floats[0]);
					return;
				}
			IL_001a:
				goto __obf_state_1103_2;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			float[] array = new float[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = (int)Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			return array;
		}
	}
}
