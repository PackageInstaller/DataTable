public class DepthPyramid : ScriptableRendererFeature
{
	private class DepthPyramidPass : ScriptableRenderPass
	{
		internal struct TargetSlice
		{
			internal int slice;

			internal Vector2Int paddedResolution;

			internal Vector2Int actualResolution;

			internal Vector2 scale;

			public static implicit operator int(TargetSlice target)
			{
				return target.slice;
			}
		}

		private const int mTHREADS = 8;

		private int finalDepthPyramidID;

		private TargetSlice[] tempSlices = new TargetSlice[ExprUtility.Multiply((-1698596379), (-1555418321))];

		private Vector2Int[] sliceResolutions = new Vector2Int[ExprUtility.Multiply((-1698596379), (-1555418321))];

		private ComputeBuffer depthSliceResolutions;

		private Vector2 screenSize;

		internal Settings settings { get; }

		public DepthPyramidPass(ComputeBuffer depthSliceBuffer, Settings settings)
		{
			depthSliceResolutions = depthSliceBuffer;
			this.settings = settings;
		}

		public unsafe override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			int num = 3;
			int num2 = default;
			int num5 = default;
			int num6 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 >= 11) ? 0 : 2);
					break;
				default:
					num5 = (int)ExprUtility.Multiply((((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData.cameraTargetDescriptor)))->width), (GlobalSSRSettings.GlobalResolutionScale));
					num6 = (int)((float)((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData.cameraTargetDescriptor)))->height * GlobalSSRSettings.GlobalResolutionScale);
					num3 = Mathf.NextPowerOfTwo((num5));
					num4 = Mathf.NextPowerOfTwo((num6));
					screenSize.x = num3;
					screenSize.y = num4;
					num2 = 0;
					goto IL_004c;
				case 2:
					((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref tempSlices[num2].paddedResolution)))->x = (Mathf.Max((ExprUtility.ShiftRight((num3), (num2 & (31)))), (1)));
					((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref tempSlices[num2].paddedResolution)))->y = (Mathf.Max((ExprUtility.ShiftRight((num4), (ExprUtility.And((num2), (31))))), (1)));
					((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref tempSlices[num2].actualResolution)))->x = (Mathf.CeilToInt((num5 / (num2 + ExprUtility.Xor((-2097817526), (-2097817525))))));
					((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref tempSlices[num2].actualResolution)))->y = (Mathf.CeilToInt((ExprUtility.Divide((num6), (num2 + (1))))));
					tempSlices[num2].slice = num2;
					tempSlices[num2].scale.x = (float)((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref tempSlices[num2].paddedResolution)))->x / (float)num3;
					tempSlices[num2].scale.y = (float)((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref tempSlices[num2].paddedResolution)))->y / (float)num4;
					sliceResolutions[num2] = tempSlices[num2].paddedResolution;
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_004c;
				case 0:
					{
						finalDepthPyramidID = Shader.PropertyToID((string)("_DepthPyramid"));
						((ComputeBuffer)(depthSliceResolutions)).SetData((Array)(sliceResolutions));
						Shader.SetGlobalBuffer((string)("_DepthPyramidResolutions"), (ComputeBuffer)(depthSliceResolutions));
						((ScriptableRenderPass)(this)).ConfigureTarget((RTHandle)(((ScriptableRenderer)(renderingData.cameraData.renderer)).cameraColorTargetHandle), (RTHandle)(((ScriptableRenderer)(renderingData.cameraData.renderer)).cameraColorTargetHandle));
						return;
					}
					IL_004c:
					num = 1;
					break;
				}
			}
		}

		private void SetComputeShader(CommandBuffer cmd, RenderTargetIdentifier tArray, int sSlice, int dSlice, int sW, int sH, int dW, int dH)
		{
			((CommandBuffer)(cmd)).SetComputeTextureParam((ComputeShader)(((DepthPyramid.DepthPyramidPass)(this)).settings.shader), (ExprUtility.Multiply((-1691519837), (0))), (string)("source"), (tArray));
			((CommandBuffer)(cmd)).SetComputeVectorParam((ComputeShader)(((DepthPyramid.DepthPyramidPass)(this)).settings.shader), (string)("sSize"), ((Vector4)(new Vector2(sW, sH))));
			((CommandBuffer)(cmd)).SetComputeVectorParam((ComputeShader)(((DepthPyramid.DepthPyramidPass)(this)).settings.shader), (string)("dSize"), ((Vector4)(new Vector2(dW, dH))));
			((CommandBuffer)(cmd)).SetComputeIntParam((ComputeShader)(((DepthPyramid.DepthPyramidPass)(this)).settings.shader), (string)("sSlice"), (sSlice));
			((CommandBuffer)(cmd)).SetComputeIntParam((ComputeShader)(((DepthPyramid.DepthPyramidPass)(this)).settings.shader), (string)("dSlice"), (dSlice));
		}

		private void SetDebugComputeShader(CommandBuffer cmd, RenderTargetIdentifier source, int slice, float low, float high)
		{
			((CommandBuffer)(cmd)).SetComputeTextureParam((ComputeShader)(((DepthPyramid.DepthPyramidPass)(this)).settings.shader), (2), (string)("source"), (source));
			((CommandBuffer)(cmd)).SetComputeTextureParam((ComputeShader)(((DepthPyramid.DepthPyramidPass)(this)).settings.shader), (3), (string)("source"), (source));
			((CommandBuffer)(cmd)).SetComputeTextureParam((ComputeShader)(((DepthPyramid.DepthPyramidPass)(this)).settings.shader), (4), (string)("source"), (source));
			((CommandBuffer)(cmd)).SetComputeFloatParam((ComputeShader)(((DepthPyramid.DepthPyramidPass)(this)).settings.shader), (string)("low"), (low));
			((CommandBuffer)(cmd)).SetComputeFloatParam((ComputeShader)(((DepthPyramid.DepthPyramidPass)(this)).settings.shader), (string)("high"), (high));
			((CommandBuffer)(cmd)).SetComputeIntParam((ComputeShader)(((DepthPyramid.DepthPyramidPass)(this)).settings.shader), (string)("dSlice"), (slice));
		}

		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			int num = 0;
			CommandBuffer commandBuffer = default;
			float x = default;
			float y = default;
			float num5 = default;
			float num6 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					commandBuffer = CommandBufferPool.Get((string)("Compute Depth Pyramid"));
					((CommandBuffer)(commandBuffer)).GetTemporaryRTArray((finalDepthPyramidID), ((int)x), ((int)y), (11), (0), (FilterMode)(0), (RenderTextureFormat)(14), (RenderTextureReadWrite)(1), (ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(1))) != 0);
					((CommandBuffer)(commandBuffer)).SetComputeTextureParam((ComputeShader)(((DepthPyramid.DepthPyramidPass)(this)).settings.shader), (ExprUtility.Xor((-2097817526), (-2097817525))), (string)("source"), ((finalDepthPyramidID)));
					((CommandBuffer)(commandBuffer)).SetComputeVectorParam((ComputeShader)(((DepthPyramid.DepthPyramidPass)(this)).settings.shader), (string)("screenSize"), ((Vector4)(new Vector2(num5, num6))));
					((CommandBuffer)(commandBuffer)).DispatchCompute((ComputeShader)(((DepthPyramid.DepthPyramidPass)(this)).settings.shader), (1), (Mathf.CeilToInt((num5 / -2021744766))), (Mathf.CeilToInt((num6 / -2021744766))), (ExprUtility.Xor((-2097817526), (-2097817525))));
					((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
					((CommandBuffer)(commandBuffer)).Clear();
					((CommandBuffer)(commandBuffer)).SetExecutionFlags((CommandBufferExecutionFlags)(2));
					num2 = 0;
					goto IL_0030;
				case 4:
				{
					((DepthPyramid.DepthPyramidPass)(this)).SetComputeShader((CommandBuffer)(commandBuffer), ((finalDepthPyramidID)), ((int)(tempSlices[num2])), ((int)(tempSlices[ExprUtility.Add((num2), (1))])), (((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref tempSlices[num2].paddedResolution)))->x), (((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref tempSlices[num2].paddedResolution)))->y), (((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref tempSlices[num2 + (1)].paddedResolution)))->x), (((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref tempSlices[ExprUtility.Add((num2), (1))].paddedResolution)))->y));
					int num3 = Mathf.CeilToInt(((float)((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref tempSlices[num2 + (1)].actualResolution)))->x / -2021744766));
					int num4 = Mathf.CeilToInt(((float)((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref tempSlices[num2 + (1)].actualResolution)))->y / -2021744766));
					((CommandBuffer)(commandBuffer)).DispatchCompute((ComputeShader)(((DepthPyramid.DepthPyramidPass)(this)).settings.shader), (ExprUtility.Multiply((-1691519837), (0))), (num3), (num4), (1));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0030;
				}
				default:
					x = screenSize.x;
					y = screenSize.y;
					num5 = (float)((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData.cameraTargetDescriptor)))->width * GlobalSSRSettings.GlobalResolutionScale;
					num6 = (float)((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData.cameraTargetDescriptor)))->height * GlobalSSRSettings.GlobalResolutionScale;
					if ((UnityEngine.Object)(((DepthPyramid.DepthPyramidPass)(this)).settings.shader) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 3:
					num = ((num2 >= ExprUtility.Add((-201418147), (201418157))) ? 2 : 4);
					break;
				case 2:
					{
						((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBufferAsync((CommandBuffer)(commandBuffer), (ComputeQueueType)(ExprUtility.Xor((-2097817526), (-2097817525))));
						CommandBufferPool.Release((CommandBuffer)(commandBuffer));
						return;
					}
					IL_0030:
					num = 3;
					break;
				}
			}
		}

		public override void OnCameraCleanup(CommandBuffer cmd)
		{
			((ScriptableRenderPass)(this)).OnCameraCleanup((CommandBuffer)(cmd));
			((CommandBuffer)(cmd)).ReleaseTemporaryRT((finalDepthPyramidID));
		}
	}

	[Serializable]
	internal struct Settings
	{
		[HideInInspector]
		internal ComputeShader shader;

		[SerializeField]
		internal bool ShowDebug;

		[Range(0f, 10f)]
		[SerializeField]
		internal int DebugSlice;

		[SerializeField]
		internal Vector2 DebugMinMax;
	}

	private const int mBUFFERSIZE = 11;

	[SerializeField]
	internal ComputeShader depthPyramidShader;

	private Settings settings;

	private DepthPyramidPass m_ScriptablePass;

	private ComputeBuffer depthSliceBuffer;

	private void ReleaseSliceBuffer()
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 0:
				((ComputeBuffer)(depthSliceBuffer)).Release();
				depthSliceBuffer = null;
				return;
			}
			if (depthSliceBuffer != null)
			{
				num = 0;
				continue;
			}
			return;
		}
	}

	private void CreateSliceBuffer()
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 1:
				depthSliceBuffer = new ComputeBuffer(11, 8, (ComputeBufferType)(0));
				return;
			}
			if (depthSliceBuffer == null)
			{
				num = 1;
				continue;
			}
			return;
		}
	}

	public override void Create()
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 1:
				((ScriptableRenderPass)(m_ScriptablePass)).renderPassEvent = (RenderPassEvent)(500);
				return;
			}
			((DepthPyramid)(this)).ReleaseSliceBuffer();
			((DepthPyramid)(this)).CreateSliceBuffer();
			m_ScriptablePass = new DepthPyramidPass(depthSliceBuffer, settings);
			settings.shader = depthPyramidShader;
			((ScriptableRenderPass)(m_ScriptablePass)).renderPassEvent = (RenderPassEvent)(ExprUtility.Xor((-1168556284), (-1168556497)));
			if (settings.ShowDebug)
			{
				num = 1;
				continue;
			}
			return;
		}
	}

	private void OnDestroy()
	{
		((DepthPyramid)(this)).ReleaseSliceBuffer();
	}

	private void OnDisable()
	{
		((DepthPyramid)(this)).ReleaseSliceBuffer();
	}

	private void OnValidate()
	{
		((DepthPyramid)(this)).ReleaseSliceBuffer();
		((DepthPyramid)(this)).CreateSliceBuffer();
		((ScriptableRendererFeature)(this)).Create();
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				if (!renderingData.cameraData.postProcessEnabled)
				{
					return;
				}
				break;
			case 1:
				settings.shader = depthPyramidShader;
				((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(m_ScriptablePass));
				return;
			}
			num = 1;
		}
	}
}
