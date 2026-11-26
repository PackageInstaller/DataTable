using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Framework.UI;

public class LInstanceProxy
{
	private const int MAX_INSTANCES = 1023;

	private List<LUIInstanceData> instances = new List<LUIInstanceData>();

	private List<Matrix4x4[]> batchMatrices = new List<Matrix4x4[]>();

	private Matrix4x4 parentWorldMatrix;

	private bool needsRefresh = true;

	public int count => instances.Count;

	public int batchCount => Mathf.CeilToInt((float)instances.Count / 1023f);

	public LInstanceProxy()
	{
		parentWorldMatrix = Matrix4x4.identity;
	}

	public void UpdateParentMatrix(Matrix4x4 worldMatrix)
	{
		if (parentWorldMatrix != worldMatrix)
		{
			parentWorldMatrix = worldMatrix;
			needsRefresh = true;
		}
	}

	public void AddInstance(LUIInstanceData instance)
	{
		instances.Add(instance);
		needsRefresh = true;
	}

	public void AddInstances(IEnumerable<LUIInstanceData> newInstances)
	{
		if (newInstances != null)
		{
			instances.AddRange(newInstances);
			needsRefresh = true;
		}
	}

	public void SetInstances(IEnumerable<LUIInstanceData> newInstances)
	{
		instances.Clear();
		if (newInstances != null)
		{
			instances.AddRange(newInstances);
		}
		needsRefresh = true;
	}

	public void UpdateInstance(int index, LUIInstanceData instance)
	{
		if (index >= 0 && index < instances.Count)
		{
			instances.set_Item(index, instance);
			needsRefresh = true;
		}
	}

	public void Clear()
	{
		instances.Clear();
		needsRefresh = true;
	}

	public LUIInstanceData GetInstance(int index)
	{
		if (index < 0 || index >= instances.Count)
		{
			throw new IndexOutOfRangeException("实例索引超出范围");
		}
		return instances.get_Item(index);
	}

	public void RefreshMatrices()
	{
		if (!needsRefresh)
		{
			return;
		}
		int num = batchCount;
		while (batchMatrices.Count < num)
		{
			batchMatrices.Add(new Matrix4x4[1023]);
		}
		for (int i = 0; i < num; i++)
		{
			int num2 = i * 1023;
			int num3 = Math.Min(1023, instances.Count - num2);
			Matrix4x4[] array = batchMatrices.get_Item(i);
			if (array.Length < num3)
			{
				array = new Matrix4x4[num3];
				batchMatrices.set_Item(i, array);
			}
			for (int j = 0; j < num3; j++)
			{
				int index = num2 + j;
				Matrix4x4 localMatrix = instances.get_Item(index).GetLocalMatrix();
				array[j] = parentWorldMatrix * localMatrix;
			}
		}
		needsRefresh = false;
	}

	public void DrawBatch(Mesh mesh, Material material, ShadowCastingMode shadowMode, int layer)
	{
		if (needsRefresh || batchMatrices.Count < batchCount)
		{
			RefreshMatrices();
		}
		for (int i = 0; i < batchCount; i++)
		{
			if (i < batchMatrices.Count)
			{
				int num = Math.Min(1023, instances.Count - i * 1023);
				if (num > 0)
				{
					Matrix4x4[] matrices = batchMatrices.get_Item(i);
					Graphics.DrawMeshInstanced(mesh, 0, material, matrices, num, null, shadowMode, receiveShadows: false, layer);
				}
			}
		}
	}
}
