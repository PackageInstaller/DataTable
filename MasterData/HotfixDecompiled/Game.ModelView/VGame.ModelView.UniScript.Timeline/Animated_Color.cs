namespace VGame.ModelView.UniScript.Timeline
{
	[Decorator(typeof(Color))]
	public struct Animated_Color : IAnimatedParameterModel
	{
		private Action<object, Color> setter;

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
			return new Color(floats[ExprUtility.Multiply((-1691519837), (0))], floats[1], floats[2], floats[3]);
		}

		public float[] ConvertToFloats(object value)
		{
			Color color = (Color)value;
			float[] array = new float[4];
			array[ExprUtility.Multiply((-1691519837), (0))] = color.r;
			array[1] = color.g;
			array[2] = color.b;
			array[3] = color.a;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			Color32 color = (Color32)(new Color(floats[ExprUtility.Multiply((-1691519837), (0))], floats[ExprUtility.Xor((-2097817526), (-2097817525))], floats[2], floats[3]));
			string text = ZString.Concat((string)("#"), (string)(color.r.ToString("X2")), (string)(color.g.ToString("X2")), (string)(color.b.ToString("X2"))).ToLower();
			return ZString.Format((string)("(<color={0}><size=14>●</size></color>)"), (string)(text));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_1107_default;
			__obf_state_1107_0:
				setter = Game.Base.UniScript.CanvasCore.ReflectionTools.GetFieldOrPropSetter<object, Color>((MemberInfo)(info));
				goto IL_003d;
			__obf_state_1107_default:
				if (setter == null)
				{
					goto __obf_state_1107_0;
				}
				goto IL_003d;
			__obf_state_1107_1:
				{
					setter(target, new Color(floats[0], floats[ExprUtility.Xor((-2097817526), (-2097817525))], floats[2], floats[3]));
					return;
				}
			IL_003d:
				goto __obf_state_1107_1;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			Color color = (Color)Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			float[] array = new float[4];
			array[0] = color.r;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = color.g;
			array[2] = color.b;
			array[3] = color.a;
			return array;
		}
	}
}
