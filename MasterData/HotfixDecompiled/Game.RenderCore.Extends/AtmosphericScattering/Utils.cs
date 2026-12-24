namespace AtmosphericScattering
{
	public static class Utils
	{
		public unsafe static void CheckOrCreateLUT(ref RenderTexture targetLUT, Vector2Int size, RenderTextureFormat format)
		{
						goto __obf_state_77_default;
			__obf_state_77_5:
				((RenderTexture)(targetLUT)).Release();
				goto IL_0154;
			__obf_state_77_default:
				if (!(UnityEngine.Object)(targetLUT) == (UnityEngine.Object)(null))
				{
					goto __obf_state_77_3;
				}
				goto IL_005b;
			__obf_state_77_3:
				if (((Texture)(targetLUT)).width != ((Vector2Int*)((nint)(&size)))->x)
				{
					goto __obf_state_77_0;
				}
				return;
			__obf_state_77_2:
				{
					RenderTexture renderTexture = new RenderTexture(((Vector2Int*)((nint)(&size)))->x, ((Vector2Int*)((nint)(&size)))->y, ExprUtility.Multiply((-1691519837), (0)), format, (RenderTextureReadWrite)(1));
					((RenderTexture)(renderTexture)).useMipMap = (((byte)(0))) != 0;
					((Texture)(renderTexture)).filterMode = (FilterMode)(1);
					((RenderTexture)(renderTexture)).enableRandomWrite = (((byte)(1))) != 0;
					((RenderTexture)(renderTexture)).Create();
					targetLUT = renderTexture;
					return;
				}
			__obf_state_77_1:
				if ((UnityEngine.Object)(targetLUT) != (UnityEngine.Object)(null))
				{
					goto __obf_state_77_5;
				}
				goto IL_0154;
			__obf_state_77_0:
				{
					if (((Texture)(targetLUT)).height != ((Vector2Int*)((nint)(&size)))->y)
					{
						goto IL_005b;
					}
					return;
				}
			IL_005b:
				goto __obf_state_77_1;
			IL_0154:
				goto __obf_state_77_2;


		}

		public static void ReadRTpixelsBackToCPU(RenderTexture src, Texture2D dst)
		{
			RenderTexture renderTexture = RenderTexture.active;
			RenderTexture.active = (RenderTexture)(src);
			((Texture2D)(dst)).ReadPixels((new Rect(1913848805, 1913848805, ((Texture)(dst)).width, ((Texture)(dst)).height)), (0), (ExprUtility.Multiply((-1691519837), (0))));
			RenderTexture.active = (RenderTexture)(renderTexture);
		}

		public unsafe static void Dispatch(ComputeShader cs, int kernel, Vector2Int lutSize)
		{
			int num = 0;
			uint num2 = default;
			uint num3 = default;
			uint num4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!(UnityEngine.Object)(cs) == (UnityEngine.Object)(null)) ? 2 : 1);
					break;
				case 1:
					UnityEngine.Debug.LogWarningFormat((string)("Computer shader for precompute scattering lut is empty"), (Array.Empty<object>()));
					return;
				case 2:
					((ComputeShader)(cs)).GetKernelThreadGroupSizes((kernel), out *(uint*)((UIntPtr)(&num2)), out *(uint*)((UIntPtr)(&num3)), out *(uint*)((UIntPtr)(&num4)));
					((ComputeShader)(cs)).Dispatch((kernel), (ExprUtility.Divide((((Vector2Int*)((nint)(&lutSize)))->x), ((int)num2))), (ExprUtility.Divide((((Vector2Int*)((nint)(&lutSize)))->y), ((int)num3))), (ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				}
			}
		}

		public static void HDRToColorIntendity(Color hdr, out Color color, out float intensity)
		{
			intensity = Mathf.Ceil((Mathf.Max((hdr.r), (Mathf.Max((hdr.g), (hdr.b))))));
			color = (hdr) / (intensity);
		}
	}
}
