namespace UnityEngine.Rendering.Universal
{
	internal sealed class SceneColorCapturePass : ScriptableRenderPass
	{
		private sealed class CaptureRequest : IDisposable
		{
			public readonly Camera camera;

			public readonly RenderTexture cameraTarget;

			public readonly RenderTexture destination;

			public readonly RTHandle destinationHandle;

			public readonly Action<bool> onCopied;

			public CaptureRequest(Camera camera, RenderTexture destination, Action<bool> onCopied)
			{
				this.camera = camera;
				cameraTarget = camera.targetTexture;
				this.destination = destination;
				destinationHandle = RTHandles.Alloc(new RenderTargetIdentifier(destination));
				this.onCopied = onCopied;
			}

			public void Dispose()
			{
				if (WrappersManagerImpl.IsPatched(1889))
				{
					WrappersManagerImpl.GetPatch(1889).__Gen_Wrap_1(this);
					return;
				}
				if (s_Pending.TryGetValue(camera, out var value) && value == this)
				{
					s_Pending.Remove(camera);
				}
				destinationHandle.Release();
			}
		}

		private static readonly Dictionary<Camera, CaptureRequest> s_Pending = new Dictionary<Camera, CaptureRequest>();

		internal SceneColorCapturePass()
		{
			renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
			useNativeRenderPass = false;
		}

		internal static IDisposable RequestCapture(Camera camera, RenderTexture destination, Action<bool> onCopied)
		{
			if (WrappersManagerImpl.IsPatched(1884))
			{
				return WrappersManagerImpl.GetPatch(1884).__Gen_Wrap_593(camera, destination, onCopied);
			}
			if (camera == null || !camera.isActiveAndEnabled || destination == null || onCopied == null || destination == camera.targetTexture || s_Pending.ContainsKey(camera))
			{
				return null;
			}
			CaptureRequest captureRequest = new CaptureRequest(camera, destination, onCopied);
			s_Pending.Add(camera, captureRequest);
			return captureRequest;
		}

		private static CaptureRequest FindRequest(in CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1885))
			{
				return WrappersManagerImpl.GetPatch(1885).__Gen_Wrap_594(ref cameraData);
			}
			if (cameraData.renderType == CameraRenderType.Base && cameraData.cameraType == CameraType.Game && s_Pending.TryGetValue(cameraData.camera, out var value) && value.cameraTarget == cameraData.targetTexture)
			{
				return value;
			}
			return null;
		}

		internal static bool HasPending(in CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1886))
			{
				return WrappersManagerImpl.GetPatch(1886).__Gen_Wrap_595(ref cameraData);
			}
			return FindRequest(in cameraData) != null;
		}

		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1887))
			{
				WrappersManagerImpl.GetPatch(1887).__Gen_Wrap_29(this, cmd, ref renderingData);
				return;
			}
			CaptureRequest captureRequest = FindRequest(in renderingData.cameraData);
			if (captureRequest != null)
			{
				ConfigureTarget(captureRequest.destinationHandle);
			}
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1888))
			{
				WrappersManagerImpl.GetPatch(1888).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			CaptureRequest captureRequest = FindRequest(in renderingData.cameraData);
			if (captureRequest != null)
			{
				s_Pending.Remove(captureRequest.camera);
				RTHandle cameraColorTargetHandle = renderingData.cameraData.renderer.cameraColorTargetHandle;
				if (cameraColorTargetHandle?.rt == null || !cameraColorTargetHandle.rt.IsCreated() || cameraColorTargetHandle.rt.bindTextureMS || cameraColorTargetHandle.rt.dimension != TextureDimension.Tex2D || captureRequest.destination == null)
				{
					captureRequest.onCopied(obj: false);
					return;
				}
				Vector4 vector = (cameraColorTargetHandle.useScaling ? cameraColorTargetHandle.rtHandleProperties.rtHandleScale : Vector4.one);
				Blitter.BlitTexture(renderingData.commandBuffer, cameraColorTargetHandle, new Vector4(vector.x, vector.y, 0f, 0f), 0f, bilinear: true);
				captureRequest.onCopied(obj: true);
			}
		}

		public void <>iFixBaseProxy_OnCameraSetup(CommandBuffer P0, ref RenderingData P1)
		{
			base.OnCameraSetup(P0, ref P1);
		}
	}
}
