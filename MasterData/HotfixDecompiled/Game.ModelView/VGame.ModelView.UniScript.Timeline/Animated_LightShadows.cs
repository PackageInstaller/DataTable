namespace VGame.ModelView.UniScript.Timeline
{
	[Decorator(typeof(LightShadows))]
	public struct Animated_LightShadows : IAnimatedParameterModel
	{
		private Action<object, LightShadows> setter;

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
			return (LightShadows)floats[0];
		}

		public float[] ConvertToFloats(object value)
		{
			float[] array = new float[1];
			array[0] = (int)value;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			return ZString.Format((string)("({0})"), (LightShadows)((int)floats[0]));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_1097_default;
			__obf_state_1097_default:
				if (setter == null)
				{
					goto __obf_state_1097_0;
				}
				goto IL_0047;
			__obf_state_1097_0:
				setter = Game.Base.UniScript.CanvasCore.ReflectionTools.GetFieldOrPropSetter<object, LightShadows>((MemberInfo)(info));
				goto IL_0047;
			__obf_state_1097_2:
				{
					setter(target, (LightShadows)floats[ExprUtility.Multiply((-1691519837), (0))]);
					return;
				}
			IL_0047:
				goto __obf_state_1097_2;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			float[] array = new float[1];
			array[0] = (int)Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			return array;
		}
	}
}
