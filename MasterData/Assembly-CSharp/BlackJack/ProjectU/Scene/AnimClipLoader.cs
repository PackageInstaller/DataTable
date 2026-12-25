using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ProjectU.Other;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class AnimClipLoader : Singleton<AnimClipLoader>
{
	public class AnimClipRefData
	{
		public int m_refCount;

		public AnimationClip m_animationClip;
	}

	private bool m_isUseLoader;

	private Dictionary<string, AnimClipRefData> m_clipMap = new Dictionary<string, AnimClipRefData>();

	private Dictionary<string, AnimationClip> m_emptyClipMap = new Dictionary<string, AnimationClip>();

	public bool IsUseLoader => m_isUseLoader;

	public void Clear()
	{
		m_clipMap.Clear();
		m_emptyClipMap.Clear();
	}

	public void SetLoaderEnable(bool p1)
	{
		m_isUseLoader = p1;
	}

	public AnimationClip LoadClip(string p1)
	{
		if (!m_isUseLoader)
		{
			return ResourceManager.Instance.LoadAssetSync<AnimationClip>(p1);
		}
		if (m_clipMap.TryGetValue(p1, out var value))
		{
			value.m_refCount++;
			return value.m_animationClip;
		}
		AnimClipRefData animClipRefData = Singleton<ClassPoolManager>.Instance.Fetch<AnimClipRefData>();
		animClipRefData.m_refCount = 1;
		AnimationClip result = (animClipRefData.m_animationClip = ResourceManager.Instance.LoadAssetSync<AnimationClip>(p1));
		m_clipMap.Add(p1, animClipRefData);
		return result;
	}

	public void ReleaseClip(string p1, bool p2 = false)
	{
		if (!m_isUseLoader || !m_clipMap.TryGetValue(p1, out var value))
		{
			return;
		}
		if (value.m_refCount <= 0)
		{
			Debug.LogError($"animClip path:{p1} 引用计数异常 refCount:{value.m_refCount}");
			return;
		}
		value.m_refCount--;
		if (p2 && value.m_refCount == 0)
		{
			ReleaseOneClip(value, p1);
		}
	}

	public void ReleaseUnusedClips()
	{
		if (!m_isUseLoader)
		{
			return;
		}
		List<string> list = Singleton<ClassPoolManager>.Instance.Fetch<List<string>>();
		list.Clear();
		foreach (KeyValuePair<string, AnimClipRefData> item in m_clipMap)
		{
			if (item.Value.m_refCount <= 0)
			{
				list.Add(item.Key);
			}
		}
		foreach (string item2 in list)
		{
			AnimClipRefData p = m_clipMap.get_Item(item2);
			ReleaseOneClip(p, item2);
		}
		Singleton<ClassPoolManager>.Instance.Release(list, p2: true);
	}

	public AnimationClip GetEmptyClip(string p1)
	{
		if (m_emptyClipMap.TryGetValue(p1, out var value))
		{
			return value;
		}
		value = new AnimationClip
		{
			name = p1
		};
		m_emptyClipMap.Add(p1, value);
		return value;
	}

	private void ReleaseOneClip(AnimClipRefData p1, string p2)
	{
		_ = p1.m_animationClip;
		p1.m_animationClip = null;
		m_clipMap.Remove(p2);
		Singleton<ClassPoolManager>.Instance.Release(p1, p2: true);
	}
}
