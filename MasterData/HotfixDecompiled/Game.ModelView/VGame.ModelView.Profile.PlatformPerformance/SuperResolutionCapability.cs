namespace VGame.ModelView.Profile.PlatformPerformance
{
	public static class SuperResolutionCapability
	{
		private static GpuVendor? _cachedVendor;

		private static bool? _cachedXeSS;

		private static bool? _cachedDLSS;

		private static SuperResolutionFailureReason _cachedDLSSReason;

		private static bool? _cachedFSR;

		private static bool? _cachedSGSR;

		private static int _cachedMsaaProbedMask;

		private static int _cachedMsaaSupportedMask;

		public static GpuVendor GetGpuVendor()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return _cachedVendor.Value;
				default:
					num = (_cachedVendor.HasValue ? 1 : 2);
					break;
				case 2:
					_cachedVendor = SuperResolutionCapability.DetectGpuVendor();
					return _cachedVendor.Value;
				}
			}
		}

		private static GpuVendor DetectGpuVendor()
		{
			int num = 24;
			string text2 = default;
			string text = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				string text4;
				string text3;
				switch (num)
				{
				case 13:
					if (text2.Contains("mali"))
					{
						goto IL_02f2;
					}
					num = 15;
					break;
				case 1:
					if (text2.Contains("arc "))
					{
						goto IL_0295;
					}
					num = 2;
					break;
				case 14:
					if (!text2.Contains("rtx"))
					{
						num = 5;
						break;
					}
					goto IL_00c4;
				case 11:
					if (!text.Contains("amd"))
					{
						num = 12;
						break;
					}
					goto IL_00ac;
				case 7:
					text = ((string)obj).ToLowerInvariant();
					text4 = SystemInfo.graphicsDeviceName;
					if (text4 == null)
					{
						obj2 = text4;
						num = 27;
						break;
					}
					goto IL_0401;
				case 4:
					return (GpuVendor)ExprUtility.Xor((-2097817526), (-2097817525));
				case 20:
					if (!text2.Contains("powervr"))
					{
						num = 23;
						break;
					}
					goto IL_0085;
				case 27:
					text4 = string.Empty;
					goto IL_0401;
				case 9:
					if (!text.Contains("advanced micro"))
					{
						num = 25;
						break;
					}
					goto IL_00ac;
				case 23:
					if (!text.Contains("apple"))
					{
						num = 26;
						break;
					}
					goto IL_0320;
				case 18:
					if (text2.Contains("snapdragon"))
					{
						goto IL_011b;
					}
					num = 3;
					break;
				case 22:
					if (!text2.Contains("geforce"))
					{
						num = 14;
						break;
					}
					goto IL_00c4;
				case 8:
					if (text2.Contains("amd "))
					{
						goto IL_00ac;
					}
					num = 28;
					break;
				case 26:
					if (!text2.Contains("apple"))
					{
						num = 6;
						break;
					}
					goto IL_0320;
				case 0:
					return (GpuVendor)ExprUtility.Add((2018297415), (-2018297411));
				case 2:
					if (!text.Contains("qualcomm"))
					{
						num = 10;
						break;
					}
					goto IL_011b;
				case 19:
					text2 = ((string)obj2).ToLowerInvariant();
					if (!text.Contains("nvidia"))
					{
						num = 16;
						break;
					}
					goto IL_00c4;
				case 16:
					if (!text2.Contains("nvidia"))
					{
						num = 22;
						break;
					}
					goto IL_00c4;
				case 15:
					if (!text.Contains("imagination"))
					{
						num = 20;
						break;
					}
					goto IL_0085;
				case 17:
					if (!text2.Contains("intel"))
					{
						num = 1;
						break;
					}
					goto IL_0295;
				case 3:
					if (!text.Contains("arm"))
					{
						num = 13;
						break;
					}
					goto IL_02f2;
				case 28:
					if (!text.Contains("intel"))
					{
						num = 17;
						break;
					}
					goto IL_0295;
				case 5:
					if (!text2.Contains("gtx"))
					{
						num = 11;
						break;
					}
					goto IL_00c4;
				case 25:
					if (!text2.Contains("radeon"))
					{
						num = 8;
						break;
					}
					goto IL_00ac;
				case 10:
					if (!text2.Contains("adreno"))
					{
						num = 18;
						break;
					}
					goto IL_011b;
				default:
					text3 = SystemInfo.graphicsDeviceVendor;
					if (text3 == null)
					{
						obj = text3;
						num = 21;
						break;
					}
					goto IL_03e8;
				case 21:
					text3 = string.Empty;
					goto IL_03e8;
				case 12:
					if (!text.Contains("ati"))
					{
						num = 9;
						break;
					}
					goto IL_00ac;
				case 6:
					{
						return (GpuVendor)ExprUtility.Multiply((-1691519837), (0));
					}
					IL_0320:
					num = 0;
					break;
					IL_03e8:
					obj = text3;
					num = 7;
					break;
					IL_00c4:
					num = 4;
					break;
					IL_0085:
					return (GpuVendor)7;
					IL_0295:
					return (GpuVendor)3;
					IL_0401:
					obj2 = text4;
					num = 19;
					break;
					IL_02f2:
					return (GpuVendor)6;
					IL_00ac:
					return (GpuVendor)2;
					IL_011b:
					return (GpuVendor)5;
				}
			}
		}

		public static bool IsDesktopPlatform()
		{
			return (byte)(0) != 0;
		}

		public static bool IsMobilePlatform()
		{
			return (Application.isEditor ? 1 : 0) == 0;
		}

		public static bool IsXeSSSupported()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = (_cachedXeSS.HasValue ? 1 : 0);
					break;
				case 1:
					return _cachedXeSS.Value;
				case 0:
					_cachedXeSS = SuperResolutionCapability.DetectXeSSSupported();
					return _cachedXeSS.Value;
				}
			}
		}

		private static bool DetectXeSSSupported()
		{
			return (byte)(0) != 0;
		}

		public static bool IsDLSSSupported(out SuperResolutionFailureReason reason)
		{
						goto __obf_state_1159_default;
			__obf_state_1159_0:
				_cachedDLSSReason = SuperResolutionCapability.DetectDLSSSupported();
				_cachedDLSS = _cachedDLSSReason == (SuperResolutionFailureReason)(0);
				goto IL_0057;
			__obf_state_1159_default:
				if (!_cachedDLSS.HasValue)
				{
					goto __obf_state_1159_0;
				}
				goto IL_0057;
			__obf_state_1159_1:
				{
					reason = _cachedDLSSReason;
					return _cachedDLSS.Value;
				}
			IL_0057:
				goto __obf_state_1159_1;


		}

		public unsafe static bool IsDLSSSupported()
		{
			SuperResolutionFailureReason superResolutionFailureReason = default;
			return SuperResolutionCapability.IsDLSSSupported(out *(SuperResolutionFailureReason*)((UIntPtr)(&superResolutionFailureReason)));
		}

		public static void InvalidateDLSS()
		{
			_cachedDLSS = null;
		}

		private static SuperResolutionFailureReason DetectDLSSSupported()
		{
			return (SuperResolutionFailureReason)(1);
		}

		public static bool IsSGSRSupported()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return _cachedSGSR.Value;
				default:
					num = (_cachedSGSR.HasValue ? 1 : 0);
					break;
				case 0:
					_cachedSGSR = SuperResolutionCapability.DetectSGSRSupported();
					return _cachedSGSR.Value;
				}
			}
		}

		private static bool DetectSGSRSupported()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				default:
					num = ((Application.platform == (RuntimePlatform)(11)) ? 5 : 1);
					break;
				case 5:
					num = (SystemInfo.supportsRenderTextures ? 4 : 2);
					break;
				case 4:
					num = ((SystemInfo.graphicsShaderLevel < 45) ? 0 : 6);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public static bool IsMSAASupported(int sampleCount)
		{
			int num = 4;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 5:
					if (sampleCount != 2)
					{
						num = 2;
						break;
					}
					goto IL_0080;
				case 6:
					if (sampleCount != 8)
					{
						num = 3;
						break;
					}
					goto IL_0080;
				case 0:
					num4 = ExprUtility.ShiftLeft((1), (ExprUtility.And((sampleCount), (31))));
					num = ((ExprUtility.And((_cachedMsaaProbedMask), (num4)) == 0) ? 8 : 7);
					break;
				case 2:
					if (sampleCount != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 6;
						break;
					}
					goto IL_0080;
				case 7:
					return (uint)ExprUtility.And((_cachedMsaaSupportedMask), (num4)) > (uint)ExprUtility.Multiply((-1691519837), (0));
				case 8:
					num3 = (SuperResolutionCapability.DetectMSAASupported((sampleCount)) ? 1 : 0);
					_cachedMsaaProbedMask |= num4;
					if (num3 != 0)
					{
						num2 = num3;
						num = 1;
						break;
					}
					goto IL_01b1;
				default:
					num = ((sampleCount > ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 9);
					break;
				case 1:
					num3 = num2;
					_cachedMsaaSupportedMask = ExprUtility.Or((_cachedMsaaSupportedMask), (num4));
					goto IL_01b1;
				case 10:
					{
						return (byte)num2 != 0;
					}
					IL_0080:
					num = 0;
					break;
					IL_01b1:
					num2 = num3;
					num = 10;
					break;
				}
			}
		}

		private static bool DetectMSAASupported(int sampleCount)
		{
			int num = 5;
			string text = default;
			GpuVendor gpuVendor = default;
			int num3 = default;
			object obj = default;
			while (true)
			{
				string text2;
				int num2;
				switch (num)
				{
				case 13:
					if (!text.Contains("arc("))
					{
						num = 16;
						break;
					}
					goto IL_0081;
				case 2:
					if (gpuVendor == (GpuVendor)3)
					{
						num = 11;
						break;
					}
					goto IL_0331;
				case 22:
					if (num3 == 0)
					{
						num = 27;
						break;
					}
					goto IL_0331;
				case 25:
					return SuperResolutionCapability.ProbeMSAARenderTexture((sampleCount));
				case 20:
					text2 = string.Empty;
					goto IL_035e;
				case 3:
					return SuperResolutionCapability.ProbeMSAARenderTexture((sampleCount));
				case 19:
					return (byte)(0) != 0;
				case 12:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_036a;
				case 26:
					text = ((string)obj).ToLowerInvariant();
					if (!text.Contains("arc "))
					{
						num = 13;
						break;
					}
					goto IL_0081;
				case 11:
					text2 = SystemInfo.graphicsDeviceName;
					if (text2 == null)
					{
						obj = text2;
						num = 20;
						break;
					}
					goto IL_035e;
				case 9:
					num = ((sampleCount == 4) ? 7 : 10);
					break;
				default:
					num = ((SystemInfo.supportsMultisampledTextures != 0) ? 21 : 17);
					break;
				case 27:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 23:
					num = ((gpuVendor == (GpuVendor)7) ? 19 : 24);
					break;
				case 4:
					return (byte)(0) != 0;
				case 21:
					gpuVendor = SuperResolutionCapability.GetGpuVendor();
					num = ((!SuperResolutionCapability.IsDesktopPlatform()) ? 15 : 8);
					break;
				case 17:
					return (byte)(0) != 0;
				case 8:
					if (sampleCount != 2)
					{
						num = 0;
						break;
					}
					goto IL_0242;
				case 7:
					num = ((gpuVendor == (GpuVendor)7) ? 4 : 3);
					break;
				case 1:
					num = ((sampleCount == 8) ? 2 : 18);
					break;
				case 15:
					num = ((sampleCount == 2) ? 23 : 9);
					break;
				case 14:
					return SuperResolutionCapability.ProbeMSAARenderTexture((sampleCount));
				case 6:
					num2 = (text.Contains("alchemist") ? 1 : 0);
					goto IL_036a;
				case 0:
					if (sampleCount != 4)
					{
						num = 1;
						break;
					}
					goto IL_0242;
				case 24:
					return SuperResolutionCapability.ProbeMSAARenderTexture((sampleCount));
				case 16:
					if (!text.Contains("battlemage"))
					{
						num = 6;
						break;
					}
					goto IL_0081;
				case 18:
					return (byte)(0) != 0;
				case 10:
					{
						return (byte)(0) != 0;
					}
					IL_0081:
					num = 12;
					break;
					IL_0331:
					num = 14;
					break;
					IL_036a:
					num3 = num2;
					num = 22;
					break;
					IL_0242:
					num = 25;
					break;
					IL_035e:
					obj = text2;
					num = 26;
					break;
				}
			}
		}

		private unsafe static bool ProbeMSAARenderTexture(int sampleCount)
		{
			switch (0)
			{
			default:
				Log.LogInfo((string)("ProbeMSAARenderTexture : {0}"), (sampleCount));
				try
				{
					int num = 1;
					RenderTexture renderTexture = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							return (byte)(0) != 0;
						case 2:
						{
							bool result = ((((RenderTexture)(renderTexture)).antiAliasing < sampleCount) ? 1 : 0) == 0;
							RenderTexture.ReleaseTemporary((RenderTexture)(renderTexture));
							return result;
						}
						}
						RenderTextureDescriptor renderTextureDescriptor = new RenderTextureDescriptor(ExprUtility.Add((2018297415), (-2018297411)), 4, (RenderTextureFormat)7, 0);
						((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->msaaSamples = (sampleCount);
						((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->useMipMap = (((byte)(0))) != 0;
						((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->autoGenerateMips = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						renderTexture = RenderTexture.GetTemporary((renderTextureDescriptor));
						num = ((UnityEngine.Object)(renderTexture) == (UnityEngine.Object)(null) ? 0 : 2);
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					default:
					{
						Exception ex2 = ex;
						Log.LogWarning((string)("[SuperResolutionCapability] ProbeMSAARenderTexture sampleCount={0} 失败：{1}"), (sampleCount), (string)(ex2.Message));
						return (byte)(0) != 0;
					}
					}
				}
			}
		}

		public static string DumpInfo()
		{
			return ZString.Format((string)("GPU={0} Device={1} Gfx={2} Compute={3} DLSS={7} XeSS={4} SGSR2={5} MetalFX={6}"), (GpuVendor)((int)SuperResolutionCapability.GetGpuVendor()), (string)(SystemInfo.graphicsDeviceName), (GraphicsDeviceType)((int)SystemInfo.graphicsDeviceType), ((SystemInfo.supportsComputeShaders ? ((byte)1) : ((byte)0))) != 0, ((SuperResolutionCapability.IsXeSSSupported() ? ((byte)1) : ((byte)0))) != 0, ((SuperResolutionCapability.IsSGSRSupported() ? ((byte)1) : ((byte)0))) != 0, ((SuperResolutionDetailUtil.IsMetalFXSupported() ? ((byte)1) : ((byte)0))) != 0, ((SuperResolutionCapability.IsDLSSSupported() ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
