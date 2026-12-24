namespace VGame.ModelView.UniScript.Timeline
{
	[Decorator(typeof(AdditionalLightBudgetPriority))]
	public struct Animated_AdditionalLightBudgetPriority : IAnimatedParameterModel
	{
		private Action<object, AdditionalLightBudgetPriority> setter;

		public bool ForceStepMode()
		{
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public int RequiredCurvesCount()
		{
			return 1;
		}

		public object ConvertToObject(params float[] floats)
		{
			return (AdditionalLightBudgetPriority)floats[0];
		}

		public float[] ConvertToFloats(object value)
		{
			float[] array = new float[1];
			array[0] = (int)value;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			return ZString.Format((string)("({0})"), (AdditionalLightBudgetPriority)((int)floats[0]));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_1100_default;
			__obf_state_1100_1:
				setter = Game.Base.UniScript.CanvasCore.ReflectionTools.GetFieldOrPropSetter<object, AdditionalLightBudgetPriority>((MemberInfo)(info));
				goto IL_001a;
			__obf_state_1100_default:
				if (setter == null)
				{
					goto __obf_state_1100_1;
				}
				goto IL_001a;
			__obf_state_1100_0:
				{
					setter(target, (AdditionalLightBudgetPriority)floats[ExprUtility.Multiply((-1691519837), (0))]);
					return;
				}
			IL_001a:
				goto __obf_state_1100_0;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			float[] array = new float[1];
			array[0] = (int)Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			return array;
		}
	}
}
