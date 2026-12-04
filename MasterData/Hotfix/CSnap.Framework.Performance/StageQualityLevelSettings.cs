using System;
using CSnap.Core;
using CSnap.Performance;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[Serializable]
public class StageQualityLevelSettings
{
	public UniversalRenderPipelineAsset renderPipeline;

	public int vSyncCount = 1;

	public int realtimeGICPUUsage = 25;

	public bool enablePostProcessing = true;

	public AnisotropicFiltering anisotropicFiltering = AnisotropicFiltering.Enable;

	public AntiAliasingFlags antiAliasing;

	public bool streamingMipmapsActive;

	public bool streamingMipmapsAddAllCameras;

	public int streamingMipmapsMaxFileIORequests = 1024;

	public int streamingMipmapsMaxLevelReduction = 1;

	public float streamingMipmapsMemoryBudget = 512f;

	public int streamingMipmapsRenderersPerFrame = 512;

	public int particleRaycastBudget = 64;

	public int asyncUploadBufferSize = 16;

	public bool asyncUploadPersistentBuffer = true;

	public int asyncUploadTimeSlice = 2;

	public SkinWeights skinWeights = SkinWeights.FourBones;

	public static void CopyAllSettingsWithoutPipelineAsset(StageQualityLevelSettings src, StageQualityLevelSettings dst)
	{
		dst.vSyncCount = src.vSyncCount;
		dst.realtimeGICPUUsage = src.realtimeGICPUUsage;
		dst.enablePostProcessing = src.enablePostProcessing;
		dst.anisotropicFiltering = src.anisotropicFiltering;
		dst.streamingMipmapsActive = src.streamingMipmapsActive;
		dst.streamingMipmapsAddAllCameras = src.streamingMipmapsAddAllCameras;
		dst.streamingMipmapsMaxFileIORequests = src.streamingMipmapsMaxFileIORequests;
		dst.streamingMipmapsMaxLevelReduction = src.streamingMipmapsMaxLevelReduction;
		dst.streamingMipmapsMemoryBudget = src.streamingMipmapsMemoryBudget;
		dst.streamingMipmapsRenderersPerFrame = src.streamingMipmapsRenderersPerFrame;
		dst.particleRaycastBudget = src.particleRaycastBudget;
		dst.asyncUploadBufferSize = src.asyncUploadBufferSize;
		dst.asyncUploadPersistentBuffer = src.asyncUploadPersistentBuffer;
		dst.asyncUploadTimeSlice = src.asyncUploadTimeSlice;
		dst.skinWeights = src.skinWeights;
	}

	internal void ApplySettings()
	{
		QualitySettings.renderPipeline = renderPipeline;
		QualitySettings.vSyncCount = vSyncCount;
		QualitySettings.realtimeGICPUUsage = realtimeGICPUUsage;
		if (Application.isPlaying)
		{
			if (MonoSingleton<QualityManager>.Instance.CurDeviceLevel <= DeviceLevel.Low)
			{
				MonoSingleton<QualityManager>.Instance.CurrentResolutionLevel = ResolutionLevel._720p;
			}
			else
			{
				MonoSingleton<QualityManager>.Instance.CurrentResolutionLevel = ResolutionLevel._1080p;
			}
			MonoSingleton<QualityManager>.Instance.SetPostProcessingEnable(enablePostProcessing);
			if (antiAliasing.HasFlag(AntiAliasingFlags.FXAA))
			{
				MonoSingleton<QualityManager>.Instance.SetAntialiasing(AntialiasingMode.FastApproximateAntialiasing);
			}
			else
			{
				MonoSingleton<QualityManager>.Instance.SetAntialiasing(AntialiasingMode.None);
			}
		}
		QualitySettings.anisotropicFiltering = anisotropicFiltering;
		QualitySettings.particleRaycastBudget = particleRaycastBudget;
		QualitySettings.shadowmaskMode = ShadowmaskMode.DistanceShadowmask;
		QualitySettings.asyncUploadBufferSize = asyncUploadBufferSize;
		QualitySettings.asyncUploadPersistentBuffer = asyncUploadPersistentBuffer;
		QualitySettings.asyncUploadTimeSlice = asyncUploadTimeSlice;
		QualitySettings.skinWeights = SkinWeights.FourBones;
	}
}
