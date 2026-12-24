namespace VGame.SGSR2
{
	public sealed class SGSR2TwoPassFSPass
	{
		private static readonly int InputDepth = Shader.PropertyToID("_SGSRInputDepth");

		private static readonly int InputVelocity = Shader.PropertyToID("_SGSRInputVelocity");

		private static readonly int PreviousHistory = Shader.PropertyToID("_SGSRPrevHistory");

		private static readonly int MotionDepthClip = Shader.PropertyToID("_SGSRMotionDepthClipBuffer");

		private static readonly int InputColor = Shader.PropertyToID("_SGSRInputColor");

		private static readonly int RenderSize = Shader.PropertyToID("InputInfo_ViewportSize");

		private static readonly int OutputSize = Shader.PropertyToID("OutputInfo_ViewportSize");

		private static readonly int RenderSizeInverse = Shader.PropertyToID("InputInfo_ViewportSizeInverse");

		private static readonly int JitterOffset = Shader.PropertyToID("InputJitter");

		private static readonly int BiasMax = Shader.PropertyToID("Biasmax_viewportXScale");

		private static readonly int ScaleFactor = Shader.PropertyToID("Scalefactor");

		private static readonly int CameraFov = Shader.PropertyToID("AngleVertical");

		private static readonly int MinLerpContribution = Shader.PropertyToID("MinLerpContribution");

		private static readonly int Reset = Shader.PropertyToID("ValidReset");

		private static readonly int SameCamera = Shader.PropertyToID("bSameCamera");

		private static readonly int ClipToPreviousClip = Shader.PropertyToID("ReClipToPrevClip");

		private readonly Material convertMaterial;

		private readonly Material upscaleMaterial;

		private readonly SGSR2HistoryManager historyManager = new SGSR2HistoryManager();

		private RTHandle motionDepthClip;

		private Vector2Int motionDepthResolution;

		private readonly RenderTargetIdentifier[] outputTargets = new RenderTargetIdentifier[2];

		public bool IsValid
		{
			get
			{
				if (convertMaterial != null)
				{
					return upscaleMaterial != null;
				}
				return false;
			}
		}

		public SGSR2TwoPassFSPass(Shader convertShader, Shader upscaleShader)
		{
			convertMaterial = ((convertShader == null) ? null : CoreUtils.CreateEngineMaterial(convertShader));
			upscaleMaterial = ((upscaleShader == null) ? null : CoreUtils.CreateEngineMaterial(upscaleShader));
		}

		public bool Execute(CommandBuffer cmd, SGSR2DirectPassContext context, SGSR2RuntimeSettings options)
		{
			if (!IsValid || context.commandBuffer == null || context.camera == null || context.source == null || context.source.rt == null || !context.source.rt.IsCreated() || context.destination == null || context.destination.rt == null || !context.destination.rt.IsCreated())
			{
				UnityEngine.Debug.LogWarning("[SGSR2-URP14] 2-Pass FS skipped: source or destination RTHandle is not usable.");
				return false;
			}
			cmd = context.commandBuffer;
			EnsureMotionDepthTarget(context.inputResolution);
			if (motionDepthClip == null || motionDepthClip.rt == null || !motionDepthClip.rt.IsCreated())
			{
				UnityEngine.Debug.LogWarning("[SGSR2-URP14] MotionDepthClip allocation unavailable; 2-Pass FS skipped.");
				return false;
			}
			SGSR2HistoryManager.State orCreate = historyManager.GetOrCreate(context.camera, context.outputResolution);
			if (orCreate == null || orCreate.previous == null || orCreate.output == null || orCreate.previous.rt == null || orCreate.output.rt == null || !orCreate.previous.rt.IsCreated() || !orCreate.output.rt.IsCreated())
			{
				UnityEngine.Debug.LogWarning("[SGSR2-URP14] Temporal history allocation unavailable; 2-Pass FS skipped.");
				return false;
			}
			Matrix4x4 matrix4x = GL.GetGPUProjectionMatrix(context.camera.nonJitteredProjectionMatrix, renderIntoTexture: true) * context.camera.worldToCameraMatrix;
			Matrix4x4 matrix4x2 = ((orCreate.previousViewProjection == Matrix4x4.zero) ? matrix4x : orCreate.previousViewProjection);
			Matrix4x4 clipToPreviousClip = matrix4x2 * matrix4x.inverse;
			orCreate.previousViewProjection = matrix4x;
			bool flag = SGSR2DirectPassUtility.IsCameraCut(matrix4x, matrix4x2);
			int num;
			float num2;
			if (!context.resetHistory && !orCreate.needsReset)
			{
				num = (((options != null && options.detectCameraCuts) & flag) ? 1 : 0);
				if (num == 0)
				{
					num2 = 0f;
					goto IL_01e5;
				}
			}
			else
			{
				num = 1;
			}
			num2 = 1f;
			goto IL_01e5;
			IL_01e5:
			float reset = num2;
			if (num != 0)
			{
				ClearHistory(cmd, orCreate.previous);
				ClearHistory(cmd, orCreate.output);
			}
			bool staticCamera = num == 0 && !flag && context.jitter.sqrMagnitude <= 1E-08f;
			SetCommonUniforms(convertMaterial, context, clipToPreviousClip, reset, staticCamera, options);
			CoreUtils.SetKeyword(upscaleMaterial, "SGSR2_USE_5_TAP", options != null && options.use5Tap);
			CoreUtils.SetKeyword(upscaleMaterial, "SGSR2_COMPUTE_THIN_FEATURE", options != null && options.computeThinFeature);
			upscaleMaterial.DisableKeyword("SGSR2_LANCZOS_OPT");
			if (IsUsable(context.depth))
			{
				cmd.SetGlobalTexture(InputDepth, context.depth.nameID);
			}
			else
			{
				cmd.SetGlobalTexture(InputDepth, Texture2D.blackTexture);
			}
			if (IsUsable(context.motionVectors))
			{
				cmd.SetGlobalTexture(InputVelocity, context.motionVectors.nameID);
			}
			else
			{
				cmd.SetGlobalTexture(InputVelocity, Texture2D.blackTexture);
			}
			CoreUtils.SetRenderTarget(cmd, motionDepthClip);
			Blitter.BlitTexture(cmd, context.source, new Vector4(1f, 1f, 0f, 0f), convertMaterial, 0);
			SetCommonUniforms(upscaleMaterial, context, clipToPreviousClip, reset, staticCamera, options);
			cmd.SetGlobalTexture(InputColor, context.source.nameID);
			cmd.SetGlobalTexture(MotionDepthClip, motionDepthClip.nameID);
			cmd.SetGlobalTexture(PreviousHistory, orCreate.previous.nameID);
			outputTargets[0] = context.destination.nameID;
			outputTargets[1] = orCreate.output.nameID;
			CoreUtils.SetRenderTarget(cmd, outputTargets, BuiltinRenderTextureType.None);
			Blitter.BlitTexture(cmd, context.source, new Vector4(1f, 1f, 0f, 0f), upscaleMaterial, 0);
			historyManager.Swap(context.camera);
			return true;
		}

		public void ResetHistory(Camera camera)
		{
			historyManager.MarkReset(camera);
		}

		public void Dispose()
		{
			CoreUtils.Destroy(convertMaterial);
			CoreUtils.Destroy(upscaleMaterial);
			if (motionDepthClip != null)
			{
				RTHandles.Release(motionDepthClip);
				motionDepthClip = null;
			}
			historyManager.Dispose();
		}

		private void EnsureMotionDepthTarget(Vector2Int resolution)
		{
			if (!IsUsable(motionDepthClip) || !(motionDepthResolution == resolution))
			{
				if (motionDepthClip != null)
				{
					RTHandles.Release(motionDepthClip);
				}
				motionDepthResolution = resolution;
				motionDepthClip = RTHandles.Alloc(Mathf.Max(1, resolution.x), Mathf.Max(1, resolution.y), TextureWrapMode.Clamp, TextureWrapMode.Clamp, TextureWrapMode.Repeat, 1, DepthBits.None, GraphicsFormat.R16G16B16A16_SFloat, FilterMode.Bilinear, TextureDimension.Tex2D, enableRandomWrite: false, useMipMap: false, autoGenerateMips: true, isShadowMap: false, 1, 0f, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, VRTextureUsage.None, "SGSR2_MotionDepthClip");
			}
		}

		private static bool IsUsable(RTHandle handle)
		{
			if (handle != null && handle.rt != null)
			{
				return handle.rt.IsCreated();
			}
			return false;
		}

		private static void ClearHistory(CommandBuffer cmd, RTHandle history)
		{
			CoreUtils.SetRenderTarget(cmd, history);
			cmd.ClearRenderTarget(clearDepth: false, clearColor: true, Color.clear);
		}

		private static void SetCommonUniforms(Material material, SGSR2DirectPassContext context, Matrix4x4 clipToPreviousClip, float reset, bool staticCamera, SGSR2RuntimeSettings options)
		{
			float num = Mathf.Max(1, context.inputResolution.x);
			float num2 = Mathf.Max(1, context.inputResolution.y);
			float num3 = Mathf.Max(1, context.outputResolution.x);
			float num4 = Mathf.Max(1, context.outputResolution.y);
			float num5 = num3 / num;
			material.SetVector(RenderSize, new Vector4(num, num2, 0f, 0f));
			material.SetVector(OutputSize, new Vector4(num3, num4, 0f, 0f));
			material.SetVector(RenderSizeInverse, new Vector4(1f / num, 1f / num2, 0f, 0f));
			material.SetVector(JitterOffset, new Vector4(context.jitter.x, context.jitter.y, 0f, 0f));
			material.SetFloat(BiasMax, num5);
			material.SetFloat(ScaleFactor, Mathf.Min(20f, Mathf.Pow(num5 * (num4 / num2), 3f)));
			material.SetFloat(CameraFov, Mathf.Tan(context.camera.fieldOfView * (MathF.PI / 180f) * 0.5f) * (num / num2));
			int minLerpContribution = MinLerpContribution;
			float value;
			if (staticCamera)
			{
				value = ((options == null) ? 0.3f : options.minLerpContribution);
			}
			else
			{
				value = 0f;
			}
			material.SetFloat(minLerpContribution, value);
			material.SetFloat(Reset, reset);
			material.SetInteger(SameCamera, staticCamera ? 1 : 0);
			material.SetMatrix(ClipToPreviousClip, clipToPreviousClip);
		}
	}
}
