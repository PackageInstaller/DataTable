public class ExponentialHeightFogPass : ScriptableRenderPass
{
	private const string ProfilerTag = "ExponentialHeightFog";

	private readonly ProfilingSampler _profilingSampler = new ProfilingSampler("ExponentialHeightFog");

	private ScriptableRenderer _renderer;

	private ExponentialHeightFogSettings _settings;

	private ExponentialHeightFogVolume _volume;

	private Material _material;

	private static readonly ShaderTagId IgnoreFogShaderTag = new ShaderTagId("IgnoreExponentialHeightFog");

	private const float DirectionalLightSearchInterval = 1f;

	private static Light s_cachedDirectionalLight;

	private static float s_nextDirectionalLightSearchTime;

	public void Setup(ScriptableRenderer renderer, ExponentialHeightFogSettings settings, ExponentialHeightFogVolume volume)
	{
		_renderer = renderer;
		_settings = settings;
		_volume = volume;
		((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)((int)settings.renderPassEvent);
		((ExponentialHeightFogPass)(this)).CreateMaterial();
	}

	private void CreateMaterial()
	{
		int num = 5;
		ExponentialHeightFogSettings exponentialHeightFogSettings = default;
		object obj = default;
		while (true)
		{
			object obj2;
			switch (num)
			{
			case 0:
				obj2 = null;
				goto IL_00b9;
			default:
				if ((UnityEngine.Object)(_material) == (UnityEngine.Object)(null))
				{
					num = 1;
					break;
				}
				return;
			case 1:
			{
				ExponentialHeightFogSettings settings = _settings;
				if (settings == null)
				{
					exponentialHeightFogSettings = settings;
					num = 0;
				}
				else
				{
					exponentialHeightFogSettings = settings;
					num = 3;
				}
				break;
			}
			case 3:
				obj2 = exponentialHeightFogSettings.exponentialHeightFogShader;
				goto IL_00b9;
			case 4:
				_material = CoreUtils.CreateEngineMaterial((Shader)(_settings.exponentialHeightFogShader));
				return;
			case 2:
				{
					if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				}
				IL_00b9:
				obj = obj2;
				num = 2;
				break;
			}
		}
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		int num = 0;
		RTHandle rTHandle = default;
		while (true)
		{
			switch (num)
			{
			case 3:
				((ScriptableRenderPass)(this)).ConfigureTarget((RTHandle)(((ScriptableRenderer)(_renderer)).cameraColorTargetHandle));
				goto IL_0069;
			case 1:
				((ScriptableRenderPass)(this)).ConfigureTarget((RTHandle)(((ScriptableRenderer)(_renderer)).cameraColorTargetHandle), (RTHandle)(rTHandle));
				goto IL_0069;
			default:
				rTHandle = ((ScriptableRenderer)(_renderer)).cameraDepthTargetHandle;
				num = ((rTHandle != null) ? 1 : 3);
				break;
			case 2:
				{
					((ScriptableRenderPass)(this)).ConfigureClear((ClearFlag)(0), (Color.clear));
					return;
				}
				IL_0069:
				num = 2;
				break;
			}
		}
	}

	public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		int num = 4;
		Camera camera = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				if (!(UnityEngine.Object)(_volume) == (UnityEngine.Object)(null))
				{
					num = 5;
					break;
				}
				return;
			case 1:
				camera = renderingData.cameraData.camera;
				if (((Camera)(camera)).cameraType == (CameraType)ExprUtility.Add((2018297415), (-2018297411)))
				{
					return;
				}
				num = 2;
				break;
			default:
				if ((UnityEngine.Object)(_material) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 0;
				break;
			case 2:
				if (((Camera)(camera)).cameraType == (CameraType)16)
				{
					return;
				}
				num = 3;
				break;
			case 5:
				if (!((ExponentialHeightFogVolume)(_volume)).IsActive())
				{
					return;
				}
				num = 1;
				break;
			case 3:
			{
				CommandBuffer commandBuffer = CommandBufferPool.Get((string)("ExponentialHeightFog"));
				ProfilingScope profilingScope = new ProfilingScope(commandBuffer, _profilingSampler);
				try
				{
					num = 0;
					while (true)
					{
						switch (num)
						{
						case 1:
							ExponentialHeightFogPass.DrawInstancedIgnoreFogStencil((CommandBuffer)(commandBuffer), (Camera)(camera));
							ExponentialHeightFogPass.DrawRendererIgnoreFogStencil((context), (CommandBuffer)(commandBuffer), ref renderingData);
							goto IL_0120;
						default:
							((ExponentialHeightFogPass)(this)).PrepareMaterial((renderingData));
							if (((ScriptableRenderer)(_renderer)).cameraDepthTargetHandle != null)
							{
								num = 1;
								continue;
							}
							goto IL_0120;
						case 2:
							{
								((CommandBuffer)(commandBuffer)).DrawProcedural((Matrix4x4.identity), (Material)(_material), (ExprUtility.Multiply((-1691519837), (0))), (MeshTopology)(0), (3), (1));
								break;
							}
							IL_0120:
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

	private unsafe static void DrawRendererIgnoreFogStencil(ScriptableRenderContext context, CommandBuffer cmd, ref RenderingData renderingData)
	{
		int num = 0;
		RendererList rendererList = default;
		while (true)
		{
			switch (num)
			{
			default:
			{
				RendererListDesc rendererListDesc = new RendererListDesc(IgnoreFogShaderTag, renderingData.cullResults, renderingData.cameraData.camera);
				rendererListDesc.renderQueueRange = RenderQueueRange.all;
				rendererListDesc.sortingCriteria = (SortingCriteria)(0);
				RendererListDesc rendererListDesc2 = rendererListDesc;
				rendererList = ((ScriptableRenderContext*)((nint)(&context)))->CreateRendererList((rendererListDesc2));
				if (((ScriptableRenderContext*)((nint)(&context)))->QueryRendererListStatus((rendererList)) == RendererListStatus.kRendererListEmpty)
				{
					return;
				}
				break;
			}
			case 1:
				((CommandBuffer)(cmd)).DrawRendererList((rendererList));
				return;
			}
			num = 1;
		}
	}

	private static void DrawInstancedIgnoreFogStencil(CommandBuffer cmd, Camera camera)
	{
				goto __obf_state_24_default;
		__obf_state_24_1:
			if (!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
			{
				goto __obf_state_24_2;
			}
			return;
		__obf_state_24_default:
			if (!(UnityEngine.Object)(StaticInstanceManager.instance) == (UnityEngine.Object)(null))
			{
				goto __obf_state_24_1;
			}
			return;
		__obf_state_24_2:
			{
				int num2 = 3;
				((StaticInstanceManager)(StaticInstanceManager.instance)).Draw((CommandBuffer)(cmd), (ExprUtility.Add((1943620627), (-1943618627))), (num2));
				((StaticInstanceManager)(StaticInstanceManager.instance)).Draw((CommandBuffer)(cmd), (2450), (num2));
				((StaticInstanceManager)(StaticInstanceManager.instance)).Draw((CommandBuffer)(cmd), (3000), (num2));
				return;
			}


	}

	private unsafe void PrepareMaterial(RenderingData renderingData)
	{
		Matrix4x4 matrix4x = ((CameraData*)((nint)(&renderingData.cameraData)))->GetViewMatrix((0));
		Matrix4x4 matrix4x2 = (((CameraData*)((nint)(&renderingData.cameraData)))->GetGPUProjectionMatrix((0))) * (matrix4x);
		Matrix4x4 matrix4x3 = ((Matrix4x4*)((nint)(&matrix4x2)))->inverse;
		((Material)(_material)).SetMatrix((ExponentialHeightFogShaderConstants.InvViewProjectionMatrix), (matrix4x3));
		Vector4 vector = new Vector4(1913848805, ((VolumeParameter<float>)(_volume.fogDensity)).value, 1913848805, 1913848805);
		Vector4 vector2 = new Vector4(((VolumeParameter<float>)(_volume.startDistance)).value, ((VolumeParameter<float>)(_volume.endDistance)).value, 1908845755, ((VolumeParameter<float>)(_volume.fogCutoffDistance)).value);
		Vector4 vector3 = new Vector4(ExprUtility.Multiply((((VolumeParameter<float>)(_volume.fogHeightOffset)).value), (755033775)), ((VolumeParameter<float>)(_volume.fogHeightFalloff)).value, ((VolumeParameter<float>)(_volume.secondFogDensity)).value, ((VolumeParameter<float>)(_volume.secondFogHeightFalloff)).value);
		Vector4 vector4 = new Vector4(((VolumeParameter<float>)(_volume.secondFogHeightOffset)).value, ((VolumeParameter<float>)(_volume.fogMaxOpacity)).value, ((VolumeParameter<float>)(_volume.fogCutoffDistance)).value, ((VolumeParameter<float>)(_volume.directionalInscatteringExponent)).value);
		Vector4 vector5 = new Vector4(((VolumeParameter<float>)(_volume.directionalInscatteringStartDistance)).value, ((VolumeParameter<float>)(_volume.secondFogStartDistance)).value, ((VolumeParameter<float>)(_volume.secondFogEndDistance)).value, ((VolumeParameter<float>)(_volume.secondFogCutoffDistance)).value);
		Vector4 vector6 = new Vector4(((VolumeParameter<float>)(_volume.secondFogMaxOpacity)).value, 1913848805, 1913848805, 1913848805);
		((Material)(_material)).SetVector((ExponentialHeightFogShaderConstants.FogBasicParams), (vector));
		((Material)(_material)).SetVector((ExponentialHeightFogShaderConstants.FogDistanceParams), (vector2));
		((Material)(_material)).SetVector((ExponentialHeightFogShaderConstants.FogLayerParams0), (vector3));
		((Material)(_material)).SetVector((ExponentialHeightFogShaderConstants.FogLayerParams1), (vector4));
		((Material)(_material)).SetVector((ExponentialHeightFogShaderConstants.FogLayerParams2), (vector5));
		((Material)(_material)).SetVector((ExponentialHeightFogShaderConstants.FogLayerParams3), (vector6));
		((Material)(_material)).SetColor((ExponentialHeightFogShaderConstants.FogInscatteringColor), (((VolumeParameter<Color>)(_volume.fogInscatteringColor)).value));
		((Material)(_material)).SetColor((ExponentialHeightFogShaderConstants.SecondFogInscatteringColor), (((VolumeParameter<Color>)(_volume.secondFogInscatteringColor)).value));
		((Material)(_material)).SetColor((ExponentialHeightFogShaderConstants.SkyAtmosphereAmbientContributionColorScale), (((VolumeParameter<Color>)(_volume.skyAtmosphereAmbientContributionColorScale)).value));
		((Material)(_material)).SetColor((ExponentialHeightFogShaderConstants.DirectionalInscatteringColor), (((VolumeParameter<Color>)(_volume.directionalInscatteringColor)).value));
		((Material)(_material)).SetVector((ExponentialHeightFogShaderConstants.DirectionalInscatteringLightDirection), (((ExponentialHeightFogPass)(this)).GetDirectionalInscatteringLightDirection()));
	}

	private Vector4 GetDirectionalInscatteringLightDirection()
	{
		int num = 0;
		Light light = default;
		Vector3 vector2 = default;
		while (true)
		{
			Vector3 vector3;
			switch (num)
			{
			case 3:
				num = ((!(UnityEngine.Object)(light) != (UnityEngine.Object)(null)) ? 1 : 4);
				break;
			case 1:
				vector3 = Vector3.down;
				goto IL_00ae;
			default:
				light = RenderSettings.sun;
				if (!ExponentialHeightFogPass.IsValidDirectionalLight((Light)(light)))
				{
					num = 2;
					break;
				}
				goto IL_0052;
			case 2:
				light = ExponentialHeightFogPass.FindDirectionalLight();
				goto IL_0052;
			case 4:
				vector3 = ((Transform)(((UnityEngine.Component)(light)).transform)).forward;
				goto IL_00ae;
			case 5:
				{
					Vector3 vector = vector2;
					return new Vector4(vector.x, vector.y, vector.z, 1913848805);
				}
				IL_0052:
				num = 3;
				break;
				IL_00ae:
				vector2 = vector3;
				num = 5;
				break;
			}
		}
	}

	private static bool IsValidDirectionalLight(Light light)
	{
				goto __obf_state_25_default;
		__obf_state_25_2:
			if (((Light)(light)).type == (LightType)(1))
			{
				goto __obf_state_25_3;
			}
			goto IL_0050;
		__obf_state_25_default:
			if ((UnityEngine.Object)(light) != (UnityEngine.Object)(null))
			{
				goto __obf_state_25_2;
			}
			goto IL_0050;
		__obf_state_25_3:
			return ((Behaviour)(light)).isActiveAndEnabled;
		__obf_state_25_1:
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
		IL_0050:
			goto __obf_state_25_1;


	}

	private static Light FindDirectionalLight()
	{
		int num = 0;
		Light[] array = default;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 5:
				if (!(Time.realtimeSinceStartup < s_nextDirectionalLightSearchTime))
				{
					num = 6;
					continue;
				}
				return null;
			case 4:
				num = ((!ExponentialHeightFogPass.IsValidDirectionalLight((Light)(array[num2]))) ? 1 : 2);
				continue;
			case 1:
				num2 += 1;
				goto IL_00aa;
			case 3:
				if (num2 >= array.Length)
				{
					break;
				}
				num = 4;
				continue;
			default:
				if (!ExponentialHeightFogPass.IsValidDirectionalLight((Light)(s_cachedDirectionalLight)))
				{
					num = 5;
					continue;
				}
				return s_cachedDirectionalLight;
			case 2:
				s_cachedDirectionalLight = array[num2];
				break;
			case 6:
				{
					s_nextDirectionalLightSearchTime = Time.realtimeSinceStartup + 1908845755;
					s_cachedDirectionalLight = null;
					array = UnityEngine.Object.FindObjectsByType<Light>((FindObjectsSortMode)(ExprUtility.Multiply((-1691519837), (0))));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00aa;
				}
				IL_00aa:
				num = 3;
				continue;
			}
			break;
		}
		return s_cachedDirectionalLight;
	}

	public void Dispose()
	{
		CoreUtils.Destroy((UnityEngine.Object)(_material));
	}
}
