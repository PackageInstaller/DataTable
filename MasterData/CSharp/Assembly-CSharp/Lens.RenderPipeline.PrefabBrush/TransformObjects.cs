using System;
using UnityEngine;

namespace Lens.RenderPipeline.PrefabBrush;

public class TransformObjects : IObjects
{
	private Transform root;

	private GameObject prefab;

	public int ChildCount => root.childCount;

	public object Ref => root;

	public TransformObjects(Transform root, GameObject prefab)
	{
		this.root = root;
		this.prefab = prefab;
	}

	public Vector3 GetPosition(int index)
	{
		Transform child = GetChild(index);
		if (!child)
		{
			return Vector3.zero;
		}
		return child.position;
	}

	public Vector3 GetScale(int index)
	{
		Transform child = GetChild(index);
		if (!child)
		{
			return Vector3.zero;
		}
		return child.localScale;
	}

	public Quaternion GetRotation(int index)
	{
		Transform child = GetChild(index);
		if (!child)
		{
			return Quaternion.identity;
		}
		return child.rotation;
	}

	public Vector3 GetNormal(int index)
	{
		return Vector3.up;
	}

	public void Del(int index)
	{
		Transform child = GetChild(index);
		if ((bool)child)
		{
			UnityEngine.Object.DestroyImmediate(child.gameObject);
			SetDirty();
		}
	}

	public void Add(Vector3 position, Vector3 scale, Quaternion rotation, Vector3 normal)
	{
	}

	public void SetPosition(int index, Vector3 position)
	{
		Transform child = GetChild(index);
		if ((bool)child)
		{
			child.position = position;
		}
	}

	public void SetScale(int index, Vector3 scale)
	{
		Transform child = GetChild(index);
		if ((bool)child)
		{
			child.localScale = scale;
		}
	}

	public void SetRotation(int index, Quaternion rotation)
	{
		Transform child = GetChild(index);
		if ((bool)child)
		{
			child.rotation = rotation;
		}
	}

	public void SetTerrainNormal(int index, Vector3 normal)
	{
	}

	public void Set(int index, Vector3 position, Vector3 scale, Quaternion rotation)
	{
		Transform child = GetChild(index);
		if ((bool)child)
		{
			child.position = position;
			child.localScale = scale;
			child.rotation = rotation;
		}
	}

	public bool ForEach(Func<int, bool> Handled)
	{
		bool result = false;
		for (int num = ChildCount - 1; num >= 0; num--)
		{
			if (!Handled(num))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public bool ForEachUntil(Func<int, bool> Handled)
	{
		for (int num = ChildCount - 1; num >= 0; num--)
		{
			if (!Handled(num))
			{
				return true;
			}
		}
		return false;
	}

	public void SetDirty()
	{
	}

	public void Clear()
	{
		for (int num = ChildCount - 1; num >= 0; num--)
		{
			Del(num);
		}
	}

	public void Append(IObjects objects)
	{
		for (int i = 0; i < objects.ChildCount; i++)
		{
			Vector3 position = objects.GetPosition(i);
			Vector3 scale = objects.GetScale(i);
			Quaternion rotation = objects.GetRotation(i);
			Add(position, scale, rotation, Vector3.up);
		}
	}

	private Transform GetChild(int index)
	{
		return root?.GetChild(index);
	}
}
