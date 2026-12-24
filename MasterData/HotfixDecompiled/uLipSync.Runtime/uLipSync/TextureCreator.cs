namespace uLipSync
{
	public static class TextureCreator
	{
		[BurstCompile]
		private struct CreateBakedDataWaveTextureJob : IJob
		{
			[WriteOnly]
			public NativeArray<Color32> texColors;

			[DeallocateOnJobCompletion]
			[Unity.Collections.ReadOnly]
			public NativeArray<Color> phonemeColors;

			[DeallocateOnJobCompletion]
			[Unity.Collections.ReadOnly]
			public NativeArray<float> phonemeRatios;

			[DeallocateOnJobCompletion]
			[Unity.Collections.ReadOnly]
			public NativeArray<float> volumes;

			[Unity.Collections.ReadOnly]
			public int width;

			[Unity.Collections.ReadOnly]
			public int height;

			[Unity.Collections.ReadOnly]
			public int phonemeCount;

			[Unity.Collections.ReadOnly]
			public float smooth;

			public void Execute()
			{
				Color color = default;
				for (int i = 0; i < width; i++)
				{
					Color color2 = default;
					for (int j = 0; j < phonemeCount; j++)
					{
						int index = j % phonemeColors.Length;
						int index2 = i * phonemeCount + j;
						color2 += phonemeColors[index] * phonemeRatios[index2];
					}
					color += (color2 - color) * (1f - smooth);
					for (int k = 0; k < height; k++)
					{
						int index3 = width * k + i;
						Color color3 = color;
						float x = ((float)k - (float)height / 2f) / ((float)height / 2f);
						x = math.abs(x);
						x = math.pow(x, 2f);
						color3.a = ((x > volumes[i]) ? 0f : 1f);
						texColors[index3] = color3;
					}
				}
			}
		}

		[BurstCompile]
		private struct CreateMfccTextureJob : IJob
		{
			[WriteOnly]
			public NativeArray<Color32> texColors;

			[Unity.Collections.ReadOnly]
			[DeallocateOnJobCompletion]
			public NativeArray<float> array;

			[Unity.Collections.ReadOnly]
			public int width;

			[Unity.Collections.ReadOnly]
			public int height;

			[Unity.Collections.ReadOnly]
			public float min;

			[Unity.Collections.ReadOnly]
			public float max;

			private Color ToRGB(float hue)
			{
				hue = (1f - math.cos(MathF.PI * hue)) * 0.5f;
				hue = 1f - hue;
				hue *= 5f;
				float num = 1f - math.abs(hue % 2f - 1f);
				if (!(hue < 1f))
				{
					if (!(hue < 2f))
					{
						if (!(hue < 3f))
						{
							if (!(hue < 4f))
							{
								return new Color(num * 0.5f, 0f, 0.5f);
							}
							return new Color(0f, num, 1f);
						}
						return new Color(0f, 1f, num);
					}
					return new Color(num, 1f, 0f);
				}
				return new Color(1f, num, 0f);
			}

			public void Execute()
			{
				float num = max - min;
				for (int i = 0; i < height; i++)
				{
					for (int j = 0; j < width; j++)
					{
						int index = width * i + j;
						float hue = (array[index] - min) / num;
						texColors[index] = ToRGB(hue);
					}
				}
			}
		}

		private static NativeArray<Color32> GetOrCreatePixelData(Texture2D tex)
		{
			return tex.GetPixelData<Color32>(0);
		}

		private static void ApplyPixelData(Texture2D tex, NativeArray<Color32> array)
		{
			tex.Apply();
		}

		public static Texture2D CreateBakedDataWaveTexture(BakedData data, int width, int height, float smooth = 0.85f)
		{
			Texture2D texture2D = new Texture2D(width, height);
			if (!data.isValid)
			{
				return texture2D;
			}
			NativeArray<Color32> orCreatePixelData = GetOrCreatePixelData(texture2D);
			NativeArray<Color> phonemeColors = new NativeArray<Color>(BakedData.phonemeColors, Allocator.TempJob);
			int count = data.frames[0].phonemes.Count;
			NativeArray<float> phonemeRatios = new NativeArray<float>(width * count, Allocator.TempJob);
			NativeArray<float> volumes = new NativeArray<float>(width, Allocator.TempJob);
			float duration = data.duration;
			for (int i = 0; i < width; i++)
			{
				float t = (float)i / (float)width * duration;
				BakedFrame frame = data.GetFrame(t);
				for (int j = 0; j < count; j++)
				{
					phonemeRatios[i * count + j] = frame.phonemes[j].ratio;
				}
				volumes[i] = frame.volume;
			}
			IJobExtensions.Schedule(new CreateBakedDataWaveTextureJob
			{
				texColors = orCreatePixelData,
				phonemeColors = phonemeColors,
				phonemeRatios = phonemeRatios,
				volumes = volumes,
				width = width,
				height = height,
				phonemeCount = count,
				smooth = Mathf.Clamp(smooth, 0f, 1f)
			}).Complete();
			ApplyPixelData(texture2D, orCreatePixelData);
			return texture2D;
		}

		public static Texture2D CreateMfccTexture(Texture2D tex, Profile profile, int index)
		{
			if (!profile)
			{
				return tex;
			}
			if (index < 0 || index >= profile.mfccs.Count)
			{
				return tex;
			}
			MfccData mfcc = profile.mfccs[index];
			return CreateMfccTexture(tex, mfcc, -50f, 30f);
		}

		public static Texture2D CreateMfccTexture(Texture2D tex, MfccData mfcc, float min, float max)
		{
			List<MfccCalibrationData> mfccCalibrationDataList = mfcc.mfccCalibrationDataList;
			if (mfccCalibrationDataList.Count == 0)
			{
				return tex;
			}
			int num = mfccCalibrationDataList[0].array.Length;
			int count = mfccCalibrationDataList.Count;
			if (!tex || tex.width != num || tex.height != count)
			{
				tex = new Texture2D(num, count)
				{
					filterMode = FilterMode.Point,
					wrapMode = TextureWrapMode.Clamp
				};
			}
			NativeArray<Color32> orCreatePixelData = GetOrCreatePixelData(tex);
			NativeArray<float> array = new NativeArray<float>(num * count, Allocator.TempJob);
			for (int i = 0; i < count; i++)
			{
				int start = num * i;
				new NativeSlice<float>(array, start, num).CopyFrom(mfccCalibrationDataList[i].array);
			}
			IJobExtensions.Schedule(new CreateMfccTextureJob
			{
				texColors = orCreatePixelData,
				array = array,
				width = num,
				height = count,
				min = min,
				max = max
			}).Complete();
			ApplyPixelData(tex, orCreatePixelData);
			return tex;
		}
	}
}
