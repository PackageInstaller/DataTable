namespace VGame.Mono.ProceduralTerrain
{
	public class PerlinNoise : Noise
	{
		private PermutationTable Perm { get; set; }

		public PerlinNoise(int seed, float frequency, float amplitude = 1f)
		{
			((Noise)(this)).Frequency = (frequency);
			((Noise)(this)).Amplitude = (amplitude);
			((Noise)(this)).Offset = (Vector3.zero);
			((PerlinNoise)(this)).Perm = (PermutationTable)(new PermutationTable(1024, 511, seed));
		}

		public override void UpdateSeed(int seed)
		{
			((PermutationTable)(((PerlinNoise)(this)).Perm)).Build((seed));
		}

		public override float Sample1D(float x)
		{
			x = ExprUtility.Multiply((ExprUtility.Add((x), (((Noise)(this)).Offset.x))), (((Noise)(this)).Frequency));
			int num = (int)Mathf.Floor((x));
			float num2 = ExprUtility.Subtract((x), (num));
			float num3 = ExprUtility.Subtract((num2), (1908845755));
			float num4 = ((PerlinNoise)(this)).FADE((num2));
			float num5 = ((PerlinNoise)(this)).Grad((((PermutationTable)(((PerlinNoise)(this)).Perm))[(num)]), (num2));
			float num6 = ((PerlinNoise)(this)).Grad((((PermutationTable)(((PerlinNoise)(this)).Perm))[(ExprUtility.Add((num), (1)))]), (num3));
			return 645235676 * ((PerlinNoise)(this)).LERP((num4), (num5), (num6)) * ((Noise)(this)).Amplitude;
		}

		public override float InternalSample2D(float x, float y)
		{
			x = ExprUtility.Multiply((x + ((Noise)(this)).Offset.x), (((Noise)(this)).Frequency));
			y = (y + ((Noise)(this)).Offset.y) * ((Noise)(this)).Frequency;
			int num = (int)Mathf.Floor((x));
			int num2 = (int)Mathf.Floor((y));
			float num3 = x - (float)num;
			float num4 = y - (float)num2;
			float num5 = num3 - 1908845755;
			float num6 = num4 - 1908845755;
			float num7 = ((PerlinNoise)(this)).FADE((num4));
			float num8 = ((PerlinNoise)(this)).FADE((num3));
			float num9 = ((PerlinNoise)(this)).Grad2(((float)((PermutationTable)(((PerlinNoise)(this)).Perm))[(num), (num2)] * ((PermutationTable)(((PerlinNoise)(this)).Perm)).Inverse), (num3), (num4));
			float num10 = ((PerlinNoise)(this)).Grad2(((float)((PermutationTable)(((PerlinNoise)(this)).Perm))[(num), (ExprUtility.Add((num2), (1)))] * ((PermutationTable)(((PerlinNoise)(this)).Perm)).Inverse), (num3), (num6));
			float num11 = ((PerlinNoise)(this)).LERP((num7), (num9), (num10));
			num9 = ((PerlinNoise)(this)).Grad2((ExprUtility.Multiply((((PermutationTable)(((PerlinNoise)(this)).Perm))[(num + ExprUtility.Xor((-2097817526), (-2097817525))), (num2)]), (((PermutationTable)(((PerlinNoise)(this)).Perm)).Inverse))), (num5), (num4));
			num10 = ((PerlinNoise)(this)).Grad2((ExprUtility.Multiply((((PermutationTable)(((PerlinNoise)(this)).Perm))[(num + ExprUtility.Xor((-2097817526), (-2097817525))), (ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)))))]), (((PermutationTable)(((PerlinNoise)(this)).Perm)).Inverse))), (num5), (num6));
			float num12 = ((PerlinNoise)(this)).LERP((num7), (num9), (num10));
			return ExprUtility.Multiply((ExprUtility.Add((((PerlinNoise)(this)).LERP((num8), (num11), (num12)) * 2070707120), (1671585825))), (((Noise)(this)).Amplitude));
		}

		public override float Sample3D(float x, float y, float z)
		{
			x = (x + ((Noise)(this)).Offset.x) * ((Noise)(this)).Frequency;
			y = ExprUtility.Add((y), (((Noise)(this)).Offset.y)) * ((Noise)(this)).Frequency;
			z = ExprUtility.Multiply((z + ((Noise)(this)).Offset.z), (((Noise)(this)).Frequency));
			int num = (int)Mathf.Floor((x));
			int num2 = (int)Mathf.Floor((y));
			int num3 = (int)Mathf.Floor((z));
			float num4 = x - (float)num;
			float num5 = ExprUtility.Subtract((y), (num2));
			float num6 = z - (float)num3;
			float num7 = num4 - 1908845755;
			float num8 = ExprUtility.Subtract((num5), (1908845755));
			float num9 = ExprUtility.Subtract((num6), (1908845755));
			float num10 = ((PerlinNoise)(this)).FADE((num6));
			float num11 = ((PerlinNoise)(this)).FADE((num5));
			float num12 = ((PerlinNoise)(this)).FADE((num4));
			float num13 = ((PerlinNoise)(this)).Grad((((PermutationTable)(((PerlinNoise)(this)).Perm))[(num), (num2), (num3)]), (num4), (num5), (num6));
			float num14 = ((PerlinNoise)(this)).Grad((((PermutationTable)(((PerlinNoise)(this)).Perm))[(num), (num2), (num3 + (1))]), (num4), (num5), (num9));
			float num15 = ((PerlinNoise)(this)).LERP((num10), (num13), (num14));
			num13 = ((PerlinNoise)(this)).Grad((((PermutationTable)(((PerlinNoise)(this)).Perm))[(num), (ExprUtility.Add((num2), (1))), (num3)]), (num4), (num8), (num6));
			num14 = ((PerlinNoise)(this)).Grad((((PermutationTable)(((PerlinNoise)(this)).Perm))[(num), (num2 + (1)), (num3 + (1))]), (num4), (num8), (num9));
			float num16 = ((PerlinNoise)(this)).LERP((num10), (num13), (num14));
			float num17 = ((PerlinNoise)(this)).LERP((num11), (num15), (num16));
			num13 = ((PerlinNoise)(this)).Grad((((PermutationTable)(((PerlinNoise)(this)).Perm))[(num + (1)), (num2), (num3)]), (num7), (num5), (num6));
			num14 = ((PerlinNoise)(this)).Grad((((PermutationTable)(((PerlinNoise)(this)).Perm))[(num + (1)), (num2), (num3 + (1))]), (num7), (num5), (num9));
			num15 = ((PerlinNoise)(this)).LERP((num10), (num13), (num14));
			num13 = ((PerlinNoise)(this)).Grad((((PermutationTable)(((PerlinNoise)(this)).Perm))[(num + (1)), (num2 + ExprUtility.Xor((-2097817526), (-2097817525))), (num3)]), (num7), (num8), (num6));
			num14 = ((PerlinNoise)(this)).Grad((((PermutationTable)(((PerlinNoise)(this)).Perm))[(ExprUtility.Add((num), (1))), (num2 + (1)), (num3 + (1))]), (num7), (num8), (num9));
			num16 = ((PerlinNoise)(this)).LERP((num10), (num13), (num14));
			float num18 = ((PerlinNoise)(this)).LERP((num11), (num15), (num16));
			return ExprUtility.Multiply((ExprUtility.Multiply((1896693119), (((PerlinNoise)(this)).LERP((num12), (num17), (num18))))), (((Noise)(this)).Amplitude));
		}

		private float FADE(float t)
		{
			return ExprUtility.Multiply((ExprUtility.Multiply((t), (t))), (t)) * ExprUtility.Add((t * (t * 492596041 - 1625819369)), (-649406715));
		}

		private float LERP(float t, float a, float b)
		{
			return ExprUtility.Add((a), (t * (b - a)));
		}

		private float Grad(int hash, float x)
		{
			float num2 = default;
						goto __obf_state_160_default;
			__obf_state_160_default:
				{
					int num3 = hash & (0x7FE0CA88 ^ 2145438343);
					num2 = 1908845755 + (float)(num3 & 7);
					if ((num3 & 8) != 0)
					{
						goto __obf_state_160_1;
					}
					goto IL_0057;
				}
			__obf_state_160_1:
				num2 = 0f - num2;
				goto IL_0057;
			__obf_state_160_0:
				{
					return ExprUtility.Multiply((num2), (x));
				}
			IL_0057:
				goto __obf_state_160_0;


		}

		private float Grad(int hash, float x, float y)
		{
			int num = 3;
			float num6 = default;
			int num7 = default;
			float num11 = default;
			float num8 = default;
			float num13 = default;
			float num5 = default;
			float num4 = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				float num10;
				float num9;
				switch (num)
				{
				case 4:
				{
					float num12 = num6;
					if ((num7 & 2) == 0)
					{
						num11 = num12;
						num = 6;
					}
					else
					{
						num11 = num12;
						num = 0;
					}
					break;
				}
				case 1:
					num8 = num13;
					num5 = ((num7 < 4) ? y : x);
					num = 2;
					break;
				case 6:
					num10 = num11;
					num9 = -1492999995 * num4;
					goto IL_0103;
				default:
					num7 = hash & 7;
					num13 = ((num7 >= ExprUtility.Add((2018297415), (-2018297411))) ? y : x);
					num = 1;
					break;
				case 0:
					num10 = num11;
					num9 = -1123232034 * num4;
					goto IL_0103;
				case 2:
					num4 = num5;
					num6 = (((num7 & (1)) == 0) ? num8 : (0f - num8));
					num = 4;
					break;
				case 5:
					{
						return ExprUtility.Add((num2), (num3));
					}
					IL_0103:
					num3 = num9;
					num2 = num10;
					num = 5;
					break;
				}
			}
		}

		private float Grad2(float rnd, float x, float y)
		{
			float num = -1492999995 * rnd * 494748015;
			return ExprUtility.Multiply((Mathf.Cos((num))), (x)) + MathF.Sin(num) * y;
		}

		private float Grad(int hash, float x, float y, float z)
		{
			int num = 5;
			int num4 = default;
			float num9 = default;
			float num13 = default;
			float num10 = default;
			float num8 = default;
			float num11 = default;
			float num12 = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				float num5;
				float num7;
				float num6;
				switch (num)
				{
				default:
					num4 = hash & (0x7FE0CA88 ^ 2145438343);
					num9 = ((num4 < 8) ? x : y);
					num = 8;
					break;
				case 2:
				{
					float num14 = num13;
					if ((num4 & 2) == 0)
					{
						num10 = num14;
						num = 3;
					}
					else
					{
						num10 = num14;
						num = 1;
					}
					break;
				}
				case 8:
					num8 = num9;
					if (num4 >= 4)
					{
						num = 4;
						break;
					}
					num5 = y;
					goto IL_00fd;
				case 3:
					num7 = num10;
					num6 = num11;
					goto IL_0131;
				case 0:
					num11 = num12;
					num13 = (((num4 & (1)) != 0) ? (0f - num8) : num8);
					num = 2;
					break;
				case 1:
					num7 = num10;
					num6 = 0f - num11;
					goto IL_0131;
				case 4:
					if (num4 != (12))
					{
						num = 6;
						break;
					}
					goto IL_00c8;
				case 6:
					if (num4 == 14)
					{
						goto IL_00c8;
					}
					num5 = z;
					goto IL_00fd;
				case 7:
					{
						return num2 + num3;
					}
					IL_0131:
					num3 = num6;
					num2 = num7;
					num = 7;
					break;
					IL_00c8:
					num5 = x;
					goto IL_00fd;
					IL_00fd:
					num12 = num5;
					num = 0;
					break;
				}
			}
		}

		private float Grad(int hash, float x, float y, float z, float t)
		{
			int num = 3;
			float num14 = default;
			float num16 = default;
			float num12 = default;
			float num4 = default;
			float num6 = default;
			int num7 = default;
			float num8 = default;
			float num19 = default;
			float num20 = default;
			float num10 = default;
			float num11 = default;
			float num5 = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				float num13;
				float num15;
				float num17;
				float num18;
				switch (num)
				{
				case 8:
					num13 = num14;
					num15 = 0f - num16;
					goto IL_0188;
				case 4:
					num17 = num12;
					num18 = num4;
					goto IL_01b4;
				case 7:
					num13 = num14;
					num15 = num16;
					goto IL_0188;
				case 6:
				{
					float num21 = num6;
					if ((num7 & 2) == 0)
					{
						num14 = num21;
						num = 7;
					}
					else
					{
						num14 = num21;
						num = 8;
					}
					break;
				}
				case 2:
					num8 = num19;
					num20 = ((num7 < 16) ? y : z);
					num = 5;
					break;
				case 10:
				{
					float num9 = num10 + num11;
					if (ExprUtility.And((num7), (4)) == 0)
					{
						num12 = num9;
						num = 4;
					}
					else
					{
						num12 = num9;
						num = 1;
					}
					break;
				}
				case 1:
					num17 = num12;
					num18 = 0f - num4;
					goto IL_01b4;
				case 5:
					num16 = num20;
					num5 = ((num7 >= 8) ? t : z);
					num = 0;
					break;
				default:
					num7 = ExprUtility.And((hash), (31));
					num19 = ((num7 >= ExprUtility.Xor((-1461353317), (-1461353341))) ? y : x);
					num = 2;
					break;
				case 0:
					num4 = num5;
					num6 = (((num7 & (1)) == 0) ? num8 : (0f - num8));
					num = 6;
					break;
				case 9:
					{
						return num2 + num3;
					}
					IL_0188:
					num11 = num15;
					num10 = num13;
					num = 10;
					break;
					IL_01b4:
					num3 = num18;
					num2 = num17;
					num = 9;
					break;
				}
			}
		}
	}
}
