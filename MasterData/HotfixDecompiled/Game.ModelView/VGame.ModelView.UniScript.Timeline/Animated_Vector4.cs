namespace VGame.ModelView.UniScript.Timeline
{
	[Decorator(typeof(Vector4))]
	public struct Animated_Vector4 : IAnimatedParameterModel
	{
		private Action<object, Vector4> setter;

		public bool ForceStepMode()
		{
			return (byte)(0) != 0;
		}

		public int RequiredCurvesCount()
		{
			return 4;
		}

		public object ConvertToObject(params float[] floats)
		{
			return new Vector4(floats[ExprUtility.Multiply((-1691519837), (0))], floats[1], floats[2], floats[3]);
		}

		public float[] ConvertToFloats(object value)
		{
			Vector4 vector = (Vector4)value;
			float[] array = new float[ExprUtility.Add((2018297415), (-2018297411))];
			array[0] = vector.x;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = vector.y;
			array[2] = vector.z;
			array[3] = vector.w;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			return ZString.Format((string)("({0},{1},{2},{3})"), (string)(floats[0].ToString("0")), (string)(floats[1].ToString("0")), (string)(floats[2].ToString("0")), (string)(floats[3].ToString("0")));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_1108_default;
			__obf_state_1108_default:
				if (setter == null)
				{
					goto __obf_state_1108_2;
				}
				goto IL_0022;
			__obf_state_1108_2:
				setter = Game.Base.UniScript.CanvasCore.ReflectionTools.GetFieldOrPropSetter<object, Vector4>((MemberInfo)(info));
				goto IL_0022;
			__obf_state_1108_0:
				{
					setter(target, new Vector4(floats[0], floats[1], floats[2], floats[3]));
					return;
				}
			IL_0022:
				goto __obf_state_1108_0;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			Vector4 vector = (Vector4)Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			float[] array = new float[ExprUtility.Add((2018297415), (-2018297411))];
			array[ExprUtility.Multiply((-1691519837), (0))] = vector.x;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = vector.y;
			array[2] = vector.z;
			array[3] = vector.w;
			return array;
		}
	}
}
