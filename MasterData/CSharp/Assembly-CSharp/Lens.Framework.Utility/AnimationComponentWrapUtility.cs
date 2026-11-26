using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.Utility;

public static class AnimationComponentWrapUtility
{
	public static string[] GetClipNames(AnimationClipsWrap wrap)
	{
		AnimationClip[] array = wrap.clips ?? Array.Empty<AnimationClip>();
		List<string> list = new List<string>(array.Length);
		AnimationClip[] array2 = array;
		foreach (AnimationClip animationClip in array2)
		{
			if (animationClip != null && !string.IsNullOrEmpty(animationClip.name))
			{
				list.Add(animationClip.name);
			}
		}
		return list.ToArray();
	}

	public static bool TryBuildClipMismatchMessage(AnimationClipsWrap current, AnimationClipsWrap other, out string message)
	{
		message = null;
		string[] clipNames = GetClipNames(current);
		string[] clipNames2 = GetClipNames(other);
		List<string> list = new List<string>();
		if (clipNames.Length != clipNames2.Length)
		{
			list.Add($"数量不一致: 当前 {clipNames.Length}，对比 {clipNames2.Length}");
		}
		HashSet<string> hashSet = new HashSet<string>(clipNames);
		HashSet<string> hashSet2 = new HashSet<string>(clipNames2);
		List<string> list2 = new List<string>();
		foreach (string item in hashSet)
		{
			if (!hashSet2.Contains(item))
			{
				list2.Add(item);
			}
		}
		List<string> list3 = new List<string>();
		foreach (string item2 in hashSet2)
		{
			if (!hashSet.Contains(item2))
			{
				list3.Add(item2);
			}
		}
		if (list2.Count > 0)
		{
			list.Add("对比平台缺少: " + string.Join(", ", list2));
		}
		if (list3.Count > 0)
		{
			list.Add("对比平台多出: " + string.Join(", ", list3));
		}
		if (list.Count == 0)
		{
			return false;
		}
		message = string.Join("；", list);
		return true;
	}

	public static AnimationClip GetAnimation(Animation animation)
	{
		if (animation == null)
		{
			return null;
		}
		return animation.clip;
	}

	public static AnimationClipsWrap GetAnimations(Animation animation)
	{
		if (animation == null)
		{
			return default;
		}
		List<AnimationClip> list = new List<AnimationClip>();
		foreach (AnimationState item in animation)
		{
			if (!(item == null) && !(item.clip == null) && !list.Contains(item.clip))
			{
				list.Add(item.clip);
			}
		}
		if (animation.clip != null && !list.Contains(animation.clip))
		{
			list.Add(animation.clip);
		}
		return new AnimationClipsWrap
		{
			clips = list.ToArray()
		};
	}

	public static void SetAnimation(Animation animation, AnimationClip clip)
	{
		if (!(animation == null))
		{
			animation.clip = clip;
			if (Application.isPlaying && !(clip == null) && animation.gameObject.activeInHierarchy && (animation.playAutomatically || animation.isPlaying))
			{
				animation.Play(clip.name);
			}
		}
	}

	public static void SetAnimations(Animation animation, AnimationClipsWrap wrap)
	{
		if (animation == null)
		{
			return;
		}
		AnimationClip[] array = wrap.clips ?? Array.Empty<AnimationClip>();
		bool flag = Application.isPlaying && animation.playAutomatically;
		bool flag2 = Application.isPlaying && animation.isPlaying;
		string text = null;
		float num = 0f;
		float speed = 1f;
		if (flag2)
		{
			foreach (AnimationState item in animation)
			{
				if (!(item == null) && item.enabled && !(item.weight <= 0f))
				{
					text = item.name;
					num = item.time;
					speed = item.speed;
					break;
				}
			}
			if (string.IsNullOrEmpty(text) && animation.clip != null)
			{
				text = animation.clip.name;
			}
		}
		List<string> list = new List<string>();
		foreach (AnimationState item2 in animation)
		{
			if (!(item2 == null))
			{
				list.Add(item2.name);
			}
		}
		foreach (string item3 in list)
		{
			animation.RemoveClip(item3);
		}
		AnimationClip[] array2 = array;
		foreach (AnimationClip animationClip in array2)
		{
			if (!(animationClip == null))
			{
				animation.AddClip(animationClip, animationClip.name);
			}
		}
		if (!(flag | flag2) || !Application.isPlaying)
		{
			return;
		}
		string firstPlayableStateName = GetFirstPlayableStateName(animation, text);
		if (string.IsNullOrEmpty(firstPlayableStateName))
		{
			return;
		}
		if (animation.gameObject.activeInHierarchy)
		{
			animation.Play(firstPlayableStateName);
		}
		AnimationState animationState3 = animation.get_Item(firstPlayableStateName);
		if (!(animationState3 == null) && !(num <= 0f))
		{
			animationState3.time = Mathf.Min(num, animationState3.length);
			animationState3.speed = speed;
			if (animation.gameObject.activeInHierarchy)
			{
				animation.Sample();
			}
		}
	}

	private static string GetFirstPlayableStateName(Animation animation, string preferredName)
	{
		if (!string.IsNullOrEmpty(preferredName) && animation.GetClip(preferredName) != null)
		{
			return preferredName;
		}
		if (animation.clip != null && animation.GetClip(animation.clip.name) != null)
		{
			return animation.clip.name;
		}
		foreach (AnimationState item in animation)
		{
			if (!(item?.clip == null))
			{
				return item.name;
			}
		}
		return null;
	}
}
