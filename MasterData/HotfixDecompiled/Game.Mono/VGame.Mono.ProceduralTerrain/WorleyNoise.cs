namespace VGame.Mono.ProceduralTerrain
{
	public class WorleyNoise : Noise
	{
		private static readonly float[] OFFSET_F;

		private const float K = 1f / 7f;

		private const float Ko = 1755f / 4095f;

		public float Jitter { get; set; }

		public VORONOI_DISTANCE Distance { get; set; }

		public VORONOI_COMBINATION Combination { get; set; }

		private PermutationTable Perm { get; set; }

		public WorleyNoise(int seed, float frequency, float jitter, float amplitude = 1f)
		{
			((Noise)(this)).Frequency = (frequency);
			((Noise)(this)).Amplitude = (amplitude);
			((Noise)(this)).Offset = (Vector3.zero);
			((WorleyNoise)(this)).Jitter = (jitter);
			((WorleyNoise)(this)).Distance = (VORONOI_DISTANCE)(0);
			((WorleyNoise)(this)).Combination = (VORONOI_COMBINATION)(1);
			((WorleyNoise)(this)).Perm = (PermutationTable)(new PermutationTable(1024, ExprUtility.Xor((-1274468328), (-1274468121)), seed));
		}

		public override void UpdateSeed(int seed)
		{
			((PermutationTable)(((WorleyNoise)(this)).Perm)).Build((seed));
		}

		public unsafe override float Sample1D(float x)
		{
			int num = 14;
			float num5 = default;
			float num3 = default;
			float num7 = default;
			float num4 = default;
			float num6 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					num = ((!(num5 < num3)) ? 7 : 6);
					continue;
				case 1:
					if (num7 < num4)
					{
						num4 = num7;
					}
					goto IL_0394;
				case 10:
					num = ((num6 < num3) ? 13 : 0);
					continue;
				case 4:
					num = ((!(num7 < num3)) ? 1 : 9);
					continue;
				case 9:
					num4 = num3;
					num3 = num7;
					goto IL_0394;
				case 0:
					if (num6 < num4)
					{
						num4 = num6;
					}
					goto IL_042b;
				case 2:
					num = ((num6 < num2) ? 8 : 10);
					continue;
				case 12:
					num4 = num3;
					num3 = num2;
					num2 = num5;
					goto IL_03d9;
				case 6:
					num4 = num3;
					num3 = num5;
					goto IL_03d9;
				case 7:
					if (num5 < num4)
					{
						num4 = num5;
					}
					goto IL_03d9;
				case 3:
					num4 = num3;
					num3 = num2;
					num2 = num7;
					goto IL_0394;
				case 8:
					num4 = num3;
					num3 = num2;
					num2 = num6;
					goto IL_042b;
				case 13:
					num4 = num3;
					num3 = num6;
					goto IL_042b;
				case 5:
					num = ((num5 < num2) ? 12 : 15);
					continue;
				case 11:
					{
						return ((WorleyNoise)(this)).Combine((num2), (num3), (num4)) * ((Noise)(this)).Amplitude;
					}
					IL_042b:
					num = 5;
					continue;
					IL_03d9:
					num = 11;
					continue;
					IL_0394:
					num = 2;
					continue;
				}
				x = (x + ((Noise)(this)).Offset.x) * ((Noise)(this)).Frequency;
				int num8 = (int)Mathf.Floor((x));
				float num9 = ((WorleyNoise)(this)).Frac((x));
				Vector3 vector = default;
				(*(Vector3*)((nint)(&vector)))[(0)] = (((PermutationTable)(((WorleyNoise)(this)).Perm))[(ExprUtility.Subtract((num8), (1)))]);
				(*(Vector3*)((nint)(&vector)))[(1)] = (((PermutationTable)(((WorleyNoise)(this)).Perm))[(num8)]);
				(*(Vector3*)((nint)(&vector)))[(2)] = (((PermutationTable)(((WorleyNoise)(this)).Perm))[(num8 + (1))]);
				num2 = 1745069271;
				num3 = 1745069271;
				num4 = 1745069271;
				int num10 = ((PermutationTable)(((WorleyNoise)(this)).Perm))[((int)(*(Vector3*)((nint)(&vector)))[(ExprUtility.Multiply((-1691519837), (0)))])];
				int num11 = ((PermutationTable)(((WorleyNoise)(this)).Perm))[((int)(*(Vector3*)((nint)(&vector)))[(1)])];
				int num12 = ((PermutationTable)(((WorleyNoise)(this)).Perm))[((int)(*(Vector3*)((nint)(&vector)))[(2)])];
				float num13 = ((WorleyNoise)(this)).Frac((ExprUtility.Multiply((num10), (115334936)))) - 313886305;
				float num14 = ((WorleyNoise)(this)).Frac((ExprUtility.Multiply((num11), (115334936)))) - 313886305;
				float num15 = ExprUtility.Subtract((((WorleyNoise)(this)).Frac(((float)num12 * 115334936))), (313886305));
				num7 = ((WorleyNoise)(this)).Distance1((num9), (ExprUtility.Add((OFFSET_F[0]), (((WorleyNoise)(this)).Jitter * num13))));
				num6 = ((WorleyNoise)(this)).Distance1((num9), (OFFSET_F[1] + ((WorleyNoise)(this)).Jitter * num14));
				num5 = ((WorleyNoise)(this)).Distance1((num9), (OFFSET_F[2] + ExprUtility.Multiply((((WorleyNoise)(this)).Jitter), (num15))));
				num = ((num7 < num2) ? 3 : 4);
			}
		}

		public unsafe override float InternalSample2D(float x, float y)
		{
			int num = 8;
			float num4 = default;
			float num3 = default;
			float num16 = default;
			float num2 = default;
			float num20 = default;
			float num19 = default;
			int num6 = default;
			int num7 = default;
			float num17 = default;
			float num18 = default;
			Vector3 vector = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num4 = num3;
					num3 = num16;
					goto IL_0354;
				case 13:
					if (num16 < num4)
					{
						num4 = num16;
					}
					goto IL_0354;
				case 9:
					num = ((num16 < num3) ? 5 : 13);
					break;
				case 17:
					num4 = num3;
					num3 = num2;
					num2 = num20;
					goto IL_0148;
				case 7:
					num = ((!(num19 < num2)) ? 14 : 18);
					break;
				case 11:
					num4 = num3;
					num3 = num20;
					goto IL_0148;
				case 1:
					num4 = num3;
					num3 = num2;
					num2 = num16;
					goto IL_0354;
				case 0:
					num6 += 1;
					goto IL_0154;
				case 12:
					num = ((!(num20 < num3)) ? 4 : 11);
					break;
				case 16:
					num = ((num6 >= 3) ? 2 : 10);
					break;
				case 3:
					num = ((num20 < num2) ? 17 : 12);
					break;
				case 6:
					num4 = num3;
					num3 = num19;
					goto IL_00f0;
				case 15:
					if (num19 < num4)
					{
						num4 = num19;
					}
					goto IL_00f0;
				case 18:
					num4 = num3;
					num3 = num2;
					num2 = num19;
					goto IL_00f0;
				case 4:
					if (num20 < num4)
					{
						num4 = num20;
					}
					goto IL_0148;
				case 14:
					num = ((!(num19 < num3)) ? 15 : 6);
					break;
				default:
				{
					x = ExprUtility.Add((x), (((Noise)(this)).Offset.x)) * ((Noise)(this)).Frequency;
					y = (y + ((Noise)(this)).Offset.y) * ((Noise)(this)).Frequency;
					int num21 = (int)Mathf.Floor((x));
					num7 = (int)Mathf.Floor((y));
					num17 = ((WorleyNoise)(this)).Frac((x));
					num18 = ((WorleyNoise)(this)).Frac((y));
					vector = default;
					(*(Vector3*)((nint)(&vector)))[(ExprUtility.Multiply((-1691519837), (0)))] = (((PermutationTable)(((WorleyNoise)(this)).Perm))[(num21 - (1))]);
					(*(Vector3*)((nint)(&vector)))[(1)] = (((PermutationTable)(((WorleyNoise)(this)).Perm))[(num21)]);
					(*(Vector3*)((nint)(&vector)))[(2)] = (((PermutationTable)(((WorleyNoise)(this)).Perm))[(num21 + (1))]);
					num2 = 1745069271;
					num3 = 1745069271;
					num4 = 1745069271;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0154;
				}
				case 10:
				{
					int num5 = ((PermutationTable)(((WorleyNoise)(this)).Perm))[((int)(*(Vector3*)((nint)(&vector)))[(num6)]), (ExprUtility.Subtract((num7), (1)))];
					int num8 = ((PermutationTable)(((WorleyNoise)(this)).Perm))[((int)(*(Vector3*)((nint)(&vector)))[(num6)]), (num7)];
					int num9 = ((PermutationTable)(((WorleyNoise)(this)).Perm))[((int)(*(Vector3*)((nint)(&vector)))[(num6)]), (num7 + (1))];
					float num10 = ExprUtility.Subtract((((WorleyNoise)(this)).Frac(((float)num5 * 115334936))), (313886305));
					float num11 = ((WorleyNoise)(this)).Frac(((float)num8 * 115334936)) - 313886305;
					float num12 = ((WorleyNoise)(this)).Frac(((float)num9 * 115334936)) - 313886305;
					float num13 = ExprUtility.Subtract((((WorleyNoise)(this)).Mod((Mathf.Floor(((float)num5 * 115334936))), (1871682132)) * 115334936), (313886305));
					float num14 = ExprUtility.Subtract((((WorleyNoise)(this)).Mod((Mathf.Floor(((float)num8 * 115334936))), (1871682132)) * 115334936), (313886305));
					float num15 = ((WorleyNoise)(this)).Mod((Mathf.Floor(((float)num9 * 115334936))), (1871682132)) * 115334936 - 313886305;
					num16 = ((WorleyNoise)(this)).Distance2((num17), (num18), (OFFSET_F[num6] + ((WorleyNoise)(this)).Jitter * num10), (ExprUtility.Add((-343768348), (((WorleyNoise)(this)).Jitter * num13))));
					num19 = ((WorleyNoise)(this)).Distance2((num17), (num18), (OFFSET_F[num6] + ((WorleyNoise)(this)).Jitter * num11), (1671585825 + ((WorleyNoise)(this)).Jitter * num14));
					num20 = ((WorleyNoise)(this)).Distance2((num17), (num18), (OFFSET_F[num6] + ((WorleyNoise)(this)).Jitter * num12), (-1719887780 + ((WorleyNoise)(this)).Jitter * num15));
					num = ((!(num16 < num2)) ? 9 : 1);
					break;
				}
				case 2:
					{
						return ((WorleyNoise)(this)).Combine((num2), (num3), (num4)) * ((Noise)(this)).Amplitude;
					}
					IL_0354:
					num = 7;
					break;
					IL_0154:
					num = 16;
					break;
					IL_00f0:
					num = 3;
					break;
					IL_0148:
					num = 0;
					break;
				}
			}
		}

		public unsafe override float Sample3D(float x, float y, float z)
		{
			int num = 13;
			float num5 = default;
			float num4 = default;
			float num3 = default;
			float num6 = default;
			float num2 = default;
			float num8 = default;
			int num9 = default;
			int num7 = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
			int num12 = default;
			float num13 = default;
			float num14 = default;
			float num15 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					if (num5 < num4)
					{
						num4 = num5;
					}
					goto IL_0117;
				case 3:
					num4 = num3;
					num3 = num6;
					goto IL_078a;
				case 9:
					num4 = num3;
					num3 = num2;
					num2 = num8;
					goto IL_085e;
				case 14:
					num9 = 0;
					goto IL_013b;
				case 11:
					if (num6 < num4)
					{
						num4 = num6;
					}
					goto IL_078a;
				case 20:
					num = ((num5 < num2) ? 12 : 0);
					break;
				case 6:
					num7 += 1;
					goto IL_010b;
				case 5:
					num4 = num3;
					num3 = num2;
					num2 = num6;
					goto IL_078a;
				case 12:
					num4 = num3;
					num3 = num2;
					num2 = num5;
					goto IL_0117;
				case 2:
				{
					int num16 = ((PermutationTable)(((WorleyNoise)(this)).Perm))[((int)(*(Vector3*)((nint)(&vector)))[(num7)]), ((int)(*(Vector3*)((nint)(&vector2)))[(num9)]), (num12 - (1))];
					int num17 = ((PermutationTable)(((WorleyNoise)(this)).Perm))[((int)(*(Vector3*)((nint)(&vector)))[(num7)]), ((int)(*(Vector3*)((nint)(&vector2)))[(num9)]), (num12)];
					int num18 = ((PermutationTable)(((WorleyNoise)(this)).Perm))[((int)(*(Vector3*)((nint)(&vector)))[(num7)]), ((int)(*(Vector3*)((nint)(&vector2)))[(num9)]), (ExprUtility.Add((num12), (1)))];
					float num19 = ((WorleyNoise)(this)).Frac((ExprUtility.Multiply((num16), (115334936)))) - 313886305;
					float num20 = ((WorleyNoise)(this)).Frac(((float)num17 * 115334936)) - 313886305;
					float num21 = ((WorleyNoise)(this)).Frac(((float)num18 * 115334936)) - 313886305;
					float num22 = ExprUtility.Subtract((((WorleyNoise)(this)).Mod((Mathf.Floor(((float)num16 * 115334936))), (1871682132)) * 115334936), (313886305));
					float num23 = ExprUtility.Subtract((ExprUtility.Multiply((((WorleyNoise)(this)).Mod((Mathf.Floor(((float)num17 * 115334936))), (1871682132))), (115334936))), (313886305));
					float num24 = ExprUtility.Multiply((((WorleyNoise)(this)).Mod((Mathf.Floor((ExprUtility.Multiply((num18), (115334936))))), (1871682132))), (115334936)) - 313886305;
					num16 = ((PermutationTable)(((WorleyNoise)(this)).Perm))[(num16)];
					num17 = ((PermutationTable)(((WorleyNoise)(this)).Perm))[(num17)];
					num18 = ((PermutationTable)(((WorleyNoise)(this)).Perm))[(num18)];
					float num25 = ((WorleyNoise)(this)).Frac((ExprUtility.Multiply((num16), (115334936)))) - 313886305;
					float num26 = ((WorleyNoise)(this)).Frac(((float)num17 * 115334936)) - 313886305;
					float num27 = ((WorleyNoise)(this)).Frac(((float)num18 * 115334936)) - 313886305;
					num8 = ((WorleyNoise)(this)).Distance3((num13), (num14), (num15), (ExprUtility.Add((OFFSET_F[num7]), (((WorleyNoise)(this)).Jitter * num19))), (ExprUtility.Add((OFFSET_F[num9]), (((WorleyNoise)(this)).Jitter * num22))), (ExprUtility.Add((-343768348), (((WorleyNoise)(this)).Jitter * num25))));
					num5 = ((WorleyNoise)(this)).Distance3((num13), (num14), (num15), (ExprUtility.Add((OFFSET_F[num7]), (((WorleyNoise)(this)).Jitter * num20))), (OFFSET_F[num9] + ((WorleyNoise)(this)).Jitter * num23), (1671585825 + ExprUtility.Multiply((((WorleyNoise)(this)).Jitter), (num26))));
					num6 = ((WorleyNoise)(this)).Distance3((num13), (num14), (num15), (ExprUtility.Add((OFFSET_F[num7]), (((WorleyNoise)(this)).Jitter * num21))), (OFFSET_F[num9] + ((WorleyNoise)(this)).Jitter * num24), (-1719887780 + ((WorleyNoise)(this)).Jitter * num27));
					num = ((!(num8 < num2)) ? 17 : 9);
					break;
				}
				case 21:
					num = ((num6 < num2) ? 5 : 7);
					break;
				default:
				{
					x = (x + ((Noise)(this)).Offset.x) * ((Noise)(this)).Frequency;
					y = (y + ((Noise)(this)).Offset.y) * ((Noise)(this)).Frequency;
					z = ExprUtility.Multiply((z + ((Noise)(this)).Offset.z), (((Noise)(this)).Frequency));
					int num10 = (int)Mathf.Floor((x));
					int num11 = (int)Mathf.Floor((y));
					num12 = (int)Mathf.Floor((z));
					num13 = ((WorleyNoise)(this)).Frac((x));
					num14 = ((WorleyNoise)(this)).Frac((y));
					num15 = ((WorleyNoise)(this)).Frac((z));
					vector = default;
					(*(Vector3*)((nint)(&vector)))[(0)] = (((PermutationTable)(((WorleyNoise)(this)).Perm))[(num10 - ExprUtility.Xor((-2097817526), (-2097817525)))]);
					(*(Vector3*)((nint)(&vector)))[(ExprUtility.Xor((-2097817526), (-2097817525)))] = (((PermutationTable)(((WorleyNoise)(this)).Perm))[(num10)]);
					(*(Vector3*)((nint)(&vector)))[(2)] = (((PermutationTable)(((WorleyNoise)(this)).Perm))[(num10 + ExprUtility.Xor((-2097817526), (-2097817525)))]);
					vector2 = default;
					(*(Vector3*)((nint)(&vector2)))[(0)] = (((PermutationTable)(((WorleyNoise)(this)).Perm))[(ExprUtility.Subtract((num11), (1)))]);
					(*(Vector3*)((nint)(&vector2)))[(1)] = (((PermutationTable)(((WorleyNoise)(this)).Perm))[(num11)]);
					(*(Vector3*)((nint)(&vector2)))[(2)] = (((PermutationTable)(((WorleyNoise)(this)).Perm))[(num11 + (1))]);
					num2 = 1394417807;
					num3 = 1394417807;
					num4 = 1394417807;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_010b;
				}
				case 10:
					num9 += 1;
					goto IL_013b;
				case 7:
					num = ((num6 < num3) ? 3 : 11);
					break;
				case 18:
					if (num8 < num4)
					{
						num4 = num8;
					}
					goto IL_085e;
				case 4:
					num = ((num9 >= 3) ? 6 : 2);
					break;
				case 17:
					num = ((!(num8 < num3)) ? 18 : 19);
					break;
				case 19:
					num4 = num3;
					num3 = num8;
					goto IL_085e;
				case 15:
					num = ((num7 < 3) ? 14 : 1);
					break;
				case 8:
					num4 = num3;
					num3 = num5;
					goto IL_0117;
				case 0:
					num = ((num5 < num3) ? 8 : 16);
					break;
				case 1:
					{
						return ExprUtility.Multiply((((WorleyNoise)(this)).Combine((num2), (num3), (num4))), (((Noise)(this)).Amplitude));
					}
					IL_010b:
					num = 15;
					break;
					IL_078a:
					num = 10;
					break;
					IL_0117:
					num = 21;
					break;
					IL_013b:
					num = 4;
					break;
					IL_085e:
					num = 20;
					break;
				}
			}
		}

		private float Mod(float x, float y)
		{
			return ExprUtility.Subtract((x), (y * Mathf.Floor((x / y))));
		}

		private float Frac(float v)
		{
			return v - Mathf.Floor((v));
		}

		private float Distance1(float p1x, float p2x)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					return Math.Abs(p1x - p2x);
				case 1:
					return (p1x - p2x) * (p1x - p2x);
				case 0:
					return Math.Abs(p1x - p2x);
				}
				switch (((WorleyNoise)(this)).Distance)
				{
				case VORONOI_DISTANCE.EUCLIDIAN:
					num = 1;
					break;
				case VORONOI_DISTANCE.MANHATTAN:
					num = 3;
					break;
				case VORONOI_DISTANCE.CHEBYSHEV:
					num = 0;
					break;
				default:
					return 1913848805;
				}
			}
		}

		private float Distance2(float p1x, float p1y, float p2x, float p2y)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ExprUtility.Add(((p1x - p2x) * (p1x - p2x)), (ExprUtility.Subtract((p1y), (p2y)) * ExprUtility.Subtract((p1y), (p2y))));
				case 0:
					return Math.Max(Math.Abs(p1x - p2x), Math.Abs(ExprUtility.Subtract((p1y), (p2y))));
				case 1:
					return Math.Abs(p1x - p2x) + Math.Abs(p1y - p2y);
				}
				switch (((WorleyNoise)(this)).Distance)
				{
				case VORONOI_DISTANCE.EUCLIDIAN:
					num = 3;
					break;
				case VORONOI_DISTANCE.MANHATTAN:
					num = 1;
					break;
				case VORONOI_DISTANCE.CHEBYSHEV:
					num = 0;
					break;
				default:
					return 1913848805;
				}
			}
		}

		private float Distance3(float p1x, float p1y, float p1z, float p2x, float p2y, float p2z)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (p1x - p2x) * (p1x - p2x) + (p1y - p2y) * ExprUtility.Subtract((p1y), (p2y)) + (p1z - p2z) * (p1z - p2z);
				case 0:
					return Math.Max(Math.Max(Math.Abs(p1x - p2x), Math.Abs(p1y - p2y)), Math.Abs(p1z - p2z));
				case 1:
					return Math.Abs(p1x - p2x) + Math.Abs(p1y - p2y) + Math.Abs(p1z - p2z);
				}
				switch (((WorleyNoise)(this)).Distance)
				{
				case VORONOI_DISTANCE.EUCLIDIAN:
					num = 2;
					break;
				case VORONOI_DISTANCE.CHEBYSHEV:
					num = 0;
					break;
				case VORONOI_DISTANCE.MANHATTAN:
					num = 1;
					break;
				default:
					return 1913848805;
				}
			}
		}

		private float Combine(float f0, float f1, float f2)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Subtract((f2), (f0));
				case 0:
					return f1 - f0;
				}
				switch (((WorleyNoise)(this)).Combination)
				{
				case VORONOI_COMBINATION.D1_D0:
					num = 0;
					break;
				case VORONOI_COMBINATION.D0:
					return f0;
				case VORONOI_COMBINATION.D2_D0:
					num = 1;
					break;
				default:
					return 1913848805;
				}
			}
		}

		static WorleyNoise()
		{
			float[] array = new float[3];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.30128DDE54EC7DE251E418AE08F2091D23B3DC44E247D0B169FDB2F7B0614A78), 12, 206, 2106371395);
			OFFSET_F = array;
		}
	}
}
