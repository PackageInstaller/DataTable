namespace uLipSync
{
	[BurstCompile]
	public static class Algorithm
	{
		internal unsafe delegate float GetMaxValue_00000004$PostfixBurstDelegate(float* array, int len);

		internal static class GetMaxValue_00000004$BurstDirectCall
		{
			private static IntPtr Pointer;

			private static IntPtr DeferredCompilation;

			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
				if (Pointer == (IntPtr)0)
				{
					Pointer = (nint)BurstCompiler.GetILPPMethodFunctionPointer2(DeferredCompilation, __ldtoken(Algorithm.GetMaxValue$BurstManaged(float*, int)), typeof(GetMaxValue_00000004$PostfixBurstDelegate).TypeHandle);
				}
				P_0 = Pointer;
			}

			private static IntPtr GetFunctionPointer()
			{
				nint result = 0;
				GetFunctionPointerDiscard(ref result);
				return result;
			}

			public unsafe static void Constructor()
			{
				DeferredCompilation = BurstCompiler.CompileILPPMethod2(__ldtoken(Algorithm.GetMaxValue(float*, int)));
			}

			public static void Initialize()
			{
			}

			static GetMaxValue_00000004$BurstDirectCall()
			{
				Constructor();
			}

			public unsafe static float Invoke(float* array, int len)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = GetFunctionPointer();
					if (functionPointer != (IntPtr)0)
					{
						return ((delegate* unmanaged[Cdecl]<float*, int, float>)functionPointer)(array, len);
					}
				}
				return GetMaxValue$BurstManaged(array, len);
			}
		}

		internal unsafe delegate float GetRMSVolume_00000006$PostfixBurstDelegate(float* array, int len);

		internal static class GetRMSVolume_00000006$BurstDirectCall
		{
			private static IntPtr Pointer;

			private static IntPtr DeferredCompilation;

			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
				if (Pointer == (IntPtr)0)
				{
					Pointer = (nint)BurstCompiler.GetILPPMethodFunctionPointer2(DeferredCompilation, __ldtoken(Algorithm.GetRMSVolume$BurstManaged(float*, int)), typeof(GetRMSVolume_00000006$PostfixBurstDelegate).TypeHandle);
				}
				P_0 = Pointer;
			}

			private static IntPtr GetFunctionPointer()
			{
				nint result = 0;
				GetFunctionPointerDiscard(ref result);
				return result;
			}

			public unsafe static void Constructor()
			{
				DeferredCompilation = BurstCompiler.CompileILPPMethod2(__ldtoken(Algorithm.GetRMSVolume(float*, int)));
			}

			public static void Initialize()
			{
			}

			static GetRMSVolume_00000006$BurstDirectCall()
			{
				Constructor();
			}

			public unsafe static float Invoke(float* array, int len)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = GetFunctionPointer();
					if (functionPointer != (IntPtr)0)
					{
						return ((delegate* unmanaged[Cdecl]<float*, int, float>)functionPointer)(array, len);
					}
				}
				return GetRMSVolume$BurstManaged(array, len);
			}
		}

		internal unsafe delegate void CopyRingBuffer_00000008$PostfixBurstDelegate(float* input, float* output, int len, int startSrcIndex);

		internal static class CopyRingBuffer_00000008$BurstDirectCall
		{
			private static IntPtr Pointer;

			private static IntPtr DeferredCompilation;

			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
				if (Pointer == (IntPtr)0)
				{
					Pointer = (nint)BurstCompiler.GetILPPMethodFunctionPointer2(DeferredCompilation, __ldtoken(Algorithm.CopyRingBuffer$BurstManaged(float*, float*, int, int)), typeof(CopyRingBuffer_00000008$PostfixBurstDelegate).TypeHandle);
				}
				P_0 = Pointer;
			}

			private static IntPtr GetFunctionPointer()
			{
				nint result = 0;
				GetFunctionPointerDiscard(ref result);
				return result;
			}

			public unsafe static void Constructor()
			{
				DeferredCompilation = BurstCompiler.CompileILPPMethod2(__ldtoken(Algorithm.CopyRingBuffer(float*, float*, int, int)));
			}

			public static void Initialize()
			{
			}

			static CopyRingBuffer_00000008$BurstDirectCall()
			{
				Constructor();
			}

			public unsafe static void Invoke(float* input, float* output, int len, int startSrcIndex)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = GetFunctionPointer();
					if (functionPointer != (IntPtr)0)
					{
						((delegate* unmanaged[Cdecl]<float*, float*, int, int, void>)functionPointer)(input, output, len, startSrcIndex);
						return;
					}
				}
				CopyRingBuffer$BurstManaged(input, output, len, startSrcIndex);
			}
		}

		internal unsafe delegate void Normalize_0000000A$PostfixBurstDelegate(float* array, int len, float value = 1f);

		internal static class Normalize_0000000A$BurstDirectCall
		{
			private static IntPtr Pointer;

			private static IntPtr DeferredCompilation;

			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
				if (Pointer == (IntPtr)0)
				{
					Pointer = (nint)BurstCompiler.GetILPPMethodFunctionPointer2(DeferredCompilation, __ldtoken(Algorithm.Normalize$BurstManaged(float*, int, float)), typeof(Normalize_0000000A$PostfixBurstDelegate).TypeHandle);
				}
				P_0 = Pointer;
			}

			private static IntPtr GetFunctionPointer()
			{
				nint result = 0;
				GetFunctionPointerDiscard(ref result);
				return result;
			}

			public unsafe static void Constructor()
			{
				DeferredCompilation = BurstCompiler.CompileILPPMethod2(__ldtoken(Algorithm.Normalize(float*, int, float)));
			}

			public static void Initialize()
			{
			}

			static Normalize_0000000A$BurstDirectCall()
			{
				Constructor();
			}

			public unsafe static void Invoke(float* array, int len, float value = 1f)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = GetFunctionPointer();
					if (functionPointer != (IntPtr)0)
					{
						((delegate* unmanaged[Cdecl]<float*, int, float, void>)functionPointer)(array, len, value);
						return;
					}
				}
				Normalize$BurstManaged(array, len, value);
			}
		}

		internal unsafe delegate void LowPassFilter_0000000C$PostfixBurstDelegate(float* data, int len, float cutoff, float* tmp, float* b, int bLen);

		internal static class LowPassFilter_0000000C$BurstDirectCall
		{
			private static IntPtr Pointer;

			private static IntPtr DeferredCompilation;

			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
				if (Pointer == (IntPtr)0)
				{
					Pointer = (nint)BurstCompiler.GetILPPMethodFunctionPointer2(DeferredCompilation, __ldtoken(Algorithm.LowPassFilter$BurstManaged(float*, int, float, float*, float*, int)), typeof(LowPassFilter_0000000C$PostfixBurstDelegate).TypeHandle);
				}
				P_0 = Pointer;
			}

			private static IntPtr GetFunctionPointer()
			{
				nint result = 0;
				GetFunctionPointerDiscard(ref result);
				return result;
			}

			public unsafe static void Constructor()
			{
				DeferredCompilation = BurstCompiler.CompileILPPMethod2(__ldtoken(Algorithm.LowPassFilter(float*, int, float, float*, float*, int)));
			}

			public static void Initialize()
			{
			}

			static LowPassFilter_0000000C$BurstDirectCall()
			{
				Constructor();
			}

			public unsafe static void Invoke(float* data, int len, float cutoff, float* tmp, float* b, int bLen)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = GetFunctionPointer();
					if (functionPointer != (IntPtr)0)
					{
						((delegate* unmanaged[Cdecl]<float*, int, float, float*, float*, int, void>)functionPointer)(data, len, cutoff, tmp, b, bLen);
						return;
					}
				}
				LowPassFilter$BurstManaged(data, len, cutoff, tmp, b, bLen);
			}
		}

		internal unsafe delegate void DownSample1_0000000E$PostfixBurstDelegate(float* input, float* output, int outputLen, int skip);

		internal static class DownSample1_0000000E$BurstDirectCall
		{
			private static IntPtr Pointer;

			private static IntPtr DeferredCompilation;

			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
				if (Pointer == (IntPtr)0)
				{
					Pointer = (nint)BurstCompiler.GetILPPMethodFunctionPointer2(DeferredCompilation, __ldtoken(Algorithm.DownSample1$BurstManaged(float*, float*, int, int)), typeof(DownSample1_0000000E$PostfixBurstDelegate).TypeHandle);
				}
				P_0 = Pointer;
			}

			private static IntPtr GetFunctionPointer()
			{
				nint result = 0;
				GetFunctionPointerDiscard(ref result);
				return result;
			}

			public unsafe static void Constructor()
			{
				DeferredCompilation = BurstCompiler.CompileILPPMethod2(__ldtoken(Algorithm.DownSample1(float*, float*, int, int)));
			}

			public static void Initialize()
			{
			}

			static DownSample1_0000000E$BurstDirectCall()
			{
				Constructor();
			}

			public unsafe static void Invoke(float* input, float* output, int outputLen, int skip)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = GetFunctionPointer();
					if (functionPointer != (IntPtr)0)
					{
						((delegate* unmanaged[Cdecl]<float*, float*, int, int, void>)functionPointer)(input, output, outputLen, skip);
						return;
					}
				}
				DownSample1$BurstManaged(input, output, outputLen, skip);
			}
		}

		internal unsafe delegate void DownSample2_0000000F$PostfixBurstDelegate(float* input, int inputLen, float* output, int outputLen, float df);

		internal static class DownSample2_0000000F$BurstDirectCall
		{
			private static IntPtr Pointer;

			private static IntPtr DeferredCompilation;

			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
				if (Pointer == (IntPtr)0)
				{
					Pointer = (nint)BurstCompiler.GetILPPMethodFunctionPointer2(DeferredCompilation, __ldtoken(Algorithm.DownSample2$BurstManaged(float*, int, float*, int, float)), typeof(DownSample2_0000000F$PostfixBurstDelegate).TypeHandle);
				}
				P_0 = Pointer;
			}

			private static IntPtr GetFunctionPointer()
			{
				nint result = 0;
				GetFunctionPointerDiscard(ref result);
				return result;
			}

			public unsafe static void Constructor()
			{
				DeferredCompilation = BurstCompiler.CompileILPPMethod2(__ldtoken(Algorithm.DownSample2(float*, int, float*, int, float)));
			}

			public static void Initialize()
			{
			}

			static DownSample2_0000000F$BurstDirectCall()
			{
				Constructor();
			}

			public unsafe static void Invoke(float* input, int inputLen, float* output, int outputLen, float df)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = GetFunctionPointer();
					if (functionPointer != (IntPtr)0)
					{
						((delegate* unmanaged[Cdecl]<float*, int, float*, int, float, void>)functionPointer)(input, inputLen, output, outputLen, df);
						return;
					}
				}
				DownSample2$BurstManaged(input, inputLen, output, outputLen, df);
			}
		}

		internal unsafe delegate void PreEmphasis_00000011$PostfixBurstDelegate(float* data, float* tmp, int len, float p);

		internal static class PreEmphasis_00000011$BurstDirectCall
		{
			private static IntPtr Pointer;

			private static IntPtr DeferredCompilation;

			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
				if (Pointer == (IntPtr)0)
				{
					Pointer = (nint)BurstCompiler.GetILPPMethodFunctionPointer2(DeferredCompilation, __ldtoken(Algorithm.PreEmphasis$BurstManaged(float*, float*, int, float)), typeof(PreEmphasis_00000011$PostfixBurstDelegate).TypeHandle);
				}
				P_0 = Pointer;
			}

			private static IntPtr GetFunctionPointer()
			{
				nint result = 0;
				GetFunctionPointerDiscard(ref result);
				return result;
			}

			public unsafe static void Constructor()
			{
				DeferredCompilation = BurstCompiler.CompileILPPMethod2(__ldtoken(Algorithm.PreEmphasis(float*, float*, int, float)));
			}

			public static void Initialize()
			{
			}

			static PreEmphasis_00000011$BurstDirectCall()
			{
				Constructor();
			}

			public unsafe static void Invoke(float* data, float* tmp, int len, float p)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = GetFunctionPointer();
					if (functionPointer != (IntPtr)0)
					{
						((delegate* unmanaged[Cdecl]<float*, float*, int, float, void>)functionPointer)(data, tmp, len, p);
						return;
					}
				}
				PreEmphasis$BurstManaged(data, tmp, len, p);
			}
		}

		internal unsafe delegate void HammingWindow_00000013$PostfixBurstDelegate(float* array, int len);

		internal static class HammingWindow_00000013$BurstDirectCall
		{
			private static IntPtr Pointer;

			private static IntPtr DeferredCompilation;

			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
				if (Pointer == (IntPtr)0)
				{
					Pointer = (nint)BurstCompiler.GetILPPMethodFunctionPointer2(DeferredCompilation, __ldtoken(Algorithm.HammingWindow$BurstManaged(float*, int)), typeof(HammingWindow_00000013$PostfixBurstDelegate).TypeHandle);
				}
				P_0 = Pointer;
			}

			private static IntPtr GetFunctionPointer()
			{
				nint result = 0;
				GetFunctionPointerDiscard(ref result);
				return result;
			}

			public unsafe static void Constructor()
			{
				DeferredCompilation = BurstCompiler.CompileILPPMethod2(__ldtoken(Algorithm.HammingWindow(float*, int)));
			}

			public static void Initialize()
			{
			}

			static HammingWindow_00000013$BurstDirectCall()
			{
				Constructor();
			}

			public unsafe static void Invoke(float* array, int len)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = GetFunctionPointer();
					if (functionPointer != (IntPtr)0)
					{
						((delegate* unmanaged[Cdecl]<float*, int, void>)functionPointer)(array, len);
						return;
					}
				}
				HammingWindow$BurstManaged(array, len);
			}
		}

		internal unsafe delegate void FFT_00000016$PostfixBurstDelegate(float* data, float* spectrum, int N);

		internal static class FFT_00000016$BurstDirectCall
		{
			private static IntPtr Pointer;

			private static IntPtr DeferredCompilation;

			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
				if (Pointer == (IntPtr)0)
				{
					Pointer = (nint)BurstCompiler.GetILPPMethodFunctionPointer2(DeferredCompilation, __ldtoken(Algorithm.FFT$BurstManaged(float*, float*, int)), typeof(FFT_00000016$PostfixBurstDelegate).TypeHandle);
				}
				P_0 = Pointer;
			}

			private static IntPtr GetFunctionPointer()
			{
				nint result = 0;
				GetFunctionPointerDiscard(ref result);
				return result;
			}

			public unsafe static void Constructor()
			{
				DeferredCompilation = BurstCompiler.CompileILPPMethod2(__ldtoken(Algorithm.FFT(float*, float*, int)));
			}

			public static void Initialize()
			{
			}

			static FFT_00000016$BurstDirectCall()
			{
				Constructor();
			}

			public unsafe static void Invoke(float* data, float* spectrum, int N)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = GetFunctionPointer();
					if (functionPointer != (IntPtr)0)
					{
						((delegate* unmanaged[Cdecl]<float*, float*, int, void>)functionPointer)(data, spectrum, N);
						return;
					}
				}
				FFT$BurstManaged(data, spectrum, N);
			}
		}

		internal unsafe delegate void _FFT_00000017$PostfixBurstDelegate(float* spectrumRe, float* spectrumIm, int N);

		internal static class _FFT_00000017$BurstDirectCall
		{
			private static IntPtr Pointer;

			private static IntPtr DeferredCompilation;

			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
				if (Pointer == (IntPtr)0)
				{
					Pointer = (nint)BurstCompiler.GetILPPMethodFunctionPointer2(DeferredCompilation, __ldtoken(Algorithm._FFT$BurstManaged(float*, float*, int)), typeof(_FFT_00000017$PostfixBurstDelegate).TypeHandle);
				}
				P_0 = Pointer;
			}

			private static IntPtr GetFunctionPointer()
			{
				nint result = 0;
				GetFunctionPointerDiscard(ref result);
				return result;
			}

			public unsafe static void Constructor()
			{
				DeferredCompilation = BurstCompiler.CompileILPPMethod2(__ldtoken(Algorithm._FFT(float*, float*, int)));
			}

			public static void Initialize()
			{
			}

			static _FFT_00000017$BurstDirectCall()
			{
				Constructor();
			}

			public unsafe static void Invoke(float* spectrumRe, float* spectrumIm, int N)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = GetFunctionPointer();
					if (functionPointer != (IntPtr)0)
					{
						((delegate* unmanaged[Cdecl]<float*, float*, int, void>)functionPointer)(spectrumRe, spectrumIm, N);
						return;
					}
				}
				_FFT$BurstManaged(spectrumRe, spectrumIm, N);
			}
		}

		internal unsafe delegate void MelFilterBank_00000019$PostfixBurstDelegate(float* spectrum, float* melSpectrum, int len, float sampleRate, int melDiv);

		internal static class MelFilterBank_00000019$BurstDirectCall
		{
			private static IntPtr Pointer;

			private static IntPtr DeferredCompilation;

			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
				if (Pointer == (IntPtr)0)
				{
					Pointer = (nint)BurstCompiler.GetILPPMethodFunctionPointer2(DeferredCompilation, __ldtoken(Algorithm.MelFilterBank$BurstManaged(float*, float*, int, float, int)), typeof(MelFilterBank_00000019$PostfixBurstDelegate).TypeHandle);
				}
				P_0 = Pointer;
			}

			private static IntPtr GetFunctionPointer()
			{
				nint result = 0;
				GetFunctionPointerDiscard(ref result);
				return result;
			}

			public unsafe static void Constructor()
			{
				DeferredCompilation = BurstCompiler.CompileILPPMethod2(__ldtoken(Algorithm.MelFilterBank(float*, float*, int, float, int)));
			}

			public static void Initialize()
			{
			}

			static MelFilterBank_00000019$BurstDirectCall()
			{
				Constructor();
			}

			public unsafe static void Invoke(float* spectrum, float* melSpectrum, int len, float sampleRate, int melDiv)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = GetFunctionPointer();
					if (functionPointer != (IntPtr)0)
					{
						((delegate* unmanaged[Cdecl]<float*, float*, int, float, int, void>)functionPointer)(spectrum, melSpectrum, len, sampleRate, melDiv);
						return;
					}
				}
				MelFilterBank$BurstManaged(spectrum, melSpectrum, len, sampleRate, melDiv);
			}
		}

		internal unsafe delegate void PowerToDb_0000001B$PostfixBurstDelegate(float* array, int len);

		internal static class PowerToDb_0000001B$BurstDirectCall
		{
			private static IntPtr Pointer;

			private static IntPtr DeferredCompilation;

			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
				if (Pointer == (IntPtr)0)
				{
					Pointer = (nint)BurstCompiler.GetILPPMethodFunctionPointer2(DeferredCompilation, __ldtoken(Algorithm.PowerToDb$BurstManaged(float*, int)), typeof(PowerToDb_0000001B$PostfixBurstDelegate).TypeHandle);
				}
				P_0 = Pointer;
			}

			private static IntPtr GetFunctionPointer()
			{
				nint result = 0;
				GetFunctionPointerDiscard(ref result);
				return result;
			}

			public unsafe static void Constructor()
			{
				DeferredCompilation = BurstCompiler.CompileILPPMethod2(__ldtoken(Algorithm.PowerToDb(float*, int)));
			}

			public static void Initialize()
			{
			}

			static PowerToDb_0000001B$BurstDirectCall()
			{
				Constructor();
			}

			public unsafe static void Invoke(float* array, int len)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = GetFunctionPointer();
					if (functionPointer != (IntPtr)0)
					{
						((delegate* unmanaged[Cdecl]<float*, int, void>)functionPointer)(array, len);
						return;
					}
				}
				PowerToDb$BurstManaged(array, len);
			}
		}

		internal delegate float ToMel_0000001C$PostfixBurstDelegate(float hz, bool slaney = false);

		internal static class ToMel_0000001C$BurstDirectCall
		{
			private static IntPtr Pointer;

			private static IntPtr DeferredCompilation;

			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
				if (Pointer == (IntPtr)0)
				{
					Pointer = (nint)BurstCompiler.GetILPPMethodFunctionPointer2(DeferredCompilation, __ldtoken(Algorithm.ToMel$BurstManaged(float, bool)), typeof(ToMel_0000001C$PostfixBurstDelegate).TypeHandle);
				}
				P_0 = Pointer;
			}

			private static IntPtr GetFunctionPointer()
			{
				nint result = 0;
				GetFunctionPointerDiscard(ref result);
				return result;
			}

			public static void Constructor()
			{
				DeferredCompilation = BurstCompiler.CompileILPPMethod2(__ldtoken(Algorithm.ToMel(float, bool)));
			}

			public static void Initialize()
			{
			}

			static ToMel_0000001C$BurstDirectCall()
			{
				Constructor();
			}

			public unsafe static float Invoke(float hz, bool slaney = false)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = GetFunctionPointer();
					if (functionPointer != (IntPtr)0)
					{
						return ((delegate* unmanaged[Cdecl]<float, bool, float>)functionPointer)(hz, slaney);
					}
				}
				return ToMel$BurstManaged(hz, slaney);
			}
		}

		internal delegate float ToHz_0000001D$PostfixBurstDelegate(float mel, bool slaney = false);

		internal static class ToHz_0000001D$BurstDirectCall
		{
			private static IntPtr Pointer;

			private static IntPtr DeferredCompilation;

			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
				if (Pointer == (IntPtr)0)
				{
					Pointer = (nint)BurstCompiler.GetILPPMethodFunctionPointer2(DeferredCompilation, __ldtoken(Algorithm.ToHz$BurstManaged(float, bool)), typeof(ToHz_0000001D$PostfixBurstDelegate).TypeHandle);
				}
				P_0 = Pointer;
			}

			private static IntPtr GetFunctionPointer()
			{
				nint result = 0;
				GetFunctionPointerDiscard(ref result);
				return result;
			}

			public static void Constructor()
			{
				DeferredCompilation = BurstCompiler.CompileILPPMethod2(__ldtoken(Algorithm.ToHz(float, bool)));
			}

			public static void Initialize()
			{
			}

			static ToHz_0000001D$BurstDirectCall()
			{
				Constructor();
			}

			public unsafe static float Invoke(float mel, bool slaney = false)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = GetFunctionPointer();
					if (functionPointer != (IntPtr)0)
					{
						return ((delegate* unmanaged[Cdecl]<float, bool, float>)functionPointer)(mel, slaney);
					}
				}
				return ToHz$BurstManaged(mel, slaney);
			}
		}

		internal unsafe delegate void DCT_0000001F$PostfixBurstDelegate(float* spectrum, float* cepstrum, int len);

		internal static class DCT_0000001F$BurstDirectCall
		{
			private static IntPtr Pointer;

			private static IntPtr DeferredCompilation;

			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
				if (Pointer == (IntPtr)0)
				{
					Pointer = (nint)BurstCompiler.GetILPPMethodFunctionPointer2(DeferredCompilation, __ldtoken(Algorithm.DCT$BurstManaged(float*, float*, int)), typeof(DCT_0000001F$PostfixBurstDelegate).TypeHandle);
				}
				P_0 = Pointer;
			}

			private static IntPtr GetFunctionPointer()
			{
				nint result = 0;
				GetFunctionPointerDiscard(ref result);
				return result;
			}

			public unsafe static void Constructor()
			{
				DeferredCompilation = BurstCompiler.CompileILPPMethod2(__ldtoken(Algorithm.DCT(float*, float*, int)));
			}

			public static void Initialize()
			{
			}

			static DCT_0000001F$BurstDirectCall()
			{
				Constructor();
			}

			public unsafe static void Invoke(float* spectrum, float* cepstrum, int len)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = GetFunctionPointer();
					if (functionPointer != (IntPtr)0)
					{
						((delegate* unmanaged[Cdecl]<float*, float*, int, void>)functionPointer)(spectrum, cepstrum, len);
						return;
					}
				}
				DCT$BurstManaged(spectrum, cepstrum, len);
			}
		}

		internal unsafe delegate float Norm_00000022$PostfixBurstDelegate(float* array, int len);

		internal static class Norm_00000022$BurstDirectCall
		{
			private static IntPtr Pointer;

			private static IntPtr DeferredCompilation;

			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
				if (Pointer == (IntPtr)0)
				{
					Pointer = (nint)BurstCompiler.GetILPPMethodFunctionPointer2(DeferredCompilation, __ldtoken(Algorithm.Norm$BurstManaged(float*, int)), typeof(Norm_00000022$PostfixBurstDelegate).TypeHandle);
				}
				P_0 = Pointer;
			}

			private static IntPtr GetFunctionPointer()
			{
				nint result = 0;
				GetFunctionPointerDiscard(ref result);
				return result;
			}

			public unsafe static void Constructor()
			{
				DeferredCompilation = BurstCompiler.CompileILPPMethod2(__ldtoken(Algorithm.Norm(float*, int)));
			}

			public static void Initialize()
			{
			}

			static Norm_00000022$BurstDirectCall()
			{
				Constructor();
			}

			public unsafe static float Invoke(float* array, int len)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = GetFunctionPointer();
					if (functionPointer != (IntPtr)0)
					{
						return ((delegate* unmanaged[Cdecl]<float*, int, float>)functionPointer)(array, len);
					}
				}
				return Norm$BurstManaged(array, len);
			}
		}

		public unsafe static float GetMaxValue(in NativeArray<float> array)
		{
			return GetMaxValue((float*)array.GetUnsafeReadOnlyPtr(), array.Length);
		}

		[BurstCompile]
		private unsafe static float GetMaxValue(float* array, int len)
		{
			return GetMaxValue_00000004$BurstDirectCall.Invoke(array, len);
		}

		public unsafe static float GetRMSVolume(in NativeArray<float> array)
		{
			return GetRMSVolume((float*)array.GetUnsafeReadOnlyPtr(), array.Length);
		}

		[BurstCompile]
		private unsafe static float GetRMSVolume(float* array, int len)
		{
			return GetRMSVolume_00000006$BurstDirectCall.Invoke(array, len);
		}

		public unsafe static void CopyRingBuffer(in NativeArray<float> input, out NativeArray<float> output, int startSrcIndex)
		{
			output = new NativeArray<float>(input.Length, Allocator.Temp);
			CopyRingBuffer((float*)input.GetUnsafeReadOnlyPtr(), (float*)output.GetUnsafePtr(), input.Length, startSrcIndex);
		}

		[BurstCompile]
		private unsafe static void CopyRingBuffer(float* input, float* output, int len, int startSrcIndex)
		{
			CopyRingBuffer_00000008$BurstDirectCall.Invoke(input, output, len, startSrcIndex);
		}

		public unsafe static void Normalize(ref NativeArray<float> array, float value = 1f)
		{
			Normalize((float*)array.GetUnsafePtr(), array.Length, value);
		}

		[BurstCompile]
		private unsafe static void Normalize(float* array, int len, float value = 1f)
		{
			Normalize_0000000A$BurstDirectCall.Invoke(array, len, value);
		}

		public unsafe static void LowPassFilter(ref NativeArray<float> data, float sampleRate, float cutoff, float range)
		{
			cutoff = (cutoff - range) / sampleRate;
			range /= sampleRate;
			NativeArray<float> nativeArray = new NativeArray<float>(data, Allocator.Temp);
			int num = (int)math.round(3.1f / range);
			if ((num + 1) % 2 == 0)
			{
				num++;
			}
			NativeArray<float> nativeArray2 = new NativeArray<float>(num, Allocator.Temp);
			LowPassFilter((float*)data.GetUnsafePtr(), data.Length, cutoff, (float*)nativeArray.GetUnsafeReadOnlyPtr(), (float*)nativeArray2.GetUnsafePtr(), num);
			nativeArray.Dispose();
			nativeArray2.Dispose();
		}

		[BurstCompile]
		private unsafe static void LowPassFilter(float* data, int len, float cutoff, float* tmp, float* b, int bLen)
		{
			LowPassFilter_0000000C$BurstDirectCall.Invoke(data, len, cutoff, tmp, b, bLen);
		}

		public unsafe static void DownSample(in NativeArray<float> input, out NativeArray<float> output, int sampleRate, int targetSampleRate)
		{
			if (sampleRate <= targetSampleRate)
			{
				output = new NativeArray<float>(input, Allocator.Temp);
			}
			else if (sampleRate % targetSampleRate == 0)
			{
				int num = sampleRate / targetSampleRate;
				output = new NativeArray<float>(input.Length / num, Allocator.Temp);
				DownSample1((float*)input.GetUnsafeReadOnlyPtr(), (float*)output.GetUnsafePtr(), output.Length, num);
			}
			else
			{
				float num2 = (float)sampleRate / (float)targetSampleRate;
				int length = (int)math.round((float)input.Length / num2);
				output = new NativeArray<float>(length, Allocator.Temp);
				DownSample2((float*)input.GetUnsafeReadOnlyPtr(), input.Length, (float*)output.GetUnsafePtr(), output.Length, num2);
			}
		}

		[BurstCompile]
		private unsafe static void DownSample1(float* input, float* output, int outputLen, int skip)
		{
			DownSample1_0000000E$BurstDirectCall.Invoke(input, output, outputLen, skip);
		}

		[BurstCompile]
		private unsafe static void DownSample2(float* input, int inputLen, float* output, int outputLen, float df)
		{
			DownSample2_0000000F$BurstDirectCall.Invoke(input, inputLen, output, outputLen, df);
		}

		public unsafe static void PreEmphasis(ref NativeArray<float> data, float p)
		{
			NativeArray<float> nativeArray = new NativeArray<float>(data, Allocator.Temp);
			PreEmphasis((float*)data.GetUnsafePtr(), (float*)nativeArray.GetUnsafeReadOnlyPtr(), data.Length, p);
			nativeArray.Dispose();
		}

		[BurstCompile]
		private unsafe static void PreEmphasis(float* data, float* tmp, int len, float p)
		{
			PreEmphasis_00000011$BurstDirectCall.Invoke(data, tmp, len, p);
		}

		public unsafe static void HammingWindow(ref NativeArray<float> array)
		{
			HammingWindow((float*)array.GetUnsafePtr(), array.Length);
		}

		[BurstCompile]
		private unsafe static void HammingWindow(float* array, int len)
		{
			HammingWindow_00000013$BurstDirectCall.Invoke(array, len);
		}

		public unsafe static void ZeroPadding(ref NativeArray<float> data, out NativeArray<float> dataWithPadding)
		{
			int length = data.Length;
			dataWithPadding = new NativeArray<float>(length * 2, Allocator.Temp);
			NativeSlice<float> nativeSlice = new NativeSlice<float>(dataWithPadding, 0, length / 2);
			UnsafeUtility.MemSet(nativeSlice.GetUnsafePtr(), 0, 4 * nativeSlice.Length);
			new NativeSlice<float>(dataWithPadding, length / 2, length).CopyFrom(data);
			UnsafeUtility.MemSet(new NativeSlice<float>(dataWithPadding, length * 3 / 2, length / 2).GetUnsafePtr(), 0, 4 * nativeSlice.Length);
		}

		public unsafe static void FFT(in NativeArray<float> data, out NativeArray<float> spectrum)
		{
			int length = data.Length;
			spectrum = new NativeArray<float>(length, Allocator.Temp);
			FFT((float*)data.GetUnsafePtr(), (float*)spectrum.GetUnsafePtr(), length);
		}

		[BurstCompile]
		private unsafe static void FFT(float* data, float* spectrum, int N)
		{
			FFT_00000016$BurstDirectCall.Invoke(data, spectrum, N);
		}

		[BurstCompile]
		private unsafe static void _FFT(float* spectrumRe, float* spectrumIm, int N)
		{
			_FFT_00000017$BurstDirectCall.Invoke(spectrumRe, spectrumIm, N);
		}

		public unsafe static void MelFilterBank(in NativeArray<float> spectrum, out NativeArray<float> melSpectrum, float sampleRate, int melDiv)
		{
			melSpectrum = new NativeArray<float>(melDiv, Allocator.Temp);
			MelFilterBank((float*)spectrum.GetUnsafeReadOnlyPtr(), (float*)melSpectrum.GetUnsafePtr(), spectrum.Length, sampleRate, melDiv);
		}

		[BurstCompile]
		private unsafe static void MelFilterBank(float* spectrum, float* melSpectrum, int len, float sampleRate, int melDiv)
		{
			MelFilterBank_00000019$BurstDirectCall.Invoke(spectrum, melSpectrum, len, sampleRate, melDiv);
		}

		public unsafe static void PowerToDb(ref NativeArray<float> array)
		{
			PowerToDb((float*)array.GetUnsafePtr(), array.Length);
		}

		[BurstCompile]
		private unsafe static void PowerToDb(float* array, int len)
		{
			PowerToDb_0000001B$BurstDirectCall.Invoke(array, len);
		}

		[BurstCompile]
		private static float ToMel(float hz, bool slaney = false)
		{
			return ToMel_0000001C$BurstDirectCall.Invoke(hz, slaney);
		}

		[BurstCompile]
		private static float ToHz(float mel, bool slaney = false)
		{
			return ToHz_0000001D$BurstDirectCall.Invoke(mel, slaney);
		}

		public unsafe static void DCT(in NativeArray<float> spectrum, out NativeArray<float> cepstrum)
		{
			cepstrum = new NativeArray<float>(spectrum.Length, Allocator.Temp);
			DCT((float*)spectrum.GetUnsafeReadOnlyPtr(), (float*)cepstrum.GetUnsafePtr(), spectrum.Length);
		}

		[BurstCompile]
		private unsafe static void DCT(float* spectrum, float* cepstrum, int len)
		{
			DCT_0000001F$BurstDirectCall.Invoke(spectrum, cepstrum, len);
		}

		public unsafe static float Norm(in NativeArray<float> array)
		{
			return Norm((float*)array.GetUnsafeReadOnlyPtr(), array.Length);
		}

		public unsafe static float Norm(in NativeSlice<float> slice)
		{
			return Norm((float*)slice.GetUnsafeReadOnlyPtr(), slice.Length);
		}

		[BurstCompile]
		private unsafe static float Norm(float* array, int len)
		{
			return Norm_00000022$BurstDirectCall.Invoke(array, len);
		}

		[MethodImpl((MethodImplOptions)256)]
		[BurstCompile]
		internal unsafe static float GetMaxValue$BurstManaged(float* array, int len)
		{
			float num = 0f;
			for (int i = 0; i < len; i++)
			{
				num = math.max(num, math.abs(array[i]));
			}
			return num;
		}

		[MethodImpl((MethodImplOptions)256)]
		[BurstCompile]
		internal unsafe static float GetRMSVolume$BurstManaged(float* array, int len)
		{
			float num = 0f;
			for (int i = 0; i < len; i++)
			{
				num += array[i] * array[i];
			}
			return math.sqrt(num / (float)len);
		}

		[MethodImpl((MethodImplOptions)256)]
		[BurstCompile]
		internal unsafe static void CopyRingBuffer$BurstManaged(float* input, float* output, int len, int startSrcIndex)
		{
			for (int i = 0; i < len; i++)
			{
				output[i] = input[(startSrcIndex + i) % len];
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[BurstCompile]
		internal unsafe static void Normalize$BurstManaged(float* array, int len, float value = 1f)
		{
			float maxValue = GetMaxValue(array, len);
			if (!(maxValue < 1.1920929E-07f))
			{
				float num = value / maxValue;
				for (int i = 0; i < len; i++)
				{
					array[i] *= num;
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[BurstCompile]
		internal unsafe static void LowPassFilter$BurstManaged(float* data, int len, float cutoff, float* tmp, float* b, int bLen)
		{
			for (int i = 0; i < bLen; i++)
			{
				float num = (float)i - (float)(bLen - 1) / 2f;
				float num2 = MathF.PI * 2f * cutoff * num;
				b[i] = 2f * cutoff * math.sin(num2) / num2;
			}
			for (int j = 0; j < len; j++)
			{
				for (int k = 0; k < bLen; k++)
				{
					if (j - k >= 0)
					{
						data[j] += b[k] * tmp[j - k];
					}
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[BurstCompile]
		internal unsafe static void DownSample1$BurstManaged(float* input, float* output, int outputLen, int skip)
		{
			for (int i = 0; i < outputLen; i++)
			{
				output[i] = input[i * skip];
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[BurstCompile]
		internal unsafe static void DownSample2$BurstManaged(float* input, int inputLen, float* output, int outputLen, float df)
		{
			for (int i = 0; i < outputLen; i++)
			{
				float num = df * (float)i;
				int num2 = (int)math.floor(num);
				int num3 = math.min(num2, inputLen - 1);
				float s = num - (float)num2;
				float x = input[num2];
				float y = input[num3];
				output[i] = math.lerp(x, y, s);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[BurstCompile]
		internal unsafe static void PreEmphasis$BurstManaged(float* data, float* tmp, int len, float p)
		{
			for (int i = 1; i < len; i++)
			{
				data[i] = tmp[i] - p * tmp[i - 1];
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[BurstCompile]
		internal unsafe static void HammingWindow$BurstManaged(float* array, int len)
		{
			for (int i = 0; i < len; i++)
			{
				float num = (float)i / (float)(len - 1);
				array[i] *= 0.54f - 0.46f * math.cos(MathF.PI * 2f * num);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[BurstCompile]
		internal unsafe static void FFT$BurstManaged(float* data, float* spectrum, int N)
		{
			NativeArray<float> nativeArray = new NativeArray<float>(N, Allocator.Temp);
			NativeArray<float> nativeArray2 = new NativeArray<float>(N, Allocator.Temp);
			for (int i = 0; i < N; i++)
			{
				nativeArray[i] = data[i];
			}
			_FFT((float*)nativeArray.GetUnsafePtr(), (float*)nativeArray2.GetUnsafePtr(), N);
			for (int j = 0; j < N; j++)
			{
				float x = nativeArray[j];
				float y = nativeArray2[j];
				spectrum[j] = math.length(new float2(x, y));
			}
			nativeArray.Dispose();
			nativeArray2.Dispose();
		}

		[MethodImpl((MethodImplOptions)256)]
		[BurstCompile]
		internal unsafe static void _FFT$BurstManaged(float* spectrumRe, float* spectrumIm, int N)
		{
			if (N >= 2)
			{
				NativeArray<float> nativeArray = new NativeArray<float>(N / 2, Allocator.Temp);
				NativeArray<float> nativeArray2 = new NativeArray<float>(N / 2, Allocator.Temp);
				NativeArray<float> nativeArray3 = new NativeArray<float>(N / 2, Allocator.Temp);
				NativeArray<float> nativeArray4 = new NativeArray<float>(N / 2, Allocator.Temp);
				for (int i = 0; i < N / 2; i++)
				{
					nativeArray[i] = spectrumRe[i * 2];
					nativeArray2[i] = spectrumIm[i * 2];
					nativeArray3[i] = spectrumRe[i * 2 + 1];
					nativeArray4[i] = spectrumIm[i * 2 + 1];
				}
				_FFT((float*)nativeArray.GetUnsafePtr(), (float*)nativeArray2.GetUnsafePtr(), N / 2);
				_FFT((float*)nativeArray3.GetUnsafePtr(), (float*)nativeArray4.GetUnsafePtr(), N / 2);
				for (int j = 0; j < N / 2; j++)
				{
					float num = nativeArray[j];
					float num2 = nativeArray2[j];
					float num3 = nativeArray3[j];
					float num4 = nativeArray4[j];
					float x = MathF.PI * -2f * (float)j / (float)N;
					float2 float5 = new float2(math.cos(x), math.sin(x));
					float5 = new float2(float5.x * num3 - float5.y * num4, float5.x * num4 + float5.y * num3);
					spectrumRe[j] = num + float5.x;
					spectrumIm[j] = num2 + float5.y;
					spectrumRe[N / 2 + j] = num - float5.x;
					spectrumIm[N / 2 + j] = num2 - float5.y;
				}
				nativeArray.Dispose();
				nativeArray2.Dispose();
				nativeArray3.Dispose();
				nativeArray4.Dispose();
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[BurstCompile]
		internal unsafe static void MelFilterBank$BurstManaged(float* spectrum, float* melSpectrum, int len, float sampleRate, int melDiv)
		{
			float num = sampleRate / 2f;
			float num2 = ToMel(num);
			int num3 = len / 2;
			float num4 = num / (float)num3;
			float num5 = num2 / (float)(melDiv + 1);
			for (int i = 0; i < melDiv; i++)
			{
				float mel = num5 * (float)i;
				float mel2 = num5 * (float)(i + 1);
				float mel3 = num5 * (float)(i + 2);
				float num6 = ToHz(mel);
				float num7 = ToHz(mel2);
				float num8 = ToHz(mel3);
				int num9 = (int)math.ceil(num6 / num4);
				int num10 = (int)math.round(num7 / num4);
				int num11 = (int)math.floor(num8 / num4);
				float num12 = 0f;
				for (int j = num9 + 1; j <= num11; j++)
				{
					float num13 = num4 * (float)j;
					float num14 = ((j < num10) ? ((num13 - num6) / (num7 - num6)) : ((num8 - num13) / (num8 - num7)));
					num14 /= (num8 - num6) * 0.5f;
					num12 += num14 * spectrum[j];
				}
				melSpectrum[i] = num12;
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[BurstCompile]
		internal unsafe static void PowerToDb$BurstManaged(float* array, int len)
		{
			for (int i = 0; i < len; i++)
			{
				array[i] = 10f * math.log10(array[i]);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[BurstCompile]
		internal static float ToMel$BurstManaged(float hz, bool slaney = false)
		{
			return (slaney ? 2595f : 1127f) * math.log(hz / 700f + 1f);
		}

		[MethodImpl((MethodImplOptions)256)]
		[BurstCompile]
		internal static float ToHz$BurstManaged(float mel, bool slaney = false)
		{
			float num = (slaney ? 2595f : 1127f);
			return 700f * (math.exp(mel / num) - 1f);
		}

		[MethodImpl((MethodImplOptions)256)]
		[BurstCompile]
		internal unsafe static void DCT$BurstManaged(float* spectrum, float* cepstrum, int len)
		{
			float num = MathF.PI / (float)len;
			for (int i = 0; i < len; i++)
			{
				float num2 = 0f;
				for (int j = 0; j < len; j++)
				{
					float x = ((float)j + 0.5f) * (float)i * num;
					num2 += spectrum[j] * math.cos(x);
				}
				cepstrum[i] = num2;
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[BurstCompile]
		internal unsafe static float Norm$BurstManaged(float* array, int len)
		{
			float num = 0f;
			for (int i = 0; i < len; i++)
			{
				float num2 = array[i];
				num += num2 * num2;
			}
			return math.sqrt(num);
		}
	}
}
