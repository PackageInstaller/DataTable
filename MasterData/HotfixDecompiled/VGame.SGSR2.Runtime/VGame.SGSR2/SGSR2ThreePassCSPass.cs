namespace VGame.SGSR2
{
	public sealed class SGSR2ThreePassCSPass
	{
		private static readonly int InputColor = Shader.PropertyToID("InputColor");

		private static readonly int InputDepth = Shader.PropertyToID("InputDepth");

		private static readonly int InputVelocity = Shader.PropertyToID("InputVelocity");

		private static readonly int YCoCgLuma = Shader.PropertyToID("YCoCgLuma");

		private static readonly int MotionDepthLuma = Shader.PropertyToID("DilatedMotionDepthLuma");

		private static readonly int ReactiveMask = Shader.PropertyToID("ReactiveMask");

		private static readonly int NewLocks = Shader.PropertyToID("NewLocks");

		private static readonly int PreviousHistory = Shader.PropertyToID("PrevHistoryOutput");

		private static readonly int HistoryOutput = Shader.PropertyToID("HistoryOutput");

		private static readonly int SceneColorOutput = Shader.PropertyToID("SceneColorOutput");

		private static readonly int InputSize = Shader.PropertyToID("InputInfo_ViewportSize");

		private static readonly int InputSizeInverse = Shader.PropertyToID("InputInfo_ViewportSizeInverse");

		private static readonly int HistorySize = Shader.PropertyToID("HistoryInfo_ViewportSize");

		private static readonly int HistorySizeInverse = Shader.PropertyToID("HistoryInfo_ViewportSizeInverse");

		private static readonly int DepthSize = Shader.PropertyToID("DepthInfo_ViewportSize");

		private static readonly int DepthSizeInverse = Shader.PropertyToID("DepthInfo_ViewportSizeInverse");

		private static readonly int OutputSize = Shader.PropertyToID("OutputInfo_ViewportSize");

		private static readonly int OutputSizeInverse = Shader.PropertyToID("OutputInfo_ViewportSizeInverse");

		private static readonly int InputJitter = Shader.PropertyToID("InputJitter");

		private static readonly int DeviceToViewDepth = Shader.PropertyToID("DeviceToViewDepth");

		private static readonly int DepthClipKfov = Shader.PropertyToID("DepthClipKfov");

		private static readonly int StoppedHistoryMode = Shader.PropertyToID("StoppedHistoryMode");

		private static readonly int EdgeHistoryMode = Shader.PropertyToID("EdgeHistoryMode");

		private static readonly int ReClipToPrevClip = Shader.PropertyToID("ReClipToPrevClip");

		private static readonly int ValidReset = Shader.PropertyToID("ValidReset");

		private static readonly int JitterSeqLength = Shader.PropertyToID("JitterSeqLength");

		private static readonly int ScaleFactor = Shader.PropertyToID("Scalefactor");

		private static readonly int Sharpness = Shader.PropertyToID("Sharpness");

		private readonly ComputeShader convertCS;

		private readonly ComputeShader activateCS;

		private readonly ComputeShader upscaleCS;

		private readonly ComputeShader sharpenCS;

		private readonly int convertKernel;

		private readonly int activateKernel;

		private readonly int upscaleKernel;

		private readonly int sharpenKernel;

		private readonly SGSR2CSHistoryManager historyManager = new SGSR2CSHistoryManager();

		private RTHandle yCoCgLuma;

		private RTHandle motionDepthLuma;

		private RTHandle reactiveMask;

		private RTHandle sceneColorOutput;

		private RTHandle upscaledOutput;

		private Vector2Int inputResolution;

		private Vector2Int outputResolution;

		public bool IsValid
		{
			get
			{
				if (convertKernel >= 0 && activateKernel >= 0)
				{
					return upscaleKernel >= 0;
				}
				return false;
			}
		}

		public SGSR2ThreePassCSPass(ComputeShader convert, ComputeShader activate, ComputeShader upscale, ComputeShader sharpen)
		{
			convertCS = convert;
			activateCS = activate;
			upscaleCS = upscale;
			sharpenCS = sharpen;
			convertKernel = ((convertCS == null) ? (-1) : convertCS.FindKernel("MainCS"));
			activateKernel = ((activateCS == null) ? (-1) : activateCS.FindKernel("MainCS"));
			upscaleKernel = ((upscaleCS == null) ? (-1) : upscaleCS.FindKernel("MainCS"));
			sharpenKernel = ((sharpenCS == null) ? (-1) : sharpenCS.FindKernel("MainCS"));
		}

		public bool Execute(CommandBuffer cmd, SGSR2DirectPassContext context, SGSR2RuntimeSettings options)
		{
			if (!IsValid || context.commandBuffer == null || context.camera == null || !IsUsable(context.source) || !IsUsable(context.destination))
			{
				return false;
			}
			cmd = context.commandBuffer;
			SGSR2CSHistoryManager.State orCreate = historyManager.GetOrCreate(context.camera, context.outputResolution);
			if (orCreate == null || !IsUsable(orCreate.previous) || !IsUsable(orCreate.output) || !IsUsable(orCreate.locks))
			{
				UnityEngine.Debug.LogWarning("[SGSR2-URP14] 3-Pass CS skipped: history RT is not usable.");
				return false;
			}
			bool flag = options != null && options.enablePixelLock;
			Matrix4x4 gPUProjectionMatrix = GL.GetGPUProjectionMatrix(context.camera.nonJitteredProjectionMatrix, renderIntoTexture: true);
			GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
			bool isOpenGL = graphicsDeviceType == GraphicsDeviceType.OpenGLES3 || graphicsDeviceType == GraphicsDeviceType.OpenGLCore;
			if (context.camera.orthographic || !TryComputeProjectionParameters(gPUProjectionMatrix, isOpenGL, context.inputResolution, out var deviceToViewDepth, out var depthClipKfov))
			{
				orCreate.previousViewProjection = Matrix4x4.zero;
				historyManager.MarkReset(context.camera);
				return false;
			}
			Matrix4x4 matrix4x = gPUProjectionMatrix * context.camera.worldToCameraMatrix;
			Matrix4x4 matrix4x2 = ((orCreate.needsReset || orCreate.previousViewProjection == Matrix4x4.zero) ? matrix4x : orCreate.previousViewProjection);
			Matrix4x4 reprojection = matrix4x2 * matrix4x.inverse;
			bool flag2 = SGSR2DirectPassUtility.IsCameraCut(matrix4x, matrix4x2);
			int num;
			if (!context.resetHistory && !orCreate.needsReset)
			{
				num = (((options != null && options.csDetectCameraCuts) & flag2) ? 1 : 0);
				if (num == 0 && (!flag || orCreate.pixelLockWasEnabled))
				{
					goto IL_019a;
				}
			}
			else
			{
				num = 1;
			}
			orCreate.newLocksNeedsReset = true;
			goto IL_019a;
			IL_019a:
			float validReset = ((num != 0 || orCreate.needsReset) ? 1f : 0f);
			EnsureTargets(context.inputResolution, context.outputResolution);
			if (!IsUsable(yCoCgLuma) || !IsUsable(motionDepthLuma) || !IsUsable(reactiveMask) || !IsUsable(sceneColorOutput))
			{
				UnityEngine.Debug.LogWarning("[SGSR2-URP14] 3-Pass CS skipped: intermediate RT is not usable.");
				return false;
			}
			if (flag && orCreate.newLocksNeedsReset)
			{
				ClearHistory(cmd, orCreate.locks);
			}
			bool enabled = options != null && options.csUse5Tap;
			bool flag3 = options != null && options.enableSharpening && sharpenCS != null && sharpenKernel >= 0;
			if (graphicsDeviceType == GraphicsDeviceType.OpenGLES3)
			{
				CoreUtils.SetRenderTarget(cmd, context.destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, ClearFlag.Color, Color.clear);
			}
			SetCommonUniforms(cmd, convertCS, context, reprojection, deviceToViewDepth, depthClipKfov, validReset, options);
			Bind(cmd, convertCS, convertKernel, InputColor, context.source);
			Bind(cmd, convertCS, convertKernel, InputDepth, context.depth);
			Bind(cmd, convertCS, convertKernel, InputVelocity, context.motionVectors);
			Bind(cmd, convertCS, convertKernel, YCoCgLuma, yCoCgLuma);
			Bind(cmd, convertCS, convertKernel, MotionDepthLuma, motionDepthLuma);
			Dispatch(cmd, convertCS, convertKernel, context.inputResolution);
			SetKeyword(cmd, activateCS, "PIXEL_LOCK_ON", flag);
			SetCommonUniforms(cmd, activateCS, context, Matrix4x4.identity, deviceToViewDepth, depthClipKfov, validReset, options);
			Bind(cmd, activateCS, activateKernel, MotionDepthLuma, motionDepthLuma);
			Bind(cmd, activateCS, activateKernel, ReactiveMask, reactiveMask);
			if (flag)
			{
				Bind(cmd, activateCS, activateKernel, NewLocks, orCreate.locks);
			}
			Dispatch(cmd, activateCS, activateKernel, context.inputResolution);
			SetKeyword(cmd, upscaleCS, "PIXEL_LOCK_ON", flag);
			SetKeyword(cmd, upscaleCS, "FIVE_TAP_ON", enabled);
			SetKeyword(cmd, upscaleCS, "SHARPENING_ON", flag3);
			SetCommonUniforms(cmd, upscaleCS, context, Matrix4x4.identity, deviceToViewDepth, depthClipKfov, validReset, options);
			cmd.SetComputeFloatParam(upscaleCS, StoppedHistoryMode, (float)((options == null) ? SGSR2CSStoppedHistoryMode.TightBoxClip : options.csStoppedHistory));
			Bind(cmd, upscaleCS, upscaleKernel, YCoCgLuma, yCoCgLuma);
			Bind(cmd, upscaleCS, upscaleKernel, MotionDepthLuma, motionDepthLuma);
			Bind(cmd, upscaleCS, upscaleKernel, ReactiveMask, reactiveMask);
			Bind(cmd, upscaleCS, upscaleKernel, PreviousHistory, orCreate.previous);
			Bind(cmd, upscaleCS, upscaleKernel, HistoryOutput, orCreate.output);
			Bind(cmd, upscaleCS, upscaleKernel, SceneColorOutput, sceneColorOutput);
			if (flag)
			{
				Bind(cmd, upscaleCS, upscaleKernel, NewLocks, orCreate.locks);
			}
			Dispatch(cmd, upscaleCS, upscaleKernel, context.outputResolution);
			if (flag)
			{
				orCreate.newLocksNeedsReset = false;
			}
			if (flag3)
			{
				cmd.SetComputeFloatParam(sharpenCS, Sharpness, options.sharpness);
				cmd.SetComputeVectorParam(sharpenCS, OutputSize, new Vector4(outputResolution.x, outputResolution.y, 0f, 0f));
				cmd.SetComputeVectorParam(sharpenCS, OutputSizeInverse, new Vector4(1f / (float)outputResolution.x, 1f / (float)outputResolution.y, 0f, 0f));
				Bind(cmd, sharpenCS, sharpenKernel, Shader.PropertyToID("Input"), orCreate.output);
				Bind(cmd, sharpenCS, sharpenKernel, Shader.PropertyToID("UpscaledOutput"), upscaledOutput);
				Dispatch(cmd, sharpenCS, sharpenKernel, context.outputResolution);
				Blitter.BlitCameraTexture(cmd, upscaledOutput, context.destination);
			}
			else
			{
				Blitter.BlitCameraTexture(cmd, sceneColorOutput, context.destination);
			}
			orCreate.pixelLockWasEnabled = flag;
			orCreate.previousViewProjection = matrix4x;
			historyManager.Swap(context.camera);
			return true;
		}

		public void ResetHistory(Camera camera)
		{
			historyManager.MarkReset(camera);
		}

		public void Dispose()
		{
			historyManager.Dispose();
			Release(ref yCoCgLuma);
			Release(ref motionDepthLuma);
			Release(ref reactiveMask);
			Release(ref sceneColorOutput);
			Release(ref upscaledOutput);
		}

		private void EnsureTargets(Vector2Int input, Vector2Int output)
		{
			if (inputResolution != input || !IsUsable(yCoCgLuma) || !IsUsable(motionDepthLuma) || !IsUsable(reactiveMask))
			{
				Release(ref yCoCgLuma);
				Release(ref motionDepthLuma);
				Release(ref reactiveMask);
				inputResolution = input;
				yCoCgLuma = Allocate(input, GraphicsFormat.R16G16B16A16_SFloat, randomWrite: true, "SGSR2CS_YCoCgLuma");
				motionDepthLuma = Allocate(input, GraphicsFormat.R16G16B16A16_SFloat, randomWrite: true, "SGSR2CS_MotionDepthLuma");
				reactiveMask = Allocate(input, GetReactiveFormat(), randomWrite: true, "SGSR2CS_ReactiveMask");
			}
			if (outputResolution != output || !IsUsable(sceneColorOutput) || !IsUsable(upscaledOutput))
			{
				Release(ref sceneColorOutput);
				Release(ref upscaledOutput);
				outputResolution = output;
				sceneColorOutput = Allocate(output, GraphicsFormat.R16G16B16A16_SFloat, randomWrite: true, "SGSR2CS_SceneColorOutput");
				upscaledOutput = Allocate(output, GraphicsFormat.R16G16B16A16_SFloat, randomWrite: true, "SGSR2CS_UpscaledOutput");
			}
		}

		private static void SetKeyword(CommandBuffer cmd, ComputeShader shader, string keyword, bool enabled)
		{
			if (cmd != null && !(shader == null))
			{
				cmd.SetKeyword(shader, new LocalKeyword(shader, keyword), enabled);
			}
		}

		private static void Bind(CommandBuffer cmd, ComputeShader shader, int kernel, int id, RTHandle texture)
		{
			if (!IsUsable(texture))
			{
				cmd.SetComputeTextureParam(shader, kernel, id, Texture2D.blackTexture);
			}
			else
			{
				cmd.SetComputeTextureParam(shader, kernel, id, texture.nameID);
			}
		}

		private static bool IsUsable(RTHandle texture)
		{
			if (texture != null && texture.rt != null)
			{
				return texture.rt.IsCreated();
			}
			return false;
		}

		private static void ClearHistory(CommandBuffer cmd, RTHandle history)
		{
			CoreUtils.SetRenderTarget(cmd, history);
			cmd.ClearRenderTarget(clearDepth: false, clearColor: true, Color.clear);
		}

		private static void Dispatch(CommandBuffer cmd, ComputeShader shader, int kernel, Vector2Int resolution)
		{
			cmd.DispatchCompute(shader, kernel, Mathf.Max(1, (resolution.x + 15) / 16), Mathf.Max(1, (resolution.y + 7) / 8), 1);
		}

		private static void SetCommonUniforms(CommandBuffer cmd, ComputeShader shader, SGSR2DirectPassContext context, Matrix4x4 reprojection, Vector4 deviceToViewDepth, float depthClipKfov, float validReset, SGSR2RuntimeSettings options)
		{
			float num = Mathf.Max(1, context.inputResolution.x);
			float num2 = Mathf.Max(1, context.inputResolution.y);
			float num3 = Mathf.Max(1, context.outputResolution.x);
			float num4 = Mathf.Max(1, context.outputResolution.y);
			cmd.SetComputeVectorParam(shader, InputSize, new Vector4(num, num2, 0f, 0f));
			cmd.SetComputeVectorParam(shader, InputSizeInverse, new Vector4(1f / num, 1f / num2, 0f, 0f));
			cmd.SetComputeVectorParam(shader, HistorySize, new Vector4(num3, num4, 0f, 0f));
			cmd.SetComputeVectorParam(shader, HistorySizeInverse, new Vector4(1f / num3, 1f / num4, 0f, 0f));
			cmd.SetComputeVectorParam(shader, DepthSize, new Vector4(num, num2, 0f, 0f));
			cmd.SetComputeVectorParam(shader, DepthSizeInverse, new Vector4(1f / num, 1f / num2, 0f, 0f));
			cmd.SetComputeVectorParam(shader, OutputSize, new Vector4(num3, num4, 0f, 0f));
			cmd.SetComputeVectorParam(shader, OutputSizeInverse, new Vector4(1f / num3, 1f / num4, 0f, 0f));
			cmd.SetComputeVectorParam(shader, InputJitter, new Vector4(context.jitter.x, context.jitter.y, 0f, 0f));
			cmd.SetComputeVectorParam(shader, DeviceToViewDepth, deviceToViewDepth);
			cmd.SetComputeFloatParam(shader, DepthClipKfov, depthClipKfov);
			cmd.SetComputeMatrixParam(shader, ReClipToPrevClip, reprojection);
			cmd.SetComputeFloatParam(shader, ValidReset, validReset);
			cmd.SetComputeFloatParam(shader, JitterSeqLength, Mathf.Max(1f, context.jitterSequenceLength));
			cmd.SetComputeFloatParam(shader, ScaleFactor, Mathf.Min(20f, Mathf.Pow(num3 / num * (num4 / num2), 3f)));
			cmd.SetComputeFloatParam(shader, Sharpness, (options == null) ? 1.12f : options.sharpness);
			cmd.SetComputeFloatParam(shader, EdgeHistoryMode, (float)((!(options == null)) ? options.csEdgeHistory : SGSR2CSEdgeHistoryMode.Original));
		}

		private static bool TryComputeProjectionParameters(Matrix4x4 proj, bool isOpenGL, Vector2Int renderSize, out Vector4 deviceToViewDepth, out float depthClipKfov)
		{
			deviceToViewDepth = Vector4.zero;
			depthClipKfov = 0f;
			if (renderSize.x <= 0 || renderSize.y <= 0)
			{
				return false;
			}
			if (proj[0, 0] == 0f || proj[1, 1] == 0f || proj[2, 3] == 0f || proj[2, 0] != 0f || proj[2, 1] != 0f || proj[3, 0] != 0f || proj[3, 1] != 0f || proj[3, 2] != -1f || proj[3, 3] != 0f)
			{
				return false;
			}
			float num = (isOpenGL ? 2f : 1f);
			float num2 = (isOpenGL ? (-1f) : 0f);
			deviceToViewDepth = new Vector4((0f - (proj[2, 2] + num2)) / num, proj[2, 3] / num, 1f / proj[0, 0], 1f / proj[1, 1]);
			for (int i = 0; i < 4; i++)
			{
				if (!IsFinite(deviceToViewDepth[i]))
				{
					return false;
				}
			}
			if (deviceToViewDepth.y == 0f)
			{
				return false;
			}
			float num3 = 2f * (float)(renderSize.x / 2) / (float)renderSize.x - 1f;
			float num4 = 2f * (float)(renderSize.y / 2) / (float)renderSize.y - 1f;
			float num5 = num3 * deviceToViewDepth.z;
			float num6 = num4 * deviceToViewDepth.w;
			float z = deviceToViewDepth.z;
			float w = deviceToViewDepth.w;
			depthClipKfov = Mathf.Sqrt((1f + z * z + w * w) / (1f + num5 * num5 + num6 * num6));
			if (IsFinite(depthClipKfov))
			{
				return depthClipKfov > 0f;
			}
			return false;
		}

		private static bool IsFinite(float value)
		{
			if (!float.IsNaN(value))
			{
				return !float.IsInfinity(value);
			}
			return false;
		}

		private static RTHandle Allocate(Vector2Int resolution, GraphicsFormat format, bool randomWrite, string name)
		{
			return RTHandles.Alloc(Mathf.Max(1, resolution.x), Mathf.Max(1, resolution.y), TextureWrapMode.Clamp, TextureWrapMode.Clamp, TextureWrapMode.Repeat, 1, DepthBits.None, format, FilterMode.Bilinear, TextureDimension.Tex2D, randomWrite, useMipMap: false, autoGenerateMips: true, isShadowMap: false, 1, 0f, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, VRTextureUsage.None, name);
		}

		private static GraphicsFormat GetReactiveFormat()
		{
			if (!SystemInfo.IsFormatSupported(GraphicsFormat.R16_SFloat, FormatUsage.LoadStore))
			{
				return GraphicsFormat.R32_SFloat;
			}
			return GraphicsFormat.R16_SFloat;
		}

		private static void Release(ref RTHandle handle)
		{
			if (handle != null)
			{
				RTHandles.Release(handle);
				handle = null;
			}
		}
	}
}
