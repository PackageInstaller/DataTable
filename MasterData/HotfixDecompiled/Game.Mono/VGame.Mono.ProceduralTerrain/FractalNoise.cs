namespace VGame.Mono.ProceduralTerrain
{
	public class FractalNoise : INoise
	{
		public int Octaves { get; set; }

		public float Frequency { get; set; }

		public float Amplitude { get; set; }

		public Vector3 Offset { get; set; }

		public float Lacunarity { get; set; }

		public float Gain { get; set; }

		public INoise[] Noises { get; set; }

		public float[] Amplitudes { get; set; }

		public float[] Frequencies { get; set; }

		public FractalNoise(INoise noise, int octaves, float frequency, float amplitude = 1f, float lacunarity = 2f, float gain = 0.5f)
		{
			((FractalNoise)(this)).Octaves = (octaves);
			((FractalNoise)(this)).Frequency = (frequency);
			((FractalNoise)(this)).Amplitude = (amplitude);
			((FractalNoise)(this)).Offset = (Vector3.zero);
			((FractalNoise)(this)).Lacunarity = (lacunarity);
			((FractalNoise)(this)).Gain = (gain);
			INoise[] array = new INoise[1];
			array[0] = noise;
			((FractalNoise)(this)).UpdateTable((array));
		}

		public FractalNoise(INoise[] noises, int octaves, float frequency, float amplitude = 1f, float lacunarity = 2f, float gain = 0.5f)
		{
			((FractalNoise)(this)).Octaves = (octaves);
			((FractalNoise)(this)).Frequency = (frequency);
			((FractalNoise)(this)).Amplitude = (amplitude);
			((FractalNoise)(this)).Offset = (Vector3.zero);
			((FractalNoise)(this)).Lacunarity = (lacunarity);
			((FractalNoise)(this)).Gain = (gain);
			((FractalNoise)(this)).UpdateTable((noises));
		}

		public virtual void UpdateTable()
		{
			((FractalNoise)(this)).UpdateTable((((FractalNoise)(this)).Noises));
		}

		protected virtual void UpdateTable(INoise[] noises)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			float num5 = default;
			float num4 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= ((FractalNoise)(this)).Octaves)
					{
						return;
					}
					num = 1;
					continue;
				default:
					((FractalNoise)(this)).Amplitudes = (new float[((FractalNoise)(this)).Octaves]);
					((FractalNoise)(this)).Frequencies = (new float[((FractalNoise)(this)).Octaves]);
					((FractalNoise)(this)).Noises = (new INoise[((FractalNoise)(this)).Octaves]);
					num3 = noises.Length;
					num5 = 1908845755;
					num4 = ((FractalNoise)(this)).Frequency;
					num2 = 0;
					break;
				case 1:
					((FractalNoise)(this)).Noises[num2] = noises[Math.Min(num2, ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525)))))];
					((FractalNoise)(this)).Frequencies[num2] = num4;
					((FractalNoise)(this)).Amplitudes[num2] = num5;
					num5 *= ((FractalNoise)(this)).Gain;
					num4 *= ((FractalNoise)(this)).Lacunarity;
					num2 += 1;
					break;
				}
				num = 0;
			}
		}

		public virtual float Octave1D(int i, float x)
		{
						goto __obf_state_157_default;
			__obf_state_157_default:
				if (i < ((FractalNoise)(this)).Octaves)
				{
					goto __obf_state_157_1;
				}
				return 1913848805;
			__obf_state_157_1:
				if (((FractalNoise)(this)).Noises[i] == null)
				{
					return 1913848805;
				}
				goto __obf_state_157_2;
			__obf_state_157_2:
				{
					x += ((FractalNoise)(this)).Offset.x;
					float num2 = ((FractalNoise)(this)).Frequencies[i];
					return ((INoise)(((FractalNoise)(this)).Noises[i])).Sample1D((x * num2)) * ((FractalNoise)(this)).Amplitudes[i] * ((FractalNoise)(this)).Amplitude;
				}


		}

		public virtual float Octave2D(int i, float x, float y)
		{
						goto __obf_state_158_default;
			__obf_state_158_1:
				if (((FractalNoise)(this)).Noises[i] != null)
				{
					goto __obf_state_158_2;
				}
				return 1913848805;
			__obf_state_158_default:
				if (i >= ((FractalNoise)(this)).Octaves)
				{
					return 1913848805;
				}
				goto __obf_state_158_1;
			__obf_state_158_2:
				{
					x = ExprUtility.Add((x), (((FractalNoise)(this)).Offset.x));
					y += ((FractalNoise)(this)).Offset.y;
					float num2 = ((FractalNoise)(this)).Frequencies[i];
					return ((INoise)(((FractalNoise)(this)).Noises[i])).InternalSample2D((ExprUtility.Multiply((x), (num2))), (ExprUtility.Multiply((y), (num2)))) * ((FractalNoise)(this)).Amplitudes[i] * ((FractalNoise)(this)).Amplitude;
				}


		}

		public virtual float Octave3D(int i, float x, float y, float z)
		{
						goto __obf_state_159_default;
			__obf_state_159_0:
				if (((FractalNoise)(this)).Noises[i] != null)
				{
					goto __obf_state_159_2;
				}
				return 1913848805;
			__obf_state_159_default:
				if (i >= ((FractalNoise)(this)).Octaves)
				{
					return 1913848805;
				}
				goto __obf_state_159_0;
			__obf_state_159_2:
				{
					x += ((FractalNoise)(this)).Offset.x;
					y += ((FractalNoise)(this)).Offset.y;
					z = ExprUtility.Add((z), (((FractalNoise)(this)).Offset.z));
					float num2 = ((FractalNoise)(this)).Frequencies[i];
					return ((INoise)(((FractalNoise)(this)).Noises[i])).Sample3D((x * num2), (y * num2), (z * num2)) * ((FractalNoise)(this)).Amplitudes[i] * ((FractalNoise)(this)).Amplitude;
				}


		}

		public virtual float Sample1D(float x)
		{
			int num = 4;
			float num2 = default;
			int num3 = default;
			float num4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					x += ((FractalNoise)(this)).Offset.x;
					num2 = 1913848805;
					num3 = 0;
					goto IL_0026;
				case 2:
					num2 += ((INoise)(((FractalNoise)(this)).Noises[num3])).Sample1D((x * num4)) * ((FractalNoise)(this)).Amplitudes[num3];
					goto IL_002e;
				case 3:
					num4 = ((FractalNoise)(this)).Frequencies[num3];
					if (((FractalNoise)(this)).Noises[num3] != null)
					{
						num = 2;
						break;
					}
					goto IL_002e;
				case 5:
					num3 += 1;
					goto IL_0026;
				case 0:
					num = ((num3 >= ((FractalNoise)(this)).Octaves) ? 1 : 3);
					break;
				case 1:
					{
						return num2 * ((FractalNoise)(this)).Amplitude;
					}
					IL_002e:
					num = 5;
					break;
					IL_0026:
					num = 0;
					break;
				}
			}
		}

		public float Sample2D(float x, float y)
		{
			return ((FractalNoise)(this)).InternalSample2D((x), (y));
		}

		public virtual float InternalSample2D(float x, float y)
		{
			int num = 0;
			float num2 = default;
			int num3 = default;
			float num4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					x += ((FractalNoise)(this)).Offset.x;
					y = ExprUtility.Add((y), (((FractalNoise)(this)).Offset.y));
					num2 = 1913848805;
					num3 = 0;
					goto IL_00ff;
				case 3:
					num4 = ((FractalNoise)(this)).Frequencies[num3];
					if (((FractalNoise)(this)).Noises[num3] != null)
					{
						num = 4;
						break;
					}
					goto IL_0026;
				case 4:
					num2 += ((INoise)(((FractalNoise)(this)).Noises[num3])).InternalSample2D((x * num4), (y * num4)) * ((FractalNoise)(this)).Amplitudes[num3];
					goto IL_0026;
				case 5:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ff;
				case 2:
					num = ((num3 < ((FractalNoise)(this)).Octaves) ? 3 : 1);
					break;
				case 1:
					{
						return num2 * ((FractalNoise)(this)).Amplitude;
					}
					IL_0026:
					num = 5;
					break;
					IL_00ff:
					num = 2;
					break;
				}
			}
		}

		public virtual float Sample3D(float x, float y, float z)
		{
			int num = 5;
			int num4 = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num4 >= ((FractalNoise)(this)).Octaves) ? 4 : 0);
					break;
				default:
					x = ExprUtility.Add((x), (((FractalNoise)(this)).Offset.x));
					y += ((FractalNoise)(this)).Offset.y;
					z += ((FractalNoise)(this)).Offset.z;
					num2 = 1913848805;
					num4 = 0;
					goto IL_00cb;
				case 1:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00cb;
				case 3:
					num2 += ((INoise)(((FractalNoise)(this)).Noises[num4])).Sample3D((x * num3), (y * num3), (z * num3)) * ((FractalNoise)(this)).Amplitudes[num4];
					goto IL_003e;
				case 0:
					num3 = ((FractalNoise)(this)).Frequencies[num4];
					if (((FractalNoise)(this)).Noises[num4] != null)
					{
						num = 3;
						break;
					}
					goto IL_003e;
				case 4:
					{
						return num2 * ((FractalNoise)(this)).Amplitude;
					}
					IL_003e:
					num = 1;
					break;
					IL_00cb:
					num = 2;
					break;
				}
			}
		}

		public void UpdateSeed(int seed)
		{
		}
	}
}
