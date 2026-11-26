using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace Lens.Gameplay.Tools.DialogueSystem;

public static class DialogueTweenExtensions
{
	public static TweenerCore<Vector3, Path, PathOptions> DOPath(this Transform transform, List<Vector3> path, float duration, int pathType = 0, int pathMode = 1, int resolution = 10, int easeType = 1)
	{
		Vector3[] array = new Vector3[path.Count];
		for (int i = 0; i < path.Count; i++)
		{
			array[i] = new Vector3(path.get_Item(i).x, path.get_Item(i).y, path.get_Item(i).z);
		}
		return transform.DOPath(array, duration, (PathType)pathType, (PathMode)pathMode, resolution).SetEase((Ease)easeType);
	}
}
