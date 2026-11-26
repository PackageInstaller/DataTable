using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Internal;

public static class PipelineAssetConstant
{
	public enum PlatformType
	{
		Windows,
		Mobile,
		PS5
	}

	public enum SceneType
	{
		Default,
		AmalaSea,
		Onijima,
		TransparentDOF
	}

	public struct LoadStruct<T> where T : Object
	{
		private AssetHandle handle;

		public T result
		{
			get
			{
				if (!handle.IsValid)
				{
					return null;
				}
				return handle.GetAssetObject<T>();
			}
		}

		public static LoadStruct<T> Load(string _path)
		{
			AssetHandle assetHandle = AzurAssets.LoadAssetSync<T>(_path);
			return new LoadStruct<T>
			{
				handle = assetHandle
			};
		}

		public void Release()
		{
			handle?.Release();
		}
	}

	public static readonly string postProcessPrefabPath = "Pipeline/Volume/pre_post_process.prefab";

	public static readonly string uiPostProcessPrefabPath = "Pipeline/Volume/pre_post_process_character_preview.prefab";

	private static readonly string m_volumePath = "Pipeline/Volume";

	private static readonly string[] m_assetPath = new string[3] { "Pipeline/RendererData/Windows", "Pipeline/RendererData/Mobile", "Pipeline/RendererData/PS5" };

	public static string GetRendererDataAssetPath(PlatformType _type, ERenderQuality _quality)
	{
		return _quality switch
		{
			ERenderQuality.Low => GetAssetPath(_type) + "/ast_renderer_data_low.asset", 
			ERenderQuality.Medium => GetAssetPath(_type) + "/ast_renderer_data_medium.asset", 
			ERenderQuality.High => GetAssetPath(_type) + "/ast_renderer_data_high.asset", 
			_ => GetAssetPath(_type) + "/ast_renderer_data_perfect.asset", 
		};
	}

	public static string GetPreviewRendererDataAssetPath(PlatformType _type, bool onijima)
	{
		if (onijima)
		{
			return GetAssetPath(_type) + "/ast_renderer_data_character_preview_02.asset";
		}
		return GetAssetPath(_type) + "/ast_renderer_data_character_preview.asset";
	}

	public static string GetPreviewRendererDataAssetPath(PlatformType _type, string name)
	{
		return GetAssetPath(_type) + "/ast_renderer_data_character_preview_" + name + ".asset";
	}

	public static string GetAmalaSeaDataPath(ERenderQuality _quality)
	{
		return _quality switch
		{
			ERenderQuality.Low => "Pipeline/PipelineVariants/ast_renderer_amalasea_low.asset", 
			ERenderQuality.Medium => "Pipeline/PipelineVariants/ast_renderer_amalasea_medium.asset", 
			ERenderQuality.High => "Pipeline/PipelineVariants/ast_renderer_amalasea_high.asset", 
			_ => "Pipeline/PipelineVariants/ast_renderer_amalasea_perfect.asset", 
		};
	}

	public static string GetPreviewAmalaSeaDataPath()
	{
		return "Pipeline/PipelineVariants/ast_renderer_amalasea_character_preview.asset";
	}

	public static string GetVolumePrefabPath(ERenderQuality _quality)
	{
		return _quality switch
		{
			ERenderQuality.Low => m_volumePath + "/pre_volume_low.prefab", 
			ERenderQuality.Medium => m_volumePath + "/pre_volume_medium.prefab", 
			ERenderQuality.High => m_volumePath + "/pre_volume_high.prefab", 
			_ => m_volumePath + "/pre_volume_perfect.prefab", 
		};
	}

	public static string GetUIVolumePrefabPath()
	{
		return m_volumePath + "/pre_volume_character_preview.prefab";
	}

	private static string GetAssetPath(PlatformType type)
	{
		return m_assetPath[(int)type];
	}
}
