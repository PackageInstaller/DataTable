public class GTAOPass : ScriptableRenderPass
{
	private enum ShaderPasses
	{
		AOLow,
		AOMedium,
		AOHigh,
		AOVeryHigh,
		BlurHorizontal,
		BlurVertical,
		BlurFinal,
		ClearTemporal,
		Temporal
	}

	private GTAO gtaoVolume;

	private const string k_OrthographicCameraKeyword = "_ORTHOGRAPHIC";

	private const string k_NormalReconstructionLowKeyword = "_RECONSTRUCT_NORMAL_LOW";

	private const string k_NormalReconstructionMediumKeyword = "_RECONSTRUCT_NORMAL_MEDIUM";

	private const string k_NormalReconstructionHighKeyword = "_RECONSTRUCT_NORMAL_HIGH";

	private const string k_SourceDepthKeyword = "_SOURCE_DEPTH";

	private const string k_SourceDepthNormalsKeyword = "_SOURCE_DEPTH_NORMALS";

	internal string profilerTag;

	internal Material material;

	private static readonly float[] m_TemporalRotations;

	private static readonly float[] m_SpatialOffsets;

	private uint m_sampleStep;

	private GroundTruthAmbientOcclusionSettings m_CurrentSettings;

	private Matrix4x4[] m_CameraViews = new Matrix4x4[2];

	private Matrix4x4[] m_CameraViewProjections = new Matrix4x4[2];

	private Matrix4x4[] m_InvCameraViewProjections = new Matrix4x4[2];

	private Matrix4x4[] m_PrevCameraViewProjections = new Matrix4x4[2];

	private Vector4[] m_CameraTopLeftCorner = new Vector4[2];

	private Vector4[] m_CameraXExtent = new Vector4[2];

	private Vector4[] m_CameraYExtent = new Vector4[2];

	private Vector4[] m_CameraZExtent = new Vector4[2];

	private ProfilingSampler m_ProfilingSampler = new ProfilingSampler("GTAO");

	private ScriptableRenderer m_Renderer;

	private RenderTargetIdentifier m_SSAOTexture1Target = new RenderTargetIdentifier(s_SSAOTexture1ID, ExprUtility.Multiply((-1691519837), (0)), (CubemapFace)-1, -1);

	private RenderTargetIdentifier m_SSAOTexture2Target = new RenderTargetIdentifier(s_SSAOTexture2ID, ExprUtility.Multiply((-1691519837), (0)), (CubemapFace)-1, -1);

	private RenderTargetIdentifier m_SSAOTexture3Target = new RenderTargetIdentifier(s_SSAOTexture3ID, 0, (CubemapFace)-1, -1);

	private RenderTexture m_PreviousTexture;

	private RenderTextureDescriptor m_Descriptor;

	private const string k_SSAOAmbientOcclusionParamName = "_AmbientOcclusionParam";

	private const string k_SSAOTextureName = "_ScreenSpaceOcclusionTexture";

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

	private static readonly int s_SSAOTexture1ID;

	private static readonly int s_SSAOTexture2ID;

	private static readonly int s_SSAOTexture3ID;

	private static readonly int s_SourceSize;

	private static readonly int s_HalfProjScaleID;

	private static readonly int s_FadeParamsID;

	private static readonly int s_PowExponentID;

	private static readonly int s_BiasID;

	private static readonly int s_ThicknessDecayID;

	private static readonly int s_PrevTemporalID;

	private static readonly int s_TemporalDirectionsID;

	private static readonly int s_TemporalOffsetsID;

	public GTAOPass()
	{
		m_CurrentSettings = new GroundTruthAmbientOcclusionSettings();
		m_PrevCameraViewProjections[0] = Matrix4x4.identity;
		m_PrevCameraViewProjections[1] = Matrix4x4.identity;
	}

	public bool Setup(GroundTruthAmbientOcclusionSettings featureSettings, ScriptableRenderer renderer)
	{
		int num = 1;
		GroundTruthAmbientOcclusionSettings.DepthSource source = default;
		while (true)
		{
			switch (num)
			{
			case 7:
				((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)(220);
				goto IL_0099;
			case 3:
				source = m_CurrentSettings.Source;
				num = ((source != GroundTruthAmbientOcclusionSettings.DepthSource.Depth) ? 5 : 2);
				break;
			case 5:
				if (source != (GroundTruthAmbientOcclusionSettings.DepthSource)(1))
				{
					throw new ArgumentOutOfRangeException();
				}
				num = 4;
				break;
			case 0:
				((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)(201);
				_ = m_CurrentSettings.Source;
				goto IL_0099;
			default:
				m_Renderer = renderer;
				m_CurrentSettings = featureSettings;
				num = ((m_CurrentSettings.DeferredHint == (GroundTruthAmbientOcclusionSettings.RenderPath)(1)) ? 7 : 0);
				break;
			case 2:
				((ScriptableRenderPass)(this)).ConfigureInput((ScriptableRenderPassInput)(1));
				goto IL_0120;
			case 4:
				((ScriptableRenderPass)(this)).ConfigureInput((ScriptableRenderPassInput)(2));
				goto IL_0120;
			case 6:
				{
					return (UnityEngine.Object)(material) != (UnityEngine.Object)(null);
				}
				IL_0120:
				num = 6;
				break;
				IL_0099:
				num = 3;
				break;
			}
		}
	}

	private RenderTexture SafeAllocateRT(string name, int width, int height, RenderTextureFormat format, RenderTextureReadWrite readWrite, FilterMode filterMode = FilterMode.Point, int antiAliasing = 1, bool aUseMipMap = false)
	{
		width = Mathf.Clamp((width), (1), (ExprUtility.Xor((2139387043), (2139452579))));
		height = Mathf.Clamp((height), (1), (65536));
		RenderTexture renderTexture = new RenderTexture(width, height, 0, format, readWrite);
		((UnityEngine.Object)(renderTexture)).hideFlags = (HideFlags)(ExprUtility.Add((582985239), (-582985187)));
		((UnityEngine.Object)(renderTexture)).name = (string)(name);
		((Texture)(renderTexture)).filterMode = (FilterMode)((int)filterMode);
		((Texture)(renderTexture)).wrapMode = (TextureWrapMode)(ExprUtility.Xor((-2097817526), (-2097817525)));
		((RenderTexture)(renderTexture)).antiAliasing = (Mathf.Max((antiAliasing), (1)));
		((RenderTexture)(renderTexture)).useMipMap = ((aUseMipMap ? ((byte)1) : ((byte)0))) != 0;
		((RenderTexture)(renderTexture)).Create();
		return renderTexture;
	}

	private void SafeReleaseRT(ref RenderTexture rt)
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			default:
				if ((UnityEngine.Object)(rt) != (UnityEngine.Object)(null))
				{
					break;
				}
				return;
			case 0:
				RenderTexture.active = (RenderTexture)(null);
				((RenderTexture)(rt)).Release();
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(rt));
				rt = null;
				return;
			}
			num = 0;
		}
	}

	private unsafe void SetSourceSize(CommandBuffer cmd, RenderTextureDescriptor desc)
	{
		float num2 = default;
		float num3 = default;
				goto __obf_state_27_default;
		__obf_state_27_default:
			num2 = ((RenderTextureDescriptor*)((nint)(&desc)))->width;
			num3 = ((RenderTextureDescriptor*)((nint)(&desc)))->height;
			if (((RenderTextureDescriptor*)((nint)(&desc)))->useDynamicScale)
			{
				goto __obf_state_27_1;
			}
			goto IL_0072;
		__obf_state_27_1:
			num2 *= ScalableBufferManager.widthScaleFactor;
			num3 *= ScalableBufferManager.heightScaleFactor;
			goto IL_0072;
		__obf_state_27_2:
			{
				((CommandBuffer)(cmd)).SetGlobalVector((s_SourceSize), (new Vector4(num2, num3, 1908845755 / num2, 1908845755 / num3)));
				return;
			}
		IL_0072:
			goto __obf_state_27_2;


	}

	private void FetchVolumeComponent()
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				if ((UnityEngine.Object)(gtaoVolume) == (UnityEngine.Object)(null))
				{
					break;
				}
				return;
			case 1:
				gtaoVolume = ((VolumeStack)(((VolumeManager)(VolumeManager.instance)).stack)).GetComponent<GTAO>();
				return;
			}
			num = 1;
		}
	}

	public unsafe override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
	{
		int num = 0;
		RenderTextureDescriptor cameraTargetDescriptor = default;
		int num6 = default;
		int num4 = default;
		float num2 = default;
		int num3 = default;
		int num5 = default;
		int num8 = default;
		float num7 = default;
		while (true)
		{
			int num9;
			switch (num)
			{
			case 14:
				((GTAOPass)(this)).SetKeyword((Material)(material), (string)("_RECONSTRUCT_NORMAL_LOW"), (((byte)(1))) != 0);
				((GTAOPass)(this)).SetKeyword((Material)(material), (string)("_RECONSTRUCT_NORMAL_MEDIUM"), (((byte)(0))) != 0);
				((GTAOPass)(this)).SetKeyword((Material)(material), (string)("_RECONSTRUCT_NORMAL_HIGH"), (((byte)(0))) != 0);
				goto IL_0647;
			default:
				((GTAOPass)(this)).FetchVolumeComponent();
				if ((UnityEngine.Object)(gtaoVolume) != (UnityEngine.Object)(null))
				{
					num = 6;
					break;
				}
				return;
			case 30:
				cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
				if (!m_CurrentSettings.Downsample)
				{
					num = 19;
					break;
				}
				num9 = 2;
				goto IL_0eeb;
			case 4:
				((Material)(material)).SetVector((s_ProjectionParams2ID), (new Vector4(1908845755 / ((Camera)(renderingData.cameraData.camera)).nearClipPlane, 1913848805, 1913848805, 1913848805)));
				((Material)(material)).SetMatrixArray((s_CameraViewsID), (m_CameraViews));
				((Material)(material)).SetMatrixArray((s_CameraViewProjectionsID), (m_CameraViewProjections));
				((Material)(material)).SetMatrixArray((s_InvCameraViewProjectionsID), (m_InvCameraViewProjections));
				((Material)(material)).SetMatrixArray((s_PrevCameraViewProjectionsID), (m_PrevCameraViewProjections));
				((Material)(material)).SetVectorArray((s_CameraViewTopLeftCornerID), (m_CameraTopLeftCorner));
				((Material)(material)).SetVectorArray((s_CameraViewXExtentID), (m_CameraXExtent));
				((Material)(material)).SetVectorArray((s_CameraViewYExtentID), (m_CameraYExtent));
				((Material)(material)).SetVectorArray((s_CameraViewZExtentID), (m_CameraZExtent));
				num6 = 0;
				goto IL_0d8a;
			case 9:
				m_PreviousTexture = ((GTAOPass)(this)).SafeAllocateRT((string)("PrevTemporal"), (((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Descriptor)))->width), (((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Descriptor)))->height), (RenderTextureFormat)((int)((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Descriptor)))->colorFormat), (RenderTextureReadWrite)(ExprUtility.Xor((-2097817526), (-2097817525))), (FilterMode)(1), (1), (((byte)(0))) != 0);
				((GTAOPass)(this)).ClearTemporal((CommandBuffer)(cmd));
				goto IL_0a18;
			case 11:
				num = ((num6 >= num4) ? 16 : 17);
				break;
			case 20:
				num2 = ExprUtility.Multiply((num2 * ExprUtility.Divide((1908845755), (num3))), (1671585825));
				((Material)(material)).SetFloat((s_HalfProjScaleID), (num2));
				num4 = 1;
				num5 = 0;
				goto IL_0409;
			case 1:
				num = ((num5 >= num4) ? 4 : 5);
				break;
			case 16:
				((GTAOPass)(this)).SetKeyword((Material)(material), (string)("_ORTHOGRAPHIC"), ((((Camera)(renderingData.cameraData.camera)).orthographic ? ((byte)1) : ((byte)0))) != 0);
				if (m_CurrentSettings.Source == GroundTruthAmbientOcclusionSettings.DepthSource.Depth)
				{
					num = 7;
					break;
				}
				goto IL_0647;
			case 19:
				num9 = 1;
				goto IL_0eeb;
			case 28:
				if ((UnityEngine.Object)(m_PreviousTexture) == (UnityEngine.Object)(null))
				{
					num = 9;
					break;
				}
				goto IL_0a18;
			case 15:
				if (((Texture)(m_PreviousTexture)).height != ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Descriptor)))->height)
				{
					goto IL_0df2;
				}
				goto IL_0edf;
			case 8:
			{
				m_Descriptor = cameraTargetDescriptor;
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Descriptor)))->msaaSamples = (1);
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Descriptor)))->depthBufferBits = (0);
				ref RenderTextureDescriptor descriptor = ref m_Descriptor;
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->width = (((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->width / num3);
				ref RenderTextureDescriptor descriptor2 = ref m_Descriptor;
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor2)))->height = (((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor2)))->height / num3);
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Descriptor)))->colorFormat = (RenderTextureFormat)(ExprUtility.Multiply((-1691519837), (0)));
				((CommandBuffer)(cmd)).GetTemporaryRT((s_SSAOTexture1ID), (m_Descriptor), (FilterMode)(1));
				ref RenderTextureDescriptor descriptor3 = ref m_Descriptor;
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor3)))->width = (((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor3)))->width * num3);
				ref RenderTextureDescriptor descriptor4 = ref m_Descriptor;
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor4)))->height = (((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor4)))->height * num3);
				((CommandBuffer)(cmd)).GetTemporaryRT((s_SSAOTexture2ID), (m_Descriptor), (FilterMode)(ExprUtility.Xor((-2097817526), (-2097817525))));
				((CommandBuffer)(cmd)).GetTemporaryRT((s_SSAOTexture3ID), (m_Descriptor), (FilterMode)(1));
				num = ((!m_CurrentSettings.UseTemporalFilter) ? 13 : 23);
				break;
			}
			case 17:
				m_PrevCameraViewProjections[num6] = m_CameraViewProjections[num6];
				num6 += 1;
				goto IL_0d8a;
			case 18:
			{
				num3 = num8;
				Vector4 vector5 = new Vector4(m_CurrentSettings.Intensity, m_CurrentSettings.ViewRadius, 1908845755 / (float)num3, m_CurrentSettings.RadiusTotalMultiple);
				((Material)(material)).SetVector((s_SSAOParamsID), (vector5));
				Vector2 vector6 = new Vector2(m_CurrentSettings.FadeStart, 1908845755 / m_CurrentSettings.FadeLength);
				((Material)(material)).SetVector((s_FadeParamsID), ((Vector4)(vector6)));
				((Material)(material)).SetFloat((s_PowExponentID), (m_CurrentSettings.PowExponent));
				((Material)(material)).SetFloat((s_BiasID), (m_CurrentSettings.Bias));
				float num10 = 1908845755 - m_CurrentSettings.Thickness;
				((Material)(material)).SetFloat((s_ThicknessDecayID), (ExprUtility.Multiply((1908845755 - num10 * num10), (-874934629))));
				num7 = ((Camera)(renderingData.cameraData.camera)).fieldOfView * -290689601;
				num = ((!((Camera)(renderingData.cameraData.camera)).orthographic) ? 12 : 26);
				break;
			}
			case 7:
				num = m_CurrentSettings.NormalSamples switch
				{
					GroundTruthAmbientOcclusionSettings.NormalQuality.Low => 14, 
					GroundTruthAmbientOcclusionSettings.NormalQuality.High => 22, 
					GroundTruthAmbientOcclusionSettings.NormalQuality.Medium => 29, 
					_ => throw new ArgumentOutOfRangeException(), 
				};
				break;
			case 6:
				if (((GTAO)(gtaoVolume)).IsActive())
				{
					num = 21;
					break;
				}
				return;
			case 5:
			{
				Matrix4x4 matrix4x = ((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData)))->GetViewMatrix((num5));
				Matrix4x4 matrix4x2 = ((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData)))->GetProjectionMatrix((num5));
				m_CameraViews[num5] = matrix4x;
				m_CameraViewProjections[num5] = (matrix4x2) * (matrix4x);
				m_InvCameraViewProjections[num5] = Matrix4x4.Inverse(((matrix4x2) * (matrix4x)));
				Matrix4x4 matrix4x3 = matrix4x;
				((Matrix4x4*)((nint)(&matrix4x3)))->SetColumn((3), (new Vector4(1913848805, 1913848805, 1913848805, 1908845755)));
				Matrix4x4 matrix4x4 = (matrix4x2) * (matrix4x3);
				Matrix4x4 matrix4x5 = ((Matrix4x4*)((nint)(&matrix4x4)))->inverse;
				Vector4 vector = (Vector4)(((Matrix4x4*)((nint)(&matrix4x5)))->MultiplyPoint(((Vector3)(new Vector4(943836882, 1908845755, 943836882, 1908845755)))));
				Vector4 vector2 = (Vector4)(((Matrix4x4*)((nint)(&matrix4x5)))->MultiplyPoint(((Vector3)(new Vector4(1908845755, 1908845755, 943836882, 1908845755)))));
				Vector4 vector3 = (Vector4)(((Matrix4x4*)((nint)(&matrix4x5)))->MultiplyPoint(((Vector3)(new Vector4(943836882, 943836882, 943836882, 1908845755)))));
				Vector4 vector4 = (Vector4)(((Matrix4x4*)((nint)(&matrix4x5)))->MultiplyPoint(((Vector3)(new Vector4(1913848805, 1913848805, 1908845755, 1908845755)))));
				m_CameraTopLeftCorner[num5] = vector;
				m_CameraXExtent[num5] = (vector2) - (vector);
				m_CameraYExtent[num5] = (vector3) - (vector);
				m_CameraZExtent[num5] = vector4;
				num5 += 1;
				goto IL_0409;
			}
			case 12:
				num2 = (float)((RenderTextureDescriptor*)((nint)(&cameraTargetDescriptor)))->height / (Mathf.Tan((num7 * 1671585825)) * -1492999995);
				goto IL_029f;
			case 21:
				m_CurrentSettings.Downsample = ((VolumeParameter<bool>)(gtaoVolume.Downsample)).value;
				m_CurrentSettings.Quality = ((VolumeParameter<GroundTruthAmbientOcclusionSettings.QualityLevel>)(gtaoVolume.Quality)).value;
				m_CurrentSettings.DeferredHint = ((VolumeParameter<GroundTruthAmbientOcclusionSettings.RenderPath>)(gtaoVolume.DeferredHint)).value;
				m_CurrentSettings.Source = ((VolumeParameter<GroundTruthAmbientOcclusionSettings.DepthSource>)(gtaoVolume.Source)).value;
				m_CurrentSettings.NormalSamples = ((VolumeParameter<GroundTruthAmbientOcclusionSettings.NormalQuality>)(gtaoVolume.NormalSamples)).value;
				m_CurrentSettings.DirectLightingStrength = ((VolumeParameter<float>)(gtaoVolume.DirectLightingStrength)).value;
				m_CurrentSettings.Intensity = ((VolumeParameter<float>)(gtaoVolume.Intensity)).value;
				m_CurrentSettings.PowExponent = ((VolumeParameter<float>)(gtaoVolume.PowExponent)).value;
				m_CurrentSettings.Bias = ((VolumeParameter<float>)(gtaoVolume.Bias)).value;
				m_CurrentSettings.ViewRadius = ((VolumeParameter<float>)(gtaoVolume.ViewRadius)).value;
				m_CurrentSettings.RadiusTotalMultiple = ((VolumeParameter<float>)(gtaoVolume.RadiusTotalMultiple)).value;
				m_CurrentSettings.Thickness = ((VolumeParameter<float>)(gtaoVolume.Thickness)).value;
				m_CurrentSettings.FadeStart = ((VolumeParameter<float>)(gtaoVolume.FadeStart)).value;
				m_CurrentSettings.FadeLength = ((VolumeParameter<float>)(gtaoVolume.FadeLength)).value;
				m_CurrentSettings.UseTemporalFilter = ((VolumeParameter<bool>)(gtaoVolume.UseTemporalFilter)).value;
				num = 30;
				break;
			case 25:
				((GTAOPass)(this)).SetKeyword((Material)(material), (string)("_SOURCE_DEPTH"), (((byte)(0))) != 0);
				((GTAOPass)(this)).SetKeyword((Material)(material), (string)("_SOURCE_DEPTH_NORMALS"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_0de6;
			case 13:
				((GTAOPass)(this)).SafeReleaseRT(ref m_PreviousTexture);
				goto IL_0a18;
			case 2:
				num = ((m_CurrentSettings.Source != (GroundTruthAmbientOcclusionSettings.DepthSource)(1)) ? 10 : 25);
				break;
			case 22:
				((GTAOPass)(this)).SetKeyword((Material)(material), (string)("_RECONSTRUCT_NORMAL_LOW"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((GTAOPass)(this)).SetKeyword((Material)(material), (string)("_RECONSTRUCT_NORMAL_MEDIUM"), (((byte)(0))) != 0);
				((GTAOPass)(this)).SetKeyword((Material)(material), (string)("_RECONSTRUCT_NORMAL_HIGH"), (((byte)(1))) != 0);
				goto IL_0647;
			case 26:
				num2 = ExprUtility.Divide((((RenderTextureDescriptor*)((nint)(&cameraTargetDescriptor)))->height), (((Camera)(renderingData.cameraData.camera)).orthographicSize));
				goto IL_029f;
			case 10:
				((GTAOPass)(this)).SetKeyword((Material)(material), (string)("_SOURCE_DEPTH"), (((byte)(1))) != 0);
				((GTAOPass)(this)).SetKeyword((Material)(material), (string)("_SOURCE_DEPTH_NORMALS"), (((byte)(0))) != 0);
				goto IL_0de6;
			case 3:
				if (((Texture)(m_PreviousTexture)).width == ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Descriptor)))->width)
				{
					num = 15;
					break;
				}
				goto IL_0df2;
			case 27:
				((GTAOPass)(this)).SafeReleaseRT(ref m_PreviousTexture);
				goto IL_0edf;
			case 23:
				if ((UnityEngine.Object)(m_PreviousTexture) != (UnityEngine.Object)(null))
				{
					num = 3;
					break;
				}
				goto IL_0edf;
			case 29:
				((GTAOPass)(this)).SetKeyword((Material)(material), (string)("_RECONSTRUCT_NORMAL_LOW"), (((byte)(0))) != 0);
				((GTAOPass)(this)).SetKeyword((Material)(material), (string)("_RECONSTRUCT_NORMAL_MEDIUM"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((GTAOPass)(this)).SetKeyword((Material)(material), (string)("_RECONSTRUCT_NORMAL_HIGH"), (((byte)(0))) != 0);
				goto IL_0647;
			case 24:
				{
					((ScriptableRenderPass)(this)).ConfigureTarget(((s_SSAOTexture2ID)));
					((ScriptableRenderPass)(this)).ConfigureClear((ClearFlag)(0), (Color.white));
					return;
				}
				IL_0409:
				num = 1;
				break;
				IL_0de6:
				num = 8;
				break;
				IL_029f:
				num = 20;
				break;
				IL_0eeb:
				num8 = num9;
				num = 18;
				break;
				IL_0a18:
				num = 24;
				break;
				IL_0df2:
				num = 27;
				break;
				IL_0edf:
				num = 28;
				break;
				IL_0d8a:
				num = 11;
				break;
				IL_0647:
				num = 2;
				break;
			}
		}
	}

	private void ClearTemporal(CommandBuffer cmd)
	{
		((CommandBuffer)(cmd)).SetRenderTarget(((Texture)(m_PreviousTexture)));
		((CommandBuffer)(cmd)).DrawMesh((Mesh)(RenderingUtils.fullscreenMesh), (Matrix4x4.identity), (Material)(material), (0), (7));
	}

	private void SetTemporalParams(CommandBuffer cmd)
	{
		int num = 2;
		while (true)
		{
			switch (num)
			{
			case 1:
			{
				m_sampleStep += (uint)(1);
				float num2 = m_TemporalRotations[ExprUtility.RemUn(((int)m_sampleStep), (6))];
				float num3 = m_SpatialOffsets[m_sampleStep / (uint)6 % (uint)(4)];
				((CommandBuffer)(cmd)).SetGlobalFloat((s_TemporalDirectionsID), (num2 / 1151386240));
				((CommandBuffer)(cmd)).SetGlobalFloat((s_TemporalOffsetsID), (num3));
				return;
			}
			default:
				num = (m_CurrentSettings.UseTemporalFilter ? 1 : 0);
				break;
			case 0:
				((CommandBuffer)(cmd)).SetGlobalFloat((s_TemporalDirectionsID), (1913848805));
				((CommandBuffer)(cmd)).SetGlobalFloat((s_TemporalOffsetsID), (1913848805));
				return;
			}
		}
	}

	public void SetKeyword(CommandBuffer cmd, string keyword, bool state)
	{
		switch (state ? 1 : 0)
		{
		default:
			((CommandBuffer)(cmd)).EnableShaderKeyword((string)(keyword));
			break;
		case 0:
			((CommandBuffer)(cmd)).DisableShaderKeyword((string)(keyword));
			break;
		}
	}

	public void SetKeyword(Material material, string keyword, bool state)
	{
		switch ((!state) ? 1 : 0)
		{
		default:
			((Material)(material)).EnableKeyword((string)(keyword));
			break;
		case 1:
			((Material)(material)).DisableKeyword((string)(keyword));
			break;
		}
	}

	public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 1:
				if (!((GTAO)(gtaoVolume)).IsActive())
				{
					return;
				}
				num = 2;
				break;
			case 3:
			{
				object[] array = new object[2];
				array[ExprUtility.Multiply((-1691519837), (0))] = GetType().Name;
				array[1] = profilerTag;
				UnityEngine.Debug.LogErrorFormat((string)("{0}.Execute(): Missing material. {1} render pass will not execute. Check for missing reference in the renderer resources."), (array));
				return;
			}
			case 2:
				num = ((UnityEngine.Object)(material) == (UnityEngine.Object)(null) ? 3 : 4);
				break;
			default:
				if ((UnityEngine.Object)(gtaoVolume) != (UnityEngine.Object)(null))
				{
					num = 1;
					break;
				}
				return;
			case 4:
			{
				CommandBuffer commandBuffer = CommandBufferPool.Get();
				ProfilingScope profilingScope = new ProfilingScope(commandBuffer, m_ProfilingSampler);
				try
				{
					num = 8;
					while (true)
					{
						switch (num)
						{
						case 1:
							((GTAOPass)(this)).Render((CommandBuffer)(commandBuffer), (m_SSAOTexture1Target), (GTAOPass.ShaderPasses)(2));
							goto IL_0328;
						case 0:
							((GTAOPass)(this)).RenderAndSetBaseMap((CommandBuffer)(commandBuffer), (m_SSAOTexture1Target), (m_SSAOTexture2Target), (GTAOPass.ShaderPasses)(ExprUtility.Add((2018297415), (-2018297411))));
							((GTAOPass)(this)).RenderAndSetBaseMap((CommandBuffer)(commandBuffer), (m_SSAOTexture2Target), (m_SSAOTexture3Target), (GTAOPass.ShaderPasses)(5));
							num = (m_CurrentSettings.UseTemporalFilter ? 2 : 6);
							continue;
						case 6:
							((GTAOPass)(this)).RenderAndSetBaseMap((CommandBuffer)(commandBuffer), (m_SSAOTexture3Target), (m_SSAOTexture2Target), (GTAOPass.ShaderPasses)(6));
							goto IL_0228;
						case 2:
							((GTAOPass)(this)).RenderTemporal((CommandBuffer)(commandBuffer), (m_SSAOTexture3Target), ((Texture)(m_PreviousTexture)), (m_SSAOTexture2Target));
							((CommandBuffer)(commandBuffer)).CopyTexture((m_SSAOTexture2Target), ((Texture)(m_PreviousTexture)));
							goto IL_0228;
						case 7:
							((GTAOPass)(this)).Render((CommandBuffer)(commandBuffer), (m_SSAOTexture1Target), (GTAOPass.ShaderPasses)(3));
							goto IL_0328;
						case 5:
							((GTAOPass)(this)).Render((CommandBuffer)(commandBuffer), (m_SSAOTexture1Target), (GTAOPass.ShaderPasses)(1));
							goto IL_0328;
						case 4:
							((GTAOPass)(this)).Render((CommandBuffer)(commandBuffer), (m_SSAOTexture1Target), (GTAOPass.ShaderPasses)(0));
							goto IL_0328;
						default:
							((GTAOPass)(this)).SetKeyword((CommandBuffer)(commandBuffer), (string)("_SCREEN_SPACE_OCCLUSION"), (((byte)(1))) != 0);
							((GTAOPass)(this)).SetSourceSize((CommandBuffer)(commandBuffer), (m_Descriptor));
							((GTAOPass)(this)).SetTemporalParams((CommandBuffer)(commandBuffer));
							num = m_CurrentSettings.Quality switch
							{
								GroundTruthAmbientOcclusionSettings.QualityLevel.MEDIUM => 5, 
								GroundTruthAmbientOcclusionSettings.QualityLevel.VERYHIGH => 7, 
								GroundTruthAmbientOcclusionSettings.QualityLevel.HIGH => 1, 
								GroundTruthAmbientOcclusionSettings.QualityLevel.Low => 4, 
								_ => throw new ArgumentOutOfRangeException(), 
							};
							continue;
						case 3:
							{
								((CommandBuffer)(commandBuffer)).SetGlobalTexture((string)("_ScreenSpaceOcclusionTexture"), (m_SSAOTexture2Target));
								((CommandBuffer)(commandBuffer)).SetGlobalVector((string)("_AmbientOcclusionParam"), (new Vector4(1908845755, 1913848805, 1913848805, m_CurrentSettings.DirectLightingStrength)));
								break;
							}
							IL_0228:
							num = 3;
							continue;
							IL_0328:
							num = 0;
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

	private void Render(CommandBuffer cmd, RenderTargetIdentifier target, ShaderPasses pass)
	{
		((CommandBuffer)(cmd)).SetRenderTarget((target), (RenderBufferLoadAction)(2), (RenderBufferStoreAction)(ExprUtility.Multiply((-1691519837), (0))), (target), (RenderBufferLoadAction)(2), (RenderBufferStoreAction)(3));
		((CommandBuffer)(cmd)).DrawMesh((Mesh)(RenderingUtils.fullscreenMesh), (Matrix4x4.identity), (Material)(material), (ExprUtility.Multiply((-1691519837), (0))), ((int)pass));
	}

	private void RenderAndSetBaseMap(CommandBuffer cmd, RenderTargetIdentifier baseMap, RenderTargetIdentifier target, ShaderPasses pass)
	{
		((CommandBuffer)(cmd)).SetGlobalTexture((s_BaseMapID), (baseMap));
		((GTAOPass)(this)).Render((CommandBuffer)(cmd), (target), (GTAOPass.ShaderPasses)((int)pass));
	}

	private void RenderTemporal(CommandBuffer cmd, RenderTargetIdentifier baseMap, RenderTargetIdentifier prevTemporal, RenderTargetIdentifier target)
	{
		((CommandBuffer)(cmd)).SetGlobalTexture((s_BaseMapID), (baseMap));
		((CommandBuffer)(cmd)).SetGlobalTexture((s_PrevTemporalID), (prevTemporal));
		((GTAOPass)(this)).Render((CommandBuffer)(cmd), (target), (GTAOPass.ShaderPasses)(8));
	}

	public override void OnCameraCleanup(CommandBuffer cmd)
	{
		switch ((cmd != null) ? 0 : 1)
		{
		default:
			throw new ArgumentNullException("cmd");
		case 0:
			((GTAOPass)(this)).SetKeyword((CommandBuffer)(cmd), (string)("_SCREEN_SPACE_OCCLUSION"), (((byte)(0))) != 0);
			((CommandBuffer)(cmd)).ReleaseTemporaryRT((s_SSAOTexture1ID));
			((CommandBuffer)(cmd)).ReleaseTemporaryRT((s_SSAOTexture2ID));
			((CommandBuffer)(cmd)).ReleaseTemporaryRT((s_SSAOTexture3ID));
			break;
		}
	}

	public unsafe void Dispose()
	{
		((GTAOPass)(this)).SafeReleaseRT(ref m_PreviousTexture);
	}

	static GTAOPass()
	{
		float[] array = new float[6];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.53A6DC4CCABA998BBEC14F08A0AF96428CC4DC39504A1A6FF8033E9E8E5F8248), 24, 21, 1990089283);
		m_TemporalRotations = array;
		float[] array2 = new float[4];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.C215755794210E90D92868EB5012E9D07820FF8605477A9DE6E9744D7BA3CBE9), 16, 71, 616569965);
		m_SpatialOffsets = array2;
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
		s_SSAOTexture1ID = Shader.PropertyToID((string)("_SSAO_OcclusionTexture1"));
		s_SSAOTexture2ID = Shader.PropertyToID((string)("_SSAO_OcclusionTexture2"));
		s_SSAOTexture3ID = Shader.PropertyToID((string)("_SSAO_OcclusionTexture3"));
		s_SourceSize = Shader.PropertyToID((string)("_SourceSize"));
		s_HalfProjScaleID = Shader.PropertyToID((string)("_HalfProjScale"));
		s_FadeParamsID = Shader.PropertyToID((string)("_FadeParams"));
		s_PowExponentID = Shader.PropertyToID((string)("_PowExponent"));
		s_BiasID = Shader.PropertyToID((string)("_Bias"));
		s_ThicknessDecayID = Shader.PropertyToID((string)("_ThicknessDecay"));
		s_PrevTemporalID = Shader.PropertyToID((string)("_PrevTemporal"));
		s_TemporalDirectionsID = Shader.PropertyToID((string)("_TemporalDirections"));
		s_TemporalOffsetsID = Shader.PropertyToID((string)("_TemporalOffsets"));
	}
}
