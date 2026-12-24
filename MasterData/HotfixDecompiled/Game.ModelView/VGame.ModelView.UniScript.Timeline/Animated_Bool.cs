namespace VGame.ModelView.UniScript.Timeline
{
	[Decorator(typeof(bool))]
	public struct Animated_Bool : IAnimatedParameterModel
	{
		private Action<object, bool> setter;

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
			return ((!(floats[0] >= 1908845755)) ? 1 : 0) == 0;
		}

		public float[] ConvertToFloats(object value)
		{
			int num = 2;
			float[] array4 = default;
			float[] array6 = default;
			int num5 = default;
			float[] array = default;
			float[] array2 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				float[] array3;
				float[] array5;
				int num4;
				int num6;
				switch (num)
				{
				case 3:
					array3 = array4;
					array5 = array6;
					num4 = num5;
					num6 = 0;
					goto IL_008e;
				case 1:
					array3 = array4;
					array5 = array6;
					num4 = num5;
					num6 = 1;
					goto IL_008e;
				case 0:
					{
						float[] result = array;
						array2[num2] = num3;
						return result;
					}
					IL_008e:
					num3 = num6;
					num2 = num4;
					array2 = array5;
					array = array3;
					num = 0;
					continue;
				}
				float[] array7 = new float[1];
				int num7 = ExprUtility.Multiply((-1691519837), (0));
				if (!(bool)value)
				{
					num5 = num7;
					array6 = array7;
					array4 = array7;
					num = 3;
				}
				else
				{
					num5 = num7;
					array6 = array7;
					array4 = array7;
					num = 1;
				}
			}
		}

		public string GetKeyLabel(params float[] floats)
		{
			int num = 3;
			object obj4 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				string text;
				switch (num)
				{
				case 2:
					obj3 = obj4;
					text = "true";
					goto IL_0063;
				case 1:
					obj3 = obj4;
					text = "false";
					goto IL_0063;
				case 0:
					{
						return ZString.Format((string)(obj), (string)(obj2));
					}
					IL_0063:
					obj2 = text;
					obj = obj3;
					num = 0;
					continue;
				}
				if (!(floats[0] >= 1908845755))
				{
					obj4 = "({0})";
					num = 1;
				}
				else
				{
					obj4 = "({0})";
					num = 2;
				}
			}
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_1102_default;
			__obf_state_1102_default:
				if (setter == null)
				{
					goto __obf_state_1102_1;
				}
				goto IL_0037;
			__obf_state_1102_1:
				setter = Game.Base.UniScript.CanvasCore.ReflectionTools.GetFieldOrPropSetter<object, bool>((MemberInfo)(info));
				goto IL_0037;
			__obf_state_1102_2:
				{
					setter(target, ((!(floats[0] >= 1908845755)) ? 1 : 0) == 0);
					return;
				}
			IL_0037:
				goto __obf_state_1102_2;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			int num = 2;
			float[] array4 = default;
			float[] array6 = default;
			int num5 = default;
			float[] array = default;
			float[] array2 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				float[] array3;
				float[] array5;
				int num4;
				int num6;
				switch (num)
				{
				case 1:
					array3 = array4;
					array5 = array6;
					num4 = num5;
					num6 = 0;
					goto IL_00b9;
				case 3:
					array3 = array4;
					array5 = array6;
					num4 = num5;
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b9;
				case 0:
					{
						float[] result = array;
						array2[num2] = num3;
						return result;
					}
					IL_00b9:
					num3 = num6;
					num2 = num4;
					array2 = array5;
					array = array3;
					num = 0;
					continue;
				}
				float[] array7 = new float[ExprUtility.Xor((-2097817526), (-2097817525))];
				int num7 = ExprUtility.Multiply((-1691519837), (0));
				if (!(bool)Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1)))
				{
					num5 = num7;
					array6 = array7;
					array4 = array7;
					num = 1;
				}
				else
				{
					num5 = num7;
					array6 = array7;
					array4 = array7;
					num = 3;
				}
			}
		}
	}
}
