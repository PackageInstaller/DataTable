namespace VGame.ModelView.UniScript.Timeline
{
	[Decorator(typeof(AddLightBlendMode))]
	public struct AddLightBlendModeEnum : IAnimatedParameterModel
	{
		private Action<object, AddLightBlendMode> setter;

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
			return (AddLightBlendMode)floats[ExprUtility.Multiply((-1691519837), (0))];
		}

		public float[] ConvertToFloats(object value)
		{
			float[] array = new float[1];
			array[0] = (int)value;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			return ZString.Format((string)("({0})"), (AddLightBlendMode)((int)floats[0]));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_1099_default;
			__obf_state_1099_default:
				if (setter == null)
				{
					goto __obf_state_1099_2;
				}
				goto IL_002c;
			__obf_state_1099_2:
				setter = Game.Base.UniScript.CanvasCore.ReflectionTools.GetFieldOrPropSetter<object, AddLightBlendMode>((MemberInfo)(info));
				goto IL_002c;
			__obf_state_1099_1:
				{
					setter(target, (AddLightBlendMode)floats[ExprUtility.Multiply((-1691519837), (0))]);
					return;
				}
			IL_002c:
				goto __obf_state_1099_1;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			float[] array = new float[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = (int)Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			return array;
		}
	}
}
