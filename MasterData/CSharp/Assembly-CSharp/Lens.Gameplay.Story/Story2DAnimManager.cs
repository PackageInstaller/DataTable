using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using Spine.Unity;
using UnityEngine;

namespace Lens.Gameplay.Story;

public class Story2DAnimManager
{
	private struct LoadedAssetInfo<T> where T : Object
	{
		public T asset;

		public AssetOperation handle;

		public void Dispose()
		{
			asset = null;
			if (handle.IsValid)
			{
				handle.Dispose();
				handle = default;
			}
		}
	}

	private static Story2DAnimManager s_Instance;

	private StorySpineAsset m_SpineConfig;

	private AssetOperation m_SpineConfigHandle;

	private Dictionary<VString4, string> m_SpinePathDict;

	private Dictionary<VString4, LoadedAssetInfo<AnimationReferenceAsset>> m_LoadedSpineAnims;

	private StoryLive2DAsset m_Live2DConfig;

	private AssetOperation m_Live2DConfigHandle;

	private Dictionary<VString4, string> m_Live2DPathDict;

	private Dictionary<VString4, LoadedAssetInfo<AnimationClip>> m_LoadedLive2DAnims;

	public static Story2DAnimManager instance => s_Instance ?? (s_Instance = new Story2DAnimManager());

	public AnimationReferenceAsset GetSpineAnimationReference(string matchNum, string aniName)
	{
		VString4 key = StorySpineAsset.GetKey(matchNum, aniName);
		if (m_LoadedSpineAnims != null && m_LoadedSpineAnims.TryGetValue(key, out var value))
		{
			return value.asset;
		}
		if (!EnsureSpineConfig() || !m_SpinePathDict.TryGetValue(key, out var value2))
		{
			return null;
		}
		LoadedAssetInfo<AnimationReferenceAsset> value3 = LoadAsset<AnimationReferenceAsset>(value2);
		m_LoadedSpineAnims.set_Item(key, value3);
		return value3.asset;
	}

	public AnimationClip GetLive2DAnimationClip(string matchNum, string aniName)
	{
		VString4 key = StoryLive2DAsset.GetKey(matchNum, aniName);
		if (m_LoadedLive2DAnims != null && m_LoadedLive2DAnims.TryGetValue(key, out var value))
		{
			return value.asset;
		}
		if (!EnsureLive2DConfig() || !m_Live2DPathDict.TryGetValue(key, out var value2))
		{
			return null;
		}
		LoadedAssetInfo<AnimationClip> value3 = LoadAsset<AnimationClip>(value2);
		m_LoadedLive2DAnims.set_Item(key, value3);
		return value3.asset;
	}

	private bool EnsureSpineConfig()
	{
		if (m_SpineConfig == null)
		{
			m_SpineConfig = LoadConfig<StorySpineAsset>("Config/StoryData/ast_storySpineConfig.asset", out m_SpineConfigHandle);
			if (m_SpineConfig == null)
			{
				return false;
			}
		}
		if (m_SpinePathDict == null)
		{
			m_SpinePathDict = new Dictionary<VString4, string>();
			if (m_SpineConfig.animItems != null)
			{
				StorySpineAsset.StorySpineItem[] animItems = m_SpineConfig.animItems;
				foreach (StorySpineAsset.StorySpineItem storySpineItem in animItems)
				{
					if (storySpineItem != null && !string.IsNullOrEmpty(storySpineItem.path))
					{
						m_SpinePathDict.set_Item(StorySpineAsset.GetKey(storySpineItem.matchNum, storySpineItem.aniName), storySpineItem.path);
					}
				}
			}
		}
		if (m_LoadedSpineAnims == null)
		{
			m_LoadedSpineAnims = new Dictionary<VString4, LoadedAssetInfo<AnimationReferenceAsset>>();
		}
		return true;
	}

	private bool EnsureLive2DConfig()
	{
		if (m_Live2DConfig == null)
		{
			m_Live2DConfig = LoadConfig<StoryLive2DAsset>("Config/StoryData/ast_storyLive2DConfig.asset", out m_Live2DConfigHandle);
			if (m_Live2DConfig == null)
			{
				return false;
			}
		}
		if (m_Live2DPathDict == null)
		{
			m_Live2DPathDict = new Dictionary<VString4, string>();
			if (m_Live2DConfig.animItems != null)
			{
				StoryLive2DAsset.StoryLive2DItem[] animItems = m_Live2DConfig.animItems;
				foreach (StoryLive2DAsset.StoryLive2DItem storyLive2DItem in animItems)
				{
					if (storyLive2DItem != null && !string.IsNullOrEmpty(storyLive2DItem.path))
					{
						m_Live2DPathDict.set_Item(StoryLive2DAsset.GetKey(storyLive2DItem.matchNum, storyLive2DItem.aniName), storyLive2DItem.path);
					}
				}
			}
		}
		if (m_LoadedLive2DAnims == null)
		{
			m_LoadedLive2DAnims = new Dictionary<VString4, LoadedAssetInfo<AnimationClip>>();
		}
		return true;
	}

	private static T LoadConfig<T>(string path, out AssetOperation handle) where T : Object
	{
		handle = default;
		if (Define.projectType == EProjectType.Editor)
		{
			return null;
		}
		handle = AssetManager.Instance.LoadAssetSync<T>(path, EAssetOperationModule.Story);
		if (handle.Success)
		{
			return handle.GetAsset<T>();
		}
		DisposeHandle(ref handle);
		return null;
	}

	private static LoadedAssetInfo<T> LoadAsset<T>(string path) where T : Object
	{
		LoadedAssetInfo<T> result = default;
		if (Define.projectType != EProjectType.Editor)
		{
			result.handle = AssetManager.Instance.LoadAssetSync<T>(path, EAssetOperationModule.Story);
			if (result.handle.Success)
			{
				result.asset = result.handle.GetAsset<T>();
			}
		}
		return result;
	}

	public void DisposeAllAnims()
	{
		DisposeLoadedAssets(m_LoadedSpineAnims);
		DisposeLoadedAssets(m_LoadedLive2DAnims);
		m_LoadedSpineAnims = null;
		m_LoadedLive2DAnims = null;
		DisposeHandle(ref m_SpineConfigHandle);
		DisposeHandle(ref m_Live2DConfigHandle);
		m_SpineConfig = null;
		m_Live2DConfig = null;
		m_SpinePathDict = null;
		m_Live2DPathDict = null;
		s_Instance = null;
	}

	private static void DisposeLoadedAssets<T>(Dictionary<VString4, LoadedAssetInfo<T>> loadedAssets) where T : Object
	{
		if (loadedAssets == null)
		{
			return;
		}
		foreach (KeyValuePair<VString4, LoadedAssetInfo<T>> loadedAsset in loadedAssets)
		{
			loadedAsset.Value.Dispose();
		}
	}

	private static void DisposeHandle(ref AssetOperation handle)
	{
		if (handle.IsValid)
		{
			handle.Dispose();
		}
		handle = default;
	}
}
