using System;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Rendering.InstancedObjects;

public sealed class InstanceDefinitionRegistry
{
	private readonly struct Entry(int definitionId, Bounds localBounds, InstanceRenderPartData[] renderParts, InstanceObbColliderData[] obbs, InstanceSphereColliderData[] spheres, InstanceCutoutDefinitionData? cutout)
	{
		public readonly int DefinitionId = definitionId;

		public readonly Bounds LocalBounds = localBounds;

		public readonly InstanceRenderPartData[] RenderParts = renderParts;

		public readonly InstanceObbColliderData[] Obbs = obbs;

		public readonly InstanceSphereColliderData[] Spheres = spheres;

		public readonly InstanceCutoutDefinitionData? Cutout = cutout;
	}

	private readonly List<Entry> _entries = new List<Entry>();

	private readonly Dictionary<int, int> _definitionLookup = new Dictionary<int, int>();

	private readonly float _cutoutNormalRange;

	private readonly bool _hasCutoutNormalRange;

	public int Count => _entries.Count;

	internal float CutoutNormalRange => _cutoutNormalRange;

	internal bool HasCutoutNormalRange => _hasCutoutNormalRange;

	public InstanceDefinitionRegistry()
	{
	}

	public InstanceDefinitionRegistry(float cellSize)
	{
		if (float.IsNaN(cellSize) || float.IsInfinity(cellSize) || cellSize <= 0f)
		{
			throw new ArgumentOutOfRangeException("cellSize", "Cell size must be finite and greater than zero.");
		}
		_cutoutNormalRange = cellSize;
		_hasCutoutNormalRange = true;
	}

	private void Register(InstanceDefinitionId id, in InstanceDefinitionDesc definition)
	{
		if (_definitionLookup.ContainsKey(id.Value))
		{
			throw new ArgumentException($"Duplicate InstanceDefinitionId {id.Value}.", "id");
		}
		InstanceRenderPartData[] array = CloneOrEmpty(definition.RenderParts);
		InstanceObbColliderData[] array2 = CloneOrEmpty(definition.Obbs);
		InstanceSphereColliderData[] array3 = CloneOrEmpty(definition.Spheres);
		InstanceDefinitionData instanceDefinitionData = new InstanceDefinitionData
		{
			DefinitionId = id.Value,
			LocalBoundsCenter = definition.LocalBounds.center,
			LocalBoundsExtents = definition.LocalBounds.extents,
			RenderPartStart = 0,
			RenderPartCount = array.Length,
			ObbStart = 0,
			ObbCount = array2.Length,
			SphereStart = 0,
			SphereCount = array3.Length
		};
		InstanceDefinitionValidator.ValidateRuntimeData(new InstanceDefinitionData[1] { instanceDefinitionData }, array, array2, array3);
		int count = _entries.Count;
		_entries.Add(new Entry(id.Value, definition.LocalBounds, array, array2, array3, definition.Cutout));
		_definitionLookup.Add(id.Value, count);
	}

	public void RegisterPrefab(InstanceDefinitionId id, GameObject prefab)
	{
		InstanceDefinitionDesc definition = InstancePrefabDefinitionBuilder.Build(prefab);
		InstancedObjectCutoutData component = prefab.GetComponent<InstancedObjectCutoutData>();
		InstancedObjectCutoutData[] componentsInChildren = prefab.GetComponentsInChildren<InstancedObjectCutoutData>(includeInactive: true);
		if (componentsInChildren.Length > 1 || (componentsInChildren.Length == 1 && component == null))
		{
			throw new ArgumentException("Prefab '" + prefab.name + "' 的 InstancedObjectCutoutData 必须且只能位于 Prefab 根节点。", "prefab");
		}
		if (component != null)
		{
			InstanceCutoutDefinitionData cutout = CreateCutoutDefinition(id, prefab, component);
			if (_hasCutoutNormalRange)
			{
				cutout.HalfDepth = _cutoutNormalRange;
				cutout.UsesWorldSpaceNormalRange = true;
			}
			ValidateCutoutDefinition(in cutout, prefab);
			definition.Cutout = cutout;
		}
		Register(id, in definition);
	}

	internal static InstanceDefinitionSnapshot CreatePrefabSnapshot(InstanceDefinitionId id, GameObject prefab, float cutoutNormalRange, bool hasCutoutNormalRange)
	{
		InstanceDefinitionRegistry instanceDefinitionRegistry = (hasCutoutNormalRange ? new InstanceDefinitionRegistry(cutoutNormalRange) : new InstanceDefinitionRegistry());
		instanceDefinitionRegistry.RegisterPrefab(id, prefab);
		return instanceDefinitionRegistry.CreateSnapshot();
	}

	internal InstanceDefinitionSnapshot CreateSnapshot()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < _entries.Count; i++)
		{
			Entry entry = _entries.get_Item(i);
			checked
			{
				num += entry.RenderParts.Length;
				num2 += entry.Obbs.Length;
				num3 += entry.Spheres.Length;
			}
			if (entry.Cutout.HasValue)
			{
				num4++;
			}
		}
		InstanceDefinitionData[] array = new InstanceDefinitionData[_entries.Count];
		InstanceRenderPartData[] array2 = new InstanceRenderPartData[num];
		InstanceObbColliderData[] array3 = new InstanceObbColliderData[num2];
		InstanceSphereColliderData[] array4 = new InstanceSphereColliderData[num3];
		InstanceCutoutDefinitionData[] array5 = new InstanceCutoutDefinitionData[num4];
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		for (int j = 0; j < _entries.Count; j++)
		{
			Entry entry2 = _entries.get_Item(j);
			array[j] = new InstanceDefinitionData
			{
				DefinitionId = entry2.DefinitionId,
				LocalBoundsCenter = entry2.LocalBounds.center,
				LocalBoundsExtents = entry2.LocalBounds.extents,
				RenderPartStart = num5,
				RenderPartCount = entry2.RenderParts.Length,
				ObbStart = num6,
				ObbCount = entry2.Obbs.Length,
				SphereStart = num7,
				SphereCount = entry2.Spheres.Length
			};
			Array.Copy(entry2.RenderParts, 0, array2, num5, entry2.RenderParts.Length);
			Array.Copy(entry2.Obbs, 0, array3, num6, entry2.Obbs.Length);
			Array.Copy(entry2.Spheres, 0, array4, num7, entry2.Spheres.Length);
			num5 += entry2.RenderParts.Length;
			num6 += entry2.Obbs.Length;
			num7 += entry2.Spheres.Length;
			if (entry2.Cutout.HasValue)
			{
				array5[num8++] = entry2.Cutout.Value;
			}
		}
		return new InstanceDefinitionSnapshot(array, array2, array3, array4, array5);
	}

	private static InstanceCutoutDefinitionData CreateCutoutDefinition(InstanceDefinitionId id, GameObject prefab, InstancedObjectCutoutData source)
	{
		if (!source.IsBaked)
		{
			throw new ArgumentException("Prefab '" + prefab.name + "' 的门洞数据尚未烘焙。", "prefab");
		}
		return new InstanceCutoutDefinitionData
		{
			DefinitionId = id.Value,
			Mask = source.Mask,
			LocalCenter = source.LocalCenter,
			LocalAxisX = source.LocalAxisX,
			LocalAxisY = source.LocalAxisY,
			LocalNormal = source.LocalNormal,
			Size = source.Size,
			HalfDepth = source.HalfDepth,
			MaskThreshold = source.MaskThreshold
		};
	}

	private static void ValidateCutoutDefinition(in InstanceCutoutDefinitionData cutout, GameObject prefab)
	{
		if (cutout.Mask == null)
		{
			throw new ArgumentException("Prefab '" + prefab.name + "' 的门洞 Mask 为空。", "prefab");
		}
		if (cutout.Mask.width != 256 || cutout.Mask.height != 256)
		{
			throw new ArgumentException("Prefab '" + prefab.name + "' 的门洞 Mask 必须为 256x256。", "prefab");
		}
		if (cutout.Mask.format != TextureFormat.R8)
		{
			throw new ArgumentException("Prefab '" + prefab.name + "' 的门洞 Mask 必须为 R8。", "prefab");
		}
		if (!IsFinite(cutout.LocalCenter) || !IsFinite(cutout.LocalAxisX) || !IsFinite(cutout.LocalAxisY) || !IsFinite(cutout.LocalNormal) || !IsFinite(cutout.Size.x) || !IsFinite(cutout.Size.y) || !IsFinite(cutout.HalfDepth) || !IsFinite(cutout.MaskThreshold))
		{
			throw new ArgumentException("Prefab '" + prefab.name + "' 的门洞数据包含非有限值。", "prefab");
		}
		if (cutout.Size.x <= 0f || cutout.Size.y <= 0f || cutout.HalfDepth <= 0f)
		{
			throw new ArgumentException("Prefab '" + prefab.name + "' 的门洞宽高和深度必须大于零。", "prefab");
		}
		if (cutout.MaskThreshold < 0f || cutout.MaskThreshold > 1f)
		{
			throw new ArgumentException("Prefab '" + prefab.name + "' 的门洞阈值必须位于 [0, 1]。", "prefab");
		}
		float magnitude = cutout.LocalAxisX.magnitude;
		float magnitude2 = cutout.LocalAxisY.magnitude;
		float magnitude3 = cutout.LocalNormal.magnitude;
		if (Mathf.Abs(magnitude - 1f) > 0.001f || Mathf.Abs(magnitude2 - 1f) > 0.001f || Mathf.Abs(magnitude3 - 1f) > 0.001f || Mathf.Abs(Vector3.Dot(cutout.LocalAxisX, cutout.LocalAxisY)) > 0.001f || Mathf.Abs(Vector3.Dot(cutout.LocalAxisX, cutout.LocalNormal)) > 0.001f || Mathf.Abs(Vector3.Dot(cutout.LocalAxisY, cutout.LocalNormal)) > 0.001f || Vector3.Dot(Vector3.Cross(cutout.LocalAxisX, cutout.LocalAxisY), cutout.LocalNormal) < 0.999f)
		{
			throw new ArgumentException("Prefab '" + prefab.name + "' 的门洞局部坐标轴必须为右手正交单位基。", "prefab");
		}
	}

	private static bool IsFinite(Vector3 value)
	{
		if (IsFinite(value.x) && IsFinite(value.y))
		{
			return IsFinite(value.z);
		}
		return false;
	}

	private static bool IsFinite(float value)
	{
		if (!float.IsNaN(value))
		{
			return !float.IsInfinity(value);
		}
		return false;
	}

	private static T[] CloneOrEmpty<T>(T[] values)
	{
		if (values != null && values.Length != 0)
		{
			return (T[])values.Clone();
		}
		return Array.Empty<T>();
	}
}
