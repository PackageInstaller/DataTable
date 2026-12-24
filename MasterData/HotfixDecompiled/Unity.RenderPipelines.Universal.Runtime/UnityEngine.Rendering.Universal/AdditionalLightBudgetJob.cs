namespace UnityEngine.Rendering.Universal
{
	[BurstCompile(FloatMode = FloatMode.Fast, DisableSafetyChecks = true, OptimizeFor = OptimizeFor.Performance)]
	internal struct AdditionalLightBudgetJob : IJob
	{
		public NativeArray<InclusiveRange> tileRanges;

		public NativeArray<byte> lights;

		[Unity.Collections.ReadOnly]
		public NativeArray<float> meanLit;

		public NativeArray<float2> measures;

		public int lightCount;

		public int rangesPerItem;

		public int tileWidth;

		public int2 screenResolution;

		public int2 tileResolution;

		public float overdrawBudget;

		public int maxShadowLights;

		public bool clearCulledRanges;

		public void Execute()
		{
			float num = 1f / ((float)screenResolution.x * (float)screenResolution.y);
			NativeArray<int> nativeArray = new NativeArray<int>(math.max(lightCount, 1), Allocator.Temp, NativeArrayOptions.UninitializedMemory);
			int num2 = 0;
			for (int i = 0; i < lightCount; i++)
			{
				if ((lights[i] & 1) == 0)
				{
					measures[i] = float2.zero;
					continue;
				}
				int num3 = i * rangesPerItem + 1;
				float num4 = 0f;
				for (int j = 0; j < tileResolution.y; j++)
				{
					InclusiveRange inclusiveRange = tileRanges[num3 + j];
					if (!inclusiveRange.isEmpty)
					{
						int num5 = inclusiveRange.start * tileWidth;
						int num6 = math.min((inclusiveRange.end + 1) * tileWidth, screenResolution.x);
						int num7 = j * tileWidth;
						int num8 = math.min(num7 + tileWidth, screenResolution.y);
						num4 += (float)(num6 - num5) * (float)(num8 - num7);
					}
				}
				float num9 = num4 * num;
				float num10 = num9 * meanLit[i];
				measures[i] = new float2(num9, num10);
				int num11 = (lights[i] >> 5) & 3;
				int num12;
				for (num12 = num2++; num12 > 0; num12--)
				{
					int index = nativeArray[num12 - 1];
					int num13 = (lights[index] >> 5) & 3;
					if (num11 <= num13 && (num11 != num13 || !(num10 > measures[index].y)))
					{
						break;
					}
					nativeArray[num12] = nativeArray[num12 - 1];
				}
				nativeArray[num12] = i;
			}
			float num14 = 0f;
			bool flag = false;
			bool flag2 = false;
			int num15 = 0;
			for (int k = 0; k < num2; k++)
			{
				int num16 = nativeArray[k];
				float x = measures[num16].x;
				byte b = lights[num16];
				if ((b & 0x10) == 0)
				{
					if ((!flag2 & flag) && overdrawBudget >= 0f && num14 + x > overdrawBudget)
					{
						flag2 = true;
					}
					if (flag2)
					{
						lights[num16] = (byte)(b | 4 | 8);
						if (clearCulledRanges)
						{
							int num17 = num16 * rangesPerItem + 1;
							for (int l = 0; l < tileResolution.y; l++)
							{
								tileRanges[num17 + l] = InclusiveRange.empty;
							}
						}
						continue;
					}
					num14 += x;
					flag = true;
				}
				if (maxShadowLights >= 0 && (b & 2) != 0)
				{
					if (num15 < maxShadowLights)
					{
						num15++;
					}
					else
					{
						lights[num16] = (byte)(b | 8);
					}
				}
			}
			nativeArray.Dispose();
		}
	}
}
