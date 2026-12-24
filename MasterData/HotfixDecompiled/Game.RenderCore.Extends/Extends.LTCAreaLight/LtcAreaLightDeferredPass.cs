namespace Extends.LTCAreaLight
{
	internal sealed class LtcAreaLightDeferredPass : ScriptableRenderPass, IDisposable
	{
		private static readonly int DeferredLightIndexId = Shader.PropertyToID((string)("_LtcDeferredLightIndex"));

		private static readonly int GBuffer0Id = Shader.PropertyToID((string)("_GBuffer0"));

		private static readonly int GBuffer1Id = Shader.PropertyToID((string)("_GBuffer1"));

		private static readonly int GBuffer2Id = Shader.PropertyToID((string)("_GBuffer2"));

		private readonly ProfilingSampler _profilingSampler;

		private readonly Material _material;

		private readonly Mesh _sphereMesh;

		private UniversalRenderer _renderer;

		private RTHandle _gBuffer0;

		private RTHandle _gBuffer1;

		private RTHandle _gBuffer2;

		private bool _hasValidTargets;

		public bool IsValid
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (UnityEngine.Object)(_sphereMesh) != (UnityEngine.Object)(null);
					case 1:
						return (byte)(0) != 0;
					}
					num = ((UnityEngine.Object)(_material) != (UnityEngine.Object)(null) ? 2 : 1);
				}
			}
		}

		public LtcAreaLightDeferredPass(Shader shader)
		{
			int num = 1;
			LtcAreaLightDeferredPass ltcAreaLightDeferredPass3 = default;
			LtcAreaLightDeferredPass ltcAreaLightDeferredPass = default;
			object material = default;
			while (true)
			{
				LtcAreaLightDeferredPass ltcAreaLightDeferredPass2;
				object obj;
				switch (num)
				{
				case 0:
					ltcAreaLightDeferredPass2 = ltcAreaLightDeferredPass3;
					obj = CoreUtils.CreateEngineMaterial((Shader)(shader));
					goto IL_0081;
				case 3:
					ltcAreaLightDeferredPass2 = ltcAreaLightDeferredPass3;
					obj = null;
					goto IL_0081;
				case 2:
					{
						ltcAreaLightDeferredPass._material = (Material)material;
						_sphereMesh = LtcAreaLightDeferredPass.CreateSphereMesh((12), (8));
						return;
					}
					IL_0081:
					material = obj;
					ltcAreaLightDeferredPass = ltcAreaLightDeferredPass2;
					num = 2;
					continue;
				}
				_profilingSampler = new ProfilingSampler("LTC Deferred Volumes");
				base..ctor();
				((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)(240);
				if (!(UnityEngine.Object)(shader) != (UnityEngine.Object)(null))
				{
					ltcAreaLightDeferredPass3 = this;
					num = 3;
				}
				else
				{
					ltcAreaLightDeferredPass3 = this;
					num = 0;
				}
			}
		}

		public void Setup(UniversalRenderer renderer)
		{
			_renderer = renderer;
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
						goto __obf_state_83_default;
			__obf_state_83_0:
				if (_gBuffer2 == null)
				{
					return;
				}
				goto __obf_state_83_1;
			__obf_state_83_2:
				if (_gBuffer1 != null)
				{
					goto __obf_state_83_0;
				}
				return;
			__obf_state_83_3:
				_gBuffer0 = ((UniversalRenderer)(_renderer)).GetGBufferRTHandle((ExprUtility.Multiply((-1691519837), (0))));
				_gBuffer1 = ((UniversalRenderer)(_renderer)).GetGBufferRTHandle((ExprUtility.Xor((-2097817526), (-2097817525))));
				_gBuffer2 = ((UniversalRenderer)(_renderer)).GetGBufferRTHandle((2));
				if (_gBuffer0 != null)
				{
					goto __obf_state_83_2;
				}
				return;
			__obf_state_83_default:
				_hasValidTargets = (byte)(0) != 0;
				if (_renderer == null)
				{
					return;
				}
				goto __obf_state_83_3;
			__obf_state_83_1:
				((ScriptableRenderPass)(this)).ConfigureTarget((RTHandle)(((ScriptableRenderer)(_renderer)).cameraColorTargetHandle), (RTHandle)(((ScriptableRenderer)(_renderer)).cameraDepthTargetHandle));
				((ScriptableRenderPass)(this)).ConfigureClear((ClearFlag)(0), (Color.clear));
				_hasValidTargets = (byte)(1) != 0;
				return;


		}

		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			int num = 1;
			int num2 = default;
			Vector3 vector = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((LtcAreaLightDeferredPass)(this)).IsValid)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					if (LtcAreaLightManager.UploadedSceneLightCount > 0)
					{
						num = 0;
						break;
					}
					return;
				default:
					if (!_hasValidTargets)
					{
						return;
					}
					num = 2;
					break;
				case 0:
				{
					CommandBuffer commandBuffer = CommandBufferPool.Get((string)("LTC Deferred Volumes"));
					ProfilingScope profilingScope = new ProfilingScope(commandBuffer, _profilingSampler);
					try
					{
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (LtcAreaLightManager.TryGetUploadedVolume((num2), out *(Vector3*)((UIntPtr)(&vector)), out *(float*)((UIntPtr)(&num3))))
								{
									num = 0;
									continue;
								}
								goto IL_01dd;
							default:
								((CommandBuffer)(commandBuffer)).SetGlobalTexture((GBuffer0Id), ((RTHandle)(_gBuffer0)));
								((CommandBuffer)(commandBuffer)).SetGlobalTexture((GBuffer1Id), ((RTHandle)(_gBuffer1)));
								((CommandBuffer)(commandBuffer)).SetGlobalTexture((GBuffer2Id), ((RTHandle)(_gBuffer2)));
								num2 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_01c1;
							case 0:
							{
								((CommandBuffer)(commandBuffer)).SetGlobalInt((DeferredLightIndexId), (num2));
								Matrix4x4 matrix4x = Matrix4x4.TRS((vector), (Quaternion.identity), ((Vector3.one) * (num3)));
								((CommandBuffer)(commandBuffer)).DrawMesh((Mesh)(_sphereMesh), (matrix4x), (Material)(_material), (0), (0));
								goto IL_01dd;
							}
							case 4:
								num2 += 1;
								goto IL_01c1;
							case 2:
								{
									if (num2 < LtcAreaLightManager.UploadedSceneLightCount)
									{
										num = 1;
										continue;
									}
									break;
								}
								IL_01dd:
								num = 4;
								continue;
								IL_01c1:
								num = 2;
								continue;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)profilingScope/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					}
					((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
					CommandBufferPool.Release((CommandBuffer)(commandBuffer));
					return;
				}
				}
			}
		}

		public void Dispose()
		{
			CoreUtils.Destroy((UnityEngine.Object)(_material));
			CoreUtils.Destroy((UnityEngine.Object)(_sphereMesh));
		}

		private static Mesh CreateSphereMesh(int longitudeSegments, int latitudeSegments)
		{
			int num = 0;
			int num7 = default;
			int num9 = default;
			int[] array2 = default;
			int num12 = default;
			int num2 = default;
			float num5 = default;
			float y = default;
			int num6 = default;
			Vector3[] array = default;
			int num21 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					num12 = 0;
					num7 = 0;
					goto IL_01af;
				case 4:
					num9 = 0;
					goto IL_0380;
				case 6:
				{
					int num8 = num7 * (longitudeSegments + (1)) + num9;
					int num10 = num8 + longitudeSegments + ExprUtility.Xor((-2097817526), (-2097817525));
					int[] array3 = array2;
					int num11 = num12;
					num12 = num11 + ExprUtility.Xor((-2097817526), (-2097817525));
					array3[num11] = num8;
					int[] array4 = array2;
					int num13 = num12;
					num12 = ExprUtility.Add((num13), (1));
					array4[num13] = num8 + (1);
					int[] array5 = array2;
					int num14 = num12;
					num12 = num14 + (1);
					array5[num14] = num10;
					int[] array6 = array2;
					int num15 = num12;
					num12 = num15 + (1);
					array6[num15] = ExprUtility.Add((num8), (ExprUtility.Xor((-2097817526), (-2097817525))));
					int[] array7 = array2;
					int num16 = num12;
					num12 = num16 + ExprUtility.Xor((-2097817526), (-2097817525));
					array7[num16] = num10 + (1);
					int[] array8 = array2;
					int num17 = num12;
					num12 = num17 + ExprUtility.Xor((-2097817526), (-2097817525));
					array8[num17] = num10;
					num9 += 1;
					goto IL_0380;
				}
				case 9:
				{
					float num3 = (float)num2 / (float)latitudeSegments;
					float num4 = ExprUtility.Multiply((494748015), (num3));
					num5 = Mathf.Sin((num4));
					y = Mathf.Cos((num4));
					num6 = 0;
					goto IL_0065;
				}
				default:
					array = new Vector3[ExprUtility.Multiply((longitudeSegments + (1)), (ExprUtility.Add((latitudeSegments), (1))))];
					array2 = new int[longitudeSegments * latitudeSegments * 6];
					num21 = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0077;
				case 5:
					num2 += 1;
					goto IL_0077;
				case 8:
					num7 += 1;
					goto IL_01af;
				case 1:
				{
					float num18 = ExprUtility.Divide((num6), (longitudeSegments));
					float num19 = -145561418 * num18;
					Vector3[] array9 = array;
					int num20 = num21;
					num21 = ExprUtility.Add((num20), (1));
					array9[num20] = new Vector3(num5 * Mathf.Cos((num19)), y, num5 * Mathf.Sin((num19)));
					num6 = ExprUtility.Add((num6), (1));
					goto IL_0065;
				}
				case 7:
					num = ((num6 <= longitudeSegments) ? 1 : 5);
					break;
				case 2:
					num = ((num9 < longitudeSegments) ? 6 : 8);
					break;
				case 10:
					num = ((num7 < latitudeSegments) ? 4 : 11);
					break;
				case 3:
					num = ((num2 <= latitudeSegments) ? 9 : 12);
					break;
				case 11:
					{
						Mesh mesh = new Mesh();
						((UnityEngine.Object)(mesh)).name = (string)("LTC Deferred Light Volume");
						((Mesh)(mesh)).vertices = (array);
						((Mesh)(mesh)).triangles = (array2);
						((UnityEngine.Object)(mesh)).hideFlags = (HideFlags)(61);
						((Mesh)(mesh)).RecalculateBounds();
						return mesh;
					}
					IL_0077:
					num = 3;
					break;
					IL_0065:
					num = 7;
					break;
					IL_0380:
					num = 2;
					break;
					IL_01af:
					num = 10;
					break;
				}
			}
		}
	}
}
