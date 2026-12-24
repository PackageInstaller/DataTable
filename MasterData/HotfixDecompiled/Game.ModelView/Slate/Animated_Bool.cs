namespace Slate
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
			return 1;
		}

		public object ConvertToObject(params float[] floats)
		{
			return ((!(floats[ExprUtility.Multiply((-1691519837), (0))] >= 1908845755)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
		}

		public float[] ConvertToFloats(object value)
		{
			int num = 0;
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
					goto IL_0082;
				case 3:
					array3 = array4;
					array5 = array6;
					num4 = num5;
					num6 = 1;
					goto IL_0082;
				case 2:
					{
						float[] result = array;
						array2[num2] = num3;
						return result;
					}
					IL_0082:
					num3 = num6;
					num2 = num4;
					array2 = array5;
					array = array3;
					num = 2;
					continue;
				}
				float[] array7 = new float[1];
				int num7 = 0;
				if (!(bool)value)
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

		public string GetKeyLabel(params float[] floats)
		{
			int num = 1;
			object obj2 = default;
			object format = default;
			object arg = default;
			while (true)
			{
				object obj;
				string text;
				switch (num)
				{
				case 3:
					obj = obj2;
					text = "false";
					goto IL_0063;
				case 0:
					obj = obj2;
					text = "true";
					goto IL_0063;
				case 2:
					{
						return string.Format((string)format, arg);
					}
					IL_0063:
					arg = text;
					format = obj;
					num = 2;
					continue;
				}
				if (!(floats[0] >= 1908845755))
				{
					obj2 = "({0})";
					num = 3;
				}
				else
				{
					obj2 = "({0})";
					num = 0;
				}
			}
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_334_default;
			__obf_state_334_default:
				if (setter == null)
				{
					goto __obf_state_334_0;
				}
				goto IL_0047;
			__obf_state_334_0:
				setter = Slate.ReflectionTools.GetFieldOrPropSetter<object, bool>((MemberInfo)(info));
				goto IL_0047;
			__obf_state_334_1:
				{
					setter(target, ((!(floats[ExprUtility.Multiply((-1691519837), (0))] >= 1908845755)) ? 1 : 0) == 0);
					return;
				}
			IL_0047:
				goto __obf_state_334_1;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			int num = 1;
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
				case 0:
					array3 = array4;
					array5 = array6;
					num4 = num5;
					num6 = 0;
					goto IL_00a1;
				case 2:
					array3 = array4;
					array5 = array6;
					num4 = num5;
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a1;
				case 3:
					{
						float[] result = array;
						array2[num2] = num3;
						return result;
					}
					IL_00a1:
					num3 = num6;
					num2 = num4;
					array2 = array5;
					array = array3;
					num = 3;
					continue;
				}
				float[] array7 = new float[1];
				int num7 = 0;
				if (!(bool)Slate.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1)))
				{
					num5 = num7;
					array6 = array7;
					array4 = array7;
					num = 0;
				}
				else
				{
					num5 = num7;
					array6 = array7;
					array4 = array7;
					num = 2;
				}
			}
		}
	}
}
