internal sealed class AutoExposureFragmentRenderPass : ScriptableRenderPass
{
	private static class ShaderParams
	{
		public static int _SampleCount = Shader.PropertyToID((string)("_SampleCount"));

		public static int _Response = Shader.PropertyToID((string)("_Response"));

		public static int _ClampingEnabled = Shader.PropertyToID((string)("_ClampingEnabled"));

		public static int _ClampingBracket = Shader.PropertyToID((string)("_ClampingBracket"));

		public static int _AnimateSamplePositions = Shader.PropertyToID((string)("_AnimateSamplePositions"));

		public static int _IsFirstFrame = Shader.PropertyToID((string)("_IsFirstFrame"));

		public static int _MeteringMaskMode = Shader.PropertyToID((string)("_MeteringMaskMode"));

		public static int _MeteringMaskTexture = Shader.PropertyToID((string)("_MeteringMaskTexture"));

		public static int _MeteringProceduralFalloff = Shader.PropertyToID((string)("_MeteringProceduralFalloff"));

		public static int _AdaptationMode = Shader.PropertyToID((string)("_AdaptationMode"));

		public static int _FixedCompensation = Shader.PropertyToID((string)("_FixedCompensation"));

		public static int _DarkToLightSpeed = Shader.PropertyToID((string)("_DarkToLightSpeed"));

		public static int _LightToDarkSpeed = Shader.PropertyToID((string)("_LightToDarkSpeed"));

		public static int _EvMin = Shader.PropertyToID((string)("_EvMin"));

		public static int _EvMax = Shader.PropertyToID((string)("_EvMax"));

		public static int _ExposureCompensationCurve = Shader.PropertyToID((string)("_ExposureCompensationCurve"));
	}

	private const string profilerTag = "[Auto Exposure] Fragment Pass";

	private const string cmdBufferName = "AEPass";

	private RTHandle target;

	private RTHandle[] downscaledSource;

	private RTHandle perFrameDataRt;

	private Shader fragmentCalculateExposureShader;

	private Shader fragmentApplyShader;

	private Shader fragmentBlitDataShader;

	private Shader blitScreenShader;

	private Material calculateExposure;

	private Material applyExposure;

	private Material blitData;

	private Material blitScreen;

	private const string sourceID = "_Source";

	private Dictionary<Camera, RTHandle> cameraTextureMapping;

	private AutoExposureOverride autoExposure;

	private bool isFirst;

	private const string persistentDataId = "_AutoExposureDataPrevious";

	private const string outputId = "_AutoExposureResults";

	private const string perFrameDataId = "_AutoExposureData";

	private const string downscaleId = "_DownscaleResults";

	public AutoExposureFragmentRenderPass()
	{
		int num = 2;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 1:
				if (num2 >= downscaledSource.Length)
				{
					return;
				}
				num = 0;
				continue;
			default:
				downscaledSource = new RTHandle[3];
				cameraTextureMapping = new Dictionary<Camera, RTHandle>();
				isFirst = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				base..ctor();
				cameraTextureMapping = new Dictionary<Camera, RTHandle>();
				target = RTHandles.Alloc(((Shader.PropertyToID((string)("_AutoExposureResults")))), (string)("_AutoExposureResults"));
				num2 = 0;
				break;
			case 0:
				downscaledSource[num2] = RTHandles.Alloc(((Shader.PropertyToID((string)("_DownscaleResults" + num2)))), (string)("_DownscaleResults" + num2));
				num2 += 1;
				break;
			}
			num = 1;
		}
	}

	public void Setup(AutoExposureOverride autoExposure, Shader fragmentCalculateExposureShader, Shader fragmentApplyShader, Shader fragmentBlitDataShader, Shader blitScreenShader)
	{
		this.autoExposure = autoExposure;
		this.fragmentCalculateExposureShader = fragmentCalculateExposureShader;
		this.fragmentApplyShader = fragmentApplyShader;
		this.fragmentBlitDataShader = fragmentBlitDataShader;
		this.blitScreenShader = blitScreenShader;
	}

	private unsafe void SetupMaterials()
	{
		((AutoExposureFragmentRenderPass)(this)).SetupMaterial((Shader)(fragmentCalculateExposureShader), ref calculateExposure);
		((AutoExposureFragmentRenderPass)(this)).SetupMaterial((Shader)(fragmentApplyShader), ref applyExposure);
		((AutoExposureFragmentRenderPass)(this)).SetupMaterial((Shader)(fragmentBlitDataShader), ref blitData);
		((AutoExposureFragmentRenderPass)(this)).SetupMaterial((Shader)(blitScreenShader), ref blitScreen);
	}

	private void SetupMaterial(Shader shader, ref Material material)
	{
				goto __obf_state_7_default;
		__obf_state_7_1:
			material = CoreUtils.CreateEngineMaterial((Shader)(shader));
			return;
		__obf_state_7_default:
			if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
			{
				return;
			}
			goto __obf_state_7_0;
		__obf_state_7_0:
			if ((UnityEngine.Object)(shader) != (UnityEngine.Object)(null))
			{
				goto __obf_state_7_1;
			}
			return;


	}

	private static bool IsValidRTHandle(RTHandle handle)
	{
		int num;
		if (handle != null)
		{
			num = 1;
			goto IL_0008;
		}
		goto IL_001c;
		IL_001c:
		num = 0;
		goto IL_0008;
		IL_0008:
		while (true)
		{
			switch (num)
			{
			case 2:
				return ((RenderTexture)(((RTHandle)(handle)).rt)).IsCreated();
			case 0:
				return (byte)(0) != 0;
			}
			if (!(UnityEngine.Object)(((RTHandle)(handle)).rt) != (UnityEngine.Object)(null))
			{
				break;
			}
			num = 2;
		}
		goto IL_001c;
	}

	private void ClearRenderTexture(RenderTexture renderTexture)
	{
				goto __obf_state_8_default;
		__obf_state_8_default:
			if (!(UnityEngine.Object)(renderTexture) == (UnityEngine.Object)(null))
			{
				goto __obf_state_8_2;
			}
			return;
		__obf_state_8_2:
			if (!((RenderTexture)(renderTexture)).IsCreated())
			{
				return;
			}
			goto __obf_state_8_0;
		__obf_state_8_0:
			{
				RenderTexture renderTexture2 = RenderTexture.active;
				RenderTexture.active = (RenderTexture)(renderTexture);
				GL.Clear((((byte)(1))) != 0, (((byte)(1))) != 0, (Color.black));
				RenderTexture.active = (RenderTexture)(renderTexture2);
				return;
			}


	}

	public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
	{
		((AutoExposureFragmentRenderPass)(this)).ConfigurePass((renderingData.cameraData.cameraTargetDescriptor), (Camera)(renderingData.cameraData.camera));
	}

	public unsafe void ConfigurePass(RenderTextureDescriptor cameraTextureDescriptor, Camera camera)
	{
		int num = 1;
		AutoExposureFragmentRenderPass autoExposureFragmentRenderPass2 = default;
		int num3 = default;
		int num5 = default;
		int num7 = default;
		int num9 = default;
		int num11 = default;
		int num13 = default;
		int num15 = default;
		int num17 = default;
		int num19 = default;
		int num21 = default;
		int num23 = default;
		int num25 = default;
		int num27 = default;
		float num29 = default;
		int num31 = default;
		int num33 = default;
		int num35 = default;
		int num37 = default;
		int num39 = default;
		Camera camera2 = default;
		RenderTextureDescriptor renderTextureDescriptor3 = default;
		int num78 = default;
		RTHandle value = default;
		AutoExposureFragmentRenderPass autoExposureFragmentRenderPass3 = default;
		int num116 = default;
		int num115 = default;
		int num114 = default;
		int num113 = default;
		int num112 = default;
		int num111 = default;
		int num110 = default;
		int num109 = default;
		int num108 = default;
		int num107 = default;
		int num106 = default;
		int num105 = default;
		int num104 = default;
		float num103 = default;
		int num102 = default;
		int num101 = default;
		int num100 = default;
		int num99 = default;
		int num98 = default;
		Camera camera3 = default;
		AutoExposureFragmentRenderPass autoExposureFragmentRenderPass4 = default;
		RTHandle rTHandle2 = default;
		AutoExposureFragmentRenderPass autoExposureFragmentRenderPass8 = default;
		object obj6 = default;
		AutoExposureFragmentRenderPass autoExposureFragmentRenderPass5 = default;
		int num77 = default;
		int num76 = default;
		int num75 = default;
		int num74 = default;
		int num73 = default;
		int num72 = default;
		int num71 = default;
		int num70 = default;
		int num69 = default;
		int num68 = default;
		int num67 = default;
		int num66 = default;
		int num65 = default;
		float num64 = default;
		int num63 = default;
		int num62 = default;
		int num61 = default;
		int num60 = default;
		int num59 = default;
		object obj3 = default;
		RTHandle rTHandle4 = default;
		AutoExposureFragmentRenderPass autoExposureFragmentRenderPass6 = default;
		object obj4 = default;
		int num40 = default;
		int num41 = default;
		int num42 = default;
		int num43 = default;
		int num44 = default;
		int num45 = default;
		int num46 = default;
		int num47 = default;
		int num48 = default;
		int num49 = default;
		int num50 = default;
		int num51 = default;
		int num52 = default;
		float num53 = default;
		int num54 = default;
		int num55 = default;
		int num56 = default;
		int num57 = default;
		int num58 = default;
		object obj2 = default;
		while (true)
		{
			AutoExposureFragmentRenderPass autoExposureFragmentRenderPass;
			int num2;
			int num4;
			int num6;
			int num8;
			int num10;
			int num12;
			int num14;
			int num16;
			int num18;
			int num20;
			int num22;
			int num24;
			int num26;
			float num28;
			int num30;
			int num32;
			int num34;
			int num36;
			int num38;
			object obj;
			AutoExposureFragmentRenderPass autoExposureFragmentRenderPass9;
			object obj7;
			int num136;
			int num137;
			int num138;
			int num139;
			int num140;
			int num141;
			int num142;
			int num143;
			int num144;
			int num145;
			int num146;
			int num147;
			int num148;
			float num149;
			int num150;
			int num151;
			int num152;
			int num153;
			int num154;
			object obj8;
			AutoExposureFragmentRenderPass autoExposureFragmentRenderPass7;
			object obj5;
			switch (num)
			{
			case 3:
				autoExposureFragmentRenderPass = autoExposureFragmentRenderPass2;
				num2 = num3;
				num4 = num5;
				num6 = num7;
				num8 = num9;
				num10 = num11;
				num12 = num13;
				num14 = num15;
				num16 = num17;
				num18 = num19;
				num20 = num21;
				num22 = num23;
				num24 = num25;
				num26 = num27;
				num28 = num29;
				num30 = num31;
				num32 = num33;
				num34 = num35;
				num36 = num37;
				num38 = num39;
				obj = null;
				goto IL_08bc;
			case 8:
			{
				int num117 = 1;
				int num118 = 1;
				int num119 = 1;
				int num120 = ExprUtility.Multiply((-1691519837), (0));
				int num121 = 2107430259 ^ 0x7D9CD543;
				int num122 = ExprUtility.Multiply((-1691519837), (0));
				int num123 = ExprUtility.Multiply((-1691519837), (0));
				int num124 = 2;
				int num125 = 0;
				int num126 = 0;
				int num127 = ExprUtility.Xor((-2097817526), (-2097817525));
				int num128 = 0;
				int num129 = 1;
				float num130 = 1913848805;
				int num131 = 1;
				int num132 = 0;
				int num133 = 0;
				int num134 = 0;
				int num135 = 0;
				if ((object)camera == null)
				{
					camera2 = camera;
					num39 = num135;
					num37 = num134;
					num35 = num133;
					num33 = num132;
					num31 = num131;
					num29 = num130;
					num27 = num129;
					num25 = num128;
					num23 = num127;
					num21 = num126;
					num19 = num125;
					num17 = num124;
					num15 = num123;
					num13 = num122;
					num11 = num121;
					num9 = num120;
					num7 = num119;
					num5 = num118;
					num3 = num117;
					autoExposureFragmentRenderPass2 = this;
					num = 3;
				}
				else
				{
					camera2 = camera;
					num39 = num135;
					num37 = num134;
					num35 = num133;
					num33 = num132;
					num31 = num131;
					num29 = num130;
					num27 = num129;
					num25 = num128;
					num23 = num127;
					num21 = num126;
					num19 = num125;
					num17 = num124;
					num15 = num123;
					num13 = num122;
					num11 = num121;
					num9 = num120;
					num7 = num119;
					num5 = num118;
					num3 = num117;
					autoExposureFragmentRenderPass2 = this;
					num = 24;
				}
				continue;
			}
			case 2:
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor3)))->width = (Mathf.Max((((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor3)))->width / 2), (ExprUtility.Xor((-2097817526), (-2097817525)))));
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor3)))->height = (Mathf.Max((ExprUtility.Divide((((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor3)))->height), (2))), (1)));
				RenderingUtilsHelper.ReAllocateIfNeeded(ref downscaledSource[num78], in *(RenderTextureDescriptor*)((UIntPtr)(&renderTextureDescriptor3)), (FilterMode)(ExprUtility.Xor((-2097817526), (-2097817525))), (TextureWrapMode)(1), (((byte)(0))) != 0, (1), (1913848805), (string)("_DownscaleResults" + num78));
				num78 = ExprUtility.Add((num78), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0780;
			case 20:
				if (!AutoExposureFragmentRenderPass.IsValidRTHandle((RTHandle)(value)))
				{
					goto IL_0757;
				}
				goto IL_081c;
			case 7:
			{
				((AutoExposureFragmentRenderPass)(this)).SetupMaterials();
				RenderTextureDescriptor renderTextureDescriptor = cameraTextureDescriptor;
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->colorFormat = (RenderTextureFormat)(9);
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->msaaSamples = (1);
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->depthBufferBits = (0);
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->sRGB = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				RenderingUtilsHelper.ReAllocateIfNeeded(ref target, in *(RenderTextureDescriptor*)((UIntPtr)(&renderTextureDescriptor)), (FilterMode)(0), (TextureWrapMode)(1), (((byte)(0))) != 0, (1), (1913848805), (string)("_AutoExposureResults"));
				RenderTextureDescriptor renderTextureDescriptor2 = cameraTextureDescriptor;
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor2)))->colorFormat = (RenderTextureFormat)(9);
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor2)))->sRGB = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor2)))->width = (ExprUtility.Xor((-2097817526), (-2097817525)));
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor2)))->height = (1);
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor2)))->depthBufferBits = (0);
				if (!AutoExposureFragmentRenderPass.IsValidRTHandle((RTHandle)(perFrameDataRt)))
				{
					num = 22;
					continue;
				}
				goto IL_02b7;
			}
			case 21:
				autoExposureFragmentRenderPass9 = autoExposureFragmentRenderPass3;
				obj7 = null;
				break;
			case 13:
				num136 = num116;
				num137 = num115;
				num138 = num114;
				num139 = num113;
				num140 = num112;
				num141 = num111;
				num142 = num110;
				num143 = num109;
				num144 = num108;
				num145 = num107;
				num146 = num106;
				num147 = num105;
				num148 = num104;
				num149 = num103;
				num150 = num102;
				num151 = num101;
				num152 = num100;
				num153 = num99;
				num154 = num98;
				obj8 = camera3.ToString();
				goto IL_098a;
			case 23:
				autoExposureFragmentRenderPass7 = autoExposureFragmentRenderPass4;
				obj5 = null;
				goto IL_0912;
			case 12:
				num136 = num116;
				num137 = num115;
				num138 = num114;
				num139 = num113;
				num140 = num112;
				num141 = num111;
				num142 = num110;
				num143 = num109;
				num144 = num108;
				num145 = num107;
				num146 = num106;
				num147 = num105;
				num148 = num104;
				num149 = num103;
				num150 = num102;
				num151 = num101;
				num152 = num100;
				num153 = num99;
				num154 = num98;
				obj8 = null;
				goto IL_098a;
			case 17:
				renderTextureDescriptor3 = cameraTextureDescriptor;
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor3)))->colorFormat = (RenderTextureFormat)(9);
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor3)))->msaaSamples = (1);
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor3)))->sRGB = (((byte)(0))) != 0;
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor3)))->depthBufferBits = (ExprUtility.Multiply((-1691519837), (0)));
				num78 = 0;
				goto IL_0780;
			case 19:
			{
				int num79 = 1;
				int num80 = ExprUtility.Xor((-2097817526), (-2097817525));
				int num81 = ExprUtility.Xor((-2097817526), (-2097817525));
				int num82 = 0;
				int num83 = ExprUtility.Xor((2107430259), (2107430211));
				int num84 = 0;
				int num85 = 0;
				int num86 = 2;
				int num87 = ExprUtility.Multiply((-1691519837), (0));
				int num88 = 0;
				int num89 = ExprUtility.Xor((-2097817526), (-2097817525));
				int num90 = ExprUtility.Multiply((-1691519837), (0));
				int num91 = ExprUtility.Xor((-2097817526), (-2097817525));
				float num92 = 1913848805;
				int num93 = 1;
				int num94 = ExprUtility.Multiply((-1691519837), (0));
				int num95 = 0;
				int num96 = 0;
				int num97 = 0;
				if ((object)camera == null)
				{
					camera3 = camera;
					num98 = num97;
					num99 = num96;
					num100 = num95;
					num101 = num94;
					num102 = num93;
					num103 = num92;
					num104 = num91;
					num105 = num90;
					num106 = num89;
					num107 = num88;
					num108 = num87;
					num109 = num86;
					num110 = num85;
					num111 = num84;
					num112 = num83;
					num113 = num82;
					num114 = num81;
					num115 = num80;
					num116 = num79;
					num = 12;
				}
				else
				{
					camera3 = camera;
					num98 = num97;
					num99 = num96;
					num100 = num95;
					num101 = num94;
					num102 = num93;
					num103 = num92;
					num104 = num91;
					num105 = num90;
					num106 = num89;
					num107 = num88;
					num108 = num87;
					num109 = num86;
					num110 = num85;
					num111 = num84;
					num112 = num83;
					num113 = num82;
					num114 = num81;
					num115 = num80;
					num116 = num79;
					num = 13;
				}
				continue;
			}
			case 0:
				((RTHandle)(rTHandle2)).Release();
				goto case 4;
			case 16:
				if (num78 >= downscaledSource.Length)
				{
					return;
				}
				num = 2;
				continue;
			case 18:
				autoExposureFragmentRenderPass9 = autoExposureFragmentRenderPass3;
				obj7 = ((RTHandle)(value)).rt;
				break;
			case 10:
				((AutoExposureFragmentRenderPass)(autoExposureFragmentRenderPass8)).ClearRenderTexture((RenderTexture)(obj6));
				if (cameraTextureMapping.TryGetValue(camera, out value))
				{
					num = 20;
					continue;
				}
				goto IL_0757;
			case 24:
				autoExposureFragmentRenderPass = autoExposureFragmentRenderPass2;
				num2 = num3;
				num4 = num5;
				num6 = num7;
				num8 = num9;
				num10 = num11;
				num12 = num13;
				num14 = num15;
				num16 = num17;
				num18 = num19;
				num20 = num21;
				num22 = num23;
				num24 = num25;
				num26 = num27;
				num28 = num29;
				num30 = num31;
				num32 = num33;
				num34 = num35;
				num36 = num37;
				num38 = num39;
				obj = camera2.ToString();
				goto IL_08bc;
			case 5:
				autoExposureFragmentRenderPass5.perFrameDataRt = RTHandles.Alloc((num77), (num76), (num75), (DepthBits)(num74), (GraphicsFormat)(num73), (FilterMode)(num72), (TextureWrapMode)(num71), (TextureDimension)(num70), (((byte)num69)) != 0, (((byte)num68)) != 0, (((byte)num67)) != 0, (((byte)num66)) != 0, (num65), (num64), (MSAASamples)(num63), (((byte)num62)) != 0, (((byte)num61)) != 0, (RenderTextureMemoryless)(num60), (VRTextureUsage)(num59), (string)((string)obj3 + " Per Frame Luminance Data"));
				goto IL_02b7;
			case 11:
				autoExposureFragmentRenderPass7 = autoExposureFragmentRenderPass4;
				obj5 = ((RTHandle)(rTHandle4)).rt;
				goto IL_0912;
			case 14:
				((AutoExposureFragmentRenderPass)(autoExposureFragmentRenderPass6)).ClearRenderTexture((RenderTexture)(obj4));
				cameraTextureMapping[camera] = value;
				goto IL_081c;
			case 15:
			{
				RTHandle rTHandle3 = perFrameDataRt;
				if (rTHandle3 == null)
				{
					rTHandle4 = rTHandle3;
					autoExposureFragmentRenderPass4 = this;
					num = 23;
				}
				else
				{
					rTHandle4 = rTHandle3;
					autoExposureFragmentRenderPass4 = this;
					num = 11;
				}
				continue;
			}
			case 6:
				value = RTHandles.Alloc((num40), (num41), (num42), (DepthBits)(num43), (GraphicsFormat)(num44), (FilterMode)(num45), (TextureWrapMode)(num46), (TextureDimension)(num47), (((byte)num48)) != 0, (((byte)num49)) != 0, (((byte)num50)) != 0, (((byte)num51)) != 0, (num52), (num53), (MSAASamples)(num54), (((byte)num55)) != 0, (((byte)num56)) != 0, (RenderTextureMemoryless)(num57), (VRTextureUsage)(num58), (string)((string)obj2 + " Per Frame Luminance Data Previous"));
				if (value == null)
				{
					autoExposureFragmentRenderPass3 = this;
					num = 21;
				}
				else
				{
					autoExposureFragmentRenderPass3 = this;
					num = 18;
				}
				continue;
			case 4:
				num = 8;
				continue;
			case 9:
				((RTHandle)(value)).Release();
				goto IL_0630;
			default:
				if (!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
				{
					num = 7;
					continue;
				}
				return;
			case 22:
				{
					RTHandle rTHandle = perFrameDataRt;
					if (rTHandle == null)
					{
						rTHandle2 = rTHandle;
						num = 4;
					}
					else
					{
						rTHandle2 = rTHandle;
						num = 0;
					}
					continue;
				}
				IL_02b7:
				num = 15;
				continue;
				IL_0757:
				if (value != null)
				{
					num = 9;
					continue;
				}
				goto IL_0630;
				IL_08bc:
				obj3 = obj;
				num59 = num38;
				num60 = num36;
				num61 = num34;
				num62 = num32;
				num63 = num30;
				num64 = num28;
				num65 = num26;
				num66 = num24;
				num67 = num22;
				num68 = num20;
				num69 = num18;
				num70 = num16;
				num71 = num14;
				num72 = num12;
				num73 = num10;
				num74 = num8;
				num75 = num6;
				num76 = num4;
				num77 = num2;
				autoExposureFragmentRenderPass5 = autoExposureFragmentRenderPass;
				num = 5;
				continue;
				IL_0630:
				num = 19;
				continue;
				IL_081c:
				num = 17;
				continue;
				IL_0780:
				num = 16;
				continue;
				IL_0912:
				obj6 = obj5;
				autoExposureFragmentRenderPass8 = autoExposureFragmentRenderPass7;
				num = 10;
				continue;
				IL_098a:
				obj2 = obj8;
				num58 = num154;
				num57 = num153;
				num56 = num152;
				num55 = num151;
				num54 = num150;
				num53 = num149;
				num52 = num148;
				num51 = num147;
				num50 = num146;
				num49 = num145;
				num48 = num144;
				num47 = num143;
				num46 = num142;
				num45 = num141;
				num44 = num140;
				num43 = num139;
				num42 = num138;
				num41 = num137;
				num40 = num136;
				num = 6;
				continue;
			}
			obj4 = obj7;
			autoExposureFragmentRenderPass6 = autoExposureFragmentRenderPass9;
			num = 14;
		}
	}

	public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get((string)("AEPass"));
		((AutoExposureFragmentRenderPass)(this)).ExecutePass((CommandBuffer)(commandBuffer), (RTHandle)(((ScriptableRenderer)(renderingData.cameraData.renderer)).cameraColorTargetHandle), (Camera)(renderingData.cameraData.camera), (((renderingData.cameraData.cameraType == (CameraType)2) ? ((byte)1) : ((byte)0))) != 0);
		((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
		((CommandBuffer)(commandBuffer)).Clear();
		CommandBufferPool.Release((CommandBuffer)(commandBuffer));
	}

	public unsafe void ExecutePass(CommandBuffer cmd, RTHandle source, Camera camera, bool isSceneViewCamera)
	{
		RTHandle value = default;
				goto __obf_state_9_default;
		__obf_state_9_12:
			if (!AutoExposureFragmentRenderPass.IsValidRTHandle((RTHandle)(downscaledSource[2])))
			{
				return;
			}
			goto __obf_state_9_0;
		__obf_state_9_9:
			if (AutoExposureFragmentRenderPass.IsValidRTHandle((RTHandle)(source)))
			{
				goto __obf_state_9_16;
			}
			return;
		__obf_state_9_3:
			if ((UnityEngine.Object)(blitScreen) == (UnityEngine.Object)(null))
			{
				return;
			}
			goto __obf_state_9_11;
		__obf_state_9_14:
			if (AutoExposureFragmentRenderPass.IsValidRTHandle((RTHandle)(downscaledSource[1])))
			{
				goto __obf_state_9_12;
			}
			return;
		__obf_state_9_4:
			if (!(UnityEngine.Object)(autoExposure) == (UnityEngine.Object)(null))
			{
				goto __obf_state_9_9;
			}
			return;
		__obf_state_9_10:
			if ((UnityEngine.Object)(blitData) == (UnityEngine.Object)(null))
			{
				return;
			}
			goto __obf_state_9_3;
		__obf_state_9_0:
			if (!cameraTextureMapping.TryGetValue(camera, out value))
			{
				return;
			}
			goto __obf_state_9_1;
		__obf_state_9_5:
			if (!AutoExposureFragmentRenderPass.IsValidRTHandle((RTHandle)(perFrameDataRt)))
			{
				return;
			}
			goto __obf_state_9_15;
		__obf_state_9_16:
			if (AutoExposureFragmentRenderPass.IsValidRTHandle((RTHandle)(target)))
			{
				goto __obf_state_9_5;
			}
			return;
		__obf_state_9_13:
			if (((VolumeParameter<TextureCurve>)(autoExposure.compensationCurveParameter)).value != null)
			{
				goto __obf_state_9_7;
			}
			return;
		__obf_state_9_6:
			if (!(UnityEngine.Object)(applyExposure) == (UnityEngine.Object)(null))
			{
				goto __obf_state_9_10;
			}
			return;
		__obf_state_9_7:
			if ((UnityEngine.Object)(((TextureCurve)(((VolumeParameter<TextureCurve>)(autoExposure.compensationCurveParameter)).value)).GetTexture()) == (UnityEngine.Object)(null))
			{
				return;
			}
			goto __obf_state_9_8;
		__obf_state_9_17:
			if ((UnityEngine.Object)(calculateExposure) == (UnityEngine.Object)(null))
			{
				return;
			}
			goto __obf_state_9_6;
		__obf_state_9_1:
			if (AutoExposureFragmentRenderPass.IsValidRTHandle((RTHandle)(value)))
			{
				goto __obf_state_9_17;
			}
			return;
		__obf_state_9_15:
			if (!AutoExposureFragmentRenderPass.IsValidRTHandle((RTHandle)(downscaledSource[0])))
			{
				return;
			}
			goto __obf_state_9_14;
		__obf_state_9_default:
			if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
			{
				return;
			}
			goto __obf_state_9_4;
		__obf_state_9_11:
			if ((VolumeParameter<TextureCurve>)(autoExposure.compensationCurveParameter) == (TextureCurve)(null))
			{
				return;
			}
			goto __obf_state_9_13;
		__obf_state_9_8:
			{
				((CommandBuffer)(cmd)).SetRenderTarget(((RTHandle)(source)));
				RenderTargetIdentifier renderTargetIdentifier = ((RTHandle)(value)).nameID;
				((CommandBuffer)(cmd)).SetGlobalTexture((string)("_AutoExposureDataPrevious"), (renderTargetIdentifier));
				((AutoExposureFragmentRenderPass)(this)).WriteShaderParams(ref *(CommandBuffer*)((UIntPtr)(&cmd)), ((isSceneViewCamera ? ((byte)1) : ((byte)0))) != 0);
				((CommandBuffer)(cmd)).SetGlobalTexture((string)("_Source"), ((RTHandle)(source)));
				Blitter.BlitCameraTexture((CommandBuffer)(cmd), (RTHandle)(source), (RTHandle)(downscaledSource[ExprUtility.Multiply((-1691519837), (0))]), (Material)(blitScreen), (0));
				((CommandBuffer)(cmd)).SetGlobalTexture((string)("_Source"), ((RTHandle)(downscaledSource[ExprUtility.Multiply((-1691519837), (0))])));
				Blitter.BlitCameraTexture((CommandBuffer)(cmd), (RTHandle)(source), (RTHandle)(downscaledSource[1]), (Material)(blitScreen), (ExprUtility.Multiply((-1691519837), (0))));
				((CommandBuffer)(cmd)).SetGlobalTexture((string)("_Source"), ((RTHandle)(downscaledSource[ExprUtility.Xor((-2097817526), (-2097817525))])));
				Blitter.BlitCameraTexture((CommandBuffer)(cmd), (RTHandle)(source), (RTHandle)(downscaledSource[2]), (Material)(blitScreen), (0));
				((CommandBuffer)(cmd)).SetGlobalTexture((string)("_Source"), ((RTHandle)(downscaledSource[2])));
				Blitter.BlitCameraTexture((CommandBuffer)(cmd), (RTHandle)(source), (RTHandle)(perFrameDataRt), (Material)(calculateExposure), (0));
				((CommandBuffer)(cmd)).SetGlobalTexture((string)("_Source"), ((RTHandle)(source)));
				((CommandBuffer)(cmd)).SetGlobalTexture((string)("_AutoExposureData"), ((RTHandle)(perFrameDataRt)));
				Blitter.BlitCameraTexture((CommandBuffer)(cmd), (RTHandle)(source), (RTHandle)(target), (Material)(applyExposure), (ExprUtility.Multiply((-1691519837), (0))));
				((CommandBuffer)(cmd)).SetGlobalTexture((string)("_Source"), ((RTHandle)(target)));
				Blitter.BlitCameraTexture((CommandBuffer)(cmd), (RTHandle)(target), (RTHandle)(source), (Material)(blitScreen), (0));
				Blitter.BlitCameraTexture((CommandBuffer)(cmd), (RTHandle)(source), (RTHandle)(value), (Material)(blitData), (0));
				return;
			}


	}

	private void WriteShaderParams(ref CommandBuffer cmd, bool isSceneView)
	{
		int num = 1;
		CommandBuffer commandBuffer4 = default;
		int num8 = default;
		CommandBuffer commandBuffer2 = default;
		int num6 = default;
		int num4 = default;
		AutoExposureAdaptationMode autoExposureAdaptationMode = default;
		CommandBuffer commandBuffer = default;
		int num2 = default;
		Texture texture = default;
		while (true)
		{
			CommandBuffer commandBuffer3;
			int num7;
			int num5;
			object obj;
			int num3;
			object obj2;
			switch (num)
			{
			case 4:
				commandBuffer3 = commandBuffer4;
				num7 = num8;
				num5 = ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_025b;
			case 3:
				commandBuffer3 = commandBuffer4;
				num7 = num8;
				num5 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_025b;
			case 9:
				((CommandBuffer)(commandBuffer2)).SetGlobalInteger((num6), (num4));
				autoExposureAdaptationMode = ((VolumeParameter<AutoExposureAdaptationMode>)(autoExposure.adaptationMode)).value;
				if (isSceneView)
				{
					num = 5;
					continue;
				}
				goto IL_01b7;
			case 8:
				obj = commandBuffer;
				num3 = num2;
				obj2 = Texture2D.whiteTexture;
				goto IL_027d;
			case 6:
				if (!Application.isPlaying)
				{
					num = 2;
					continue;
				}
				goto IL_0236;
			case 0:
				((CommandBuffer)(cmd)).SetGlobalInteger((ShaderParams._MeteringMaskMode), ((int)((VolumeParameter<AutoExposureMeteringMaskMode>)(autoExposure.meteringMaskMode)).value));
				obj = cmd;
				num3 = ShaderParams._MeteringMaskTexture;
				obj2 = ((VolumeParameter<Texture>)(autoExposure.meteringMaskTexture)).value;
				if (obj2 == null)
				{
					texture = (Texture)obj2;
					num2 = num3;
					commandBuffer = (CommandBuffer)obj;
					num = 8;
					continue;
				}
				goto IL_027d;
			case 2:
				autoExposureAdaptationMode = (AutoExposureAdaptationMode)ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0236;
			case 5:
				autoExposureAdaptationMode = (AutoExposureAdaptationMode)(1);
				goto IL_01b7;
			case 7:
				{
					((CommandBuffer)(commandBuffer)).SetGlobalTexture((num2), ((Texture)(texture)));
					((CommandBuffer)(cmd)).SetGlobalFloat((ShaderParams._MeteringProceduralFalloff), (((VolumeParameter<float>)(autoExposure.meteringProceduralFalloff)).value));
					((CommandBuffer)(cmd)).SetGlobalInteger((ShaderParams._AdaptationMode), ((int)autoExposureAdaptationMode));
					((CommandBuffer)(cmd)).SetGlobalFloat((ShaderParams._FixedCompensation), (((VolumeParameter<float>)(autoExposure.evCompensation)).value));
					((CommandBuffer)(cmd)).SetGlobalFloat((ShaderParams._DarkToLightSpeed), (((VolumeParameter<float>)(autoExposure.darkToLightSpeed)).value));
					((CommandBuffer)(cmd)).SetGlobalFloat((ShaderParams._LightToDarkSpeed), (((VolumeParameter<float>)(autoExposure.lightToDarkSpeed)).value));
					((CommandBuffer)(cmd)).SetGlobalFloat((ShaderParams._EvMin), (((VolumeParameter<float>)(autoExposure.evMin)).value));
					((CommandBuffer)(cmd)).SetGlobalFloat((ShaderParams._EvMax), (((VolumeParameter<float>)(autoExposure.evMax)).value));
					((CommandBuffer)(cmd)).SetGlobalTexture((ShaderParams._ExposureCompensationCurve), ((Texture)(((TextureCurve)(((VolumeParameter<TextureCurve>)(autoExposure.compensationCurveParameter)).value)).GetTexture())));
					return;
				}
				IL_01b7:
				if (!isSceneView)
				{
					num = 6;
					continue;
				}
				goto IL_0236;
				IL_025b:
				num4 = num5;
				num6 = num7;
				commandBuffer2 = commandBuffer3;
				num = 9;
				continue;
				IL_0236:
				num = 0;
				continue;
				IL_027d:
				texture = (Texture)obj2;
				num2 = num3;
				commandBuffer = (CommandBuffer)obj;
				num = 7;
				continue;
			}
			((CommandBuffer)(cmd)).SetGlobalInteger((ShaderParams._SampleCount), (((VolumeParameter<int>)(autoExposure.sampleCount)).value));
			((CommandBuffer)(cmd)).SetGlobalFloat((ShaderParams._Response), (((VolumeParameter<float>)(autoExposure.response)).value));
			((CommandBuffer)(cmd)).SetGlobalInteger((ShaderParams._ClampingEnabled), ((int)((VolumeParameter<AutoExposureMode>)(autoExposure.clampingEnabled)).value));
			((CommandBuffer)(cmd)).SetGlobalFloat((ShaderParams._ClampingBracket), (((VolumeParameter<float>)(autoExposure.clampingBracket)).value));
			((CommandBuffer)(cmd)).SetGlobalInteger((ShaderParams._AnimateSamplePositions), ((int)((VolumeParameter<AutoExposureMode>)(autoExposure.animateSamplePositions)).value));
			CommandBuffer obj3 = cmd;
			int isFirstFrame = ShaderParams._IsFirstFrame;
			if (!isFirst)
			{
				num8 = isFirstFrame;
				commandBuffer4 = obj3;
				num = 3;
			}
			else
			{
				num8 = isFirstFrame;
				commandBuffer4 = obj3;
				num = 4;
			}
		}
	}

	public override void OnCameraCleanup(CommandBuffer cmd)
	{
		isFirst = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
	}

	internal void Dispose()
	{
		int num = 12;
		RTHandle rTHandle4 = default;
		RTHandle rTHandle3 = default;
		RTHandle rTHandle5 = default;
		RTHandle rTHandle7 = default;
		RTHandle rTHandle2 = default;
		RTHandle rTHandle = default;
		while (true)
		{
			switch (num)
			{
			case 4:
			{
				downscaledSource[ExprUtility.Xor((-2097817526), (-2097817525))] = null;
				RTHandle obj3 = downscaledSource[2];
				if (obj3 == null)
				{
					rTHandle4 = obj3;
					num = 6;
				}
				else
				{
					rTHandle4 = obj3;
					num = 3;
				}
				break;
			}
			case 9:
				((RTHandle)(rTHandle3)).Release();
				goto case 8;
			case 11:
			{
				downscaledSource[2] = null;
				RTHandle rTHandle8 = perFrameDataRt;
				if (rTHandle8 == null)
				{
					rTHandle5 = rTHandle8;
					num = 10;
				}
				else
				{
					rTHandle5 = rTHandle8;
					num = 7;
				}
				break;
			}
			case 3:
				((RTHandle)(rTHandle4)).Release();
				goto case 6;
			case 2:
				((RTHandle)(rTHandle7)).Release();
				goto case 5;
			case 6:
				num = 11;
				break;
			case 14:
			{
				target = null;
				RTHandle obj2 = downscaledSource[ExprUtility.Multiply((-1691519837), (0))];
				if (obj2 == null)
				{
					rTHandle2 = obj2;
					num = 1;
				}
				else
				{
					rTHandle2 = obj2;
					num = 0;
				}
				break;
			}
			default:
			{
				RTHandle rTHandle6 = target;
				if (rTHandle6 == null)
				{
					rTHandle7 = rTHandle6;
					num = 5;
				}
				else
				{
					rTHandle7 = rTHandle6;
					num = 2;
				}
				break;
			}
			case 7:
				((RTHandle)(rTHandle5)).Release();
				goto case 10;
			case 13:
			{
				downscaledSource[0] = null;
				RTHandle obj = downscaledSource[1];
				if (obj == null)
				{
					rTHandle3 = obj;
					num = 8;
				}
				else
				{
					rTHandle3 = obj;
					num = 9;
				}
				break;
			}
			case 5:
				num = 14;
				break;
			case 0:
				((RTHandle)(rTHandle2)).Release();
				goto case 1;
			case 10:
				num = 15;
				break;
			case 8:
				num = 4;
				break;
			case 1:
				num = 13;
				break;
			case 15:
			{
				perFrameDataRt = null;
				Dictionary<Camera, RTHandle>.ValueCollection.Enumerator enumerator = cameraTextureMapping.Values.GetEnumerator();
				try
				{
					while (true)
					{
						IL_026c:
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 1:
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0254;
							default:
							{
								RTHandle current = enumerator.Current;
								if (current == null)
								{
									rTHandle = current;
									num = 1;
								}
								else
								{
									rTHandle = current;
									num = 0;
								}
								continue;
							}
							case 0:
								((RTHandle)(rTHandle)).Release();
								break;
							}
							goto IL_026c;
							continue;
							end_IL_0254:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				}
				cameraTextureMapping.Clear();
				CoreUtils.Destroy((UnityEngine.Object)(calculateExposure));
				CoreUtils.Destroy((UnityEngine.Object)(applyExposure));
				CoreUtils.Destroy((UnityEngine.Object)(blitData));
				CoreUtils.Destroy((UnityEngine.Object)(blitScreen));
				calculateExposure = null;
				applyExposure = null;
				blitData = null;
				blitScreen = null;
				return;
			}
			}
		}
	}
}
