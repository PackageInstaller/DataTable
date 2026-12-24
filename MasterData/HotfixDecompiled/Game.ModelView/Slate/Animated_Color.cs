namespace Slate
{
	[Decorator(typeof(Color))]
	public struct Animated_Color : IAnimatedParameterModel
	{
		private Action<object, Color> setter;

		public bool ForceStepMode()
		{
			return (byte)(0) != 0;
		}

		public int RequiredCurvesCount()
		{
			return ExprUtility.Add((2018297415), (-2018297411));
		}

		public object ConvertToObject(params float[] floats)
		{
			return new Color(floats[0], floats[1], floats[2], floats[3]);
		}

		public float[] ConvertToFloats(object value)
		{
			Color color = (Color)value;
			float[] array = new float[4];
			array[ExprUtility.Multiply((-1691519837), (0))] = color.r;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = color.g;
			array[2] = color.b;
			array[3] = color.a;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			Color32 color = (Color32)(new Color(floats[0], floats[ExprUtility.Xor((-2097817526), (-2097817525))], floats[2], floats[3]));
			string arg = ("#" + color.r.ToString("X2") + color.g.ToString("X2") + color.b.ToString("X2")).ToLower();
			return $"(<color={arg}><size=14>●</size></color>)";
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_339_default;
			__obf_state_339_default:
				if (setter == null)
				{
					goto __obf_state_339_1;
				}
				goto IL_002c;
			__obf_state_339_1:
				setter = Slate.ReflectionTools.GetFieldOrPropSetter<object, Color>((MemberInfo)(info));
				goto IL_002c;
			__obf_state_339_0:
				{
					setter(target, new Color(floats[0], floats[1], floats[2], floats[3]));
					return;
				}
			IL_002c:
				goto __obf_state_339_0;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			Color color = (Color)Slate.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			float[] array = new float[ExprUtility.Add((2018297415), (-2018297411))];
			array[ExprUtility.Multiply((-1691519837), (0))] = color.r;
			array[1] = color.g;
			array[2] = color.b;
			array[3] = color.a;
			return array;
		}
	}
}
