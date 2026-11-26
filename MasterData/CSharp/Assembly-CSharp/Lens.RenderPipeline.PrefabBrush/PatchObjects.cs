using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.RenderPipeline.PrefabBrush;

public class PatchObjects : IObjects
{
	private PatchData data;

	private PatchGroup group;

	public int ChildCount => group.objects.Count;

	public object Ref => group;

	private bool HasDensityIndex => group.densityCells != null;

	public PatchObjects(PatchData data, PatchGroup group)
	{
		this.data = data;
		this.group = group;
	}

	public Vector3 GetPosition(int index)
	{
		return GetChild(index).Position;
	}

	public Vector3 GetScale(int index)
	{
		return GetChild(index).Scale;
	}

	public Quaternion GetRotation(int index)
	{
		return GetChild(index).Rotation;
	}

	public Vector3 GetNormal(int index)
	{
		return GetChild(index).TerrainNormal;
	}

	public void Del(int index)
	{
		if (HasDensityIndex)
		{
			RemoveFromDensityIndex(group.objects.get_Item(index).Position);
			group.densityCount--;
		}
		group.objects.RemoveAt(index);
		group.dirty = true;
		SetDirty();
	}

	public void Add(Vector3 position, Vector3 scale, Quaternion rotation, Vector3 normal)
	{
		PatchObject item = PrefabBrushUtility.NewPatchObject(position, scale, rotation, normal);
		group.objects.Add(item);
		if (HasDensityIndex)
		{
			AddToDensityIndex(item.Position);
			group.densityCount++;
		}
		group.dirty = true;
		SetDirty();
	}

	public void SetPosition(int index, Vector3 position)
	{
		PatchObject child = GetChild(index);
		if (HasDensityIndex)
		{
			RemoveFromDensityIndex(child.Position);
		}
		child.Position = position;
		SetChild(index, child);
		if (HasDensityIndex)
		{
			AddToDensityIndex(position);
		}
		group.dirty = true;
		SetDirty();
	}

	public void SetScale(int index, Vector3 scale)
	{
		PatchObject child = GetChild(index);
		child.Scale = scale;
		SetChild(index, child);
		group.dirty = true;
		SetDirty();
	}

	public void SetRotation(int index, Quaternion rotation)
	{
		PatchObject child = GetChild(index);
		child.Rotation = rotation;
		SetChild(index, child);
		group.dirty = true;
		SetDirty();
	}

	public void SetTerrainNormal(int index, Vector3 normal)
	{
		PatchObject child = GetChild(index);
		child.TerrainNormal = normal;
		SetChild(index, child);
		group.dirty = true;
		SetDirty();
	}

	public bool ForEach(Func<int, bool> Handled)
	{
		bool result = false;
		for (int num = ChildCount - 1; num >= 0; num--)
		{
			if (!Handled(num))
			{
				result = true;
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

	public bool DensityHasBeen(Vector3 position, float density)
	{
		EnsureDensityIndex(density);
		Vector2Int key = ToCell(position);
		if (!group.densityCells.TryGetValue(key, out var value))
		{
			return false;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (Mathf.Abs(value.get_Item(i) - position.y) <= 3f)
			{
				return true;
			}
		}
		return false;
	}

	private Vector2Int ToCell(Vector3 position)
	{
		return new Vector2Int(Mathf.FloorToInt(position.x / group.densityStep), Mathf.FloorToInt(position.z / group.densityStep));
	}

	private void EnsureDensityIndex(float density)
	{
		float densityStep = PrefabBrushUtility.GetDensityStep(density);
		if (group.densityCells == null || group.densityStep != densityStep || group.densityCount != group.objects.Count)
		{
			group.densityStep = densityStep;
			BuildDensityIndex();
		}
	}

	private void BuildDensityIndex()
	{
		List<PatchObject> objects = group.objects;
		if (group.densityCells == null)
		{
			group.densityCells = new Dictionary<Vector2Int, List<float>>(objects.Count / 2 + 1);
		}
		else
		{
			group.densityCells.Clear();
		}
		for (int i = 0; i < objects.Count; i++)
		{
			AddToDensityIndex(objects.get_Item(i).Position);
		}
		group.densityCount = objects.Count;
	}

	private void AddToDensityIndex(Vector3 position)
	{
		Vector2Int key = ToCell(position);
		if (!group.densityCells.TryGetValue(key, out var value))
		{
			value = new List<float>(2);
			group.densityCells.set_Item(key, value);
		}
		value.Add(position.y);
	}

	private void RemoveFromDensityIndex(Vector3 position)
	{
		Vector2Int key = ToCell(position);
		if (group.densityCells.TryGetValue(key, out var value))
		{
			value.Remove(position.y);
			if (value.Count == 0)
			{
				group.densityCells.Remove(key);
			}
		}
	}

	public void Clear()
	{
		group.objects.Clear();
		if (HasDensityIndex)
		{
			group.densityCells.Clear();
			group.densityCount = 0;
		}
		group.dirty = true;
		SetDirty();
	}

	public void Append(IObjects objects)
	{
		for (int i = 0; i < objects.ChildCount; i++)
		{
			Vector3 position = objects.GetPosition(i);
			Vector3 scale = objects.GetScale(i);
			Quaternion rotation = objects.GetRotation(i);
			Vector3 normal = objects.GetNormal(i);
			Add(position, scale, rotation, normal);
		}
	}

	private PatchObject GetChild(int index)
	{
		return group.objects.get_Item(index);
	}

	private void SetChild(int index, PatchObject child)
	{
		group.objects.set_Item(index, child);
	}
}
