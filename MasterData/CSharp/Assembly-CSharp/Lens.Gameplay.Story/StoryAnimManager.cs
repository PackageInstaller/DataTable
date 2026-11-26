using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Story;

public class StoryAnimManager
{
	public struct LoadedClipInfo(AnimationClip clip, AssetOperation clipHandle)
	{
		public AnimationClip clip = clip;

		public AssetOperation clipHandle = clipHandle;

		public void Dispose()
		{
			if (clip != null)
			{
				clip = null;
			}
			if (clipHandle.IsValid)
			{
				clipHandle.Dispose();
				clipHandle = default;
			}
		}
	}

	private static StoryAnimManager s_Instance;

	private ConfigStoryAnimAsset m_Config;

	private Dictionary<VString4, LoadedClipInfo> m_LoadedClips;

	public static StoryAnimManager instance
	{
		get
		{
			if (s_Instance == null)
			{
				s_Instance = new StoryAnimManager();
				s_Instance.Init();
			}
			return s_Instance;
		}
	}

	public void DisposeAllAnims()
	{
		if (m_LoadedClips != null)
		{
			foreach (KeyValuePair<VString4, LoadedClipInfo> loadedClip in m_LoadedClips)
			{
				loadedClip.Value.Dispose();
			}
			m_LoadedClips = null;
		}
		m_Config = default;
		s_Instance = null;
	}

	private void Init()
	{
		EnsureConfig();
	}

	private bool EnsureConfig()
	{
		if (!m_Config.isValidConfig)
		{
			m_Config = ConfigUObjectTable.GetConfig<ConfigStoryAnimAsset>("Config/StoryData/ast_storyAnimConfig.asset");
			return m_Config.isValidConfig;
		}
		if (m_LoadedClips == null)
		{
			m_LoadedClips = new Dictionary<VString4, LoadedClipInfo>();
		}
		return true;
	}

	public AnimationClip GetAniClip(string groupName, string matchNum, string aniName, string lang = "")
	{
		VString4 key = GetKey(groupName, matchNum, aniName, lang);
		return GetAniClip(key);
	}

	public AnimationClip GetAniClip(VString groupName, VString matchNum, VString aniName, VString lang)
	{
		VString4 key = GetKey(groupName, matchNum, aniName, lang);
		return GetAniClip(key);
	}

	public AnimationClip GetAniClip(VString4 key)
	{
		if (m_LoadedClips != null && m_LoadedClips.TryGetValue(key, out var value))
		{
			return value.clip;
		}
		if (!EnsureConfig())
		{
			MJLog.LogError("[Story] ConfigStoryAnimAsset is invalid!");
			return null;
		}
		if (m_Config.pathDict.TryGetValue(key, out var value2))
		{
			LoadedClipInfo value3 = LoadClip(value2);
			m_LoadedClips.set_Item(key, value3);
			return value3.clip;
		}
		return null;
	}

	private LoadedClipInfo LoadClip(VString path)
	{
		LoadedClipInfo result = default;
		if (Define.projectType != EProjectType.Editor)
		{
			result.clipHandle = AssetManager.Instance.LoadAssetSync<AnimationClip>(path.value, EAssetOperationModule.Story);
			if (result.clipHandle.Success)
			{
				result.clip = result.clipHandle.GetAsset<AnimationClip>();
			}
		}
		return result;
	}

	public string GetAniClipPath(string groupName, string matchNum, string aniName, string lang = "")
	{
		if (!EnsureConfig())
		{
			MJLog.LogError("[Story] ConfigStoryAnimAsset is invalid!");
			return null;
		}
		VString4 key = GetKey(groupName, matchNum, aniName, lang);
		if (m_Config.pathDict.TryGetValue(key, out var value))
		{
			return value.value;
		}
		return null;
	}

	public static VString4 GetKey(string groupName, string matchNum, string aniName, string lang)
	{
		return new VString4(matchNum, groupName, aniName, lang);
	}

	public static VString4 GetKey(VString groupNameVS, VString matchNumVS, VString aniNameVS, VString langVS)
	{
		return new VString4(matchNumVS, groupNameVS, aniNameVS, langVS);
	}
}
