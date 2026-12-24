public class VolumetricFogPass : ScriptableRenderPass
{
	private class FogCameraData : IDisposable
	{
		public RenderTexture[] rts = new RenderTexture[2];

		public RenderTexture lastDepth;

		public int curRtIndex = -1;

		public Matrix4x4 lastViewProj;

		public Vector3 lastCameraPos;

		public bool hasLastDepth;

		public bool hasLastColor;

		public int frameCount;

		public Material composeMaterial;

		public Material filterMaterial;

		public Material copyDepthMaterial;

		public void CreateMaterials(VolumetricFogFeature.VolumetricFogSetting setting)
		{
						goto __obf_state_42_default;
			__obf_state_42_4:
				copyDepthMaterial = new Material(setting.copyDepthShader);
				return;
			__obf_state_42_5:
				filterMaterial = new Material(setting.filterShader);
				goto IL_004c;
			__obf_state_42_default:
				if ((UnityEngine.Object)(composeMaterial) == (UnityEngine.Object)(null))
				{
					goto __obf_state_42_2;
				}
				goto IL_006f;
			__obf_state_42_3:
				if ((UnityEngine.Object)(filterMaterial) == (UnityEngine.Object)(null))
				{
					goto __obf_state_42_5;
				}
				goto IL_004c;
			__obf_state_42_0:
				if ((UnityEngine.Object)(copyDepthMaterial) == (UnityEngine.Object)(null))
				{
					goto __obf_state_42_4;
				}
				return;
			__obf_state_42_2:
				{
					composeMaterial = new Material(setting.composeShader);
					goto IL_006f;
				}
			IL_004c:
				goto __obf_state_42_0;
			IL_006f:
				goto __obf_state_42_3;


		}

		private void DestroyMaterials()
		{
						goto __obf_state_43_default;
			__obf_state_43_2:
				if ((UnityEngine.Object)(copyDepthMaterial) != (UnityEngine.Object)(null))
				{
					goto __obf_state_43_4;
				}
				return;
			__obf_state_43_5:
				RenderUtility.SafeDestroy((UnityEngine.Object)(filterMaterial));
				goto IL_0072;
			__obf_state_43_0:
				RenderUtility.SafeDestroy((UnityEngine.Object)(composeMaterial));
				goto IL_008c;
			__obf_state_43_4:
				RenderUtility.SafeDestroy((UnityEngine.Object)(copyDepthMaterial));
				return;
			__obf_state_43_default:
				if ((UnityEngine.Object)(composeMaterial) != (UnityEngine.Object)(null))
				{
					goto __obf_state_43_0;
				}
				goto IL_008c;
			__obf_state_43_1:
				{
					if ((UnityEngine.Object)(filterMaterial) != (UnityEngine.Object)(null))
					{
						goto __obf_state_43_5;
					}
					goto IL_0072;
				}
			IL_0072:
				goto __obf_state_43_2;
			IL_008c:
				goto __obf_state_43_1;


		}

		public void Dispose()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					RenderTexture.ReleaseTemporary((RenderTexture)(lastDepth));
					lastDepth = null;
					goto IL_010e;
				case 0:
					num = ((num2 < rts.Length) ? 2 : 7);
					break;
				case 7:
					if ((UnityEngine.Object)(lastDepth) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_010e;
				case 1:
					RenderTexture.ReleaseTemporary((RenderTexture)(rts[num2]));
					rts[num2] = null;
					goto IL_0119;
				case 6:
					num2 += 1;
					goto IL_00ad;
				default:
					((VolumetricFogPass.FogCameraData)(this)).DestroyMaterials();
					num2 = 0;
					goto IL_00ad;
				case 2:
					if ((UnityEngine.Object)(rts[num2]) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0119;
				case 4:
					{
						curRtIndex = -1;
						hasLastDepth = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						hasLastColor = (byte)(0) != 0;
						frameCount = ExprUtility.Multiply((-1691519837), (0));
						return;
					}
					IL_00ad:
					num = 0;
					break;
					IL_0119:
					num = 6;
					break;
					IL_010e:
					num = 4;
					break;
				}
			}
		}
	}

	[ExecuteAlways]
	public class CameraEventHelper : MonoBehaviour
	{
		public Action<Camera> OnCameraDisable;

		public void OnDisable()
		{
			int num = 1;
			Action<Camera> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action(((UnityEngine.Component)(this)).GetComponent<Camera>());
					return;
				}
				Action<Camera> onCameraDisable = OnCameraDisable;
				if (onCameraDisable == null)
				{
					action = onCameraDisable;
					num = 2;
				}
				else
				{
					action = onCameraDisable;
					num = 0;
				}
			}
		}
	}

	private class PerCameraDataManager<T> where T : IDisposable, new()
	{
		private Dictionary<Camera, T> _dataDic = new Dictionary<Camera, T>();

		public T GetOrAddData(Camera camera)
		{
			if (!_dataDic.TryGetValue(camera, out var value))
			{
				value = new T();
				_dataDic.Add(camera, value);
				CameraEventHelper cameraEventHelper = ((UnityEngine.Component)(camera)).GetComponent<VolumetricFogPass.CameraEventHelper>();
				if ((UnityEngine.Object)(cameraEventHelper) == (UnityEngine.Object)(null))
				{
					cameraEventHelper = ((GameObject)(((UnityEngine.Component)(camera)).gameObject)).AddComponent<VolumetricFogPass.CameraEventHelper>();
				}
				cameraEventHelper.OnCameraDisable = OnCameraDisable;
				((UnityEngine.Object)(cameraEventHelper)).hideFlags = (HideFlags)(63);
			}
			return value;
		}

		public void Dispose()
		{
			foreach (T value in _dataDic.Values)
			{
				value?.Dispose();
			}
			_dataDic.Clear();
		}

		private void OnCameraDisable(Camera camera)
		{
			if (_dataDic.TryGetValue(camera, out var value))
			{
				value.Dispose();
				_dataDic.Remove(camera);
			}
		}
	}

	private const string profilerTag = "VolumetricFogPass";

	private ShaderTagId _shaderTagId = new ShaderTagId("VolumetricFog");

	private ProfilingSampler _profilingSampler = new ProfilingSampler("VolumetricFogPass");

	private FilteringSettings _filteringSettings = new FilteringSettings(RenderQueueRange.transparent, -1, (uint)-1, ExprUtility.Multiply((-1691519837), (0)));

	private RenderTargetHandle _fogRT;

	private ScriptableRenderer _renderer;

	private VolumetricFogFeature.VolumetricFogSetting _settings;

	private PerCameraDataManager<FogCameraData> _perCameraDataManager = new PerCameraDataManager<FogCameraData>();

	private static readonly int FogParam = Shader.PropertyToID((string)("_FogParam"));

	private static readonly int FogParam2 = Shader.PropertyToID((string)("_FogParam2"));

	private static readonly int FogTextureSize = Shader.PropertyToID((string)("_FogTextureSize"));

	private static readonly int ClipToLastClip = Shader.PropertyToID((string)("_ClipToLastClip"));

	private static readonly int HistoryFogTexture = Shader.PropertyToID((string)("_HistoryFogTexture"));

	private static readonly int TemporalFilterParam = Shader.PropertyToID((string)("_TemporalFilterParam"));

	private static readonly int NoiseMap = Shader.PropertyToID((string)("_NoiseMap"));

	private static readonly int NoiseMapTexelSize = Shader.PropertyToID((string)("_NoiseMap_TexelSize"));

	private static readonly string[] FogTexNames;

	private static readonly int LastDepthTexture;

	private static readonly int DepthClampParam;

	private static readonly int MyInvViewProjMatrix;

	private static readonly int DepthThresholdTex;

	private const string FogDepthTexName = "FogDepthTexture";

	private const string FogTextureName = "FogTexture";

	private const string NoiseEnableKw = "_NoiseEnable";

	private const string HighQualityKw = "_HighQuality";

	private const string AdditionalLightsKw = "_USEADDITIONALLIGHT";

	private const string VolumetricFogName = "VolumetricFog";

	private const string FilterModeGaussianKw = "_FilterMode_Gaussian";

	private const string FilterModeBilateralKw = "_FilterMode_Bilateral";

	private const string FilterModeBox4X4Kw = "_FilterMode_Box4x4";

	private const string DepthClampKw = "_DepthClamp";

	private const string DepthClampNeighborKw = "_DepthClamp_Neighbor";

	private const string MergeEnableVolumetricFogName = "_Merge_EnableVolumetricFog";

	private const string MergeVolumetricFogTextureName = "_Merge_VolumetricFogTexture";

	public unsafe VolumetricFogPass()
	{
		((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)(500);
		((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _fogRT)))->Init((string)("FogTexture"));
	}

	public void Setup(VolumetricFogFeature.VolumetricFogSetting setting, ScriptableRenderer renderer)
	{
		_settings = setting;
		_renderer = renderer;
		((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)((int)setting.Event);
	}

	public unsafe override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		int num = 1;
		VolumetricFogPass volumetricFogPass3 = default;
		ref RenderTextureDescriptor reference3 = default;
		VolumetricFogPass volumetricFogPass = default;
		ref RenderTextureDescriptor reference = default;
		int num2 = default;
		while (true)
		{
			VolumetricFogPass volumetricFogPass2;
			ref RenderTextureDescriptor reference2;
			int num3;
			switch (num)
			{
			case 0:
				volumetricFogPass2 = volumetricFogPass3;
				reference2 = ref reference3;
				num3 = 0;
				goto IL_0064;
			case 2:
				volumetricFogPass2 = volumetricFogPass3;
				reference2 = ref reference3;
				num3 = 2;
				goto IL_0064;
			case 3:
				{
					((VolumetricFogPass)(volumetricFogPass)).ConfigureColorTextureDesc(ref reference, (RenderTextureFormat)(num2));
					((CommandBuffer)(cmd)).GetTemporaryRT((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _fogRT)))->id), (cameraTextureDescriptor), (FilterMode)(0));
					((ScriptableRenderPass)(this)).ConfigureTarget((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _fogRT)))->Identifier()));
					((ScriptableRenderPass)(this)).ConfigureClear((ClearFlag)(ExprUtility.Xor((-2097817526), (-2097817525))), (Color.black));
					return;
				}
				IL_0064:
				num2 = num3;
				reference = ref reference2;
				volumetricFogPass = volumetricFogPass2;
				num = 3;
				continue;
			}
			if (_settings.forceRGBA32)
			{
				reference3 = ref cameraTextureDescriptor;
				volumetricFogPass3 = this;
				num = 0;
			}
			else
			{
				reference3 = ref cameraTextureDescriptor;
				volumetricFogPass3 = this;
				num = 2;
			}
		}
	}

	private unsafe RenderTexture GetRenderTexture(string name, ref RenderTextureDescriptor descriptor, FilterMode filter, RenderTexture rt, out bool createNew)
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 2:
				if (((Texture)(rt)).width == ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->width)
				{
					num = 6;
					continue;
				}
				goto IL_0134;
			default:
				createNew = (byte)(0) != 0;
				if ((UnityEngine.Object)(rt) != (UnityEngine.Object)(null))
				{
					num = 2;
					continue;
				}
				goto IL_002a;
			case 5:
				if ((UnityEngine.Object)(rt) == (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				break;
			case 6:
				if (((Texture)(rt)).height == ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->height)
				{
					num = 3;
					continue;
				}
				goto IL_0134;
			case 3:
				if (((Texture)(rt)).filterMode == filter)
				{
					goto IL_002a;
				}
				goto IL_0134;
			case 4:
				RenderTexture.ReleaseTemporary((RenderTexture)(rt));
				rt = null;
				goto IL_002a;
			case 0:
				{
					rt = RenderTexture.GetTemporary((descriptor));
					((Texture)(rt)).filterMode = (FilterMode)((int)filter);
					((UnityEngine.Object)(rt)).name = (string)(name);
					createNew = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					break;
				}
				IL_002a:
				num = 5;
				continue;
				IL_0134:
				num = 4;
				continue;
			}
			break;
		}
		return rt;
	}

	public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		int num = 2;
		Camera camera = default;
		while (true)
		{
			switch (num)
			{
			default:
				camera = renderingData.cameraData.camera;
				if (((Camera)(camera)).cameraType == (CameraType)(4))
				{
					return;
				}
				num = 0;
				break;
			case 0:
				if (((Camera)(camera)).cameraType == (CameraType)16)
				{
					return;
				}
				num = 1;
				break;
			case 1:
			{
				CommandBuffer commandBuffer = CommandBufferPool.Get();
				ProfilingScope profilingScope = new ProfilingScope(commandBuffer, _profilingSampler);
				try
				{
					switch (0)
					{
					default:
					{
						FogCameraData fogCameraData = ((VolumetricFogPass.PerCameraDataManager<VolumetricFogPass.FogCameraData>)(_perCameraDataManager)).GetOrAddData((Camera)(renderingData.cameraData.camera));
						((VolumetricFogPass)(this)).Prepare(ref renderingData, (CommandBuffer)(commandBuffer), (VolumetricFogPass.FogCameraData)(fogCameraData));
						((VolumetricFogPass)(this)).DoRayMarchingPass((context), (CommandBuffer)(commandBuffer), (VolumetricFogPass.FogCameraData)(fogCameraData), ref renderingData);
						((VolumetricFogPass)(this)).DoFilterPass((CommandBuffer)(commandBuffer), (VolumetricFogPass.FogCameraData)(fogCameraData), ref renderingData.cameraData);
						((VolumetricFogPass)(this)).CopyDepthPass((CommandBuffer)(commandBuffer), (VolumetricFogPass.FogCameraData)(fogCameraData), ref renderingData.cameraData);
						((VolumetricFogPass)(this)).DoComposePass((CommandBuffer)(commandBuffer), (VolumetricFogPass.FogCameraData)(fogCameraData));
						break;
					}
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

	private unsafe void Prepare(ref RenderingData renderingData, CommandBuffer cmd, FogCameraData fogData)
	{
		int num = 1;
		VolumetricFogPass volumetricFogPass2 = default;
		ref RenderTextureDescriptor reference2 = default;
		VolumetricFogPass volumetricFogPass3 = default;
		ref RenderTextureDescriptor reference3 = default;
		int num3 = default;
		RenderTexture[] rts = default;
		RenderTextureDescriptor cameraTargetDescriptor = default;
		bool flag = default;
		CameraData cameraData = default;
		bool flag2 = default;
		while (true)
		{
			VolumetricFogPass volumetricFogPass;
			ref RenderTextureDescriptor reference;
			int num2;
			switch (num)
			{
			case 2:
				volumetricFogPass = volumetricFogPass2;
				reference = ref reference2;
				num2 = 2;
				goto IL_0168;
			case 3:
				((VolumetricFogPass)(volumetricFogPass3)).ConfigureColorTextureDesc(ref reference3, (RenderTextureFormat)(num3));
				rts = fogData.rts;
				if (fogData.curRtIndex == -1)
				{
					num = 4;
					continue;
				}
				goto IL_003f;
			case 4:
				fogData.curRtIndex = 0;
				fogData.hasLastColor = (byte)(0) != 0;
				goto IL_003f;
			case 5:
				volumetricFogPass = volumetricFogPass2;
				reference = ref reference2;
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0168;
			case 0:
				{
					rts[fogData.curRtIndex] = ((VolumetricFogPass)(this)).GetRenderTexture((string)(FogTexNames[fogData.curRtIndex]), ref *(RenderTextureDescriptor*)((UIntPtr)(&cameraTargetDescriptor)), (FilterMode)(1), (RenderTexture)(rts[fogData.curRtIndex]), out *(bool*)((UIntPtr)(&flag)));
					((CommandBuffer)(cmd)).SetGlobalVector((FogTextureSize), (new Vector4(((RenderTextureDescriptor*)((nint)(&cameraTargetDescriptor)))->width, ((RenderTextureDescriptor*)((nint)(&cameraTargetDescriptor)))->height)));
					Matrix4x4 matrix4x = GL.GetGPUProjectionMatrix((((CameraData*)((nint)(&cameraData)))->GetProjectionMatrix((0))), (((byte)(0))) != 0);
					Matrix4x4 matrix4x2 = ((CameraData*)((nint)(&cameraData)))->GetViewMatrix((0));
					Matrix4x4 matrix4x3 = Matrix4x4.Inverse(((matrix4x) * (matrix4x2)));
					((CommandBuffer)(cmd)).SetGlobalMatrix((MyInvViewProjMatrix), (matrix4x3));
					return;
				}
				IL_0168:
				num3 = num2;
				reference3 = ref reference;
				volumetricFogPass3 = volumetricFogPass;
				num = 3;
				continue;
				IL_003f:
				num = 0;
				continue;
			}
			((VolumetricFogPass.FogCameraData)(fogData)).CreateMaterials((VolumetricFogFeature.VolumetricFogSetting)(_settings));
			cameraData = renderingData.cameraData;
			cameraTargetDescriptor = cameraData.cameraTargetDescriptor;
			((VolumetricFogPass)(this)).ConfigureDepthTextureDesc(ref *(RenderTextureDescriptor*)((UIntPtr)(&cameraTargetDescriptor)));
			fogData.lastDepth = ((VolumetricFogPass)(this)).GetRenderTexture((string)("FogDepthTexture"), ref *(RenderTextureDescriptor*)((UIntPtr)(&cameraTargetDescriptor)), (FilterMode)(0), (RenderTexture)(fogData.lastDepth), out *(bool*)((UIntPtr)(&flag2)));
			fogData.hasLastDepth &= (flag2 ? 1 : 0) == 0;
			if (_settings.forceRGBA32)
			{
				reference2 = ref cameraTargetDescriptor;
				volumetricFogPass2 = this;
				num = 5;
			}
			else
			{
				reference2 = ref cameraTargetDescriptor;
				volumetricFogPass2 = this;
				num = 2;
			}
		}
	}

	private unsafe void DoRayMarchingPass(ScriptableRenderContext context, CommandBuffer cmd, FogCameraData fogData, ref RenderingData renderingData)
	{
		int num = 1;
		DrawingSettings drawingSettings = default;
		Texture2D noiseTexture = default;
		float num2 = default;
		while (true)
		{
			float num3;
			switch (num)
			{
			case 2:
			{
				int frameCount = fogData.frameCount;
				fogData.frameCount = frameCount + ExprUtility.Xor((-2097817526), (-2097817525));
				num3 = ((VolumetricFogPass)(this)).Halton((frameCount)) * _settings.jitterScale;
				goto IL_0255;
			}
			case 4:
				if (!_settings.temporalFilter)
				{
					num3 = 1908845755;
					goto IL_0255;
				}
				num = 2;
				break;
			case 9:
				num = ((!_settings.highQuality) ? 6 : 0);
				break;
			default:
				drawingSettings = ((ScriptableRenderPass)(this)).CreateDrawingSettings((_shaderTagId), ref renderingData, (SortingCriteria)(23));
				num = (_settings.spatialFilter ? 5 : 12);
				break;
			case 12:
				Shader.DisableKeyword((string)("_NoiseEnable"));
				goto IL_012d;
			case 0:
				Shader.EnableKeyword((string)("_HighQuality"));
				goto IL_01ba;
			case 6:
				Shader.DisableKeyword((string)("_HighQuality"));
				goto IL_01ba;
			case 7:
				((CommandBuffer)(cmd)).SetGlobalVector((NoiseMapTexelSize), (new Vector4(((Texture)(noiseTexture)).width, ((Texture)(noiseTexture)).height)));
				goto IL_012d;
			case 3:
				num = (_settings.supportAdditionalLights ? 10 : 8);
				break;
			case 5:
				Shader.EnableKeyword((string)("_NoiseEnable"));
				noiseTexture = _settings.noiseTexture;
				((CommandBuffer)(cmd)).SetGlobalTexture((NoiseMap), ((Texture)(noiseTexture)));
				if ((UnityEngine.Object)(noiseTexture) != (UnityEngine.Object)(null))
				{
					num = 7;
					break;
				}
				goto IL_012d;
			case 8:
				Shader.DisableKeyword((string)("_USEADDITIONALLIGHT"));
				goto IL_015b;
			case 10:
				Shader.EnableKeyword((string)("_USEADDITIONALLIGHT"));
				goto IL_015b;
			case 11:
				{
					float x = num2;
					((CommandBuffer)(cmd)).SetGlobalVector((FogParam), (new Vector4(x, Mathf.Clamp((_settings.stepCount), (2), (256)), 1908845755, fogData.frameCount)));
					((CommandBuffer)(cmd)).SetGlobalInt((FogParam2), (_settings.maxAdditionalLights));
					((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(cmd));
					((CommandBuffer)(cmd)).Clear();
					((ScriptableRenderContext*)((nint)(&context)))->DrawRenderers((renderingData.cullResults), ref *(DrawingSettings*)((UIntPtr)(&drawingSettings)), ref _filteringSettings);
					return;
				}
				IL_015b:
				num = 4;
				break;
				IL_01ba:
				num = 3;
				break;
				IL_012d:
				num = 9;
				break;
				IL_0255:
				num2 = num3;
				num = 11;
				break;
			}
		}
	}

	private unsafe void DoFilterPass(CommandBuffer cmd, FogCameraData fogData, ref CameraData cameraData)
	{
		int num = 4;
		Material filterMaterial = default;
		RenderTexture[] rts = default;
		int num3 = default;
		while (true)
		{
			int num2;
			switch (num)
			{
			case 0:
				((Material)(filterMaterial)).DisableKeyword((string)("_FilterMode_Gaussian"));
				((Material)(filterMaterial)).DisableKeyword((string)("_FilterMode_Bilateral"));
				((Material)(filterMaterial)).EnableKeyword((string)("_FilterMode_Box4x4"));
				goto IL_0099;
			case 8:
			{
				Matrix4x4 lastViewProj = (GL.GetGPUProjectionMatrix((((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cameraData)))->GetProjectionMatrix((0))), (((byte)(0))) != 0)) * (((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cameraData)))->GetViewMatrix((0)));
				((Material)(filterMaterial)).SetMatrix((ClipToLastClip), ((fogData.lastViewProj) * (((Matrix4x4*)((nint)(&lastViewProj)))->inverse)));
				fogData.lastViewProj = lastViewProj;
				int num4 = (fogData.curRtIndex + rts.Length - ExprUtility.Xor((-2097817526), (-2097817525))) % rts.Length;
				((Material)(filterMaterial)).SetTexture((HistoryFogTexture), (Texture)(rts[num4]));
				((Material)(filterMaterial)).SetVector((TemporalFilterParam), (new Vector4(_settings.historyWeight, fogData.lastCameraPos.x, fogData.lastCameraPos.y, fogData.lastCameraPos.z)));
				if (_settings.depthClampEnable)
				{
					num = 12;
					break;
				}
				goto IL_008d;
			}
			case 17:
				num = ((VolumetricFogFeature.EFilterMode)num3) switch
				{
					VolumetricFogFeature.EFilterMode.Box4X4 => 0, 
					VolumetricFogFeature.EFilterMode.Bilateral => 7, 
					VolumetricFogFeature.EFilterMode.Point => 13, 
					VolumetricFogFeature.EFilterMode.Gaussian => 5, 
					_ => throw new ArgumentOutOfRangeException(), 
				};
				break;
			case 10:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_04b4;
			case 12:
				if (fogData.hasLastDepth)
				{
					num = 9;
					break;
				}
				goto IL_008d;
			case 1:
				((Material)(filterMaterial)).SetVector((TemporalFilterParam), (Vector4.zero));
				goto IL_030b;
			case 15:
				rts = fogData.rts;
				if (_settings.temporalFilter)
				{
					num = 2;
					break;
				}
				goto IL_02ff;
			case 3:
				((Material)(filterMaterial)).DisableKeyword((string)("_DepthClamp"));
				((Material)(filterMaterial)).EnableKeyword((string)("_DepthClamp_Neighbor"));
				goto IL_030b;
			case 14:
				((Material)(filterMaterial)).DisableKeyword((string)("_DepthClamp"));
				((Material)(filterMaterial)).DisableKeyword((string)("_DepthClamp_Neighbor"));
				goto IL_030b;
			case 13:
				((Material)(filterMaterial)).DisableKeyword((string)("_FilterMode_Gaussian"));
				((Material)(filterMaterial)).DisableKeyword((string)("_FilterMode_Bilateral"));
				((Material)(filterMaterial)).DisableKeyword((string)("_FilterMode_Box4x4"));
				goto IL_0099;
			case 7:
				((Material)(filterMaterial)).DisableKeyword((string)("_FilterMode_Gaussian"));
				((Material)(filterMaterial)).DisableKeyword((string)("_FilterMode_Box4x4"));
				((Material)(filterMaterial)).EnableKeyword((string)("_FilterMode_Bilateral"));
				goto IL_0099;
			case 6:
				num2 = (int)_settings.spatialFilterMode;
				goto IL_04b4;
			case 5:
				((Material)(filterMaterial)).DisableKeyword((string)("_FilterMode_Bilateral"));
				((Material)(filterMaterial)).DisableKeyword((string)("_FilterMode_Box4x4"));
				((Material)(filterMaterial)).EnableKeyword((string)("_FilterMode_Gaussian"));
				goto IL_0099;
			case 16:
				((Material)(filterMaterial)).DisableKeyword((string)("_DepthClamp_Neighbor"));
				((Material)(filterMaterial)).EnableKeyword((string)("_DepthClamp"));
				goto IL_030b;
			default:
				filterMaterial = fogData.filterMaterial;
				num = ((!_settings.spatialFilter) ? 10 : 6);
				break;
			case 9:
				((Material)(filterMaterial)).SetTexture((LastDepthTexture), (Texture)(fogData.lastDepth));
				((Material)(filterMaterial)).SetTexture((DepthThresholdTex), (Texture)(_settings.depthThresholdTex));
				((Material)(filterMaterial)).SetVector((DepthClampParam), (new Vector4(_settings.depthClampThresholdMin, _settings.depthClampThresholdMax, _settings.depthClampMaxDistance)));
				num = (_settings.depthClampSpread ? 3 : 16);
				break;
			case 2:
				if (fogData.hasLastColor)
				{
					num = 8;
					break;
				}
				goto IL_02ff;
			case 11:
				{
					((CommandBuffer)(cmd)).Blit(((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _fogRT)))->id)), ((Texture)(rts[fogData.curRtIndex])), (Material)(filterMaterial));
					return;
				}
				IL_04b4:
				num3 = num2;
				num = 17;
				break;
				IL_0099:
				num = 15;
				break;
				IL_008d:
				num = 14;
				break;
				IL_02ff:
				num = 1;
				break;
				IL_030b:
				num = 11;
				break;
			}
		}
	}

	private void DoComposePass(CommandBuffer cmd, FogCameraData fogData)
	{
		int num = 2;
		RenderTexture[] rts = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				fogData.curRtIndex = (fogData.curRtIndex + ExprUtility.Xor((-2097817526), (-2097817525))) % rts.Length;
				fogData.hasLastColor = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				return;
			case 1:
				fogData.hasLastColor = (byte)(0) != 0;
				return;
			}
			((CommandBuffer)(cmd)).SetGlobalInt((string)("_Merge_EnableVolumetricFog"), (0));
			Material composeMaterial = fogData.composeMaterial;
			rts = fogData.rts;
			((CommandBuffer)(cmd)).Blit((Texture)(rts[fogData.curRtIndex]), (((ScriptableRenderer)(_renderer)).cameraColorTarget), (Material)(composeMaterial));
			num = (_settings.temporalFilter ? 0 : 1);
		}
	}

	private void SetMergeFogData(CommandBuffer cmd, FogCameraData fogData)
	{
		int num = 1;
		RenderTexture[] rts = default;
		while (true)
		{
			switch (num)
			{
			default:
				((CommandBuffer)(cmd)).SetGlobalInt((string)("_Merge_EnableVolumetricFog"), (1));
				rts = fogData.rts;
				((CommandBuffer)(cmd)).SetGlobalTexture((string)("_Merge_VolumetricFogTexture"), ((Texture)(rts[fogData.curRtIndex])));
				num = ((!_settings.temporalFilter) ? 0 : 2);
				break;
			case 2:
				fogData.curRtIndex = (fogData.curRtIndex + (1)) % rts.Length;
				fogData.hasLastColor = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				return;
			case 0:
				fogData.hasLastColor = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				return;
			}
		}
	}

	private void CopyDepthPass(CommandBuffer cmd, FogCameraData fogData, ref CameraData cameraData)
	{
				goto __obf_state_44_default;
		__obf_state_44_default:
			if (_settings.temporalFilter)
			{
				goto __obf_state_44_2;
			}
			goto IL_0066;
		__obf_state_44_3:
			fogData.hasLastDepth = (byte)(0) != 0;
			return;
		__obf_state_44_2:
			if (_settings.depthClampEnable)
			{
				goto __obf_state_44_1;
			}
			goto IL_0066;
		__obf_state_44_1:
			{
				Material copyDepthMaterial = fogData.copyDepthMaterial;
				((CommandBuffer)(cmd)).Blit((Texture)(null), ((Texture)(fogData.lastDepth)), (Material)(copyDepthMaterial));
				fogData.hasLastDepth = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				fogData.lastCameraPos = ((Transform)(((UnityEngine.Component)(cameraData.camera)).transform)).position;
				return;
			}
		IL_0066:
			goto __obf_state_44_3;


	}

	public unsafe override void OnCameraCleanup(CommandBuffer cmd)
	{
		((ScriptableRenderPass)(this)).OnCameraCleanup((CommandBuffer)(cmd));
		((CommandBuffer)(cmd)).ReleaseTemporaryRT((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _fogRT)))->id));
		((CommandBuffer)(cmd)).SetGlobalInt((string)("_Merge_EnableVolumetricFog"), (ExprUtility.Multiply((-1691519837), (0))));
	}

	private unsafe void ConfigureColorTextureDesc(ref RenderTextureDescriptor descriptor, RenderTextureFormat textureFormat)
	{
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->msaaSamples = (1);
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->depthBufferBits = (0);
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->width = ((int)ExprUtility.Multiply((((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->width), (_settings.scale)));
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->height = ((int)((float)((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->height * _settings.scale));
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->colorFormat = (RenderTextureFormat)((int)textureFormat);
	}

	private unsafe void ConfigureDepthTextureDesc(ref RenderTextureDescriptor descriptor)
	{
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->colorFormat = (RenderTextureFormat)(ExprUtility.Xor((-2097817526), (-2097817525)));
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->depthBufferBits = (0);
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->msaaSamples = (1);
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->colorFormat = (RenderTextureFormat)(14);
	}

	private float Halton(int index)
	{
		float num2 = default;
		float num3 = default;
				goto __obf_state_45_default;
		__obf_state_45_1:
			num2 += (float)(index & ExprUtility.Xor((-2097817526), (-2097817525))) * num3;
			index >>= 1;
			num3 *= 1671585825;
			goto IL_007d;
		__obf_state_45_0:
			if (index > 0)
			{
				goto __obf_state_45_1;
			}
			return num2;
		__obf_state_45_default:
			{
				num2 = 1913848805;
				num3 = 1671585825;
				goto IL_007d;
			}
		IL_007d:
			goto __obf_state_45_0;


	}

	public void Dispose()
	{
		_renderer = null;
		((VolumetricFogPass.PerCameraDataManager<VolumetricFogPass.FogCameraData>)(_perCameraDataManager)).Dispose();
	}

	static VolumetricFogPass()
	{
		string[] array = new string[2];
		array[0] = "FogFinalTexture1";
		array[1] = "FogFinalTexture2";
		FogTexNames = array;
		LastDepthTexture = Shader.PropertyToID((string)("_LastDepthTexture"));
		DepthClampParam = Shader.PropertyToID((string)("_DepthClampParam"));
		MyInvViewProjMatrix = Shader.PropertyToID((string)("_MyInvViewProjMatrix"));
		DepthThresholdTex = Shader.PropertyToID((string)("_DepthThresholdTex"));
	}
}
