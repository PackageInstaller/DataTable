public static class RenderUtility
{
	public static void SetupActiveCameraSuperResolution(Camera camera)
	{
		(UnityEngine.Object)(camera) == (UnityEngine.Object)(null);
	}

	public static IDisposable RequestScenePhoto(Camera camera, RenderTexture target, Action<bool> onCopied)
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			default:
				if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset))
				{
					return null;
				}
				break;
			case 0:
				return UniversalRenderer.RequestSceneColorCapture((Camera)(camera), (RenderTexture)(target), (Action<bool>)(onCopied));
			}
			num = 0;
		}
	}

	public static void RenderCameraForPhoto(Camera camera, RenderTexture target)
	{
		switch (0)
		{
		}
		RenderTexture renderTexture = ((Camera)(camera)).targetTexture;
		try
		{
			switch (0)
			{
			}
			((Camera)(camera)).targetTexture = (RenderTexture)(target);
			((Camera)(camera)).Render();
		}
		finally
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
					{
						goto IL_007f;
					}
					break;
				case 0:
					((Camera)(camera)).targetTexture = (RenderTexture)(renderTexture);
					break;
				}
				break;
				IL_007f:
				num = 0;
			}
		}
	}

	public static void SetShaderProperty(this Material material, string propertyName, float value)
	{
				goto __obf_state_20_default;
		__obf_state_20_2:
			if (((Material)(material)).HasProperty((string)(propertyName)))
			{
				goto __obf_state_20_1;
			}
			return;
		__obf_state_20_default:
			if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
			{
				goto __obf_state_20_2;
			}
			return;
		__obf_state_20_1:
			((Material)(material)).SetFloat((string)(propertyName), (value));
			return;


	}

	public static void SetShaderProperty(this Material material, string propertyName, Vector4 value)
	{
				goto __obf_state_21_default;
		__obf_state_21_1:
			((Material)(material)).SetVector((string)(propertyName), (value));
			return;
		__obf_state_21_default:
			if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
			{
				return;
			}
			goto __obf_state_21_0;
		__obf_state_21_0:
			if (((Material)(material)).HasProperty((string)(propertyName)))
			{
				goto __obf_state_21_1;
			}
			return;


	}

	public static UniversalRendererData GetFirstRendererData()
	{
		int num = 2;
		UniversalRenderPipelineAsset obj = default;
		FieldInfo field = default;
		ScriptableRendererData[] array = default;
		while (true)
		{
			switch (num)
			{
			default:
				obj = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
				field = typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", (BindingFlags)36);
				if (field != null)
				{
					num = 1;
					continue;
				}
				break;
			case 1:
				array = field.GetValue(obj) as ScriptableRendererData[];
				if (array != null)
				{
					num = 0;
					continue;
				}
				break;
			case 0:
				if (array.Length != 0)
				{
					num = 3;
					continue;
				}
				break;
			case 3:
				return array[0] as UniversalRendererData;
			}
			break;
		}
		return null;
	}

	public unsafe static RenderTextureDescriptor GetNewRenderTextureDescriptor(RenderTextureDescriptor des)
	{
		RenderTextureDescriptor result = new RenderTextureDescriptor(((RenderTextureDescriptor*)((nint)(&des)))->width, ((RenderTextureDescriptor*)((nint)(&des)))->height, ((RenderTextureDescriptor*)((nint)(&des)))->colorFormat);
		((RenderTextureDescriptor*)((nint)(&result)))->dimension = (TextureDimension)((int)((RenderTextureDescriptor*)((nint)(&des)))->dimension);
		((RenderTextureDescriptor*)((nint)(&result)))->volumeDepth = (((RenderTextureDescriptor*)((nint)(&des)))->volumeDepth);
		((RenderTextureDescriptor*)((nint)(&result)))->msaaSamples = (((RenderTextureDescriptor*)((nint)(&des)))->msaaSamples);
		((RenderTextureDescriptor*)((nint)(&result)))->depthBufferBits = (((RenderTextureDescriptor*)((nint)(&des)))->depthBufferBits);
		((RenderTextureDescriptor*)((nint)(&result)))->useMipMap = ((((RenderTextureDescriptor*)((nint)(&des)))->useMipMap ? ((byte)1) : ((byte)0))) != 0;
		((RenderTextureDescriptor*)((nint)(&result)))->autoGenerateMips = ((((RenderTextureDescriptor*)((nint)(&des)))->autoGenerateMips ? ((byte)1) : ((byte)0))) != 0;
		((RenderTextureDescriptor*)((nint)(&result)))->enableRandomWrite = ((((RenderTextureDescriptor*)((nint)(&des)))->enableRandomWrite ? ((byte)1) : ((byte)0))) != 0;
		((RenderTextureDescriptor*)((nint)(&result)))->memoryless = (RenderTextureMemoryless)((int)((RenderTextureDescriptor*)((nint)(&des)))->memoryless);
		((RenderTextureDescriptor*)((nint)(&result)))->shadowSamplingMode = (ShadowSamplingMode)((int)((RenderTextureDescriptor*)((nint)(&des)))->shadowSamplingMode);
		((RenderTextureDescriptor*)((nint)(&result)))->vrUsage = (VRTextureUsage)((int)((RenderTextureDescriptor*)((nint)(&des)))->vrUsage);
		((RenderTextureDescriptor*)((nint)(&result)))->graphicsFormat = (GraphicsFormat)((int)((RenderTextureDescriptor*)((nint)(&des)))->graphicsFormat);
		((RenderTextureDescriptor*)((nint)(&result)))->stencilFormat = (GraphicsFormat)((int)((RenderTextureDescriptor*)((nint)(&des)))->stencilFormat);
		((RenderTextureDescriptor*)((nint)(&result)))->depthStencilFormat = (GraphicsFormat)((int)((RenderTextureDescriptor*)((nint)(&des)))->depthStencilFormat);
		((RenderTextureDescriptor*)((nint)(&result)))->sRGB = ((((RenderTextureDescriptor*)((nint)(&des)))->sRGB ? ((byte)1) : ((byte)0))) != 0;
		return result;
	}

	public static UniversalAdditionalCameraData GetCameraData(Camera targetCamera = null)
	{
		int num = 2;
		while (true)
		{
			switch (num)
			{
			case 0:
				targetCamera = Camera.main;
				goto IL_001e;
			default:
				if ((UnityEngine.Object)(targetCamera) == (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				goto IL_001e;
			case 1:
				if ((UnityEngine.Object)(targetCamera) != (UnityEngine.Object)(null))
				{
					num = 3;
					continue;
				}
				break;
			case 3:
				{
					UniversalAdditionalCameraData universalAdditionalCameraData = ((Camera)(targetCamera)).GetUniversalAdditionalCameraData();
					if ((UnityEngine.Object)(universalAdditionalCameraData) != (UnityEngine.Object)(null))
					{
						return universalAdditionalCameraData;
					}
					break;
				}
				IL_001e:
				num = 1;
				continue;
			}
			break;
		}
		return null;
	}

	public static Vector4 GetHDROutputLuminanceParameters(Camera targetCamera = null)
	{
		Tonemapping tonemapping = default;
		float x = default;
		float y = default;
		float num2 = default;
				goto __obf_state_22_default;
		__obf_state_22_default:
			tonemapping = ((VolumeStack)(((VolumeManager)(VolumeManager.instance)).stack)).GetComponent<Tonemapping>();
			x = 1913848805;
			y = 1913848805;
			num2 = 1913848805;
			if (!((VolumeParameter<bool>)(tonemapping.detectPaperWhite)).value)
			{
				goto __obf_state_22_3;
			}
			goto IL_00cc;
		__obf_state_22_0:
			x = ((VolumeParameter<float>)(tonemapping.minNits)).value;
			y = ((VolumeParameter<float>)(tonemapping.maxNits)).value;
			goto IL_0024;
		__obf_state_22_1:
			if (!((VolumeParameter<bool>)(tonemapping.detectBrightnessLimits)).value)
			{
				goto __obf_state_22_0;
			}
			goto IL_0024;
		__obf_state_22_3:
			num2 = ((VolumeParameter<float>)(tonemapping.paperWhite)).value;
			goto IL_00cc;
		__obf_state_22_4:
			{
				return new Vector4(x, y, num2, ExprUtility.Divide((1908845755), (num2)));
			}
		IL_00cc:
			goto __obf_state_22_1;
		IL_0024:
			goto __obf_state_22_4;


	}

	public static void SafeDestroy(UnityEngine.Object o)
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 0:
				UnityEngine.Object.Destroy((UnityEngine.Object)(o));
				return;
			default:
				num = (Application.isPlaying ? 0 : 2);
				break;
			case 2:
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(o));
				return;
			}
		}
	}

	public static T GetOrAddComponent<T>(this UnityEngine.Component obj) where T : UnityEngine.Component
	{
		T val = obj.GetComponent<T>();
		if ((UnityEngine.Object)(val) == (UnityEngine.Object)(null))
		{
			val = ((UnityEngine.Component)(obj)).gameObject.AddComponent<T>();
		}
		return val;
	}

	public static bool IsDirty<T>(T currentValue, ref T cachedValue)
	{
		if (!object.Equals(currentValue, cachedValue))
		{
			cachedValue = currentValue;
			return (byte)(1) != 0;
		}
		return (byte)(0) != 0;
	}

	public static void SetMSAA4x(this Camera camera)
	{
		((Camera)(camera)).RefreshFXAA((AntialiasingMode)(0));
		((Camera)(camera)).RefreshMSAA((MsaaQuality)(4));
		((Camera)(camera)).allowMSAA = (((byte)(1))) != 0;
	}

	public static void SetSMAAAndTAA(this Camera camera)
	{
		((Camera)(camera)).RefreshFXAA((AntialiasingMode)(2));
		((Camera)(camera)).RefreshMSAA((MsaaQuality)(1));
	}

	public static void RefreshMSAA(this Camera camera, MsaaQuality quality)
	{
		int num = 1;
		UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
		UniversalAdditionalCameraData universalAdditionalCameraData = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).msaaSampleCount = ((int)quality);
				QualitySettings.antiAliasing = ((int)quality);
				return;
			case 4:
				universalRenderPipelineAsset = GraphicsSettings.renderPipelineAsset as UniversalRenderPipelineAsset;
				if ((UnityEngine.Object)(universalRenderPipelineAsset) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			default:
				((Camera)(camera)).allowMSAA = (((((quality == (MsaaQuality)(1)) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
				universalAdditionalCameraData = ((Camera)(camera)).GetUniversalAdditionalCameraData();
				if ((UnityEngine.Object)(universalAdditionalCameraData) != (UnityEngine.Object)(null))
				{
					num = 2;
					continue;
				}
				break;
			case 2:
				if (quality != (MsaaQuality)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					num = 3;
					continue;
				}
				break;
			case 3:
				((UniversalAdditionalCameraData)(universalAdditionalCameraData)).antialiasing = (AntialiasingMode)(0);
				break;
			}
			num = 4;
		}
	}

	public static void RefreshFXAA(this Camera camera, AntialiasingMode mode)
	{
		int num = 0;
		UniversalAdditionalCameraData universalAdditionalCameraData = default;
		while (true)
		{
			switch (num)
			{
			default:
				universalAdditionalCameraData = ((Camera)(camera)).GetUniversalAdditionalCameraData();
				if ((UnityEngine.Object)(universalAdditionalCameraData) != (UnityEngine.Object)(null))
				{
					break;
				}
				return;
			case 1:
				((UniversalAdditionalCameraData)(universalAdditionalCameraData)).antialiasing = (AntialiasingMode)((int)mode);
				return;
			}
			num = 1;
		}
	}

	public static void RefreshSuperResolution(this Camera camera, bool enable, out bool isSuccess)
	{
		isSuccess = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
	}
}
