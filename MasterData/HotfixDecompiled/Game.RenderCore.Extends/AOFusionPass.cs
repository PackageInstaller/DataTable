public class AOFusionPass : ScriptableRenderPass
{
	private AOFusionSettings _settings = new AOFusionSettings();

	private Material _material;

	private Material _lastCapsuleUploadMaterial;

	private CapsuleAOManager.AOShaderData _lastCapsuleUploadData;

	private ulong _lastCapsuleUploadVersion = (ulong)-1;

	private CapsuleAOManager.AOShaderData _aoShaderData;

	private ScriptableRenderer _renderer;

	private bool _isActive;

	private bool _historyValid;

	private int _lastRenderedFrame = -1;

	private Camera _lastRenderedCamera;

	private RTHandle[] _aoFusionRTs = new RTHandle[2];

	private RTHandle _aoFusionCurr;

	private uint m_sampleStep;

	private static readonly float[] m_TemporalRotations;

	private static readonly float[] m_SpatialOffsets;

	private static readonly string AOFusionProfilerTag;

	private readonly ProfilingSampler _profilingSampler = new ProfilingSampler(AOFusionProfilerTag);

	private const string s_SSAOTextureName = "_ScreenSpaceOcclusionTexture";

	private const string s_SSAOAmbientOcclusionParamName = "_AmbientOcclusionParam";

	private static readonly int s_SSAOTextureID;

	private static readonly int s_SSAOAmbientOcclusionParamID;

	private static readonly Vector4 s_DefaultAmbientOcclusionParam;

	public static bool s_GlobalGTAOToggle;

	private Matrix4x4 m_CameraViews;

	private Matrix4x4 m_CameraViewProjections;

	private Matrix4x4 m_InvCameraViewProjections;

	private Matrix4x4 m_PrevCameraViewProjections;

	private Vector4 m_CameraTopLeftCorner;

	private Vector4 m_CameraXExtent;

	private Vector4 m_CameraYExtent;

	private Vector4 m_CameraZExtent;

	private static readonly int s_BaseMapID;

	private static readonly int s_SSAOParamsID;

	private static readonly int s_ProjectionParams2ID;

	private static readonly int s_CameraViewsID;

	private static readonly int s_CameraViewProjectionsID;

	private static readonly int s_InvCameraViewProjectionsID;

	private static readonly int s_PrevCameraViewProjectionsID;

	private static readonly int s_CameraViewTopLeftCornerID;

	private static readonly int s_CameraViewXExtentID;

	private static readonly int s_CameraViewYExtentID;

	private static readonly int s_CameraViewZExtentID;

	private static readonly int s_SourceSize;

	private static readonly int s_HalfProjScaleID;

	private static readonly int s_PowExponentID;

	private static readonly int s_BiasID;

	private static readonly int s_ThicknessDecayID;

	private static readonly int s_StaticAOParamsID;

	private static readonly Vector4 s_DefaultStaticAOParams;

	private static readonly int s_CapsuleAO_CharacterCountId;

	private static readonly int s_CapsuleAO_GlobalCapsuleRadiusId;

	private static readonly int s_CapsuleAO_PositionAndDistanceArrayId;

	private static readonly int s_CapsuleAO_StartIDArrayId;

	private static readonly int s_CapsuleAO_EndIDArrayId;

	private static readonly int s_CapsuleAO_ShadowStartIDArrayId;

	private static readonly int s_CapsuleAO_ShadowEndIDArrayId;

	private static readonly int s_CapsuleAO_CenterRadiusArrayId;

	private static readonly int s_CapsuleAO_OffsetDistanceArrayId;

	private static readonly int s_CapsuleAO_ParamsID;

	private static readonly int s_CapsuleAO_ShadowParamsArrayID;

	private static readonly int s_CapsuleAO_LightDirectionArrayID;

	private static readonly int s_PrevTemporalID;

	private static readonly int s_TemporalDirectionsID;

	private static readonly int s_TemporalOffsetsID;

	private const string k_NormalReconstructionLowKeyword = "_RECONSTRUCT_NORMAL_LOW";

	private const string k_NormalReconstructionMediumKeyword = "_RECONSTRUCT_NORMAL_MEDIUM";

	private const string k_NormalReconstructionHighKeyword = "_RECONSTRUCT_NORMAL_HIGH";

	private const string k_SourceDepthKeyword = "_SOURCE_DEPTH";

	private const string k_SourceDepthNormalsKeyword = "_SOURCE_DEPTH_NORMALS";

	private const string k_GTAOOffKeyword = "_AO_GTAO_OFF";

	public AOFusionPass()
	{
		m_PrevCameraViewProjections = Matrix4x4.identity;
		_historyValid = (byte)(0) != 0;
	}

	public void Setup(ScriptableRenderer renderer, AOFusionSettings settings, bool featureEnabled, bool shouldRender, Camera camera, CapsuleAOManager.AOShaderData aoShaderData)
	{
		int num = 12;
		bool flag = default;
		AOFusionSettings.DepthSource depthSource = default;
		while (true)
		{
			switch (num)
			{
			case 21:
				if (_lastRenderedFrame >= 0)
				{
					num = 8;
					continue;
				}
				goto IL_0328;
			case 22:
				((ScriptableRenderPass)(this)).ConfigureInput((ScriptableRenderPassInput)(1));
				return;
			case 16:
				num = (_isActive ? 9 : 14);
				continue;
			case 10:
				((AOFusionPass)(this)).ResetHistory();
				goto IL_0348;
			case 24:
				num = ((_settings.mergeMode == AOFusionSettings.AOFusionMergeMode.PostProcess) ? 4 : 7);
				continue;
			case 23:
				if (_settings.gtaoUseTemporalFilter)
				{
					num = 3;
					continue;
				}
				goto IL_0348;
			case 6:
				_isActive = (byte)(0) != 0;
				((ScriptableRenderPass)(this)).ConfigureInput((ScriptableRenderPassInput)(0));
				((AOFusionPass)(this)).ResetHistory();
				((AOFusionPass)(this)).RTHandleRelease();
				return;
			case 5:
				if ((object)_lastRenderedCamera == camera)
				{
					goto IL_0348;
				}
				goto IL_0375;
			case 1:
				((ScriptableRenderPass)(this)).ConfigureInput((ScriptableRenderPassInput)(2));
				return;
			case 18:
				((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)(250);
				goto IL_03ea;
			case 3:
				if ((object)_lastRenderedCamera != null)
				{
					num = 5;
					continue;
				}
				goto IL_0348;
			case 9:
				((AOFusionPass)(this)).CreateMaterial();
				if ((UnityEngine.Object)(_material) == (UnityEngine.Object)(null))
				{
					num = 6;
				}
				else
				{
					num = ((!flag) ? 15 : 0);
				}
				continue;
			case 20:
				((AOFusionPass)(this)).ResetHistory();
				((AOFusionPass)(this)).RTHandleRelease();
				_isActive = (byte)(0) != 0;
				_lastRenderedFrame = -1;
				_lastRenderedCamera = null;
				((ScriptableRenderPass)(this)).ConfigureInput((ScriptableRenderPassInput)(0));
				return;
			case 2:
				num = ((depthSource != (AOFusionSettings.DepthSource)(1)) ? 13 : 1);
				continue;
			case 17:
				num = ((_settings.mergeMode == AOFusionSettings.AOFusionMergeMode.PostProcess) ? 19 : 18);
				continue;
			case 14:
				((ScriptableRenderPass)(this)).ConfigureInput((ScriptableRenderPassInput)(0));
				return;
			case 19:
				((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)(300);
				goto IL_03ea;
			case 15:
				depthSource = _settings.depthSource;
				num = ((depthSource != AOFusionSettings.DepthSource.Depth) ? 2 : 22);
				continue;
			case 8:
				if (ExprUtility.Subtract((Time.frameCount), (_lastRenderedFrame)) <= (1))
				{
					goto IL_0328;
				}
				goto IL_0375;
			case 7:
				((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)(220);
				goto IL_03ea;
			case 0:
				((ScriptableRenderPass)(this)).ConfigureInput((ScriptableRenderPassInput)(1));
				return;
			case 11:
				_lastRenderedCamera = camera;
				_isActive = (byte)(1) != 0;
				num = (flag ? 24 : 17);
				continue;
			case 4:
				((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)(240);
				goto IL_03ea;
			case 25:
				_isActive = (byte)(0) != 0;
				((ScriptableRenderPass)(this)).ConfigureInput((ScriptableRenderPassInput)(0));
				return;
			case 13:
				{
					((ScriptableRenderPass)(this)).ConfigureInput((ScriptableRenderPassInput)(1));
					return;
				}
				IL_0375:
				num = 10;
				continue;
				IL_0348:
				num = 11;
				continue;
				IL_0328:
				num = 23;
				continue;
				IL_03ea:
				num = 16;
				continue;
			}
			_settings = settings;
			_renderer = renderer;
			_aoShaderData = aoShaderData;
			flag = AOFusionPass.IsDeferredRenderingMode((ScriptableRenderer)(renderer));
			if (featureEnabled)
			{
				num = (shouldRender ? 21 : 25);
			}
			else
			{
				num = 20;
			}
		}
	}

	public unsafe override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				num = ((!_isActive) ? 2 : 1);
				break;
			case 2:
				((AOFusionPass)(this)).ResetHistory();
				AOFusionPass.SetDefaultAOGlobals((CommandBuffer)(cmd));
				return;
			case 1:
				((AOFusionPass)(this)).PrepareKeywords((CommandBuffer)(cmd), ref renderingData);
				((AOFusionPass)(this)).PrepareFrustumAndTemporalParameter((CommandBuffer)(cmd), ref renderingData);
				((AOFusionPass)(this)).PrepareGTAOParameters((CommandBuffer)(cmd), ref renderingData);
				((AOFusionPass)(this)).PrepareStaticAOParameters((CommandBuffer)(cmd));
				((AOFusionPass)(this)).PrepareCapsuleAOParameters((CommandBuffer)(cmd), ref renderingData);
				return;
			}
		}
	}

	private void PrepareKeywords(CommandBuffer cmd, ref RenderingData renderingData)
	{
		int num = 13;
		AOFusionPass aOFusionPass3 = default;
		Material material3 = default;
		object obj3 = default;
		AOFusionPass aOFusionPass = default;
		Material material = default;
		object obj = default;
		int num2 = default;
		while (true)
		{
			AOFusionPass aOFusionPass2;
			Material material2;
			object obj2;
			int num3;
			switch (num)
			{
			case 8:
				((AOFusionPass)(this)).SetKeyword((Material)(_material), (string)("_RECONSTRUCT_NORMAL_LOW"), (((byte)(0))) != 0);
				((AOFusionPass)(this)).SetKeyword((Material)(_material), (string)("_RECONSTRUCT_NORMAL_MEDIUM"), (((byte)(0))) != 0);
				((AOFusionPass)(this)).SetKeyword((Material)(_material), (string)("_RECONSTRUCT_NORMAL_HIGH"), (((byte)(1))) != 0);
				goto IL_0350;
			case 2:
				((AOFusionPass)(this)).SetKeyword((Material)(_material), (string)("_SOURCE_DEPTH"), (((byte)(1))) != 0);
				((AOFusionPass)(this)).SetKeyword((Material)(_material), (string)("_SOURCE_DEPTH_NORMALS"), (((byte)(0))) != 0);
				goto IL_0059;
			case 0:
				num = _settings.normalQuality switch
				{
					AOFusionSettings.NormalQuality.Medium => 7, 
					AOFusionSettings.NormalQuality.Low => 10, 
					AOFusionSettings.NormalQuality.High => 8, 
					_ => throw new ArgumentOutOfRangeException(), 
				};
				break;
			case 4:
				((AOFusionPass)(this)).SetKeyword((Material)(_material), (string)("_RECONSTRUCT_NORMAL_LOW"), (((byte)(0))) != 0);
				((AOFusionPass)(this)).SetKeyword((Material)(_material), (string)("_RECONSTRUCT_NORMAL_MEDIUM"), (((byte)(0))) != 0);
				((AOFusionPass)(this)).SetKeyword((Material)(_material), (string)("_RECONSTRUCT_NORMAL_HIGH"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_0350;
			default:
				if (_settings.depthSource == AOFusionSettings.DepthSource.Depth)
				{
					num = 3;
					break;
				}
				goto IL_0051;
			case 11:
				aOFusionPass2 = aOFusionPass3;
				material2 = material3;
				obj2 = obj3;
				num3 = (((s_GlobalGTAOToggle ? 1 : 0) == 0) ? 1 : 0);
				goto IL_03de;
			case 12:
				((AOFusionPass)(this)).SetKeyword((Material)(_material), (string)("_SOURCE_DEPTH"), (((byte)(0))) != 0);
				((AOFusionPass)(this)).SetKeyword((Material)(_material), (string)("_SOURCE_DEPTH_NORMALS"), (((byte)(1))) != 0);
				goto IL_0059;
			case 9:
			{
				Material material4 = _material;
				if (_settings.gtaoEnable)
				{
					obj3 = "_AO_GTAO_OFF";
					material3 = material4;
					aOFusionPass3 = this;
					num = 11;
				}
				else
				{
					obj3 = "_AO_GTAO_OFF";
					material3 = material4;
					aOFusionPass3 = this;
					num = 5;
				}
				break;
			}
			case 10:
				((AOFusionPass)(this)).SetKeyword((Material)(_material), (string)("_RECONSTRUCT_NORMAL_LOW"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((AOFusionPass)(this)).SetKeyword((Material)(_material), (string)("_RECONSTRUCT_NORMAL_MEDIUM"), (((byte)(0))) != 0);
				((AOFusionPass)(this)).SetKeyword((Material)(_material), (string)("_RECONSTRUCT_NORMAL_HIGH"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_0350;
			case 5:
				aOFusionPass2 = aOFusionPass3;
				material2 = material3;
				obj2 = obj3;
				num3 = 1;
				goto IL_03de;
			case 3:
				if (!AOFusionPass.IsDeferredRenderingMode((ScriptableRenderer)(_renderer)))
				{
					num = 0;
					break;
				}
				goto IL_0051;
			case 6:
				num = ((_settings.depthSource != (AOFusionSettings.DepthSource)(1)) ? 2 : 12);
				break;
			case 7:
				((AOFusionPass)(this)).SetKeyword((Material)(_material), (string)("_RECONSTRUCT_NORMAL_LOW"), (((byte)(0))) != 0);
				((AOFusionPass)(this)).SetKeyword((Material)(_material), (string)("_RECONSTRUCT_NORMAL_MEDIUM"), (((byte)(1))) != 0);
				((AOFusionPass)(this)).SetKeyword((Material)(_material), (string)("_RECONSTRUCT_NORMAL_HIGH"), (((byte)(0))) != 0);
				goto IL_0350;
			case 1:
				{
					((AOFusionPass)(aOFusionPass)).SetKeyword((Material)(material), (string)(obj), (((byte)num2)) != 0);
					return;
				}
				IL_0059:
				num = 9;
				break;
				IL_03de:
				num2 = num3;
				obj = obj2;
				material = material2;
				aOFusionPass = aOFusionPass2;
				num = 1;
				break;
				IL_0350:
				num = 6;
				break;
				IL_0051:
				num = 4;
				break;
			}
		}
	}

	private unsafe void PrepareFrustumAndTemporalParameter(CommandBuffer cmd, ref RenderingData renderingData)
	{
		Matrix4x4 matrix4x = ((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData)))->GetViewMatrix((ExprUtility.Multiply((-1691519837), (0))));
		Matrix4x4 matrix4x2 = ((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData)))->GetProjectionMatrix((ExprUtility.Multiply((-1691519837), (0))));
		m_CameraViews = matrix4x;
		m_CameraViewProjections = (matrix4x2) * (matrix4x);
		m_InvCameraViewProjections = Matrix4x4.Inverse(((matrix4x2) * (matrix4x)));
		Matrix4x4 matrix4x3 = matrix4x;
		((Matrix4x4*)((nint)(&matrix4x3)))->SetColumn((3), (new Vector4(1913848805, 1913848805, 1913848805, 1908845755)));
		Matrix4x4 matrix4x4 = (matrix4x2) * (matrix4x3);
		Matrix4x4 matrix4x5 = ((Matrix4x4*)((nint)(&matrix4x4)))->inverse;
		Vector4 vector = (Vector4)(((Matrix4x4*)((nint)(&matrix4x5)))->MultiplyPoint(((Vector3)(new Vector4(943836882, 1908845755, 943836882, 1908845755)))));
		Vector4 vector2 = (Vector4)(((Matrix4x4*)((nint)(&matrix4x5)))->MultiplyPoint(((Vector3)(new Vector4(1908845755, 1908845755, 943836882, 1908845755)))));
		Vector4 vector3 = (Vector4)(((Matrix4x4*)((nint)(&matrix4x5)))->MultiplyPoint(((Vector3)(new Vector4(943836882, 943836882, 943836882, 1908845755)))));
		Vector4 cameraZExtent = (Vector4)(((Matrix4x4*)((nint)(&matrix4x5)))->MultiplyPoint(((Vector3)(new Vector4(1913848805, 1913848805, 1908845755, 1908845755)))));
		m_CameraTopLeftCorner = vector;
		m_CameraXExtent = (vector2) - (vector);
		m_CameraYExtent = (vector3) - (vector);
		m_CameraZExtent = cameraZExtent;
		((Material)(_material)).SetVector((s_ProjectionParams2ID), (new Vector4(1908845755 / ((Camera)(renderingData.cameraData.camera)).nearClipPlane, 1913848805, 1913848805, 1913848805)));
		((Material)(_material)).SetMatrix((s_CameraViewsID), (m_CameraViews));
		((Material)(_material)).SetMatrix((s_CameraViewProjectionsID), (m_CameraViewProjections));
		((Material)(_material)).SetMatrix((s_InvCameraViewProjectionsID), (m_InvCameraViewProjections));
		((Material)(_material)).SetMatrix((s_PrevCameraViewProjectionsID), (m_PrevCameraViewProjections));
		((Material)(_material)).SetVector((s_CameraViewTopLeftCornerID), (m_CameraTopLeftCorner));
		((Material)(_material)).SetVector((s_CameraViewXExtentID), (m_CameraXExtent));
		((Material)(_material)).SetVector((s_CameraViewYExtentID), (m_CameraYExtent));
		((Material)(_material)).SetVector((s_CameraViewZExtentID), (m_CameraZExtent));
		m_PrevCameraViewProjections = m_CameraViewProjections;
	}

	private unsafe void PrepareGTAOParameters(CommandBuffer cmd, ref RenderingData renderingData)
	{
		int num = 1;
		RenderTextureDescriptor cameraTargetDescriptor = default;
		int num3 = default;
		while (true)
		{
			int num7;
			switch (num)
			{
			case 2:
				num7 = 1;
				goto IL_005d;
			default:
				cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
				if (!_settings.donwsample)
				{
					num = 2;
					break;
				}
				num7 = 2;
				goto IL_005d;
			case 0:
				{
					int num2 = num3;
					Vector4 vector = new Vector4(_settings.gtaoIntensity, _settings.gtaoViewRadius, 1908845755 / (float)num2, _settings.gtaoRadiusTotalMultiple);
					((Material)(_material)).SetVector((s_SSAOParamsID), (vector));
					((Material)(_material)).SetFloat((s_PowExponentID), (_settings.gtaoPowExponent));
					((Material)(_material)).SetFloat((s_BiasID), (_settings.gtaoBias));
					float num4 = 1908845755 - _settings.gtaoThickness;
					((Material)(_material)).SetFloat((s_ThicknessDecayID), ((1908845755 - num4 * num4) * -874934629));
					float num5 = ((Camera)(renderingData.cameraData.camera)).fieldOfView * -290689601;
					float num6 = (float)((RenderTextureDescriptor*)((nint)(&cameraTargetDescriptor)))->height / (Mathf.Tan((num5 * 1671585825)) * -1492999995);
					num6 = ExprUtility.Multiply((ExprUtility.Multiply((num6), (1908845755 / (float)num2))), (1671585825));
					((Material)(_material)).SetFloat((s_HalfProjScaleID), (num6));
					return;
				}
				IL_005d:
				num3 = num7;
				num = 0;
				break;
			}
		}
	}

	private void PrepareStaticAOParameters(CommandBuffer cmd)
	{
		((CommandBuffer)(cmd)).SetGlobalVector((s_StaticAOParamsID), (AOFusionPass.BuildStaticAOParams((AOFusionSettings)(_settings), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)));
	}

	public static void SetStaticAOGlobals(AOFusionSettings settings, bool isActive)
	{
		Shader.SetGlobalVector((s_StaticAOParamsID), (AOFusionPass.BuildStaticAOParams((AOFusionSettings)(settings), ((isActive ? ((byte)1) : ((byte)0))) != 0)));
	}

	private static Vector4 BuildStaticAOParams(AOFusionSettings settings, bool isActive)
	{
		if (isActive)
		{
			return 0 switch
			{
				_ => new Vector4(settings.saoIntensity, settings.saoColor.r, settings.saoColor.g, settings.saoColor.b), 
			};
		}
		return s_DefaultStaticAOParams;
	}

	private void PrepareCapsuleAOParameters(CommandBuffer cmd, ref RenderingData renderingData)
	{
		int num = 6;
		CapsuleAOManager.AOShaderData aoShaderData = default;
		int num3 = default;
		while (true)
		{
			int num2;
			switch (num)
			{
			default:
				aoShaderData = _aoShaderData;
				if (aoShaderData == null)
				{
					return;
				}
				num = 4;
				break;
			case 4:
				if ((object)_lastCapsuleUploadMaterial == _material)
				{
					num = 7;
					break;
				}
				goto IL_01e2;
			case 3:
				num2 = ((((_lastCapsuleUploadVersion == aoShaderData.version) ? 1 : 0) == 0) ? 1 : 0);
				goto IL_0210;
			case 5:
				((Material)(_material)).SetInt((s_CapsuleAO_CharacterCountId), (aoShaderData.characterCount));
				((Material)(_material)).SetVectorArray((s_CapsuleAO_ShadowParamsArrayID), (aoShaderData.shadowParamsArray));
				((Material)(_material)).SetVectorArray((s_CapsuleAO_LightDirectionArrayID), (aoShaderData.lightDirectionArray));
				((Material)(_material)).SetVectorArray((s_CapsuleAO_PositionAndDistanceArrayId), (aoShaderData.posAndDistanceArray));
				((Material)(_material)).SetFloatArray((s_CapsuleAO_StartIDArrayId), (aoShaderData.startIDArray));
				((Material)(_material)).SetFloatArray((s_CapsuleAO_EndIDArrayId), (aoShaderData.endIDArray));
				((Material)(_material)).SetFloatArray((s_CapsuleAO_ShadowStartIDArrayId), (aoShaderData.shadowStartIDArray));
				((Material)(_material)).SetFloatArray((s_CapsuleAO_ShadowEndIDArrayId), (aoShaderData.shadowEndIDArray));
				((Material)(_material)).SetVectorArray((s_CapsuleAO_CenterRadiusArrayId), (aoShaderData.centerRadiusArray));
				((Material)(_material)).SetVectorArray((s_CapsuleAO_OffsetDistanceArrayId), (aoShaderData.offsetDistanceArray));
				_lastCapsuleUploadMaterial = _material;
				_lastCapsuleUploadData = aoShaderData;
				_lastCapsuleUploadVersion = aoShaderData.version;
				goto IL_0073;
			case 1:
				if (num3 != 0)
				{
					num = 5;
					break;
				}
				goto IL_0073;
			case 7:
				if (_lastCapsuleUploadData == aoShaderData)
				{
					num = 3;
					break;
				}
				goto IL_01e2;
			case 0:
				num2 = 1;
				goto IL_0210;
			case 2:
				{
					((Material)(_material)).SetFloat((s_CapsuleAO_GlobalCapsuleRadiusId), (_settings.caoGlobalCapsuleRadius));
					Vector4 vector = new Vector4(1908845755, -1492999995, 1908845755 - _settings.caoAOIntensity, _settings.caoAOScale);
					((Material)(_material)).SetVector((s_CapsuleAO_ParamsID), (vector));
					return;
				}
				IL_01e2:
				num = 0;
				break;
				IL_0073:
				num = 2;
				break;
				IL_0210:
				num3 = num2;
				num = 1;
				break;
			}
		}
	}

	public unsafe override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		int num = 6;
		RenderTextureDescriptor renderTextureDescriptor = default;
		while (true)
		{
			switch (num)
			{
			case 5:
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->height = (((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->height);
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->width = (((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->width);
				goto IL_009d;
			case 2:
				if (_settings.donwsample)
				{
					num = 5;
					break;
				}
				goto IL_009d;
			case 1:
				((ScriptableRenderPass)(this)).ResetTarget();
				return;
			default:
				num = (_isActive ? 3 : 1);
				break;
			case 3:
				renderTextureDescriptor = ((AOFusionPass)(this)).CreateAOFusionDescriptor((cameraTextureDescriptor));
				RenderingUtils.ReAllocateIfNeeded(ref _aoFusionCurr, in *(RenderTextureDescriptor*)((UIntPtr)(&renderTextureDescriptor)), (FilterMode)(ExprUtility.Xor((-2097817526), (-2097817525))), (TextureWrapMode)(1), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (1), (1913848805), (string)("_AOFusionCurr"));
				if (_settings.gtaoUseTemporalFilter)
				{
					num = 2;
					break;
				}
				goto IL_0067;
			case 0:
				RenderingUtils.ReAllocateIfNeeded(ref _aoFusionRTs[0], in *(RenderTextureDescriptor*)((UIntPtr)(&renderTextureDescriptor)), (FilterMode)(1), (TextureWrapMode)(1), (((byte)(0))) != 0, (1), (1913848805), (string)("_AOFusion0"));
				RenderingUtils.ReAllocateIfNeeded(ref _aoFusionRTs[1], in *(RenderTextureDescriptor*)((UIntPtr)(&renderTextureDescriptor)), (FilterMode)(ExprUtility.Xor((-2097817526), (-2097817525))), (TextureWrapMode)(ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (1), (1913848805), (string)("_AOFusion1"));
				goto IL_0067;
			case 4:
				{
					((Material)(_material)).SetVector((s_SourceSize), (new Vector4(((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->width, ((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->height, ExprUtility.Divide((1908845755), (((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->width)), ExprUtility.Divide((1908845755), (((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->height)))));
					((ScriptableRenderPass)(this)).ConfigureTarget((RTHandle)(_aoFusionCurr));
					((ScriptableRenderPass)(this)).ConfigureClear((ClearFlag)(0), (Color.white));
					return;
				}
				IL_0067:
				num = 4;
				break;
				IL_009d:
				num = 0;
				break;
			}
		}
	}

	public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		int num = 2;
		CommandBuffer commandBuffer = default;
		CameraType cameraType = default;
		while (true)
		{
			switch (num)
			{
			case 3:
				commandBuffer = CommandBufferPool.Get();
				if (!_isActive)
				{
					num = 1;
					continue;
				}
				num = 0;
				break;
			case 0:
				if (cameraType == (CameraType)16)
				{
					return;
				}
				num = 3;
				continue;
			default:
				cameraType = ((Camera)(renderingData.cameraData.camera)).cameraType;
				if (cameraType != (CameraType)(4))
				{
					num = 0;
					continue;
				}
				return;
			case 1:
			{
				ProfilingScope profilingScope = new ProfilingScope(commandBuffer, _profilingSampler);
				try
				{
					switch (0)
					{
					default:
						AOFusionPass.SetDefaultAOGlobals((CommandBuffer)(commandBuffer));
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
				num = 1;
				break;
			}
			}
			break;
		}
		switch (num)
		{
		default:
			((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
			CommandBufferPool.Release((CommandBuffer)(commandBuffer));
			break;
		case 0:
		{
			ProfilingScope profilingScope = new ProfilingScope(commandBuffer, _profilingSampler);
			try
			{
				num = 13;
				CommandBuffer commandBuffer12 = default;
				int num8 = default;
				RTHandle rTHandle3 = default;
				CommandBuffer commandBuffer4 = default;
				object obj = default;
				int num4 = default;
				CommandBuffer commandBuffer7 = default;
				CommandBuffer commandBuffer9 = default;
				int num6 = default;
				CommandBuffer commandBuffer10 = default;
				object obj6 = default;
				RTHandle rTHandle2 = default;
				CommandBuffer commandBuffer2 = default;
				int num2 = default;
				RTHandle rTHandle = default;
				while (true)
				{
					CommandBuffer commandBuffer5;
					object obj2;
					object obj3;
					CommandBuffer commandBuffer6;
					int num3;
					object obj4;
					CommandBuffer commandBuffer8;
					int num5;
					object obj5;
					switch (num)
					{
					case 9:
						((AOFusionPass)(this)).Render((CommandBuffer)(commandBuffer), ((RTHandle)(_aoFusionCurr)), (AOFusionPassIndex)(2));
						goto IL_01d2;
					case 2:
						((CommandBuffer)(commandBuffer12)).SetGlobalTexture((num8), ((RTHandle)(rTHandle3)));
						((AOFusionPass)(this)).Render((CommandBuffer)(commandBuffer), ((RTHandle)(_aoFusionRTs[ExprUtility.Xor((-2097817526), (-2097817525))])), (AOFusionPassIndex)(4));
						((CommandBuffer)(commandBuffer)).CopyTexture(((RTHandle)(_aoFusionRTs[1])), ((RTHandle)(_aoFusionRTs[ExprUtility.Multiply((-1691519837), (0))])));
						_historyValid = (byte)(1) != 0;
						goto IL_01de;
					case 7:
						if (_settings.gtaoUseTemporalFilter)
						{
							num = 16;
							continue;
						}
						goto IL_01de;
					case 5:
						commandBuffer5 = commandBuffer4;
						obj2 = obj;
						obj3 = _aoFusionRTs[ExprUtility.Xor((-2097817526), (-2097817525))];
						goto IL_0568;
					case 16:
					{
						((CommandBuffer)(commandBuffer)).SetGlobalTexture((s_BaseMapID), ((RTHandle)(_aoFusionCurr)));
						CommandBuffer commandBuffer13 = commandBuffer;
						int num9 = s_PrevTemporalID;
						if (!_historyValid)
						{
							num4 = num9;
							commandBuffer7 = commandBuffer13;
							num = 18;
						}
						else
						{
							num4 = num9;
							commandBuffer7 = commandBuffer13;
							num = 17;
						}
						continue;
					}
					case 3:
						((AOFusionPass)(this)).Render((CommandBuffer)(commandBuffer), ((RTHandle)(_aoFusionCurr)), (AOFusionPassIndex)(0));
						goto IL_01d2;
					case 18:
						commandBuffer6 = commandBuffer7;
						num3 = num4;
						obj4 = _aoFusionCurr;
						goto IL_0536;
					case 10:
						num = ((_settings.mergeMode != AOFusionSettings.AOFusionMergeMode.PostProcess) ? 14 : 0);
						continue;
					case 1:
						commandBuffer8 = commandBuffer9;
						num5 = num6;
						obj5 = _aoFusionCurr;
						goto IL_059a;
					case 14:
					{
						CommandBuffer commandBuffer11 = commandBuffer;
						int num7 = s_SSAOTextureID;
						if (!_settings.gtaoUseTemporalFilter)
						{
							num6 = num7;
							commandBuffer9 = commandBuffer11;
							num = 1;
						}
						else
						{
							num6 = num7;
							commandBuffer9 = commandBuffer11;
							num = 8;
						}
						continue;
					}
					case 4:
						((CommandBuffer)(commandBuffer10)).SetGlobalTexture((string)(obj6), ((RTHandle)(rTHandle2)));
						((AOFusionPass)(this)).Render((CommandBuffer)(commandBuffer), ((RTHandle)(((ScriptableRenderer)(_renderer)).cameraColorTargetHandle)), (AOFusionPassIndex)(6));
						break;
					case 11:
						((AOFusionPass)(this)).Render((CommandBuffer)(commandBuffer), ((RTHandle)(_aoFusionCurr)), (AOFusionPassIndex)(3));
						goto IL_01d2;
					case 8:
						commandBuffer8 = commandBuffer9;
						num5 = num6;
						obj5 = _aoFusionRTs[ExprUtility.Xor((-2097817526), (-2097817525))];
						goto IL_059a;
					default:
						((AOFusionPass)(this)).SetTemporalParams((CommandBuffer)(commandBuffer));
						num = _settings.gtaoQuality switch
						{
							AOFusionSettings.GTAOQuality.Medium => 12, 
							AOFusionSettings.GTAOQuality.High => 9, 
							AOFusionSettings.GTAOQuality.Low => 3, 
							AOFusionSettings.GTAOQuality.VeryHigh => 11, 
							_ => throw new ArgumentOutOfRangeException(), 
						};
						continue;
					case 17:
						commandBuffer6 = commandBuffer7;
						num3 = num4;
						obj4 = _aoFusionRTs[0];
						goto IL_0536;
					case 12:
						((AOFusionPass)(this)).Render((CommandBuffer)(commandBuffer), ((RTHandle)(_aoFusionCurr)), (AOFusionPassIndex)(ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_01d2;
					case 6:
						commandBuffer5 = commandBuffer4;
						obj2 = obj;
						obj3 = _aoFusionCurr;
						goto IL_0568;
					case 0:
					{
						CommandBuffer commandBuffer3 = commandBuffer;
						if (!_settings.gtaoUseTemporalFilter)
						{
							obj = "_BaseMap";
							commandBuffer4 = commandBuffer3;
							num = 6;
						}
						else
						{
							obj = "_BaseMap";
							commandBuffer4 = commandBuffer3;
							num = 5;
						}
						continue;
					}
					case 15:
						{
							((CommandBuffer)(commandBuffer2)).SetGlobalTexture((num2), ((RTHandle)(rTHandle)));
							((CommandBuffer)(commandBuffer)).SetGlobalVector((s_SSAOAmbientOcclusionParamID), (new Vector4(1908845755, 1913848805, 1913848805, _settings.gtaoDirectLightingStrength)));
							break;
						}
						IL_0568:
						rTHandle2 = (RTHandle)obj3;
						obj6 = obj2;
						commandBuffer10 = commandBuffer5;
						num = 4;
						continue;
						IL_059a:
						rTHandle = (RTHandle)obj5;
						num2 = num5;
						commandBuffer2 = commandBuffer8;
						num = 15;
						continue;
						IL_01d2:
						num = 7;
						continue;
						IL_0536:
						rTHandle3 = (RTHandle)obj4;
						num8 = num3;
						commandBuffer12 = commandBuffer6;
						num = 2;
						continue;
						IL_01de:
						num = 10;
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
			default:
				((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
				CommandBufferPool.Release((CommandBuffer)(commandBuffer));
				_lastRenderedFrame = Time.frameCount;
				break;
			}
			break;
		}
		}
	}

	public override void OnCameraCleanup(CommandBuffer cmd)
	{
		AOFusionPass.SetDefaultAOGlobals((CommandBuffer)(cmd));
	}

	public static void SetDefaultAOGlobals(CommandBuffer cmd)
	{
		((CommandBuffer)(cmd)).SetGlobalTexture((s_SSAOTextureID), ((Texture)(Texture2D.whiteTexture)));
		((CommandBuffer)(cmd)).SetGlobalVector((s_SSAOAmbientOcclusionParamID), (s_DefaultAmbientOcclusionParam));
	}

	public static void SetDefaultAOGlobals()
	{
		Shader.SetGlobalTexture((s_SSAOTextureID), (Texture)(Texture2D.whiteTexture));
		Shader.SetGlobalVector((s_SSAOAmbientOcclusionParamID), (s_DefaultAmbientOcclusionParam));
	}

	public void ResetHistory()
	{
		_historyValid = (byte)(0) != 0;
		m_sampleStep = (uint)(0);
		m_PrevCameraViewProjections = Matrix4x4.identity;
	}

	public void Dispose()
	{
		_aoShaderData = null;
		_lastRenderedCamera = null;
		((AOFusionPass)(this)).DestroyMaterials();
		((AOFusionPass)(this)).RTHandleRelease();
	}

	public void InvalidateCapsuleUploadCache()
	{
		_lastCapsuleUploadMaterial = null;
		_lastCapsuleUploadData = null;
		_lastCapsuleUploadVersion = (ulong)-1;
	}

	private void DestroyMaterials()
	{
				goto __obf_state_0_default;
		__obf_state_0_default:
			if ((UnityEngine.Object)(_material) != (UnityEngine.Object)(null))
			{
				goto __obf_state_0_0;
			}
			goto IL_001a;
		__obf_state_0_0:
			RenderUtility.SafeDestroy((UnityEngine.Object)(_material));
			goto IL_001a;
		__obf_state_0_2:
			{
				_material = null;
				((AOFusionPass)(this)).InvalidateCapsuleUploadCache();
				return;
			}
		IL_001a:
			goto __obf_state_0_2;


	}

	private void RTHandleRelease()
	{
		int num = 2;
		RTHandle rTHandle2 = default;
		RTHandle rTHandle3 = default;
		RTHandle rTHandle = default;
		while (true)
		{
			switch (num)
			{
			case 1:
			{
				_aoFusionRTs[1] = null;
				RTHandle aoFusionCurr = _aoFusionCurr;
				if (aoFusionCurr == null)
				{
					rTHandle2 = aoFusionCurr;
					num = 9;
				}
				else
				{
					rTHandle2 = aoFusionCurr;
					num = 6;
				}
				break;
			}
			case 6:
				((RTHandle)(rTHandle2)).Release();
				goto case 9;
			case 3:
				((RTHandle)(rTHandle3)).Release();
				goto case 8;
			case 8:
				num = 7;
				break;
			default:
			{
				RTHandle obj2 = _aoFusionRTs[ExprUtility.Multiply((-1691519837), (0))];
				if (obj2 == null)
				{
					rTHandle3 = obj2;
					num = 8;
				}
				else
				{
					rTHandle3 = obj2;
					num = 3;
				}
				break;
			}
			case 7:
			{
				_aoFusionRTs[0] = null;
				RTHandle obj = _aoFusionRTs[1];
				if (obj == null)
				{
					rTHandle = obj;
					num = 0;
				}
				else
				{
					rTHandle = obj;
					num = 5;
				}
				break;
			}
			case 5:
				((RTHandle)(rTHandle)).Release();
				goto case 0;
			case 9:
				num = 4;
				break;
			case 0:
				num = 1;
				break;
			case 4:
				_aoFusionCurr = null;
				return;
			}
		}
	}

	private void SetTemporalParams(CommandBuffer cmd)
	{
		int num = 2;
		while (true)
		{
			switch (num)
			{
			case 0:
			{
				m_sampleStep += (uint)ExprUtility.Xor((-2097817526), (-2097817525));
				float num2 = m_TemporalRotations[ExprUtility.RemUn(((int)m_sampleStep), (6))];
				float num3 = m_SpatialOffsets[m_sampleStep / (uint)6 % (uint)ExprUtility.Add((2018297415), (-2018297411))];
				((CommandBuffer)(cmd)).SetGlobalFloat((s_TemporalDirectionsID), (num2 / 1151386240));
				((CommandBuffer)(cmd)).SetGlobalFloat((s_TemporalOffsetsID), (num3));
				return;
			}
			default:
				num = (_settings.gtaoUseTemporalFilter ? 0 : 1);
				break;
			case 1:
				((CommandBuffer)(cmd)).SetGlobalFloat((s_TemporalDirectionsID), (1913848805));
				((CommandBuffer)(cmd)).SetGlobalFloat((s_TemporalOffsetsID), (1913848805));
				return;
			}
		}
	}

	public unsafe RenderTextureDescriptor CreateAOFusionDescriptor(RenderTextureDescriptor cameraTextureDescriptor)
	{
		int num = 2;
		int num3 = default;
		while (true)
		{
			int num4;
			switch (num)
			{
			default:
				if (!_settings.donwsample)
				{
					num = 1;
					break;
				}
				num4 = 2;
				goto IL_004d;
			case 1:
				num4 = 1;
				goto IL_004d;
			case 0:
				{
					int num2 = num3;
					RenderTextureDescriptor result = cameraTextureDescriptor;
					((RenderTextureDescriptor*)((nint)(&result)))->width = (((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->width / num2);
					((RenderTextureDescriptor*)((nint)(&result)))->height = (ExprUtility.Divide((((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->height), (num2)));
					((RenderTextureDescriptor*)((nint)(&result)))->colorFormat = (RenderTextureFormat)(16);
					((RenderTextureDescriptor*)((nint)(&result)))->depthBufferBits = (0);
					((RenderTextureDescriptor*)((nint)(&result)))->msaaSamples = (ExprUtility.Xor((-2097817526), (-2097817525)));
					return result;
				}
				IL_004d:
				num3 = num4;
				num = 0;
				break;
			}
		}
	}

	private void CreateMaterial()
	{
				goto __obf_state_1_default;
		__obf_state_1_default:
			if (!(UnityEngine.Object)(_material) != (UnityEngine.Object)(null))
			{
				goto __obf_state_1_1;
			}
			return;
		__obf_state_1_1:
			if (!(UnityEngine.Object)(_settings.aoFusionShader) == (UnityEngine.Object)(null))
			{
				goto __obf_state_1_0;
			}
			return;
		__obf_state_1_0:
			_material = new Material(_settings.aoFusionShader);
			return;


	}

	private void Render(CommandBuffer cmd, RenderTargetIdentifier target, AOFusionPassIndex pass)
	{
		((CommandBuffer)(cmd)).SetRenderTarget((target), (RenderBufferLoadAction)(2), (RenderBufferStoreAction)(ExprUtility.Multiply((-1691519837), (0))), (target), (RenderBufferLoadAction)(2), (RenderBufferStoreAction)(3));
		((CommandBuffer)(cmd)).DrawMesh((Mesh)(RenderingUtils.fullscreenMesh), (Matrix4x4.identity), (Material)(_material), (ExprUtility.Multiply((-1691519837), (0))), ((int)pass));
	}

	private void SetKeyword(CommandBuffer cmd, string keyword, bool state)
	{
		switch ((!state) ? 1 : 0)
		{
		default:
			((CommandBuffer)(cmd)).EnableShaderKeyword((string)(keyword));
			break;
		case 1:
			((CommandBuffer)(cmd)).DisableShaderKeyword((string)(keyword));
			break;
		}
	}

	private void SetKeyword(Material material, string keyword, bool state)
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 1:
				((Material)(material)).EnableKeyword((string)(keyword));
				return;
			case 2:
				((Material)(material)).DisableKeyword((string)(keyword));
				return;
			}
			if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
			{
				return;
			}
			num = (state ? 1 : 2);
		}
	}

	private static bool IsDeferredRenderingMode(ScriptableRenderer renderer)
	{
		int num = 1;
		UniversalRenderer universalRenderer = default;
		while (true)
		{
			switch (num)
			{
			case 2:
				return ((UniversalRenderer)(universalRenderer)).actualRenderingMode == (RenderingMode)(1);
			case 0:
				return (byte)(0) != 0;
			}
			universalRenderer = renderer as UniversalRenderer;
			num = ((universalRenderer == null) ? 0 : 2);
		}
	}

	static AOFusionPass()
	{
		float[] array = new float[6];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.53A6DC4CCABA998BBEC14F08A0AF96428CC4DC39504A1A6FF8033E9E8E5F8248), 24, 21, 1990089283);
		m_TemporalRotations = array;
		float[] array2 = new float[ExprUtility.Add((2018297415), (-2018297411))];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.C215755794210E90D92868EB5012E9D07820FF8605477A9DE6E9744D7BA3CBE9), 16, 71, 616569965);
		m_SpatialOffsets = array2;
		AOFusionProfilerTag = "AOFusionPass";
		s_SSAOTextureID = Shader.PropertyToID((string)("_ScreenSpaceOcclusionTexture"));
		s_SSAOAmbientOcclusionParamID = Shader.PropertyToID((string)("_AmbientOcclusionParam"));
		s_DefaultAmbientOcclusionParam = new Vector4(1908845755, 1913848805, 1913848805, 1913848805);
		s_GlobalGTAOToggle = (byte)(1) != 0;
		s_BaseMapID = Shader.PropertyToID((string)("_BaseMap"));
		s_SSAOParamsID = Shader.PropertyToID((string)("_SSAOParams"));
		s_ProjectionParams2ID = Shader.PropertyToID((string)("_ProjectionParams2"));
		s_CameraViewsID = Shader.PropertyToID((string)("_CameraViews"));
		s_CameraViewProjectionsID = Shader.PropertyToID((string)("_CameraViewProjections"));
		s_InvCameraViewProjectionsID = Shader.PropertyToID((string)("_InvCameraViewProjections"));
		s_PrevCameraViewProjectionsID = Shader.PropertyToID((string)("_PrevCameraViewProjections"));
		s_CameraViewTopLeftCornerID = Shader.PropertyToID((string)("_CameraViewTopLeftCorner"));
		s_CameraViewXExtentID = Shader.PropertyToID((string)("_CameraViewXExtent"));
		s_CameraViewYExtentID = Shader.PropertyToID((string)("_CameraViewYExtent"));
		s_CameraViewZExtentID = Shader.PropertyToID((string)("_CameraViewZExtent"));
		s_SourceSize = Shader.PropertyToID((string)("_SourceSize"));
		s_HalfProjScaleID = Shader.PropertyToID((string)("_HalfProjScale"));
		s_PowExponentID = Shader.PropertyToID((string)("_PowExponent"));
		s_BiasID = Shader.PropertyToID((string)("_Bias"));
		s_ThicknessDecayID = Shader.PropertyToID((string)("_ThicknessDecay"));
		s_StaticAOParamsID = Shader.PropertyToID((string)("_StaticAOParams"));
		s_DefaultStaticAOParams = new Vector4(1913848805, 1908845755, 1908845755, 1908845755);
		s_CapsuleAO_CharacterCountId = Shader.PropertyToID((string)("_CapsuleAO_CharacterCount"));
		s_CapsuleAO_GlobalCapsuleRadiusId = Shader.PropertyToID((string)("_CapsuleAO_GlobalCapsuleRadius"));
		s_CapsuleAO_PositionAndDistanceArrayId = Shader.PropertyToID((string)("_CapsuleAO_PositionAndDistanceArray"));
		s_CapsuleAO_StartIDArrayId = Shader.PropertyToID((string)("_CapsuleAO_StartIDArray"));
		s_CapsuleAO_EndIDArrayId = Shader.PropertyToID((string)("_CapsuleAO_EndIDArray"));
		s_CapsuleAO_ShadowStartIDArrayId = Shader.PropertyToID((string)("_CapsuleAO_ShadowStartIDArray"));
		s_CapsuleAO_ShadowEndIDArrayId = Shader.PropertyToID((string)("_CapsuleAO_ShadowEndIDArray"));
		s_CapsuleAO_CenterRadiusArrayId = Shader.PropertyToID((string)("_CapsuleAO_CenterRadiusArray"));
		s_CapsuleAO_OffsetDistanceArrayId = Shader.PropertyToID((string)("_CapsuleAO_OffsetDistanceArray"));
		s_CapsuleAO_ParamsID = Shader.PropertyToID((string)("_CapsuleAO_Params"));
		s_CapsuleAO_ShadowParamsArrayID = Shader.PropertyToID((string)("_CapsuleAO_ShadowParamsArray"));
		s_CapsuleAO_LightDirectionArrayID = Shader.PropertyToID((string)("_CapsuleAO_LightDirectionArray"));
		s_PrevTemporalID = Shader.PropertyToID((string)("_PrevTemporal"));
		s_TemporalDirectionsID = Shader.PropertyToID((string)("_TemporalDirections"));
		s_TemporalOffsetsID = Shader.PropertyToID((string)("_TemporalOffsets"));
	}
}
