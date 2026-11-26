using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AzurEngine.Streamix.Archetype;
using AzurEngine.Streamix.Utils;
using UnityEngine;

namespace AzurEngine.Streamix.Render;

public class DrawGroup : PoolClassBase<DrawGroup>, IDisposable
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("DrawGroup");

	public const int kMaxInstanceCount = 511;

	public DrawGroupKey Key;

	public MaterialCacheKey MatCacheKey;

	private ArchetypePrefabData m_Archetype;

	public bool MarkedForClean;

	private readonly int[] m_SlotToInstance = new int[511];

	private GCHandle m_SlotToInstancePinned;

	private readonly Matrix4x4[] m_Matrices = new Matrix4x4[511];

	private GCHandle m_MatricesPinned;

	private readonly Dictionary<int, PropertyArray<float>> m_FloatArrays = new Dictionary<int, PropertyArray<float>>();

	private readonly Dictionary<int, PropertyArray<Vector4>> m_VectorArrays = new Dictionary<int, PropertyArray<Vector4>>();

	private readonly MaterialPropertyBlock m_PropertyBlock = new MaterialPropertyBlock();

	private bool m_PropertyDirty;

	private bool m_Disposed;

	public int GroupId { get; private set; }

	public int InstanceCount { get; private set; }

	public int SubmeshCount { get; private set; }

	internal ArchetypePrefabData Archetype => m_Archetype;

	internal IntPtr SlotToInstancePtr => m_SlotToInstancePinned.AddrOfPinnedObject();

	internal IntPtr MatricesPtr => m_MatricesPinned.AddrOfPinnedObject();

	protected override void OnNew()
	{
		m_SlotToInstancePinned = GCHandle.Alloc(m_SlotToInstance, GCHandleType.Pinned);
		m_MatricesPinned = GCHandle.Alloc(m_Matrices, GCHandleType.Pinned);
	}

	public void Init(int groupId, in DrawGroupKey key, ArchetypePrefabData archetype)
	{
		if (m_Disposed)
		{
			throw new ObjectDisposedException("DrawGroup");
		}
		GroupId = groupId;
		Key = key;
		MatCacheKey = new MaterialCacheKey(Key.LodLevel, Key.RendererIndex, Key.DefaultMask, Key.KeywordMask, Key.PassType, Key.ShaderOverrideId);
		m_Archetype = archetype;
		InstanceCount = 0;
		MarkedForClean = false;
	}

	public int AddInstance(int instanceIndex)
	{
		if (m_Disposed)
		{
			throw new ObjectDisposedException("DrawGroup");
		}
		if (InstanceCount >= 511)
		{
			sLog.Error("AddInstance overflow: GroupId={0}, InstanceCount={1} >= {2}", GroupId, InstanceCount, 511);
			return -1;
		}
		int instanceCount = InstanceCount;
		m_SlotToInstance[instanceCount] = instanceIndex;
		InstanceCount++;
		m_PropertyDirty = true;
		MarkedForClean = false;
		return instanceCount;
	}

	public void RemoveInstance(int slot, out int movedInstanceIndex)
	{
		if (m_Disposed)
		{
			throw new ObjectDisposedException("DrawGroup");
		}
		movedInstanceIndex = -1;
		if (InstanceCount <= 0)
		{
			sLog.Error("RemoveInstance from empty group: GroupId={0}", GroupId);
			return;
		}
		if (slot < 0 || slot >= InstanceCount)
		{
			sLog.Error("RemoveInstance slot {0} out of range [0, {1}): GroupId={2}", slot, InstanceCount, GroupId);
			return;
		}
		int num = InstanceCount - 1;
		if (slot != num)
		{
			m_SlotToInstance[slot] = m_SlotToInstance[num];
			m_Matrices[slot] = m_Matrices[num];
			m_SlotToInstance[num] = -1;
			m_Matrices[num] = Matrix4x4.identity;
			foreach (KeyValuePair<int, PropertyArray<float>> floatArray in m_FloatArrays)
			{
				floatArray.Value.Arr[slot] = 0f;
				floatArray.Value.Arr[num] = 0f;
			}
			foreach (KeyValuePair<int, PropertyArray<Vector4>> vectorArray in m_VectorArrays)
			{
				vectorArray.Value.Arr[slot] = Vector4.zero;
				vectorArray.Value.Arr[num] = Vector4.zero;
			}
			movedInstanceIndex = m_SlotToInstance[slot];
		}
		InstanceCount--;
		m_PropertyDirty = true;
	}

	public void SetFloat(int slot, int propertyId, float value)
	{
		if (!m_FloatArrays.TryGetValue(propertyId, out var value2))
		{
			value2 = PoolClassBase<PropertyArray<float>>.Get();
			m_FloatArrays.set_Item(propertyId, value2);
		}
		if (float.IsNaN(value) || float.IsInfinity(value))
		{
			sLog.Error("SetFloat value {0} is NaN or Infinity: GroupId={1}, slot={2}, propertyId={3}", value, GroupId, slot, propertyId);
			value = 0f;
		}
		value2.Arr[slot] = value;
		m_PropertyDirty = true;
	}

	private Vector4 GetValidVector(int slot, int propertyId, in Vector4 value)
	{
		float x;
		if (float.IsNaN(value.x) || float.IsInfinity(value.x))
		{
			sLog.Error("SetVector value {0}.x is NaN or Infinity: GroupId={1}, slot={2}, propertyId={3}", value, GroupId, slot, propertyId);
			x = 0f;
		}
		else
		{
			x = value.x;
		}
		float y;
		if (float.IsNaN(value.y) || float.IsInfinity(value.y))
		{
			sLog.Error("SetVector value {0}.y is NaN or Infinity: GroupId={1}, slot={2}, propertyId={3}", value, GroupId, slot, propertyId);
			y = 0f;
		}
		else
		{
			y = value.y;
		}
		float z;
		if (float.IsNaN(value.z) || float.IsInfinity(value.z))
		{
			sLog.Error("SetVector value {0}.z is NaN or Infinity: GroupId={1}, slot={2}, propertyId={3}", value, GroupId, slot, propertyId);
			z = 0f;
		}
		else
		{
			z = value.z;
		}
		float w;
		if (float.IsNaN(value.w) || float.IsInfinity(value.w))
		{
			sLog.Error("SetVector value {0}.w is NaN or Infinity: GroupId={1}, slot={2}, propertyId={3}", value, GroupId, slot, propertyId);
			w = 0f;
		}
		else
		{
			w = value.w;
		}
		return new Vector4(x, y, z, w);
	}

	public void SetVector(int slot, int propertyId, in Vector4 value)
	{
		if (!m_VectorArrays.TryGetValue(propertyId, out var value2))
		{
			value2 = PoolClassBase<PropertyArray<Vector4>>.Get();
			m_VectorArrays.set_Item(propertyId, value2);
		}
		value2.Arr[slot] = GetValidVector(slot, propertyId, in value);
		m_PropertyDirty = true;
	}

	public void SetTransform(int slot, in Matrix4x4 matrix)
	{
		m_Matrices[slot] = matrix;
		m_PropertyDirty = true;
	}

	public void Draw(IDrawBackend backend)
	{
		if (InstanceCount == 0)
		{
			sLog.Debug("Draw(), Group {0} InstanceCount is 0, skip", GroupId);
			return;
		}
		if (m_Archetype == null)
		{
			sLog.Debug("Draw(), Group {0} Archetype is null, skip", GroupId);
			return;
		}
		int lodLevel = Key.LodLevel;
		int rendererIndex = Key.RendererIndex;
		if (!m_Archetype.IsLodReady(lodLevel))
		{
			sLog.Debug("Draw(), Group {0} Lod {1} is not ready, skip", GroupId, lodLevel);
			return;
		}
		LodRendererInfo[] array = m_Archetype.LodRenderers[lodLevel];
		if (array == null || rendererIndex >= array.Length)
		{
			sLog.Debug("Draw(), Group {0} Renderer {1} is not ready, skip", GroupId, rendererIndex);
			return;
		}
		Mesh mesh = array[rendererIndex].Mesh;
		if (mesh == null)
		{
			sLog.Warn("Draw(), Group {0} Mesh is not ready, skip", GroupId);
			return;
		}
		Material[] array2 = m_Archetype.MaterialCache.TryGet(in MatCacheKey);
		if (array2 == null || array2.Length == 0)
		{
			sLog.Warn("Draw(), Group {0} Materials is not ready, skip", GroupId);
			return;
		}
		if (m_PropertyDirty)
		{
			foreach (KeyValuePair<int, PropertyArray<float>> floatArray in m_FloatArrays)
			{
				m_PropertyBlock.SetFloatArray(floatArray.Key, floatArray.Value.Arr);
			}
			foreach (KeyValuePair<int, PropertyArray<Vector4>> vectorArray in m_VectorArrays)
			{
				m_PropertyBlock.SetVectorArray(vectorArray.Key, vectorArray.Value.Arr);
			}
			m_PropertyDirty = false;
		}
		SubmeshCount = mesh.subMeshCount;
		for (int i = 0; i < array2.Length; i++)
		{
			if (!(array2[i] == null))
			{
				int submeshIndex = i % SubmeshCount;
				backend.SubmitDrawGroup(mesh, submeshIndex, array2[i], m_Matrices, InstanceCount, m_PropertyBlock);
			}
		}
	}

	public float GetMemoryUsage()
	{
		if (m_Disposed)
		{
			throw new ObjectDisposedException("DrawGroup");
		}
		float num = 0f;
		num += 2044f;
		num += 32704f;
		foreach (KeyValuePair<int, PropertyArray<float>> floatArray in m_FloatArrays)
		{
			_ = floatArray;
			num += 2044f;
		}
		foreach (KeyValuePair<int, PropertyArray<Vector4>> vectorArray in m_VectorArrays)
		{
			_ = vectorArray;
			num += 8176f;
		}
		num += (float)(m_FloatArrays.Count * 32);
		num += (float)(m_VectorArrays.Count * 32);
		return num + 256f;
	}

	protected override void OnRelease()
	{
		if (m_Disposed)
		{
			throw new ObjectDisposedException("DrawGroup");
		}
		InstanceCount = 0;
		MarkedForClean = false;
		m_PropertyDirty = false;
		m_Archetype = null;
		m_PropertyBlock.Clear();
		foreach (KeyValuePair<int, PropertyArray<float>> floatArray in m_FloatArrays)
		{
			PoolClassBase<PropertyArray<float>>.Release(floatArray.Value);
		}
		m_FloatArrays.Clear();
		foreach (KeyValuePair<int, PropertyArray<Vector4>> vectorArray in m_VectorArrays)
		{
			PoolClassBase<PropertyArray<Vector4>>.Release(vectorArray.Value);
		}
		m_VectorArrays.Clear();
		Array.Clear(m_SlotToInstance, 0, m_SlotToInstance.Length);
		Array.Clear(m_Matrices, 0, m_Matrices.Length);
	}

	protected override void OnDestroy()
	{
		if (m_SlotToInstancePinned.IsAllocated)
		{
			m_SlotToInstancePinned.Free();
		}
		if (m_MatricesPinned.IsAllocated)
		{
			m_MatricesPinned.Free();
		}
		m_FloatArrays.Clear();
		m_VectorArrays.Clear();
		PoolClassBase<PropertyArray<float>>.Clear();
		PoolClassBase<PropertyArray<Vector4>>.Clear();
	}

	public void Dispose()
	{
		OnRelease();
		OnDestroy();
		m_Disposed = true;
	}
}
