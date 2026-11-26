using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[CreateAssetMenu(fileName = "ast_aniIndexer", menuName = "CreateCustomAsset/角色/自定义动画引用")]
public class CustomAniIndexer : ScriptableObject, ISerializationCallbackReceiver
{
	public static string assetPath = "Assets/ResourcesAssets/Character/ast_aniIndexer.asset";

	private static AssetOperation m_IdxAssetHandler;

	public static string baseResourcesAssetPath = "Assets/Arts/Character/Avatar";

	private static CustomAniIndexer theIndexer = null;

	private bool isT2SProgress;

	[NonReorderable]
	[SerializeField]
	public List<AniItem> m_baseAniList = new List<AniItem>();

	public Dictionary<string, AniItem> m_baseAniDict = new Dictionary<string, AniItem>();

	public Dictionary<string, List<string>> m_baseAniGroupDict = new Dictionary<string, List<string>>();

	[NonReorderable]
	[SerializeField]
	public List<AniItem> m_aniList = new List<AniItem>();

	public Dictionary<string, AniItem> m_aniDict = new Dictionary<string, AniItem>();

	public Dictionary<string, List<string>> m_aniGroupDict = new Dictionary<string, List<string>>();

	[NonReorderable]
	[SerializeField]
	public List<AniItem> m_faceAniList = new List<AniItem>();

	public Dictionary<string, AniItem> m_faceAniDict = new Dictionary<string, AniItem>();

	public Dictionary<string, List<string>> m_faceAniGroupDict = new Dictionary<string, List<string>>();

	public static CustomAniIndexer Instance
	{
		get
		{
			if (theIndexer == null)
			{
				if (Define.projectType == EProjectType.Bundle)
				{
					m_IdxAssetHandler = AssetManager.Instance.LoadAssetSync<ScriptableObject>(assetPath, EAssetOperationModule.World);
					if (m_IdxAssetHandler.Success)
					{
						theIndexer = m_IdxAssetHandler.GetAsset<CustomAniIndexer>();
					}
					else
					{
						Debug.LogError("Dont has Character/ast_aniIndexer.asset");
					}
				}
				if (theIndexer == null)
				{
					return null;
				}
				Intern(theIndexer.m_aniList);
				Intern(theIndexer.m_baseAniList);
				Intern(theIndexer.m_faceAniList);
			}
			return theIndexer;
		}
	}

	private static void Intern(List<AniItem> itemList)
	{
		if (itemList == null)
		{
			return;
		}
		foreach (AniItem item in itemList)
		{
			item.matchNum = string.Intern(item.matchNum);
			item.groupName = string.Intern(item.groupName);
		}
	}

	public bool HasBaseAni(string fullAniName)
	{
		return m_baseAniDict.ContainsKey(fullAniName);
	}

	public AnimationClip GetBaseAnimationClip(string raceType, string fullAniName)
	{
		if (m_baseAniDict.ContainsKey(fullAniName))
		{
			return m_baseAniDict.get_Item(fullAniName).GetClip();
		}
		return null;
	}

	public void AddBaseAniClip(string raceType, string fullAniName, string matchNum, string aniName, AnimationClip clip)
	{
		if (m_baseAniDict.ContainsKey(fullAniName))
		{
			m_baseAniDict.get_Item(fullAniName).SetItem(clip);
			return;
		}
		m_baseAniDict.Add(fullAniName, new AniItem(raceType, fullAniName, matchNum, aniName, clip));
		if (!m_baseAniGroupDict.ContainsKey(raceType))
		{
			m_baseAniGroupDict.Add(raceType, new List<string>());
		}
		m_baseAniGroupDict.get_Item(raceType).Add(fullAniName);
	}

	public void AddBaseAniClip(string raceType, string fullAniName, string matchNum, string suffix, string aniName, string path, string guid)
	{
		if (path.EndsWith(".FBX") || path.EndsWith(".fbx"))
		{
			return;
		}
		if (m_baseAniDict.ContainsKey(fullAniName))
		{
			m_baseAniDict.get_Item(fullAniName).SetItem(path, guid);
			return;
		}
		m_baseAniDict.Add(fullAniName, new AniItem(raceType, fullAniName, matchNum, suffix, aniName, path, guid));
		if (!m_baseAniGroupDict.ContainsKey(raceType))
		{
			m_baseAniGroupDict.Add(raceType, new List<string>());
		}
		m_baseAniGroupDict.get_Item(raceType).Add(fullAniName);
	}

	public List<string> GetBaseGroupList(string raceType)
	{
		if (m_baseAniGroupDict.ContainsKey(raceType))
		{
			return m_baseAniGroupDict.get_Item(raceType);
		}
		return new List<string>();
	}

	public AnimationClip GetBaseAniClip(string fullAniName)
	{
		if (Application.isPlaying)
		{
			Debug.LogError("接口已经废弃,更换接口GetBaseAniClipPath");
		}
		if (m_baseAniDict.ContainsKey(fullAniName))
		{
			return m_baseAniDict.get_Item(fullAniName).GetClip();
		}
		return null;
	}

	public AnimationClip GetBaseAniClip(string raceType, string matchNum, string aniName)
	{
		if (Application.isPlaying)
		{
			Debug.LogError("接口已经废弃,更换接口GetBaseAniClipPath");
		}
		AnimationClip animationClip = null;
		if (m_baseAniGroupDict.TryGetValue(raceType, out var value))
		{
			foreach (string item in value)
			{
				AniItem aniItem = m_baseAniDict.get_Item(item);
				if (aniItem.matchNum == matchNum && aniItem.aniName == aniName && (animationClip == null || aniItem.name.Contains("anim_")))
				{
					animationClip = aniItem.GetClip();
				}
			}
		}
		_ = animationClip == null;
		return animationClip;
	}

	public string GetBaseAniClipPath(string fullAniName)
	{
		if (m_baseAniDict.TryGetValue(fullAniName, out var value))
		{
			return value.path;
		}
		return null;
	}

	public string GetBaseAniClipPath(string raceType, string matchNum, string aniName)
	{
		string text = string.Empty;
		if (m_baseAniGroupDict.TryGetValue(raceType, out var value))
		{
			foreach (string item in value)
			{
				AniItem aniItem = m_baseAniDict.get_Item(item);
				if (aniItem.matchNum == matchNum && aniItem.aniName == aniName && (string.IsNullOrEmpty(text) || aniItem.name.Contains("anim_")))
				{
					text = aniItem.path;
				}
			}
		}
		return text;
	}

	public void RemoveBaseAniClip(string fullAniName)
	{
		if (m_baseAniDict.ContainsKey(fullAniName))
		{
			int num = m_baseAniGroupDict.get_Item(m_baseAniDict.get_Item(fullAniName).groupName).FindIndex((string p) => p == fullAniName);
			if (num > 0)
			{
				m_baseAniGroupDict.get_Item(m_baseAniDict.get_Item(fullAniName).groupName).RemoveAt(num);
			}
			m_baseAniDict.Remove(fullAniName);
		}
	}

	public void RemoveBaseGroupAniClip(string raceType)
	{
		if (!m_baseAniGroupDict.ContainsKey(raceType))
		{
			return;
		}
		foreach (string item in m_baseAniGroupDict.get_Item(raceType))
		{
			if (m_baseAniDict.ContainsKey(item))
			{
				m_baseAniDict.Remove(item);
			}
		}
		m_baseAniGroupDict.Remove(raceType);
	}

	public bool HasAni(string fullAniName)
	{
		return m_aniDict.ContainsKey(fullAniName);
	}

	public AnimationClip GetAnimationClip(string fullAniName)
	{
		if (m_aniDict.ContainsKey(fullAniName))
		{
			return m_aniDict.get_Item(fullAniName).GetClip();
		}
		return null;
	}

	public void AddAniClip(string groupName, string fullAniName, string matchNum, string suffix, string aniName, string path, string guid)
	{
		if (path.EndsWith(".FBX") || path.EndsWith(".fbx"))
		{
			return;
		}
		if (m_aniDict.ContainsKey(fullAniName))
		{
			m_aniDict.get_Item(fullAniName).SetItem(path, guid);
			return;
		}
		m_aniDict.Add(fullAniName, new AniItem(groupName, fullAniName, matchNum, suffix, aniName, path, guid));
		if (!m_aniGroupDict.ContainsKey(groupName))
		{
			m_aniGroupDict.Add(groupName, new List<string>());
		}
		m_aniGroupDict.get_Item(groupName).Add(fullAniName);
	}

	public void AddAniClip(string groupName, string fullAniName, string matchNum, string aniName, AnimationClip clip)
	{
		if (m_aniDict.ContainsKey(fullAniName))
		{
			m_aniDict.get_Item(fullAniName).SetItem(clip);
			return;
		}
		m_aniDict.Add(fullAniName, new AniItem(groupName, fullAniName, matchNum, aniName, clip));
		if (!m_aniGroupDict.ContainsKey(groupName))
		{
			m_aniGroupDict.Add(groupName, new List<string>());
		}
		m_aniGroupDict.get_Item(groupName).Add(fullAniName);
	}

	public List<string> GetGroupList(string groupName)
	{
		if (m_aniGroupDict.ContainsKey(groupName))
		{
			return m_aniGroupDict.get_Item(groupName);
		}
		return new List<string>();
	}

	public AnimationClip GetAniClip(string fullAniName)
	{
		if (Application.isPlaying)
		{
			Debug.LogError("接口已经废弃,更换接口GetAniClipPath");
		}
		if (m_aniDict.ContainsKey(fullAniName))
		{
			return m_aniDict.get_Item(fullAniName).GetClip();
		}
		return null;
	}

	public AnimationClip GetAniClip(string groupName, string matchNum, string aniName, bool ignoreCase = false)
	{
		if (Application.isPlaying)
		{
			Debug.LogError("接口已经废弃,更换接口GetAniClipPath");
		}
		AnimationClip animationClip = null;
		if (m_aniGroupDict.TryGetValue(groupName, out var value))
		{
			foreach (string item in value)
			{
				AniItem aniItem = m_aniDict.get_Item(item);
				bool flag = (!ignoreCase && aniItem.aniName == aniName) || (ignoreCase && string.Equals(aniItem.aniName, aniName, StringComparison.OrdinalIgnoreCase));
				if (((aniItem.matchNum == matchNum) & flag) && (animationClip == null || aniItem.name.Contains("anim_")))
				{
					animationClip = aniItem.GetClip();
				}
			}
		}
		_ = animationClip == null;
		return animationClip;
	}

	public string GetAniClipPath(string fullAniName)
	{
		if (m_aniDict.TryGetValue(fullAniName, out var value))
		{
			return value.path;
		}
		return null;
	}

	public string GetAniClipPath(string groupName, string matchNum, string aniName, bool ignoreCase = false)
	{
		string text = "";
		if (m_aniGroupDict.TryGetValue(groupName, out var value))
		{
			foreach (string item in value)
			{
				AniItem aniItem = m_aniDict.get_Item(item);
				bool flag = (!ignoreCase && aniItem.aniName == aniName) || (ignoreCase && string.Equals(aniItem.aniName, aniName, StringComparison.OrdinalIgnoreCase));
				if (((aniItem.matchNum == matchNum) & flag) && (string.IsNullOrEmpty(text) || aniItem.name.Contains("anim_")))
				{
					text = aniItem.path;
				}
			}
		}
		return text;
	}

	public void PreloadAniClip(string groupName, string matchNum, string aniName, Action<bool> onLoad)
	{
		if (Application.isPlaying)
		{
			Debug.LogError("接口已经废弃");
		}
		AnimationClip animationClip = null;
		if (!m_aniGroupDict.TryGetValue(groupName, out var value))
		{
			return;
		}
		foreach (string item in value)
		{
			AniItem aniItem = m_aniDict.get_Item(item);
			if (aniItem.matchNum == matchNum && aniItem.aniName == aniName && (animationClip == null || aniItem.name.Contains("anim_")))
			{
				animationClip = aniItem.GetClip();
			}
		}
	}

	public void RemoveAniClip(string fullAniName)
	{
		if (m_aniDict.ContainsKey(fullAniName))
		{
			int num = m_aniGroupDict.get_Item(m_aniDict.get_Item(fullAniName).groupName).FindIndex((string p) => p == fullAniName);
			if (num > 0)
			{
				m_aniGroupDict.get_Item(m_aniDict.get_Item(fullAniName).groupName).RemoveAt(num);
			}
			m_aniDict.Remove(fullAniName);
		}
	}

	public void RemoveGroupAniClip(string groupName)
	{
		if (!m_aniGroupDict.ContainsKey(groupName))
		{
			return;
		}
		List<string> list = m_aniGroupDict.get_Item(groupName);
		for (int i = 0; i < list.Count; i++)
		{
			string key = list.get_Item(i);
			if (m_aniDict.ContainsKey(key) && !File.Exists(m_aniDict.get_Item(key).path))
			{
				m_aniDict.Remove(key);
				list.RemoveAt(i);
				i--;
			}
		}
		if (list.Count == 0)
		{
			m_aniGroupDict.Remove(groupName);
		}
	}

	public bool HasFaceAni(string fullAniName)
	{
		return m_faceAniDict.ContainsKey(fullAniName);
	}

	public AnimationClip GetFaceAnimationClip(string fullAniName)
	{
		if (m_faceAniDict.ContainsKey(fullAniName))
		{
			return m_faceAniDict.get_Item(fullAniName).GetClip();
		}
		return null;
	}

	public void AddFaceAniClip(string raceType, string fullAniName, string matchNum, string aniName, AnimationClip clip)
	{
		if (m_faceAniDict.ContainsKey(fullAniName))
		{
			m_faceAniDict.get_Item(fullAniName).SetItem(clip);
			return;
		}
		m_faceAniDict.Add(fullAniName, new AniItem(raceType, fullAniName, matchNum, aniName, clip));
		if (!m_faceAniGroupDict.ContainsKey(raceType))
		{
			m_faceAniGroupDict.Add(raceType, new List<string>());
		}
		m_faceAniGroupDict.get_Item(raceType).Add(fullAniName);
	}

	public void AddFaceAniClip(string raceType, string fullAniName, string matchNum, string suffix, string aniName, string path, string guid)
	{
		if (path.EndsWith(".FBX") || path.EndsWith(".fbx"))
		{
			return;
		}
		if (m_faceAniDict.ContainsKey(fullAniName))
		{
			m_faceAniDict.get_Item(fullAniName).SetItem(path, guid);
			return;
		}
		m_faceAniDict.Add(fullAniName, new AniItem(raceType, fullAniName, matchNum, suffix, aniName, path, guid));
		if (!m_faceAniGroupDict.ContainsKey(raceType))
		{
			m_faceAniGroupDict.Add(raceType, new List<string>());
		}
		m_faceAniGroupDict.get_Item(raceType).Add(fullAniName);
	}

	public List<string> GetFaceGroupList(string groupName)
	{
		if (m_faceAniGroupDict.ContainsKey(groupName))
		{
			return m_faceAniGroupDict.get_Item(groupName);
		}
		return new List<string>();
	}

	public AnimationClip GetFaceAniClip(string fullAniName)
	{
		if (Application.isPlaying)
		{
			Debug.LogError("接口已废弃,需更换接口GetFaceAniClipPath");
		}
		if (m_faceAniDict.ContainsKey(fullAniName))
		{
			return m_faceAniDict.get_Item(fullAniName).GetClip();
		}
		return null;
	}

	public AnimationClip GetFaceAniClip(string groupName, string matchNum, string aniName)
	{
		if (Application.isPlaying)
		{
			Debug.LogError("接口已废弃,需更换接口GetFaceAniClipPath");
		}
		AnimationClip animationClip = null;
		if (m_faceAniGroupDict.TryGetValue(groupName, out var value))
		{
			foreach (string item in value)
			{
				AniItem aniItem = m_faceAniDict.get_Item(item);
				if (aniItem.matchNum == matchNum && aniItem.aniName == aniName && (animationClip == null || aniItem.name.Contains("anim_")))
				{
					animationClip = aniItem.GetClip();
				}
			}
		}
		return animationClip;
	}

	public string GetFaceAniClipPath(string fullAniName)
	{
		if (m_faceAniDict.TryGetValue(fullAniName, out var value))
		{
			return value.path;
		}
		return null;
	}

	public string GetFaceAniClipPath(string groupName, string matchNum, string aniName)
	{
		string text = string.Empty;
		if (m_faceAniGroupDict.TryGetValue(groupName, out var value))
		{
			foreach (string item in value)
			{
				AniItem aniItem = m_faceAniDict.get_Item(item);
				if (aniItem.matchNum == matchNum && aniItem.aniName == aniName && (string.IsNullOrEmpty(text) || aniItem.name.Contains("anim_")))
				{
					text = aniItem.path;
				}
			}
		}
		return text;
	}

	public void RemoveFaceAniClip(string fullAniName)
	{
		if (m_faceAniDict.ContainsKey(fullAniName))
		{
			int num = m_faceAniGroupDict.get_Item(m_faceAniDict.get_Item(fullAniName).groupName).FindIndex((string p) => p == fullAniName);
			if (num > 0)
			{
				m_faceAniGroupDict.get_Item(m_faceAniDict.get_Item(fullAniName).groupName).RemoveAt(num);
			}
			m_faceAniDict.Remove(fullAniName);
		}
	}

	public void RemoveFaceGroupAniClip(string groupName)
	{
		if (!m_faceAniGroupDict.ContainsKey(groupName))
		{
			return;
		}
		foreach (string item in m_faceAniGroupDict.get_Item(groupName))
		{
			if (m_faceAniDict.ContainsKey(item))
			{
				m_faceAniDict.Remove(item);
			}
		}
		m_faceAniGroupDict.Remove(groupName);
	}

	public void ClearAll()
	{
		m_baseAniList.Clear();
		m_aniList.Clear();
		m_faceAniList.Clear();
		m_baseAniDict.Clear();
		m_aniDict.Clear();
		m_faceAniDict.Clear();
		m_baseAniGroupDict.Clear();
		m_aniGroupDict.Clear();
		m_faceAniGroupDict.Clear();
	}

	public void UpdateList()
	{
		m_baseAniList.Clear();
		foreach (AniItem value in m_baseAniDict.Values)
		{
			if (value != null && (isT2SProgress || File.Exists(Path.GetFullPath(value.path))))
			{
				m_baseAniList.Add(value);
			}
		}
		m_aniList.Clear();
		foreach (AniItem value2 in m_aniDict.Values)
		{
			if (value2 != null && (isT2SProgress || File.Exists(Path.GetFullPath(value2.path))))
			{
				m_aniList.Add(value2);
			}
		}
		m_faceAniList.Clear();
		foreach (AniItem value3 in m_faceAniDict.Values)
		{
			if (value3 != null && (isT2SProgress || File.Exists(Path.GetFullPath(value3.path))))
			{
				m_faceAniList.Add(value3);
			}
		}
	}

	public void UpdateDict()
	{
		m_baseAniDict.Clear();
		m_baseAniGroupDict.Clear();
		for (int i = 0; i < m_baseAniList.Count; i++)
		{
			if (m_baseAniList.get_Item(i) != null)
			{
				m_baseAniDict.Add(m_baseAniList.get_Item(i).name, m_baseAniList.get_Item(i));
				if (!m_baseAniGroupDict.ContainsKey(m_baseAniList.get_Item(i).groupName))
				{
					m_baseAniGroupDict.Add(m_baseAniList.get_Item(i).groupName, new List<string>());
				}
				m_baseAniGroupDict.get_Item(m_baseAniList.get_Item(i).groupName).Add(m_baseAniList.get_Item(i).name);
			}
		}
		m_aniDict.Clear();
		m_aniGroupDict.Clear();
		for (int j = 0; j < m_aniList.Count; j++)
		{
			if (m_aniList.get_Item(j) != null)
			{
				m_aniDict.Add(m_aniList.get_Item(j).name, m_aniList.get_Item(j));
				if (!m_aniGroupDict.ContainsKey(m_aniList.get_Item(j).groupName))
				{
					m_aniGroupDict.Add(m_aniList.get_Item(j).groupName, new List<string>());
				}
				m_aniGroupDict.get_Item(m_aniList.get_Item(j).groupName).Add(m_aniList.get_Item(j).name);
			}
		}
		m_faceAniDict.Clear();
		m_faceAniGroupDict.Clear();
		for (int k = 0; k < m_faceAniList.Count; k++)
		{
			if (m_faceAniList.get_Item(k) != null)
			{
				m_faceAniDict.Add(m_faceAniList.get_Item(k).name, m_faceAniList.get_Item(k));
				if (!m_faceAniGroupDict.ContainsKey(m_faceAniList.get_Item(k).groupName))
				{
					m_faceAniGroupDict.Add(m_faceAniList.get_Item(k).groupName, new List<string>());
				}
				m_faceAniGroupDict.get_Item(m_faceAniList.get_Item(k).groupName).Add(m_faceAniList.get_Item(k).name);
			}
		}
	}

	public void PathT2S()
	{
	}

	public void OnBeforeSerialize()
	{
		UpdateList();
	}

	public void OnAfterDeserialize()
	{
		UpdateDict();
	}
}
