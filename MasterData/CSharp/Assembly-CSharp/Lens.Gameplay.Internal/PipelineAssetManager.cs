using Lens.RenderPipeline;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Internal;

[ExecuteInEditMode]
public class PipelineAssetManager : MonoBehaviour, IRendererDataActivator
{
	protected static PipelineAssetManager s_current;

	protected PipelineAssetConstant.PlatformType m_platformType;

	protected PipelineAssetConstant.LoadStruct<AzurRendererData> p_dataHandle;

	protected PipelineAssetConstant.LoadStruct<GameObject> p_postProcessPrefabHandle;

	protected GameObject p_postProcessPrefabInstance;

	protected PipelineAssetConstant.LoadStruct<GameObject> p_volumePrefabHandle;

	protected GameObject p_volumePrefabInstance;

	protected bool m_isDirty;

	public int rendererDataPriority;

	public virtual EPipelineManagerType PipelineManagerType => EPipelineManagerType.Scene;

	public static PipelineAssetManager Current => s_current;

	public ScriptableRendererData data => p_dataHandle.result;

	public int priority => rendererDataPriority;

	public void InitPlatform()
	{
		switch (Application.platform)
		{
		case RuntimePlatform.WindowsPlayer:
		case RuntimePlatform.WindowsEditor:
			m_platformType = PipelineAssetConstant.PlatformType.Windows;
			break;
		case RuntimePlatform.IPhonePlayer:
		case RuntimePlatform.Android:
			m_platformType = PipelineAssetConstant.PlatformType.Mobile;
			break;
		case RuntimePlatform.PS5:
			m_platformType = PipelineAssetConstant.PlatformType.PS5;
			break;
		default:
			m_platformType = PipelineAssetConstant.PlatformType.Windows;
			break;
		}
	}

	public static Uber GetSceneUber()
	{
		PipelineAssetManager current = Current;
		if (!current)
		{
			return null;
		}
		return current.GetUber();
	}

	public Volume GetUberVolume()
	{
		if ((bool)p_postProcessPrefabInstance)
		{
			Volume[] componentsInChildren = p_postProcessPrefabInstance.GetComponentsInChildren<Volume>();
			foreach (Volume volume in componentsInChildren)
			{
				if (volume.renderPassEvent == 900 && volume.renderPassEventOffset == 0)
				{
					return volume;
				}
			}
		}
		return null;
	}

	public Uber GetUber()
	{
		Volume uberVolume = GetUberVolume();
		if (!uberVolume || !uberVolume.sharedProfile || uberVolume.sharedProfile.components == null)
		{
			return null;
		}
		foreach (VolumeComponent component in uberVolume.sharedProfile.components)
		{
			if (component is Uber result)
			{
				return result;
			}
		}
		return null;
	}

	public void SetBloomIntensity(float intensity)
	{
		Uber uber = GetUber();
		if (uber != null)
		{
			uber.bloomEnable.Override(x: true);
			uber.bloomIntensity.Override(intensity);
		}
	}

	public VolumeQualitySetter GetVolumeQualitySetter()
	{
		if ((bool)p_volumePrefabInstance)
		{
			return p_volumePrefabInstance.GetComponent<VolumeQualitySetter>();
		}
		return null;
	}

	public static UniversalRenderPipeline.EUISceneType ConvertOldSceneType(PipelineAssetConstant.SceneType oldType)
	{
		return oldType switch
		{
			PipelineAssetConstant.SceneType.Default => UniversalRenderPipeline.EUISceneType.UniversalUI, 
			PipelineAssetConstant.SceneType.AmalaSea => UniversalRenderPipeline.EUISceneType.CreateAvatar, 
			PipelineAssetConstant.SceneType.Onijima => UniversalRenderPipeline.EUISceneType.PlayerShow, 
			_ => UniversalRenderPipeline.EUISceneType.UniversalUI, 
		};
	}

	protected void RefreshRendererData()
	{
	}
}
