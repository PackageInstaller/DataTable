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

	public void SetLoaderEnable(bool _1)
	{
		m_isUseLoader = _1;
	}

	public AnimationClip LoadClip(string _1)
	{
		if (!m_isUseLoader)
		{
			return ResourceManager.Instance.LoadAssetSync<AnimationClip>(_1);
		}
		if (m_clipMap.TryGetValue(_1, out var value))
		{
			value.m_refCount++;
			return value.m_animationClip;
		}
		AnimClipRefData animClipRefData = Singleton<ClassPoolManager>.Instance.Fetch<AnimClipRefData>();
		animClipRefData.m_refCount = 1;
		AnimationClip result = (animClipRefData.m_animationClip = ResourceManager.Instance.LoadAssetSync<AnimationClip>(_1));
		m_clipMap.Add(_1, animClipRefData);
		return result;
	}

	public void ReleaseClip(string _1, bool _1 = false)
	{
		if (!m_isUseLoader || !m_clipMap.TryGetValue(_1, out var value))
		{
			return;
		}
		if (value.m_refCount <= 0)
		{
			Debug.LogError($"animClip path:{_1} 引用计数异常 refCount:{value.m_refCount}");
			return;
		}
		value.m_refCount--;
		if (_1 && value.m_refCount == 0)
		{
			ReleaseOneClip(value, _1);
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
			AnimClipRefData animClipRefData = m_clipMap.get_Item(item2);
			ReleaseOneClip(animClipRefData, item2);
		}
		Singleton<ClassPoolManager>.Instance.Release(list, _1: true);
	}

	public AnimationClip GetEmptyClip(string _1)
	{
		if (m_emptyClipMap.TryGetValue(_1, out var value))
		{
			return value;
		}
		value = new AnimationClip
		{
			name = _1
		};
		m_emptyClipMap.Add(_1, value);
		return value;
	}

	private void ReleaseOneClip(AnimClipRefData _1, string _1)
	{
		_ = _1.m_animationClip;
		_1.m_animationClip = null;
		m_clipMap.Remove(_1);
		Singleton<ClassPoolManager>.Instance.Release(_1, _1: true);
	}
}
