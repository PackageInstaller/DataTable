namespace VGame.ModelView.UniScript.Timeline
{
	[Decorator(typeof(CharMaterialController.RimLightingMode))]
	public struct Animated_RimLightingMode : IAnimatedParameterModel
	{
		private Action<object, CharMaterialController.RimLightingMode> setter;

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
			return (CharMaterialController.RimLightingMode)floats[0];
		}

		public float[] ConvertToFloats(object value)
		{
			float[] array = new float[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = (int)value;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			return ZString.Format((string)("({0})"), (CharMaterialController.RimLightingMode)((int)floats[0]));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_1101_default;
			__obf_state_1101_default:
				if (setter == null)
				{
					goto __obf_state_1101_0;
				}
				goto IL_0034;
			__obf_state_1101_0:
				setter = Game.Base.UniScript.CanvasCore.ReflectionTools.GetFieldOrPropSetter<object, CharMaterialController.RimLightingMode>((MemberInfo)(info));
				goto IL_0034;
			__obf_state_1101_2:
				{
					setter(target, (CharMaterialController.RimLightingMode)floats[ExprUtility.Multiply((-1691519837), (0))]);
					return;
				}
			IL_0034:
				goto __obf_state_1101_2;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			float[] array = new float[1];
			array[0] = (int)Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			return array;
		}
	}
}
