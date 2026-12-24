namespace VGame.ModelView.UniScript.Timeline
{
	[Decorator(typeof(Vector2))]
	public struct Animated_Vector2 : IAnimatedParameterModel
	{
		private Action<object, Vector2> setter;

		public bool ForceStepMode()
		{
			return (byte)(0) != 0;
		}

		public int RequiredCurvesCount()
		{
			return 2;
		}

		public object ConvertToObject(params float[] floats)
		{
			return new Vector2(floats[0], floats[1]);
		}

		public float[] ConvertToFloats(object value)
		{
			Vector2 vector = (Vector2)value;
			float[] array = new float[2];
			array[0] = vector.x;
			array[1] = vector.y;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			return ZString.Format((string)("({0},{1})"), (string)(floats[0].ToString("0")), (string)(floats[1].ToString("0")));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_1105_default;
			__obf_state_1105_2:
				setter = Game.Base.UniScript.CanvasCore.ReflectionTools.GetFieldOrPropSetter<object, Vector2>((MemberInfo)(info));
				goto IL_0022;
			__obf_state_1105_default:
				if (setter == null)
				{
					goto __obf_state_1105_2;
				}
				goto IL_0022;
			__obf_state_1105_0:
				{
					setter(target, new Vector2(floats[0], floats[1]));
					return;
				}
			IL_0022:
				goto __obf_state_1105_0;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			Vector2 vector = (Vector2)Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			float[] array = new float[2];
			array[ExprUtility.Multiply((-1691519837), (0))] = vector.x;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = vector.y;
			return array;
		}
	}
}
