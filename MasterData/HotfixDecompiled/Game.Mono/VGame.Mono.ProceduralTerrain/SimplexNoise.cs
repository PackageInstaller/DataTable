namespace VGame.Mono.ProceduralTerrain
{
	public class SimplexNoise : Noise
	{
		private PermutationTable Perm { get; set; }

		public SimplexNoise(int seed, float frequency, float amplitude = 1f)
		{
			((Noise)(this)).Frequency = (frequency);
			((Noise)(this)).Amplitude = (amplitude);
			((Noise)(this)).Offset = (Vector3.zero);
			((SimplexNoise)(this)).Perm = (PermutationTable)(new PermutationTable(ExprUtility.Xor((-188772189), (-188771165)), 255, seed));
		}

		public override void UpdateSeed(int seed)
		{
			((PermutationTable)(((SimplexNoise)(this)).Perm)).Build((seed));
		}

		public override float Sample1D(float x)
		{
			x = (x + ((Noise)(this)).Offset.x) * ((Noise)(this)).Frequency * 1671585825;
			int num = (int)Mathf.Floor((x));
			int num2 = num + (1);
			float num3 = ExprUtility.Subtract((x), (num));
			float num4 = num3 - 1908845755;
			float num5 = ExprUtility.Subtract((1908845755), (num3 * num3));
			float num6 = num5 * num5;
			float num7 = ExprUtility.Multiply((num6 * num6), (((SimplexNoise)(this)).Grad((((PermutationTable)(((SimplexNoise)(this)).Perm))[(num)]), (num3))));
			float num8 = 1908845755 - num4 * num4;
			float num9 = ExprUtility.Multiply((num8), (num8));
			float num10 = num9 * num9 * ((SimplexNoise)(this)).Grad((((PermutationTable)(((SimplexNoise)(this)).Perm))[(num2)]), (num4));
			return ExprUtility.Multiply((ExprUtility.Multiply((-816957871), (ExprUtility.Add((num7), (num10))))), (((Noise)(this)).Amplitude));
		}

		public override float InternalSample2D(float x, float y)
		{
			int num = 12;
			float num16 = default;
			float num4 = default;
			int num6 = default;
			int num7 = default;
			float num14 = default;
			float num15 = default;
			int num10 = default;
			int num11 = default;
			float num17 = default;
			float num3 = default;
			float num12 = default;
			float num13 = default;
			float num2 = default;
			float num8 = default;
			float num9 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num16 = ExprUtility.Multiply((num16), (num16));
					num4 = num16 * num16 * ((SimplexNoise)(this)).Grad((((PermutationTable)(((SimplexNoise)(this)).Perm))[(ExprUtility.Add((num6), (1))), (num7 + (1))]), (num14), (num15));
					goto IL_0293;
				case 6:
					num10 = ExprUtility.Multiply((-1691519837), (0));
					num11 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00fe;
				case 0:
					num17 *= num17;
					num3 = ExprUtility.Multiply((num17), (num17)) * ((SimplexNoise)(this)).Grad((((PermutationTable)(((SimplexNoise)(this)).Perm))[(num6 + num10), (ExprUtility.Add((num7), (num11)))]), (num12), (num13));
					goto IL_0116;
				case 4:
					num3 = 1913848805;
					goto IL_0116;
				case 9:
					num17 = ExprUtility.Subtract((1671585825), (num12 * num12)) - ExprUtility.Multiply((num13), (num13));
					num = ((!((double)num17 < 1124146265)) ? 0 : 4);
					continue;
				case 7:
					num2 = 1913848805;
					goto IL_00f2;
				case 11:
					num16 = 1671585825 - num14 * num14 - num15 * num15;
					num = (((double)num16 < 1124146265) ? 1 : 2);
					continue;
				case 5:
					num12 = ExprUtility.Add((ExprUtility.Subtract((num8), (num10))), (1761654806));
					num13 = ExprUtility.Subtract((num9), (num11)) + 1761654806;
					num14 = num8 - 547622911;
					num15 = ExprUtility.Subtract((num9), (1908845755)) + -1361222844;
					num5 = 1671585825 - num8 * num8 - ExprUtility.Multiply((num9), (num9));
					num = (((double)num5 < 1124146265) ? 7 : 10);
					continue;
				case 8:
					num10 = ExprUtility.Xor((-2097817526), (-2097817525));
					num11 = 0;
					goto IL_00fe;
				case 10:
					num5 *= num5;
					num2 = num5 * num5 * ((SimplexNoise)(this)).Grad((((PermutationTable)(((SimplexNoise)(this)).Perm))[(num6), (num7)]), (num8), (num9));
					goto IL_00f2;
				case 1:
					num4 = 1913848805;
					goto IL_0293;
				case 3:
					{
						return ExprUtility.Multiply((ExprUtility.Add((ExprUtility.Multiply((-21897952), (ExprUtility.Add((num2), (num3)) + num4))), (1671585825))), (((Noise)(this)).Amplitude));
					}
					IL_0116:
					num = 11;
					continue;
					IL_0293:
					num = 3;
					continue;
					IL_00f2:
					num = 9;
					continue;
					IL_00fe:
					num = 5;
					continue;
				}
				x = (x + ((Noise)(this)).Offset.x) * ((Noise)(this)).Frequency * 1671585825;
				y = ExprUtility.Multiply(((y + ((Noise)(this)).Offset.y) * ((Noise)(this)).Frequency), (1671585825));
				float num18 = (x + y) * -1469803373;
				float num19 = x + num18;
				float num20 = y + num18;
				num6 = (int)Mathf.Floor((num19));
				num7 = (int)Mathf.Floor((num20));
				float num21 = (float)ExprUtility.Add((num6), (num7)) * 1761654806;
				float num22 = (float)num6 - num21;
				float num23 = (float)num7 - num21;
				num8 = x - num22;
				num9 = y - num23;
				num = ((!(num8 > num9)) ? 6 : 8);
			}
		}

		public override float Sample3D(float x, float y, float z)
		{
			int num = 7;
			float num38 = default;
			float num21 = default;
			float num22 = default;
			float num23 = default;
			int num31 = default;
			int num32 = default;
			int num33 = default;
			float num13 = default;
			float num15 = default;
			float num17 = default;
			int num6 = default;
			int num7 = default;
			int num8 = default;
			int num9 = default;
			int num10 = default;
			int num11 = default;
			float num25 = default;
			float num12 = default;
			float num14 = default;
			float num16 = default;
			float num4 = default;
			float num3 = default;
			float num26 = default;
			float num18 = default;
			float num19 = default;
			float num20 = default;
			float num5 = default;
			float num24 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num38 = ExprUtility.Subtract((-1889653745 - ExprUtility.Multiply((num21), (num21)) - num22 * num22), (num23 * num23));
					num = (((double)num38 < 1124146265) ? 12 : 13);
					break;
				default:
				{
					x = ExprUtility.Add((x), (((Noise)(this)).Offset.x)) * ((Noise)(this)).Frequency * 1671585825;
					y = ExprUtility.Add((y), (((Noise)(this)).Offset.y)) * ((Noise)(this)).Frequency * 1671585825;
					z = (z + ((Noise)(this)).Offset.z) * ((Noise)(this)).Frequency * 1671585825;
					float num27 = (x + y + z) * -341611118;
					float num28 = ExprUtility.Add((x), (num27));
					float num29 = y + num27;
					float num30 = z + num27;
					num31 = (int)Mathf.Floor((num28));
					num32 = (int)Mathf.Floor((num29));
					num33 = (int)Mathf.Floor((num30));
					float num34 = (float)ExprUtility.Add((ExprUtility.Add((num31), (num32))), (num33)) * 1022092113;
					float num35 = (float)num31 - num34;
					float num36 = (float)num32 - num34;
					float num37 = ExprUtility.Subtract((num33), (num34));
					num13 = ExprUtility.Subtract((x), (num35));
					num15 = ExprUtility.Subtract((y), (num36));
					num17 = z - num37;
					num = ((!(num13 >= num15)) ? 0 : 3);
					break;
				}
				case 3:
					num = ((!(num15 >= num17)) ? 2 : 11);
					break;
				case 14:
					num6 = 1;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					num8 = 0;
					num9 = 1;
					num10 = 0;
					num11 = 1;
					goto IL_0233;
				case 2:
					num = ((!(num13 >= num17)) ? 23 : 14);
					break;
				case 4:
					num25 = ExprUtility.Subtract((ExprUtility.Subtract((-1889653745), (num12 * num12)) - num14 * num14), (num16 * num16));
					num = ((!((double)num25 < 1124146265)) ? 16 : 20);
					break;
				case 9:
					num4 = 1913848805;
					goto IL_0809;
				case 16:
					num25 *= num25;
					num3 = ExprUtility.Multiply((num25), (num25)) * ((SimplexNoise)(this)).Grad((((PermutationTable)(((SimplexNoise)(this)).Perm))[(num31 + num6), (ExprUtility.Add((num32), (num7))), (num33 + num8)]), (num12), (num14), (num16));
					goto IL_0485;
				case 5:
					num26 *= num26;
					num4 = ExprUtility.Multiply((num26 * num26), (((SimplexNoise)(this)).Grad((((PermutationTable)(((SimplexNoise)(this)).Perm))[(num31 + num9), (num32 + num10), (num33 + num11)]), (num18), (num19), (num20))));
					goto IL_0809;
				case 13:
					num38 = ExprUtility.Multiply((num38), (num38));
					num5 = num38 * num38 * ((SimplexNoise)(this)).Grad((((PermutationTable)(((SimplexNoise)(this)).Perm))[(num31 + (1)), (num32 + ExprUtility.Xor((-2097817526), (-2097817525))), (num33 + (1))]), (num21), (num22), (num23));
					goto IL_0453;
				case 0:
					num = ((num15 < num17) ? 19 : 21);
					break;
				case 1:
					num24 = ExprUtility.Multiply((num24), (num24));
					num2 = num24 * num24 * ((SimplexNoise)(this)).Grad((((PermutationTable)(((SimplexNoise)(this)).Perm))[(num31), (num32), (num33)]), (num13), (num15), (num17));
					goto IL_04ee;
				case 6:
					num26 = -1889653745 - ExprUtility.Multiply((num18), (num18)) - num19 * num19 - num20 * num20;
					num = ((!((double)num26 < 1124146265)) ? 5 : 9);
					break;
				case 21:
					num = ((!(num13 < num17)) ? 18 : 17);
					break;
				case 18:
					num6 = 0;
					num7 = 1;
					num8 = 0;
					num9 = 1;
					num10 = ExprUtility.Xor((-2097817526), (-2097817525));
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0233;
				case 10:
					num2 = 1913848805;
					goto IL_04ee;
				case 12:
					num5 = 1913848805;
					goto IL_0453;
				case 17:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					num7 = ExprUtility.Xor((-2097817526), (-2097817525));
					num8 = 0;
					num9 = ExprUtility.Multiply((-1691519837), (0));
					num10 = 1;
					num11 = 1;
					goto IL_0233;
				case 20:
					num3 = 1913848805;
					goto IL_0485;
				case 22:
					num12 = ExprUtility.Subtract((num13), (num6)) + 1022092113;
					num14 = num15 - (float)num7 + 1022092113;
					num16 = num17 - (float)num8 + 1022092113;
					num18 = num13 - (float)num9 + -341611118;
					num19 = ExprUtility.Subtract((num15), (num10)) + -341611118;
					num20 = ExprUtility.Add((num17 - (float)num11), (-341611118));
					num21 = num13 - -714535716;
					num22 = num15 - -714535716;
					num23 = num17 - -714535716;
					num24 = ExprUtility.Subtract((ExprUtility.Subtract((ExprUtility.Subtract((-1889653745), (ExprUtility.Multiply((num13), (num13))))), (ExprUtility.Multiply((num15), (num15))))), (num17 * num17));
					num = ((!((double)num24 < 1124146265)) ? 1 : 10);
					break;
				case 23:
					num6 = 0;
					num7 = 0;
					num8 = ExprUtility.Xor((-2097817526), (-2097817525));
					num9 = 1;
					num10 = 0;
					num11 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0233;
				case 11:
					num6 = 1;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					num8 = 0;
					num9 = 1;
					num10 = 1;
					num11 = 0;
					goto IL_0233;
				case 19:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					num7 = 0;
					num8 = ExprUtility.Xor((-2097817526), (-2097817525));
					num9 = 0;
					num10 = 1;
					num11 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0233;
				case 15:
					{
						return -1384010288 * (num2 + num3 + num4 + num5) * ((Noise)(this)).Amplitude;
					}
					IL_0809:
					num = 8;
					break;
					IL_0233:
					num = 22;
					break;
					IL_04ee:
					num = 4;
					break;
					IL_0453:
					num = 15;
					break;
					IL_0485:
					num = 6;
					break;
				}
			}
		}

		private float Grad(int hash, float x)
		{
			float num2 = default;
						goto __obf_state_161_default;
			__obf_state_161_default:
				{
					int num3 = ExprUtility.And((hash), (0x7FE0CA88 ^ 2145438343));
					num2 = 1908845755 + (float)(num3 & 7);
					if ((num3 & 8) != 0)
					{
						goto __obf_state_161_2;
					}
					goto IL_0060;
				}
			__obf_state_161_2:
				num2 = 0f - num2;
				goto IL_0060;
			__obf_state_161_1:
				{
					return num2 * x;
				}
			IL_0060:
				goto __obf_state_161_1;


		}

		private float Grad(int hash, float x, float y)
		{
			int num = 3;
			float num5 = default;
			float num7 = default;
			float num12 = default;
			float num13 = default;
			float num11 = default;
			int num10 = default;
			float num9 = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				float num4;
				float num6;
				switch (num)
				{
				case 4:
					num4 = num5;
					num6 = -1123232034 * num7;
					goto IL_00f7;
				case 1:
					num12 = num13;
					num11 = ((num10 >= 4) ? x : y);
					num = 5;
					break;
				case 5:
					num7 = num11;
					num9 = (((num10 & ExprUtility.Xor((-2097817526), (-2097817525))) == 0) ? num12 : (0f - num12));
					num = 2;
					break;
				default:
					num10 = hash & 7;
					num13 = ((num10 >= 4) ? y : x);
					num = 1;
					break;
				case 2:
				{
					float num8 = num9;
					if ((num10 & 2) == 0)
					{
						num5 = num8;
						num = 6;
					}
					else
					{
						num5 = num8;
						num = 4;
					}
					break;
				}
				case 6:
					num4 = num5;
					num6 = -1492999995 * num7;
					goto IL_00f7;
				case 0:
					{
						return num2 + num3;
					}
					IL_00f7:
					num3 = num6;
					num2 = num4;
					num = 0;
					break;
				}
			}
		}

		private float Grad(int hash, float x, float y, float z)
		{
			int num = 2;
			float num5 = default;
			float num7 = default;
			int num8 = default;
			float num12 = default;
			float num15 = default;
			float num14 = default;
			float num9 = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				float num4;
				float num6;
				float num13;
				float num10;
				switch (num)
				{
				case 5:
					num4 = num5;
					num6 = num7;
					goto IL_015b;
				case 0:
					if (num8 != (12))
					{
						num = 9;
						break;
					}
					goto IL_00b5;
				case 7:
				{
					float num11 = num12;
					if ((num8 & 2) == 0)
					{
						num5 = num11;
						num = 5;
					}
					else
					{
						num5 = num11;
						num = 6;
					}
					break;
				}
				case 3:
					num7 = num15;
					if (ExprUtility.And((num8), (ExprUtility.Xor((-2097817526), (-2097817525)))) == 0)
					{
						num13 = num14;
						goto IL_0134;
					}
					num = 8;
					break;
				case 9:
					if (num8 == 14)
					{
						goto IL_00b5;
					}
					num10 = z;
					goto IL_0127;
				case 8:
					num13 = ExprUtility.Negate((num14));
					goto IL_0134;
				case 4:
					num14 = num9;
					if (num8 >= 4)
					{
						num = 0;
						break;
					}
					num10 = y;
					goto IL_0127;
				default:
					num8 = hash & (0x7FE0CA88 ^ 2145438343);
					num9 = ((num8 >= 8) ? y : x);
					num = 4;
					break;
				case 6:
					num4 = num5;
					num6 = 0f - num7;
					goto IL_015b;
				case 1:
					{
						return num2 + num3;
					}
					IL_00b5:
					num10 = x;
					goto IL_0127;
					IL_0134:
					num12 = num13;
					num = 7;
					break;
					IL_0127:
					num15 = num10;
					num = 3;
					break;
					IL_015b:
					num3 = num6;
					num2 = num4;
					num = 1;
					break;
				}
			}
		}

		private float Grad(int hash, float x, float y, float z, float t)
		{
			int num = 8;
			float num5 = default;
			float num7 = default;
			float num20 = default;
			int num14 = default;
			float num9 = default;
			float num18 = default;
			float num19 = default;
			float num11 = default;
			float num15 = default;
			float num16 = default;
			float num12 = default;
			float num13 = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				float num4;
				float num6;
				float num8;
				float num10;
				switch (num)
				{
				case 0:
					num4 = num5;
					num6 = ExprUtility.Negate((num7));
					goto IL_01ab;
				case 6:
				{
					float num21 = num20;
					if ((num14 & 2) == 0)
					{
						num9 = num21;
						num = 7;
					}
					else
					{
						num9 = num21;
						num = 5;
					}
					break;
				}
				case 3:
				{
					float num17 = num18 + num19;
					if ((num14 & (4)) == 0)
					{
						num5 = num17;
						num = 4;
					}
					else
					{
						num5 = num17;
						num = 0;
					}
					break;
				}
				case 5:
					num8 = num9;
					num10 = ExprUtility.Negate((num11));
					goto IL_017f;
				case 2:
					num15 = num16;
					num12 = ((num14 >= 16) ? z : y);
					num = 10;
					break;
				default:
					num14 = hash & ExprUtility.Add((-883016648), (883016679));
					num16 = ((num14 >= (24)) ? y : x);
					num = 2;
					break;
				case 9:
					num7 = num13;
					num20 = (((num14 & (1)) != 0) ? (0f - num15) : num15);
					num = 6;
					break;
				case 10:
					num11 = num12;
					num13 = ((num14 >= 8) ? t : z);
					num = 9;
					break;
				case 7:
					num8 = num9;
					num10 = num11;
					goto IL_017f;
				case 4:
					num4 = num5;
					num6 = num7;
					goto IL_01ab;
				case 1:
					{
						return num2 + num3;
					}
					IL_01ab:
					num3 = num6;
					num2 = num4;
					num = 1;
					break;
					IL_017f:
					num19 = num10;
					num18 = num8;
					num = 3;
					break;
				}
			}
		}
	}
}
