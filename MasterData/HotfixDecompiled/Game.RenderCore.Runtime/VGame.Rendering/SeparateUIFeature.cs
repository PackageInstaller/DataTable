namespace VGame.Rendering
{
	public class SeparateUIFeature : ScriptableRendererFeature
	{
		[SerializeField]
		private Shader m_premultipliedBlendShader;

		private static bool s_RuntimeEnabled;

		private static RenderTexture _separateUIRT;

		private SeparateUISaveBackgroundPass _savePass;

		private SeparateUIRestorePass _restorePass;

		public static bool RuntimeEnabled => s_RuntimeEnabled;

		public static RenderTexture SeparateUIRT => _separateUIRT;

		public static RenderTexture BackgroundRT => SeparateUISaveBackgroundPass._backgroundRT;

		public static long UITextureNativeHandle
		{
			get
			{
								goto __obf_state_102_default;
				__obf_state_102_0:
					return 0;
				__obf_state_102_default:
					if (!(UnityEngine.Object)(_separateUIRT) == (UnityEngine.Object)(null))
					{
						goto __obf_state_102_1;
					}
					goto IL_002e;
				__obf_state_102_1:
					if (((RenderTexture)(_separateUIRT)).IsCreated())
					{
						goto __obf_state_102_2;
					}
					goto IL_002e;
				__obf_state_102_2:
					{
						return (long)((Texture)(_separateUIRT)).GetNativeTexturePtr();
					}
				IL_002e:
					goto __obf_state_102_0;


			}
		}

		public static void SetRuntimeEnabled(bool enabled)
		{
			s_RuntimeEnabled = enabled;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		public static void ResetRuntimeState()
		{
			s_RuntimeEnabled = false;
		}

		public override void Create()
		{
						goto __obf_state_103_default;
			__obf_state_103_default:
				if ((UnityEngine.Object)(m_premultipliedBlendShader) == (UnityEngine.Object)(null))
				{
					goto __obf_state_103_0;
				}
				goto IL_0056;
			__obf_state_103_0:
				m_premultipliedBlendShader = Shader.Find((string)("Hidden/VGame/SeparateUIPremultipliedBlend"));
				goto IL_0056;
			__obf_state_103_2:
				{
					SeparateUISaveBackgroundPass separateUISaveBackgroundPass = new SeparateUISaveBackgroundPass();
					((ScriptableRenderPass)(separateUISaveBackgroundPass)).renderPassEvent = (RenderPassEvent)(450);
					_savePass = separateUISaveBackgroundPass;
					SeparateUIRestorePass separateUIRestorePass = new SeparateUIRestorePass(m_premultipliedBlendShader);
					((ScriptableRenderPass)(separateUIRestorePass)).renderPassEvent = (RenderPassEvent)(500);
					_restorePass = separateUIRestorePass;
					return;
				}
			IL_0056:
				goto __obf_state_103_2;


		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			if (!s_RuntimeEnabled)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (renderingData.cameraData.renderType != (CameraRenderType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					break;
				case 0:
					((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(_savePass));
					((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(_restorePass));
					return;
				}
				num = 0;
			}
		}

		protected override void Dispose(bool disposing)
		{
			int num = 4;
			SeparateUIRestorePass separateUIRestorePass = default;
			SeparateUISaveBackgroundPass separateUISaveBackgroundPass = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					SeparateUIRestorePass restorePass = _restorePass;
					if (restorePass == null)
					{
						separateUIRestorePass = restorePass;
						num = 2;
					}
					else
					{
						separateUIRestorePass = restorePass;
						num = 5;
					}
					break;
				}
				case 3:
					((RenderTexture)(_separateUIRT)).Release();
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(_separateUIRT));
					_separateUIRT = null;
					return;
				case 7:
					if ((UnityEngine.Object)(_separateUIRT) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 2:
					num = 7;
					break;
				case 6:
					num = 0;
					break;
				case 5:
					((SeparateUIRestorePass)(separateUIRestorePass)).Dispose();
					goto case 2;
				case 1:
					((SeparateUISaveBackgroundPass)(separateUISaveBackgroundPass)).Dispose();
					goto case 6;
				default:
				{
					SeparateUISaveBackgroundPass savePass = _savePass;
					if (savePass == null)
					{
						separateUISaveBackgroundPass = savePass;
						num = 6;
					}
					else
					{
						separateUISaveBackgroundPass = savePass;
						num = 1;
					}
					break;
				}
				}
			}
		}

		internal unsafe static void EnsureRT(ref RenderTexture rt, string name, int width, int height)
		{
						goto __obf_state_104_default;
			__obf_state_104_5:
				if ((UnityEngine.Object)(rt) != (UnityEngine.Object)(null))
				{
					goto __obf_state_104_1;
				}
				goto IL_00a0;
			__obf_state_104_0:
				if (((Texture)(rt)).width == width)
				{
					goto __obf_state_104_3;
				}
				goto IL_00b6;
			__obf_state_104_default:
				if ((UnityEngine.Object)(rt) != (UnityEngine.Object)(null))
				{
					goto __obf_state_104_0;
				}
				goto IL_00b6;
			__obf_state_104_3:
				if (((Texture)(rt)).height == height)
				{
					return;
				}
				goto IL_00b6;
			__obf_state_104_1:
				((RenderTexture)(rt)).Release();
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(rt));
				goto IL_00a0;
			__obf_state_104_4:
				{
					RenderTextureDescriptor desc = new RenderTextureDescriptor(width, height, (RenderTextureFormat)(0), ExprUtility.Multiply((-1691519837), (0)));
					((RenderTextureDescriptor*)((nint)(&desc)))->sRGB = (((byte)(0))) != 0;
					rt = new RenderTexture(desc);
					((UnityEngine.Object)(rt)).name = (string)(name);
					((RenderTexture)(rt)).Create();
					return;
				}
			IL_00a0:
				goto __obf_state_104_4;
			IL_00b6:
				goto __obf_state_104_5;


		}

		internal unsafe static void EnsureSeparateUIRT(int width, int height)
		{
			SeparateUIFeature.EnsureRT(ref _separateUIRT, (string)("_SeparateUIRT"), (width), (height));
		}
	}
}
