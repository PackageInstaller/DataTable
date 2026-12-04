using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Game;
using IQIGame.Rendering;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

internal static class UIGirlMemoryDissolveUtil
{
	public static void ResetThreshold(GameObject root)
	{
		if (root == null)
		{
			return;
		}
		UIDissolveGroup[] componentsInChildren = root.GetComponentsInChildren<UIDissolveGroup>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] != null)
			{
				componentsInChildren[i].threshold = 0f;
			}
		}
	}

	public static bool HasDissolveGroup(IReadOnlyList<GameObject> roots)
	{
		if (roots == null)
		{
			return false;
		}
		for (int i = 0; i < roots.Count; i++)
		{
			if (roots.get_Item(i) != null && roots.get_Item(i).GetComponentsInChildren<UIDissolveGroup>(includeInactive: true).Length != 0)
			{
				return true;
			}
		}
		return false;
	}

	public static async UniTask PlayAsync(IReadOnlyList<GameObject> roots, float duration, Func<bool> isValid)
	{
		if (roots == null || roots.Count == 0)
		{
			return;
		}
		List<UIDissolveGroup> groups = ListPool<UIDissolveGroup>.Get();
		try
		{
			for (int i = 0; i < roots.Count; i++)
			{
				GameObject gameObject = roots.get_Item(i);
				if (gameObject == null)
				{
					continue;
				}
				UIDissolveGroup[] componentsInChildren = gameObject.GetComponentsInChildren<UIDissolveGroup>(includeInactive: true);
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					if (componentsInChildren[j] != null && !groups.Contains(componentsInChildren[j]))
					{
						groups.Add(componentsInChildren[j]);
					}
				}
			}
			if (groups.Count == 0 || (isValid != null && !isValid()))
			{
				return;
			}
			for (int k = 0; k < groups.Count; k++)
			{
				groups.get_Item(k).threshold = 0f;
			}
			if (duration <= 0f)
			{
				for (int l = 0; l < groups.Count; l++)
				{
					groups.get_Item(l).threshold = 1f;
				}
				return;
			}
			float elapsed = 0f;
			while (isValid == null || isValid())
			{
				elapsed += Time.unscaledDeltaTime;
				float num = Mathf.Clamp01(elapsed / duration);
				for (int m = 0; m < groups.Count; m++)
				{
					if (groups.get_Item(m) != null)
					{
						groups.get_Item(m).threshold = num;
					}
				}
				if (num >= 1f)
				{
					break;
				}
				await UniTask.Yield(PlayerLoopTiming.Update);
			}
		}
		finally
		{
			ListPool<UIDissolveGroup>.Put(groups);
		}
	}
}
