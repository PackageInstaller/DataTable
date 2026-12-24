internal sealed class AutoExposureComputeRenderPass : ScriptableRenderPass
{
	private struct ConstantData(float evMin, float evMax, float evCompensation, int adaptationMode, float darkToLightInterp, float lightToDarkInterp, float deltaTime, uint screenSizeX, uint screenSizeY, int isFirstFrame, int meteringMaskMode, float meteringProceduralFalloff)
	{
		public float evMin = evMin;

		public float evMax = evMax;

		public float evCompensation = evCompensation;

		public int adaptationMode = adaptationMode;

		public float darkToLightInterp = darkToLightInterp;

		public float lightToDarkInterp = lightToDarkInterp;

		public float deltaTime = deltaTime;

		public uint screenSizeX = screenSizeX;

		public uint screenSizeY = screenSizeY;

		public int isFirstFrame = isFirstFrame;

		public int meteringMaskMode = meteringMaskMode;

		public float meteringProceduralFalloff = meteringProceduralFalloff;
	}

	private static class ShaderParams
	{
		public static int MeteringMaskTexture = Shader.PropertyToID((string)("MeteringMaskTexture"));

		public static int Constants = Shader.PropertyToID((string)("Constants"));

		public static int Data = Shader.PropertyToID((string)("Data"));

		public static int _AutoExposureTarget = Shader.PropertyToID((string)("_AutoExposureTarget"));

		public static int ExposureCompensationCurve = Shader.PropertyToID((string)("ExposureCompensationCurve"));
	}

	private const string profilerTag = "[Auto Exposure] Compute Pass";

	private const string cmdBufferName = "AEPass";

	private ComputeShader computeShader;

	private ComputeBuffer constDataBuffer;

	private int mainKernel;

	private int updateKernel;

	private int rtKernel;

	private bool isFirst = (byte)(1) != 0;

	private uint threadGroupSizeX;

	private uint threadGroupSizeY;

	private RTHandle aeHandle;

	private const string handleId = "AutoExposureHandle";

	private Dictionary<Camera, ComputeBuffer> camBufferPairs = new Dictionary<Camera, ComputeBuffer>();

	private AutoExposureOverride autoExposure;

	public AutoExposureComputeRenderPass()
	{
		aeHandle = RTHandles.Alloc(((Shader.PropertyToID((string)("AutoExposureHandle")))), (string)("AutoExposureHandle"));
		constDataBuffer = new ComputeBuffer(1, 2107430259 ^ 0x7D9CD543);
	}

	public void Setup(AutoExposureOverride autoExposure, ComputeShader computeShader)
	{
		this.autoExposure = autoExposure;
		this.computeShader = computeShader;
	}

	private static bool IsValidRTHandle(RTHandle handle)
	{
		int num;
		if (handle != null)
		{
			num = 0;
			goto IL_0008;
		}
		goto IL_0046;
		IL_0046:
		num = 2;
		goto IL_0008;
		IL_0008:
		while (true)
		{
			switch (num)
			{
			case 1:
				return ((RenderTexture)(((RTHandle)(handle)).rt)).IsCreated();
			case 2:
				return (byte)(0) != 0;
			}
			if (!(UnityEngine.Object)(((RTHandle)(handle)).rt) != (UnityEngine.Object)(null))
			{
				break;
			}
			num = 1;
		}
		goto IL_0046;
	}

	private void OnAssemblyReload()
	{
		((AutoExposureComputeRenderPass)(this)).Dispose();
	}

	public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
	{
		((AutoExposureComputeRenderPass)(this)).ConfigurePass((renderingData.cameraData.cameraTargetDescriptor), (Camera)(renderingData.cameraData.camera));
	}

	public RenderTextureDescriptor ConfigurePass(RenderTextureDescriptor cameraTextureDescriptor, Camera camera)
	{
		RenderTextureDescriptor renderTextureDescriptor = default;
				goto __obf_state_6_default;
		__obf_state_6_1:
			if (constDataBuffer == null)
			{
				goto IL_005a;
			}
			goto __obf_state_6_2;
		__obf_state_6_default:
			renderTextureDescriptor = cameraTextureDescriptor;
			if (!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
			{
				goto __obf_state_6_0;
			}
			goto IL_005a;
		__obf_state_6_0:
			if (!(UnityEngine.Object)(computeShader) == (UnityEngine.Object)(null))
			{
				goto __obf_state_6_1;
			}
			goto IL_005a;
		__obf_state_6_2:
			{
				SetupCameraBufferPair((Camera)(camera));
				SetupRenderTexture((renderTextureDescriptor));
				SetupKernel();
				return renderTextureDescriptor;
			}
		IL_005a:
			return renderTextureDescriptor;


	}

	public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get((string)("AEPass"));
		((AutoExposureComputeRenderPass)(this)).ExecutePass((CommandBuffer)(commandBuffer), (RTHandle)(((ScriptableRenderer)(renderingData.cameraData.renderer)).cameraColorTargetHandle), (renderingData.cameraData.cameraTargetDescriptor), (Camera)(renderingData.cameraData.camera), (((renderingData.cameraData.cameraType == (CameraType)2) ? ((byte)1) : ((byte)0))) != 0);
		((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
		((CommandBuffer)(commandBuffer)).Clear();
		CommandBufferPool.Release((CommandBuffer)(commandBuffer));
	}

	public unsafe void ExecutePass(CommandBuffer cmd, RTHandle source, RenderTextureDescriptor cameraTextureDescriptor, Camera camera, bool isSceneViewCamera)
	{
		int num = 4;
		<>c__DisplayClass23_0 obj = default;
		while (true)
		{
			switch (num)
			{
			case 7:
				if ((UnityEngine.Object)(((TextureCurve)(((VolumeParameter<TextureCurve>)(autoExposure.compensationCurveParameter)).value)).GetTexture()) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 9;
				continue;
			case 5:
				if (camBufferPairs.TryGetValue(camera, out obj.cameraBuffer))
				{
					num = 1;
					continue;
				}
				return;
			case 0:
				if (!(UnityEngine.Object)(autoExposure) == (UnityEngine.Object)(null))
				{
					num = 8;
					continue;
				}
				return;
			case 10:
				if (AutoExposureComputeRenderPass.IsValidRTHandle((RTHandle)(obj.source)))
				{
					num = 11;
					continue;
				}
				return;
			case 8:
				if (!(UnityEngine.Object)(computeShader) == (UnityEngine.Object)(null))
				{
					num = 3;
					continue;
				}
				return;
			case 3:
				if (constDataBuffer != null)
				{
					num = 10;
					continue;
				}
				return;
			case 2:
				if (((VolumeParameter<TextureCurve>)(autoExposure.compensationCurveParameter)).value == null)
				{
					return;
				}
				num = 7;
				continue;
			case 6:
				if ((VolumeParameter<TextureCurve>)(autoExposure.compensationCurveParameter) == (TextureCurve)(null))
				{
					return;
				}
				num = 2;
				continue;
			case 11:
				if (AutoExposureComputeRenderPass.IsValidRTHandle((RTHandle)(aeHandle)))
				{
					num = 5;
					continue;
				}
				return;
			case 1:
				if (obj.cameraBuffer != null)
				{
					num = 6;
					continue;
				}
				return;
			case 9:
				obj.desc = cameraTextureDescriptor;
				((RenderTextureDescriptor*)((nint)(&obj.desc)))->width = (Mathf.Max(((int)ExprUtility.Multiply((ScalableBufferManager.widthScaleFactor), (((RenderTextureDescriptor*)((nint)(&obj.desc)))->width))), (ExprUtility.Xor((-2097817526), (-2097817525)))));
				((RenderTextureDescriptor*)((nint)(&obj.desc)))->height = (Mathf.Max(((int)ExprUtility.Multiply((ScalableBufferManager.heightScaleFactor), (((RenderTextureDescriptor*)((nint)(&obj.desc)))->height))), (ExprUtility.Xor((-2097817526), (-2097817525)))));
				obj.isSceneView = isSceneViewCamera;
				ExecuteComputeShader((CommandBuffer)(cmd), ref *(AutoExposureComputeRenderPass.<>c__DisplayClass23_0*)((UIntPtr)(&obj)));
				return;
			}
			obj.source = source;
			obj.<>4__this = this;
			if (!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
			{
				num = 0;
				continue;
			}
			return;
		}
	}

	public override void OnCameraCleanup(CommandBuffer cmd)
	{
		isFirst = (byte)(0) != 0;
	}

	internal void Dispose()
	{
		switch (0)
		{
		default:
		{
			Dictionary<Camera, ComputeBuffer>.ValueCollection.Enumerator enumerator = camBufferPairs.Values.GetEnumerator();
			int num;
			try
			{
				ComputeBuffer computeBuffer = default;
				while (true)
				{
					IL_007b:
					num = 0;
					while (true)
					{
						switch (num)
						{
						default:
						{
							ComputeBuffer current = enumerator.Current;
							if (current == null)
							{
								computeBuffer = current;
								num = 1;
							}
							else
							{
								computeBuffer = current;
								num = 3;
							}
							continue;
						}
						case 3:
							((ComputeBuffer)(computeBuffer)).Release();
							break;
						case 0:
							if (enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							goto end_IL_0033;
						case 1:
							break;
						}
						goto IL_007b;
						continue;
						end_IL_0033:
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
			num = 4;
			RTHandle rTHandle2 = default;
			ComputeBuffer computeBuffer2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((RTHandle)(rTHandle2)).Release();
					goto case 2;
				case 1:
				{
					aeHandle = null;
					ComputeBuffer computeBuffer3 = constDataBuffer;
					if (computeBuffer3 == null)
					{
						computeBuffer2 = computeBuffer3;
						num = 6;
					}
					else
					{
						computeBuffer2 = computeBuffer3;
						num = 5;
					}
					break;
				}
				case 5:
					((ComputeBuffer)(computeBuffer2)).Release();
					goto case 6;
				default:
				{
					camBufferPairs.Clear();
					RTHandle rTHandle = aeHandle;
					if (rTHandle == null)
					{
						rTHandle2 = rTHandle;
						num = 2;
					}
					else
					{
						rTHandle2 = rTHandle;
						num = 3;
					}
					break;
				}
				case 2:
					num = 1;
					break;
				case 6:
					num = 0;
					break;
				case 0:
					constDataBuffer = null;
					return;
				}
			}
		}
		}
	}
}
