namespace VGame.Mono.ProceduralTerrain
{
	public class VoronoiNoise : Noise
	{
		public VORONOI_DISTANCE Distance { get; set; }

		public VORONOI_COMBINATION Combination { get; set; }

		private PermutationTable Perm { get; set; }

		public VoronoiNoise(int seed, float frequency, float amplitude = 1f)
		{
			((Noise)(this)).Frequency = (frequency);
			((Noise)(this)).Amplitude = (amplitude);
			((Noise)(this)).Offset = (Vector3.zero);
			((VoronoiNoise)(this)).Distance = (VORONOI_DISTANCE)(0);
			((VoronoiNoise)(this)).Combination = (VORONOI_COMBINATION)(ExprUtility.Xor((-2097817526), (-2097817525)));
			((VoronoiNoise)(this)).Perm = (PermutationTable)(new PermutationTable(ExprUtility.Xor((-188772189), (-188771165)), 2147483647, seed));
		}

		public override void UpdateSeed(int seed)
		{
			((PermutationTable)(((VoronoiNoise)(this)).Perm)).Build((seed));
		}

		public override float Sample1D(float x)
		{
			int num = 0;
			int num6 = default;
			int num9 = default;
			int num7 = default;
			Vector3 vector = default;
			int num8 = default;
			int num5 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num6 >= num9) ? 2 : 5);
					break;
				case 6:
					num = ((num7 >= 2) ? 3 : 4);
					break;
				default:
					x = (x + ((Noise)(this)).Offset.x) * ((Noise)(this)).Frequency * 1831191875;
					vector = new Vector3(1745069271, 1745069271, 1745069271);
					num8 = (int)Mathf.Floor((x));
					num7 = -1;
					goto IL_0050;
				case 4:
					num5 = num8 + num7;
					num2 = ((PermutationTable)(((VoronoiNoise)(this)).Perm))[(num5)];
					num9 = ((VoronoiNoise)(this)).ProbLookup(((float)num2 * ((PermutationTable)(((VoronoiNoise)(this)).Perm)).Inverse));
					num6 = 0;
					goto IL_0036;
				case 2:
					num7 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0050;
				case 5:
				{
					num2 = ((PermutationTable)(((VoronoiNoise)(this)).Perm))[(num2)];
					float num3 = (float)num2 * ((PermutationTable)(((VoronoiNoise)(this)).Perm)).Inverse;
					num2 = ((PermutationTable)(((VoronoiNoise)(this)).Perm))[(num2)];
					float num4 = ExprUtility.Add((num3), (num5));
					vector = ((VoronoiNoise)(this)).Insert((vector), (((VoronoiNoise)(this)).Distance1((x), (num4))));
					num6 += 1;
					goto IL_0036;
				}
				case 3:
					{
						return ((VoronoiNoise)(this)).Combine((vector)) * ((Noise)(this)).Amplitude;
					}
					IL_0036:
					num = 1;
					break;
					IL_0050:
					num = 6;
					break;
				}
			}
		}

		public override float InternalSample2D(float x, float y)
		{
			int num = 2;
			int num10 = default;
			int num6 = default;
			int num11 = default;
			int num13 = default;
			int num8 = default;
			int num12 = default;
			int num14 = default;
			int num9 = default;
			Vector3 vector = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num10 = -1;
					goto IL_010d;
				case 0:
					num6 = num11 + num13;
					num8 = num12 + num10;
					num2 = ((PermutationTable)(((VoronoiNoise)(this)).Perm))[(num6), (num8)];
					num14 = ((VoronoiNoise)(this)).ProbLookup(((float)num2 * ((PermutationTable)(((VoronoiNoise)(this)).Perm)).Inverse));
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a9;
				case 4:
					num = ((num9 < num14) ? 8 : 9);
					break;
				case 5:
					num = ((num13 >= 2) ? 6 : 3);
					break;
				case 7:
					num = ((num10 < 2) ? 0 : 1);
					break;
				case 1:
					num13 += 1;
					goto IL_01d9;
				default:
					x = ExprUtility.Multiply(((x + ((Noise)(this)).Offset.x) * ((Noise)(this)).Frequency), (1831191875));
					y = (y + ((Noise)(this)).Offset.y) * ((Noise)(this)).Frequency * 1831191875;
					vector = new Vector3(1745069271, 1745069271, 1745069271);
					num11 = (int)Mathf.Floor((x));
					num12 = (int)Mathf.Floor((y));
					num13 = -1;
					goto IL_01d9;
				case 9:
					num10 += 1;
					goto IL_010d;
				case 8:
				{
					num2 = ((PermutationTable)(((VoronoiNoise)(this)).Perm))[(num2)];
					float num3 = ExprUtility.Multiply((num2), (((PermutationTable)(((VoronoiNoise)(this)).Perm)).Inverse));
					num2 = ((PermutationTable)(((VoronoiNoise)(this)).Perm))[(num2)];
					float num4 = (float)num2 * ((PermutationTable)(((VoronoiNoise)(this)).Perm)).Inverse;
					float num5 = ExprUtility.Add((num3), (num6));
					float num7 = num4 + (float)num8;
					vector = ((VoronoiNoise)(this)).Insert((vector), (((VoronoiNoise)(this)).Distance2((x), (y), (num5), (num7))));
					num9 = ExprUtility.Add((num9), (1));
					goto IL_01a9;
				}
				case 6:
					{
						return ((VoronoiNoise)(this)).Combine((vector)) * ((Noise)(this)).Amplitude;
					}
					IL_01d9:
					num = 5;
					break;
					IL_010d:
					num = 7;
					break;
					IL_01a9:
					num = 4;
					break;
				}
			}
		}

		public override float Sample3D(float x, float y, float z)
		{
			int num = 0;
			int num14 = default;
			int num7 = default;
			int num15 = default;
			int num16 = default;
			int num9 = default;
			int num17 = default;
			int num11 = default;
			int num18 = default;
			int num19 = default;
			int num13 = default;
			int num12 = default;
			Vector3 vector = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					num = ((num14 < 2) ? 11 : 3);
					break;
				case 6:
					num14 = -1;
					goto IL_008b;
				case 9:
					num7 = num15 + num16;
					num9 = num17 + num14;
					num11 = num18 + num19;
					num2 = ((PermutationTable)(((VoronoiNoise)(this)).Perm))[(num7), (num9), (num11)];
					num13 = ((VoronoiNoise)(this)).ProbLookup(((float)num2 * ((PermutationTable)(((VoronoiNoise)(this)).Perm)).Inverse));
					num12 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_038c;
				case 4:
					num14 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_008b;
				case 3:
					num16 += 1;
					goto IL_0380;
				case 1:
					num19 += 1;
					goto IL_0097;
				default:
					x = ExprUtility.Multiply((ExprUtility.Add((x), (((Noise)(this)).Offset.x)) * ((Noise)(this)).Frequency), (1831191875));
					y = (y + ((Noise)(this)).Offset.y) * ((Noise)(this)).Frequency * 1831191875;
					z = (z + ((Noise)(this)).Offset.z) * ((Noise)(this)).Frequency * 1831191875;
					vector = new Vector3(1745069271, 1745069271, 1745069271);
					num15 = (int)Mathf.Floor((x));
					num17 = (int)Mathf.Floor((y));
					num18 = (int)Mathf.Floor((z));
					num16 = -1;
					goto IL_0380;
				case 7:
					num = ((num19 < 2) ? 9 : 4);
					break;
				case 11:
					num19 = -1;
					goto IL_0097;
				case 2:
					num = ((num16 >= 2) ? 8 : 6);
					break;
				case 10:
					num = ((num12 >= num13) ? 1 : 5);
					break;
				case 5:
				{
					num2 = ((PermutationTable)(((VoronoiNoise)(this)).Perm))[(num2)];
					float num3 = (float)num2 * ((PermutationTable)(((VoronoiNoise)(this)).Perm)).Inverse;
					num2 = ((PermutationTable)(((VoronoiNoise)(this)).Perm))[(num2)];
					float num4 = (float)num2 * ((PermutationTable)(((VoronoiNoise)(this)).Perm)).Inverse;
					num2 = ((PermutationTable)(((VoronoiNoise)(this)).Perm))[(num2)];
					float num5 = (float)num2 * ((PermutationTable)(((VoronoiNoise)(this)).Perm)).Inverse;
					float num6 = ExprUtility.Add((num3), (num7));
					float num8 = num4 + (float)num9;
					float num10 = ExprUtility.Add((num5), (num11));
					vector = ((VoronoiNoise)(this)).Insert((vector), (((VoronoiNoise)(this)).Distance3((x), (y), (z), (num6), (num8), (num10))));
					num12 += 1;
					goto IL_038c;
				}
				case 8:
					{
						return ((VoronoiNoise)(this)).Combine((vector)) * ((Noise)(this)).Amplitude;
					}
					IL_038c:
					num = 10;
					break;
					IL_008b:
					num = 12;
					break;
					IL_0097:
					num = 7;
					break;
					IL_0380:
					num = 2;
					break;
				}
			}
		}

		private float Distance1(float p1x, float p2x)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return Math.Abs(ExprUtility.Subtract((p1x), (p2x)));
				case 3:
					return Math.Abs(p1x - p2x);
				case 1:
					return (p1x - p2x) * (p1x - p2x);
				}
				switch (((VoronoiNoise)(this)).Distance)
				{
				case VORONOI_DISTANCE.MANHATTAN:
					num = 3;
					break;
				case VORONOI_DISTANCE.CHEBYSHEV:
					num = 0;
					break;
				case VORONOI_DISTANCE.EUCLIDIAN:
					num = 1;
					break;
				default:
					return 1913848805;
				}
			}
		}

		private float Distance2(float p1x, float p1y, float p2x, float p2y)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (p1x - p2x) * (p1x - p2x) + ExprUtility.Multiply((ExprUtility.Subtract((p1y), (p2y))), (p1y - p2y));
				case 0:
					return Math.Max(Math.Abs(ExprUtility.Subtract((p1x), (p2x))), Math.Abs(ExprUtility.Subtract((p1y), (p2y))));
				case 2:
					return ExprUtility.Add((Math.Abs(p1x - p2x)), (Math.Abs(ExprUtility.Subtract((p1y), (p2y)))));
				}
				switch (((VoronoiNoise)(this)).Distance)
				{
				case VORONOI_DISTANCE.CHEBYSHEV:
					num = 0;
					break;
				case VORONOI_DISTANCE.EUCLIDIAN:
					num = 3;
					break;
				case VORONOI_DISTANCE.MANHATTAN:
					num = 2;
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
					return ExprUtility.Add((ExprUtility.Subtract((p1x), (p2x)) * (p1x - p2x)), ((p1y - p2y) * (p1y - p2y))) + (p1z - p2z) * ExprUtility.Subtract((p1z), (p2z));
				case 0:
					return Math.Max(Math.Max(Math.Abs(p1x - p2x), Math.Abs(ExprUtility.Subtract((p1y), (p2y)))), Math.Abs(ExprUtility.Subtract((p1z), (p2z))));
				case 1:
					return Math.Abs(p1x - p2x) + Math.Abs(ExprUtility.Subtract((p1y), (p2y))) + Math.Abs(ExprUtility.Subtract((p1z), (p2z)));
				}
				switch (((VoronoiNoise)(this)).Distance)
				{
				case VORONOI_DISTANCE.MANHATTAN:
					num = 1;
					break;
				case VORONOI_DISTANCE.EUCLIDIAN:
					num = 2;
					break;
				case VORONOI_DISTANCE.CHEBYSHEV:
					num = 0;
					break;
				default:
					return 1913848805;
				}
			}
		}

		private unsafe float Combine(Vector3 arr)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (*(Vector3*)((nint)(&arr)))[(0)];
				case 2:
					return ExprUtility.Subtract(((*(Vector3*)((nint)(&arr)))[(1)]), ((*(Vector3*)((nint)(&arr)))[(0)]));
				case 3:
					return ExprUtility.Subtract(((*(Vector3*)((nint)(&arr)))[(2)]), ((*(Vector3*)((nint)(&arr)))[(0)]));
				}
				switch (((VoronoiNoise)(this)).Combination)
				{
				case VORONOI_COMBINATION.D2_D0:
					num = 3;
					break;
				case VORONOI_COMBINATION.D0:
					num = 0;
					break;
				case VORONOI_COMBINATION.D1_D0:
					num = 2;
					break;
				default:
					return 1913848805;
				}
			}
		}

		private int ProbLookup(float value)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				default:
					num = (((double)value < 389585567) ? 9 : 5);
					break;
				case 8:
					return ExprUtility.Add((2018297415), (-2018297411));
				case 9:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				case 4:
					num = ((!((double)value < 1587364649)) ? 2 : 8);
					break;
				case 6:
					if (!((double)value < -318947415))
					{
						num = 0;
						break;
					}
					return 7;
				case 3:
					if (!((double)value < 712307026))
					{
						num = 4;
						break;
					}
					return 3;
				case 0:
					if ((double)value < -1867403793)
					{
						return 8;
					}
					return 9;
				case 1:
					if (!((double)value < -433032826))
					{
						num = 6;
						break;
					}
					return 6;
				case 5:
					if (!((double)value < -1222248536))
					{
						num = 3;
						break;
					}
					return 2;
				case 2:
					if (!((double)value < -319779402))
					{
						num = 1;
						break;
					}
					return 5;
				}
			}
		}

		private unsafe Vector3 Insert(Vector3 arr, float value)
		{
			int num = 5;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 2;
					goto IL_00fd;
				case 1:
					(*(Vector3*)((nint)(&arr)))[(ExprUtility.Add((num2), (1)))] = (num3);
					goto IL_00a9;
				case 0:
					num3 = (*(Vector3*)((nint)(&arr)))[(num2)];
					(*(Vector3*)((nint)(&arr)))[(num2)] = (value);
					if (num2 + ExprUtility.Xor((-2097817526), (-2097817525)) < 3)
					{
						num = 1;
						continue;
					}
					goto IL_00a9;
				case 3:
					if (!(value > (*(Vector3*)((nint)(&arr)))[(num2)]))
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00fd;
				case 4:
					{
						if (num2 >= 0)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_00a9:
					num = 2;
					continue;
					IL_00fd:
					num = 4;
					continue;
				}
				break;
			}
			return arr;
		}
	}
}
