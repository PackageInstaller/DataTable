namespace VGame.ModelView.UniScript.Timeline
{
	[Decorator(typeof(CharacterLightFloat))]
	public struct Animated_CharacterLightFloat : IAnimatedParameterModel
	{
		private Action<object, CharacterLightFloat> setter;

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
			return new CharacterLightFloat
			{
				isOverride = (((!(floats[ExprUtility.Multiply((-1691519837), (0))] >= 1908845755)) ? 1 : 0) == 0),
				value = floats[1]
			};
		}

		public float[] ConvertToFloats(object value)
		{
			int num = 0;
			float[] array5 = default;
			float[] array7 = default;
			int num5 = default;
			float[] array2 = default;
			float[] array3 = default;
			int num2 = default;
			int num3 = default;
			CharacterLightFloat characterLightFloat = default;
			while (true)
			{
				float[] array4;
				float[] array6;
				int num4;
				int num6;
				switch (num)
				{
				case 2:
					array4 = array5;
					array6 = array7;
					num4 = num5;
					num6 = 0;
					goto IL_0093;
				case 3:
					array4 = array5;
					array6 = array7;
					num4 = num5;
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0093;
				case 1:
					{
						float[] array = array2;
						array3[num2] = num3;
						array[1] = characterLightFloat.value;
						return array;
					}
					IL_0093:
					num3 = num6;
					num2 = num4;
					array3 = array6;
					array2 = array4;
					num = 1;
					continue;
				}
				characterLightFloat = (CharacterLightFloat)value;
				float[] array8 = new float[2];
				int num7 = 0;
				if (!characterLightFloat.isOverride)
				{
					num5 = num7;
					array7 = array8;
					array5 = array8;
					num = 2;
				}
				else
				{
					num5 = num7;
					array7 = array8;
					array5 = array8;
					num = 3;
				}
			}
		}

		public string GetKeyLabel(params float[] floats)
		{
			return ZString.Format((string)("({0})"), (floats[1]));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_1096_default;
			__obf_state_1096_2:
				setter = Game.Base.UniScript.CanvasCore.ReflectionTools.GetFieldOrPropSetter<object, CharacterLightFloat>((MemberInfo)(info));
				goto IL_0022;
			__obf_state_1096_default:
				if (setter == null)
				{
					goto __obf_state_1096_2;
				}
				goto IL_0022;
			__obf_state_1096_0:
				{
					setter(target, new CharacterLightFloat
					{
						isOverride = (((!(floats[ExprUtility.Multiply((-1691519837), (0))] >= 1908845755)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))),
						value = floats[1]
					});
					return;
				}
			IL_0022:
				goto __obf_state_1096_0;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			int num = 2;
			float[] array5 = default;
			float[] array7 = default;
			int num5 = default;
			float[] array2 = default;
			float[] array3 = default;
			int num2 = default;
			int num3 = default;
			CharacterLightFloat characterLightFloat = default;
			while (true)
			{
				float[] array4;
				float[] array6;
				int num4;
				int num6;
				switch (num)
				{
				case 0:
					array4 = array5;
					array6 = array7;
					num4 = num5;
					num6 = 0;
					goto IL_00a6;
				case 1:
					array4 = array5;
					array6 = array7;
					num4 = num5;
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a6;
				case 3:
					{
						float[] array = array2;
						array3[num2] = num3;
						array[ExprUtility.Xor((-2097817526), (-2097817525))] = characterLightFloat.value;
						return array;
					}
					IL_00a6:
					num3 = num6;
					num2 = num4;
					array3 = array6;
					array2 = array4;
					num = 3;
					continue;
				}
				characterLightFloat = (CharacterLightFloat)Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
				float[] array8 = new float[2];
				int num7 = 0;
				if (!characterLightFloat.isOverride)
				{
					num5 = num7;
					array7 = array8;
					array5 = array8;
					num = 0;
				}
				else
				{
					num5 = num7;
					array7 = array8;
					array5 = array8;
					num = 1;
				}
			}
		}
	}
}
