namespace VGame.ModelView.UniScript.Timeline
{
	[Decorator(typeof(float))]
	public struct Animated_Float : IAnimatedParameterModel
	{
		private Action<object, float> setter;

		public bool ForceStepMode()
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public int RequiredCurvesCount()
		{
			return 1;
		}

		public object ConvertToObject(params float[] floats)
		{
			return floats[0];
		}

		public float[] ConvertToFloats(object value)
		{
			float[] array = new float[1];
			array[0] = (float)value;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			return ZString.Format((string)("({0})"), (string)(floats[0].ToString("0.0")));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_1104_default;
			__obf_state_1104_default:
				if (setter == null)
				{
					goto __obf_state_1104_2;
				}
				goto IL_003f;
			__obf_state_1104_2:
				setter = Game.Base.UniScript.CanvasCore.ReflectionTools.GetFieldOrPropSetter<object, float>((MemberInfo)(info));
				goto IL_003f;
			__obf_state_1104_1:
				{
					setter(target, floats[0]);
					return;
				}
			IL_003f:
				goto __obf_state_1104_1;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			float[] array = new float[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = (float)Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			return array;
		}
	}
}
