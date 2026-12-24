namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct MaterialVFXVector4Value
	{
		public Vector4 ConstantValue;

		public bool[] Animated;

		public AnimationCurve[] Curves;

		public unsafe Vector4 Evaluate(float normalizedTime)
		{
			int num = 9;
			Vector4 constantValue = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					(*(Vector4*)((nint)(&constantValue)))[(num2)] = (((AnimationCurve)(Curves[num2])).Evaluate((normalizedTime)));
					goto IL_0045;
				case 2:
					num2 += 1;
					goto IL_0118;
				case 8:
					if (Curves[num2] != null)
					{
						num = 4;
						continue;
					}
					goto IL_0045;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0118;
				case 4:
					if (((AnimationCurve)(Curves[num2])).length > 0)
					{
						num = 7;
						continue;
					}
					goto IL_0045;
				default:
					constantValue = ConstantValue;
					if (Animated != null)
					{
						num = 10;
						continue;
					}
					goto IL_0116;
				case 0:
					if (num2 < 4)
					{
						num = 6;
						continue;
					}
					break;
				case 10:
					if (Curves != null)
					{
						num = 1;
						continue;
					}
					goto IL_0116;
				case 5:
					if (num2 < Curves.Length)
					{
						num = 3;
						continue;
					}
					break;
				case 6:
					if (num2 < Animated.Length)
					{
						num = 5;
						continue;
					}
					break;
				case 3:
					{
						if (Animated[num2])
						{
							num = 8;
							continue;
						}
						goto IL_0045;
					}
					IL_0045:
					num = 2;
					continue;
					IL_0118:
					num = 0;
					continue;
					IL_0116:
					return constantValue;
				}
				break;
			}
			return constantValue;
		}

		public MaterialVFXVector4Value Clone()
		{
			int num = 1;
			int num2 = default;
			AnimationCurve[] array = default;
			bool[] animated = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					if (num2 >= Curves.Length)
					{
						goto IL_00a7;
					}
					num = 2;
					break;
				case 6:
					obj2 = (bool[])Animated.Clone();
					goto IL_0108;
				default:
					if (Animated != null)
					{
						num = 6;
						break;
					}
					obj2 = null;
					goto IL_0108;
				case 2:
					array[num2] = MaterialVFXFloatValue.CloneCurve((AnimationCurve)(Curves[num2]));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_002c;
				case 5:
					array = new AnimationCurve[Curves.Length];
					num2 = 0;
					goto IL_002c;
				case 0:
					animated = (bool[])obj;
					array = null;
					if (Curves != null)
					{
						num = 5;
						break;
					}
					goto IL_00a7;
				case 3:
					{
						return new MaterialVFXVector4Value
						{
							ConstantValue = ConstantValue,
							Animated = animated,
							Curves = array
						};
					}
					IL_0108:
					obj = obj2;
					num = 0;
					break;
					IL_002c:
					num = 4;
					break;
					IL_00a7:
					num = 3;
					break;
				}
			}
		}
	}
}
