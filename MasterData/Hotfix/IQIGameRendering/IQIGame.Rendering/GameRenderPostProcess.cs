using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace IQIGame.Rendering;

public sealed class GameRenderPostProcess
{
	public enum GlobalTextureType
	{
		None,
		MainCameraOpaque,
		MainCameraFinal,
		MirrorReflection
	}

	public enum VolumeCameraType
	{
		MainCamera,
		UICamera,
		All
	}

	private static GameRenderPostProcess instance;

	private ScreenCapture.CaptureRenderPass mainCapture;

	private ScreenCapture.CaptureRenderPass uiCapture;

	private ScreenCapture mainCaptureOwner;

	private ScreenCapture uiCaptureOwner;

	private List<VolumeEx> registedVolumes = new List<VolumeEx>();

	private Material uberPostMaterial;

	private HashSet<int> mainCameraOpaqueRefOwners = new HashSet<int>();

	private HashSet<int> mainCameraFinalRefOwners = new HashSet<int>();

	private HashSet<int> mirrorReflectionRefOwners = new HashSet<int>();

	public static GameRenderPostProcess Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new GameRenderPostProcess();
			}
			return instance;
		}
	}

	private GameRenderPostProcess()
	{
	}

	public static string LinkVolumeDefine(string type)
	{
		return type;
	}

	public void RequireGlobalTexture(GlobalTextureType type, UnityEngine.Object owner)
	{
		if (!(owner == null))
		{
			int instanceID = owner.GetInstanceID();
			switch (type)
			{
			case GlobalTextureType.MainCameraOpaque:
				mainCameraOpaqueRefOwners.Add(instanceID);
				break;
			case GlobalTextureType.MainCameraFinal:
				mainCameraFinalRefOwners.Add(instanceID);
				break;
			case GlobalTextureType.MirrorReflection:
				mirrorReflectionRefOwners.Add(instanceID);
				break;
			}
		}
	}

	public void ReleaseGlobalTexture(GlobalTextureType type, UnityEngine.Object owner)
	{
		if (!(owner == null))
		{
			int instanceID = owner.GetInstanceID();
			switch (type)
			{
			case GlobalTextureType.MainCameraOpaque:
				mainCameraOpaqueRefOwners.Remove(instanceID);
				break;
			case GlobalTextureType.MainCameraFinal:
				mainCameraFinalRefOwners.Remove(instanceID);
				break;
			case GlobalTextureType.MirrorReflection:
				mirrorReflectionRefOwners.Remove(instanceID);
				break;
			}
		}
	}

	public bool IsGlobalTextureRequired(GlobalTextureType type)
	{
		if (!Application.isPlaying)
		{
			return true;
		}
		return type switch
		{
			GlobalTextureType.MainCameraOpaque => mainCameraOpaqueRefOwners.Count > 0, 
			GlobalTextureType.MainCameraFinal => mainCameraFinalRefOwners.Count > 0, 
			GlobalTextureType.MirrorReflection => mirrorReflectionRefOwners.Count > 0, 
			_ => false, 
		};
	}

	public string GetGlobalTextureName(GlobalTextureType type)
	{
		return type switch
		{
			GlobalTextureType.MainCameraOpaque => GameRender.GlobalMainCameraOpaque, 
			GlobalTextureType.MainCameraFinal => GameRender.GlobalMainCameraFinal, 
			_ => null, 
		};
	}

	public RenderTexture GetGlobalTexture(GlobalTextureType type)
	{
		string globalTextureName = GetGlobalTextureName(type);
		if (string.IsNullOrEmpty(globalTextureName))
		{
			return null;
		}
		RenderTexture renderTexture = Shader.GetGlobalTexture(globalTextureName) as RenderTexture;
		if (!(renderTexture != null) || !renderTexture.IsCreated())
		{
			return null;
		}
		return renderTexture;
	}

	public void SetMainCapture(ScreenCapture.CaptureRenderPass pass)
	{
		mainCaptureOwner = null;
		mainCapture = pass;
	}

	public void SetUICapture(ScreenCapture.CaptureRenderPass pass)
	{
		uiCaptureOwner = null;
		uiCapture = pass;
	}

	public void ActivateMainCapture(ScreenCapture owner, ScreenCapture.CaptureRenderPass pass)
	{
		ActivateCapture(ref mainCaptureOwner, ref mainCapture, owner, pass, VolumeCameraType.MainCamera);
	}

	public void ActivateUICapture(ScreenCapture owner, ScreenCapture.CaptureRenderPass pass)
	{
		ActivateCapture(ref uiCaptureOwner, ref uiCapture, owner, pass, VolumeCameraType.UICamera);
	}

	private void ActivateCapture(ref ScreenCapture currentOwner, ref ScreenCapture.CaptureRenderPass currentCapture, ScreenCapture owner, ScreenCapture.CaptureRenderPass capture, VolumeCameraType cameraType)
	{
		if (!(owner == null) && capture != null && ((object)currentOwner != owner || currentCapture != capture))
		{
			if (currentCapture != null && currentCapture != capture)
			{
				currentCapture.Dispose();
			}
			currentOwner = owner;
			currentCapture = capture;
			AddRegisteredVolumes(currentCapture, cameraType);
		}
	}

	private void AddRegisteredVolumes(ScreenCapture.CaptureRenderPass capture, VolumeCameraType cameraType)
	{
		if (capture == null)
		{
			return;
		}
		for (int i = 0; i < registedVolumes.Count; i++)
		{
			VolumeEx volumeEx = registedVolumes.get_Item(i);
			if (volumeEx == null || volumeEx.CustomVolumes == null)
			{
				continue;
			}
			List<BaseVolume> customVolumes = volumeEx.CustomVolumes;
			for (int j = 0; j < customVolumes.Count; j++)
			{
				BaseVolume baseVolume = customVolumes.get_Item(j);
				if (!(baseVolume == null))
				{
					VolumeCameraType value = baseVolume.cameraType.value;
					if (value == VolumeCameraType.All || value == cameraType)
					{
						capture.AddVolume(baseVolume);
					}
				}
			}
		}
	}

	private ScreenCapture.CaptureRenderPass GetCapture(VolumeCameraType type)
	{
		if (type != VolumeCameraType.UICamera)
		{
			return mainCapture;
		}
		return uiCapture;
	}

	private void AddVolume(BaseVolume volume)
	{
		if (volume.cameraType.value == VolumeCameraType.All)
		{
			mainCapture?.AddVolume(volume);
			uiCapture?.AddVolume(volume);
		}
		else
		{
			GetCapture(volume.cameraType.value)?.AddVolume(volume);
		}
	}

	private void RemoveVolume(BaseVolume volume)
	{
		if (volume.cameraType.value == VolumeCameraType.All)
		{
			mainCapture?.RemoveVolume(volume);
			uiCapture?.RemoveVolume(volume);
		}
		else
		{
			GetCapture(volume.cameraType.value)?.RemoveVolume(volume);
		}
	}

	private void AddVolumes(List<BaseVolume> volumes)
	{
		if (volumes != null && volumes.Count >= 1)
		{
			for (int i = 0; i < volumes.Count; i++)
			{
				AddVolume(volumes.get_Item(i));
			}
		}
	}

	private void RemoveVolumes(List<BaseVolume> volumes)
	{
		if (volumes != null && volumes.Count >= 1)
		{
			for (int i = 0; i < volumes.Count; i++)
			{
				RemoveVolume(volumes.get_Item(i));
			}
		}
	}

	public void RegisterVolume(VolumeEx volume)
	{
		if (registedVolumes.Contains(volume))
		{
			registedVolumes.Remove(volume);
		}
		AddVolumes(volume.CustomVolumes);
		registedVolumes.Add(volume);
	}

	public void UnregisterVolume(VolumeEx volume)
	{
		RemoveVolumes(volume.CustomVolumes);
		if (registedVolumes.Contains(volume))
		{
			registedVolumes.Remove(volume);
		}
	}

	public void UpdateVolumePriority(VolumeEx volume)
	{
		if (volume.CustomVolumes != null && volume.CustomVolumes.Count >= 1)
		{
			mainCapture?.UpdatePriority();
			uiCapture?.UpdatePriority();
		}
	}

	public void RefreshAllVolumeComponent()
	{
		mainCapture?.Dispose();
		uiCapture?.Dispose();
		for (int i = 0; i < registedVolumes.Count; i++)
		{
			AddVolumes(registedVolumes.get_Item(i).CustomVolumes);
		}
	}

	public void ClearCapture()
	{
		mainCaptureOwner = null;
		uiCaptureOwner = null;
		mainCapture = null;
		uiCapture = null;
	}

	public void ClearCapture(ScreenCapture owner)
	{
		if ((object)mainCaptureOwner == owner)
		{
			mainCaptureOwner = null;
			mainCapture = null;
		}
		if ((object)uiCaptureOwner == owner)
		{
			uiCaptureOwner = null;
			uiCapture = null;
		}
	}

	public BaseVolume GetVolume(Type type, VolumeCameraType camera)
	{
		ScreenCapture.CaptureRenderPass captureRenderPass;
		switch (camera)
		{
		case VolumeCameraType.All:
			Debug.LogError("GetVolume can not use VolumeCameraType.All, please set MainCamera or UICamera.");
			return null;
		default:
			captureRenderPass = uiCapture;
			break;
		case VolumeCameraType.MainCamera:
			captureRenderPass = mainCapture;
			break;
		}
		return captureRenderPass?.GetVolume(type);
	}

	public BaseVolume GetVolume(string type, VolumeCameraType camera)
	{
		ScreenCapture.CaptureRenderPass captureRenderPass;
		switch (camera)
		{
		case VolumeCameraType.All:
			Debug.LogError("GetVolume can not use VolumeCameraType.All, please set MainCamera or UICamera.");
			return null;
		default:
			captureRenderPass = uiCapture;
			break;
		case VolumeCameraType.MainCamera:
			captureRenderPass = mainCapture;
			break;
		}
		return captureRenderPass?.GetVolume(type);
	}

	public Material GetUnifromUberMaterial()
	{
		if (uberPostMaterial == null)
		{
			uberPostMaterial = GameRender.Instance.GetMaterial(GameRender.UberPostShader);
		}
		return uberPostMaterial;
	}

	public void ClearUberPostParams(CommandBuffer cmd, bool usedHDR, RenderTextureDescriptor desc)
	{
		cmd.DisableShaderKeyword(GameRender.ShaderKeywords.BloomEnable);
		cmd.DisableShaderKeyword(GameRender.ShaderKeywords.UnityFXAAEnable);
		cmd.DisableShaderKeyword(GameRender.ShaderKeywords.FogEnable);
		cmd.DisableShaderKeyword(GameRender.ShaderKeywords.RoomViewEnable);
		cmd.DisableShaderKeyword(GameRender.ShaderKeywords.RGBSplitEnable);
		cmd.DisableShaderKeyword(GameRender.ShaderKeywords.BlackWhiteFlickerEnable);
		cmd.SetGlobalInt(GameRender.ShaderKeywords.UseHDR, usedHDR ? 1 : 0);
		cmd.SetGlobalVector(GameRender.ShaderKeywords.ScreenSize, new Vector4(desc.width, desc.height, 1f / (float)desc.width, 1f / (float)desc.height));
		cmd.SetGlobalVector(GameRender.ShaderKeywords.ColorAdjustParams, new Vector4(0f, 1f, 1f, 1f));
		cmd.SetGlobalColor(GameRender.ShaderKeywords.ColorFilterParams, Color.white);
		cmd.SetGlobalFloat(GameRender.ShaderKeywords.UsedColorBalance, 0f);
		cmd.SetGlobalFloat(GameRender.ShaderKeywords.UsedColorWheels, 0f);
		cmd.SetGlobalVector(GameRender.ShaderKeywords.VignetteColor, Vector4.zero);
		cmd.SetGlobalVector(GameRender.ShaderKeywords.VignetteParams, Vector4.zero);
		cmd.SetGlobalVector(GameRender.ShaderKeywords.FXAAParams, Vector4.zero);
		cmd.SetGlobalVector(GameRender.ShaderKeywords.RGBSplitParams, Vector4.zero);
		cmd.SetGlobalVector(GameRender.ShaderKeywords.NegativeParams, Vector4.zero);
		Shader.SetGlobalVector(GameRender.ShaderKeywords.WorldPlayerCenter, GameRender.Instance.WorldPlayerCenter);
	}

	public VolumeProfile GetProfiler(string name)
	{
		for (int i = 0; i < registedVolumes.Count; i++)
		{
			VolumeEx volumeEx = registedVolumes.get_Item(i);
			if (!(volumeEx == null))
			{
				VolumeProfile profile = volumeEx.profile;
				if (profile != null && profile.name == name)
				{
					return profile;
				}
			}
		}
		return null;
	}
}
