namespace uLipSync
{
	[BurstCompile]
	public struct LipSyncJob : IJob
	{
		public struct Info
		{
			public float volume;

			public int mainPhonemeIndex;
		}

		[Unity.Collections.ReadOnly]
		public NativeArray<float> input;

		[Unity.Collections.ReadOnly]
		public int startIndex;

		[Unity.Collections.ReadOnly]
		public int outputSampleRate;

		[Unity.Collections.ReadOnly]
		public int targetSampleRate;

		[Unity.Collections.ReadOnly]
		public int melFilterBankChannels;

		[Unity.Collections.ReadOnly]
		public CompareMethod compareMethod;

		[Unity.Collections.ReadOnly]
		public NativeArray<float> means;

		[Unity.Collections.ReadOnly]
		public NativeArray<float> standardDeviations;

		[Unity.Collections.ReadOnly]
		public NativeArray<float> phonemes;

		public NativeArray<float> mfcc;

		public NativeArray<float> scores;

		public NativeArray<Info> info;

		private int cutoff => targetSampleRate / 2;

		private int range => 500;

		public void Execute()
		{
			float rMSVolume = Algorithm.GetRMSVolume(in input);
			Algorithm.CopyRingBuffer(in input, out var output, startIndex);
			Algorithm.LowPassFilter(ref output, outputSampleRate, cutoff, range);
			Algorithm.DownSample(in output, out var output2, outputSampleRate, targetSampleRate);
			Algorithm.PreEmphasis(ref output2, 0.97f);
			Algorithm.HammingWindow(ref output2);
			Algorithm.Normalize(ref output2);
			Algorithm.FFT(in output2, out var spectrum);
			Algorithm.MelFilterBank(in spectrum, out var melSpectrum, targetSampleRate, melFilterBankChannels);
			Algorithm.PowerToDb(ref melSpectrum);
			Algorithm.DCT(in melSpectrum, out var cepstrum);
			for (int i = 1; i <= mfcc.Length; i++)
			{
				mfcc[i - 1] = cepstrum[i];
			}
			CalcScores();
			info[0] = new Info
			{
				volume = rMSVolume,
				mainPhonemeIndex = GetVowel()
			};
			output.Dispose();
			output2.Dispose();
			spectrum.Dispose();
			melSpectrum.Dispose();
			cepstrum.Dispose();
		}

		private void CalcScores()
		{
			float num = 0f;
			for (int i = 0; i < scores.Length; i++)
			{
				float num2 = CalcScore(i);
				scores[i] = num2;
				num += num2;
			}
			for (int j = 0; j < scores.Length; j++)
			{
				scores[j] = ((num > 0f) ? (scores[j] / num) : 0f);
			}
		}

		private float CalcScore(int index)
		{
			return compareMethod switch
			{
				CompareMethod.L1Norm => CalcL1NormScore(index), 
				CompareMethod.L2Norm => CalcL2NormScore(index), 
				CompareMethod.CosineSimilarity => CalcCosineSimilarityScore(index), 
				_ => 0f, 
			};
		}

		private float CalcL1NormScore(int index)
		{
			int length = mfcc.Length;
			NativeSlice<float> nativeSlice = new NativeSlice<float>(phonemes, index * length, length);
			float num = 0f;
			for (int i = 0; i < length; i++)
			{
				float num2 = (mfcc[i] - means[i]) / standardDeviations[i];
				float num3 = (nativeSlice[i] - means[i]) / standardDeviations[i];
				num += math.abs(num2 - num3);
			}
			num /= (float)length;
			return math.pow(10f, 0f - num);
		}

		private float CalcL2NormScore(int index)
		{
			int length = mfcc.Length;
			NativeSlice<float> nativeSlice = new NativeSlice<float>(phonemes, index * length, length);
			float num = 0f;
			for (int i = 0; i < length; i++)
			{
				float num2 = (mfcc[i] - means[i]) / standardDeviations[i];
				float num3 = (nativeSlice[i] - means[i]) / standardDeviations[i];
				num += math.pow(num2 - num3, 2f);
			}
			num = math.sqrt(num / (float)length);
			return math.pow(10f, 0f - num);
		}

		private float CalcCosineSimilarityScore(int index)
		{
			int length = mfcc.Length;
			NativeSlice<float> nativeSlice = new NativeSlice<float>(phonemes, index * length, length);
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			for (int i = 0; i < length; i++)
			{
				float num4 = (mfcc[i] - means[i]) / standardDeviations[i];
				float num5 = (nativeSlice[i] - means[i]) / standardDeviations[i];
				num += num4 * num4;
				num2 += num5 * num5;
				num3 += num4 * num5;
			}
			num = math.sqrt(num);
			num2 = math.sqrt(num2);
			return math.pow(math.max(num3 / (num * num2), 0f), 100f);
		}

		private int GetVowel()
		{
			int result = -1;
			float num = -1f;
			for (int i = 0; i < scores.Length; i++)
			{
				float num2 = scores[i];
				if (num2 > num)
				{
					result = i;
					num = num2;
				}
			}
			return result;
		}
	}
}
