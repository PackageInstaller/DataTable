using System;
using System.Text;
using DG.Tweening;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class UIDoTweenProperty
{
	[SerializeField]
	public GameObject targetGameObject;

	[SerializeField]
	public string targetPath;

	[SerializeField]
	public UITweenType tweenType;

	public float duration = 1f;

	public Ease easeType = Ease.Linear;

	public Vector3 startVector;

	public Vector3 targetVector;

	public float startFloat;

	public float targetFloat;

	public Color startColor = Color.white;

	public Color targetColor = Color.white;

	public LoopType loopType;

	public bool loops;

	public float delay;

	public Tween tweenInstance;

	public bool IsSelfOrChild(GameObject parent)
	{
		if (parent == null || targetGameObject == null)
		{
			return false;
		}
		if (parent == targetGameObject)
		{
			return true;
		}
		return targetGameObject.transform.IsChildOf(parent.transform);
	}

	public string RefreshRelativePath(GameObject root)
	{
		if (root == null || targetGameObject == null)
		{
			return string.Empty;
		}
		Transform transform = targetGameObject.transform;
		StringBuilder stringBuilder = new StringBuilder(transform.name);
		if (transform.name == root.name)
		{
			return stringBuilder.ToString();
		}
		Transform parent = transform.parent;
		while (parent != null && parent.name != root.name)
		{
			stringBuilder.Insert(0, parent.name + "/");
			parent = parent.parent;
		}
		return stringBuilder.ToString();
	}

	public GameObject ResolvePath(GameObject rootObject)
	{
		if (string.IsNullOrEmpty(targetPath))
		{
			targetGameObject = null;
			return null;
		}
		if (rootObject != null)
		{
			Transform transform = FindTransformByPath(rootObject.transform, targetPath);
			if (transform != null)
			{
				return transform.gameObject;
			}
		}
		targetGameObject = null;
		return null;
	}

	private Transform FindTransformByPath(Transform root, string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		if (path == root.name)
		{
			return root;
		}
		return root.Find(path);
	}
}
