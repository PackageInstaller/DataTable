namespace Extends.LTCAreaLight
{
	public class LtcAreaLightRendererFeature : ScriptableRendererFeature
	{
		[Serializable]
		public class Settings
		{
			public bool enable = (byte)(1) != 0;

			[Range(1f, 8f)]
			public int maxLights = 8;

			public Texture2D ltcLut1;

			public Texture2D ltcLut2;

			public Shader deferredShader;
		}

		public Settings settings = new Settings();

		private LtcAreaLightDeferredPass _deferredPass;

		private Shader deferredShader;

		public override void Create()
		{
			int num = 0;
			LtcAreaLightDeferredPass ltcAreaLightDeferredPass = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((LtcAreaLightDeferredPass)(ltcAreaLightDeferredPass)).Dispose();
					goto case 3;
				case 3:
					num = 2;
					continue;
				case 2:
					_deferredPass = new LtcAreaLightDeferredPass(deferredShader);
					((ScriptableRenderPass)(_deferredPass)).ConfigureInput((ScriptableRenderPassInput)(1));
					return;
				}
				LtcAreaLightDeferredPass deferredPass = _deferredPass;
				if (deferredPass == null)
				{
					ltcAreaLightDeferredPass = deferredPass;
					num = 3;
				}
				else
				{
					ltcAreaLightDeferredPass = deferredPass;
					num = 1;
				}
			}
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			int num = 10;
			UniversalRenderer universalRenderer = default;
			Texture2DArray texture2DArray = default;
			object obj2 = default;
			LtcAreaLightManager ltcAreaLightManager = default;
			int num4 = default;
			Texture2DArray texture2DArray2 = default;
			object obj = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 8:
					universalRenderer = renderer as UniversalRenderer;
					if (universalRenderer != null)
					{
						num = 6;
						break;
					}
					return;
				case 5:
					texture2DArray = (Texture2DArray)obj2;
					if ((UnityEngine.Object)(ltcAreaLightManager) != (UnityEngine.Object)(null))
					{
						num2 = ltcAreaLightManager.filterLevelCount;
						goto IL_02d2;
					}
					num = 13;
					break;
				default:
					if (settings != null)
					{
						num = 14;
						break;
					}
					goto IL_0173;
				case 3:
				{
					int num3 = num4;
					LtcAreaLightManager.UploadAllActive((settings.maxLights), (Texture)(settings.ltcLut1), (Texture)(settings.ltcLut2), (Texture)(texture2DArray2), (Texture)(texture2DArray), (num3), (Camera)(renderingData.cameraData.camera));
					if (_deferredPass != null)
					{
						num = 2;
						break;
					}
					return;
				}
				case 7:
					ltcAreaLightManager = LtcAreaLightManager.Instance;
					obj = ((UnityEngine.Object)(ltcAreaLightManager) != (UnityEngine.Object)(null) ? ltcAreaLightManager.filteredDiffuseTextureArray : null);
					num = 11;
					break;
				case 14:
					if (!settings.enable)
					{
						goto IL_0173;
					}
					num = 0;
					break;
				case 11:
					texture2DArray2 = (Texture2DArray)obj;
					obj2 = ((!(UnityEngine.Object)(ltcAreaLightManager) != (UnityEngine.Object)(null)) ? null : ltcAreaLightManager.filteredSpecularTextureArray);
					num = 5;
					break;
				case 1:
					((LtcAreaLightDeferredPass)(_deferredPass)).Setup((UniversalRenderer)(universalRenderer));
					((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(_deferredPass));
					return;
				case 6:
					if (((UniversalRenderer)(universalRenderer)).actualRenderingMode == (RenderingMode)(1))
					{
						num = 1;
						break;
					}
					return;
				case 13:
					num2 = 1;
					goto IL_02d2;
				case 0:
					if (((Camera)(renderingData.cameraData.camera)).cameraType == (CameraType)(4))
					{
						return;
					}
					num = 12;
					break;
				case 4:
					LtcAreaLightManager.ClearShaderData();
					return;
				case 12:
					if (((Camera)(renderingData.cameraData.camera)).cameraType == (CameraType)16)
					{
						return;
					}
					num = 7;
					break;
				case 2:
					if (((LtcAreaLightDeferredPass)(_deferredPass)).IsValid)
					{
						num = 9;
						break;
					}
					return;
				case 9:
					{
						if (LtcAreaLightManager.UploadedSceneLightCount > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 8;
							break;
						}
						return;
					}
					IL_0173:
					num = 4;
					break;
					IL_02d2:
					num4 = num2;
					num = 3;
					break;
				}
			}
		}

		protected override void Dispose(bool disposing)
		{
			int num = 3;
			LtcAreaLightDeferredPass ltcAreaLightDeferredPass = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					((LtcAreaLightDeferredPass)(ltcAreaLightDeferredPass)).Dispose();
					goto case 0;
				case 2:
					_deferredPass = null;
					((ScriptableRendererFeature)(this)).Dispose(((disposing ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				LtcAreaLightDeferredPass deferredPass = _deferredPass;
				if (deferredPass == null)
				{
					ltcAreaLightDeferredPass = deferredPass;
					num = 0;
				}
				else
				{
					ltcAreaLightDeferredPass = deferredPass;
					num = 1;
				}
			}
		}
	}
}
