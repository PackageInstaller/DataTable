namespace UnityEngine.Rendering.Universal
{
	public interface IExternalUpscaler
	{
		string Name { get; }

		ProfilingSampler Sampler { get; }

		UpscalerInputSource InputSource { get; }

		bool NeedsRandomWriteOnMainColor { get; }

		bool CanHandle(ref CameraData cameraData);

		bool IsReady(ref CameraData cameraData);

		bool NeedsTemporalInputs(ref CameraData cameraData);

		bool NeedsLowResRendering(ref CameraData cameraData);

		void OnCameraDataInitialize(UniversalAdditionalCameraData additionalCameraData, ref CameraData cameraData);

		void ConfigureJitter(ref int taaFrameIndex, ref float jitterScale);

		void ApplyShaderGlobals(CommandBuffer cmd, ref CameraData cameraData);

		void ClearShaderGlobals(CommandBuffer cmd, ref CameraData cameraData);

		void OnBeforePostProcess(CommandBuffer cmd);

		void GetInputPixelSize(ref CameraData cameraData, out int width, out int height);

		void OnPipelineSetup();

		void ReleaseResources();

		bool Execute(CommandBuffer cmd, ref CameraData cameraData, RTHandle source, RTHandle depth, RTHandle motion, RTHandle destination);
	}
}
