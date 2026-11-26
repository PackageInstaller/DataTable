using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.RenderPipeline.PrefabBrush;

public class PrefabBrushRenderer
{
	private static readonly int InstancedUnits = Shader.PropertyToID("_InstancedUnits");

	private Mesh mesh;

	private Material[] materials;

	private Material[] originMaterials;

	private ShadowCastingMode shadowCastingMode;

	private ComputeBuffer buffer;

	private PatchGroup data;

	private static readonly ProfilerMarker UpdateMarker = new ProfilerMarker("PrefabBrush.Renderer.Update");

	private static readonly ProfilerMarker DirtyFlushMarker = new ProfilerMarker("PrefabBrush.Renderer.Update.FlushDirty");

	private static readonly ProfilerMarker RenderMarker = new ProfilerMarker("PrefabBrush.Renderer.Render");

	private static readonly ProfilerMarker CopyMaterialPropertiesMarker = new ProfilerMarker("PrefabBrush.Renderer.Render.CopyMaterialProperties");

	private static readonly ProfilerMarker BindBufferMarker = new ProfilerMarker("PrefabBrush.Renderer.Render.BindBuffer");

	private static readonly ProfilerMarker DrawMeshMarker = new ProfilerMarker("PrefabBrush.Renderer.Render.DrawMeshInstancedProcedural");

	private static readonly ProfilerMarker FlushLodInstancesMarker = new ProfilerMarker("PrefabBrush.Renderer.FlushLODInstances");

	private static readonly ProfilerMarker RecreateBufferMarker = new ProfilerMarker("PrefabBrush.Renderer.FlushLODInstances.RecreateBuffer");

	private static readonly ProfilerMarker SetDataMarker = new ProfilerMarker("PrefabBrush.Renderer.FlushLODInstances.SetData");

	private static readonly ProfilerMarker FlushMarker = new ProfilerMarker("PrefabBrush.Renderer.Flush");

	private static readonly ProfilerMarker FlushOffsetDataMarker = new ProfilerMarker("PrefabBrush.Renderer.Flush.CreateOffsetData");

	public PrefabBrushRenderer(Mesh mesh, Material[] materials, ShadowCastingMode shadowCastingMode, PatchGroup data)
	{
		this.data = data;
		Init(mesh, materials, shadowCastingMode);
		Flush();
	}

	public void Init(Mesh mesh, Material[] materials, ShadowCastingMode shadowCastingMode)
	{
		this.mesh = mesh;
		this.materials = new Material[materials.Length];
		originMaterials = materials;
		this.shadowCastingMode = shadowCastingMode;
		for (int i = 0; i < materials.Length; i++)
		{
			this.materials[i] = new Material(materials[i]);
			this.materials[i].EnableKeyword("_INSTANCE_INDIRECT");
			this.materials[i].EnableKeyword("_PREFAB_BRUSH");
		}
	}

	public void Dispose()
	{
		if (buffer != null)
		{
			buffer.Dispose();
			buffer = null;
		}
	}

	public void Update()
	{
		using (UpdateMarker.Auto())
		{
			if (data.dirty)
			{
				using (DirtyFlushMarker.Auto())
				{
					Flush();
				}
				data.dirty = false;
			}
			Render();
		}
	}

	public void Render()
	{
		using (RenderMarker.Auto())
		{
			if (buffer == null)
			{
				return;
			}
			Bounds bounds = new Bounds(Vector3.zero, Vector3.one * 24000f);
			for (int i = 0; i < materials.Length; i++)
			{
				if ((bool)mesh && (bool)materials[i])
				{
					using (CopyMaterialPropertiesMarker.Auto())
					{
						materials[i].CopyPropertiesFromMaterial(originMaterials[i]);
					}
					using (BindBufferMarker.Auto())
					{
						materials[i].SetBuffer(InstancedUnits, buffer);
						materials[i].EnableKeyword("_INSTANCE_INDIRECT");
						materials[i].EnableKeyword("_PREFAB_BRUSH");
					}
					using (DrawMeshMarker.Auto())
					{
						Graphics.DrawMeshInstancedProcedural(mesh, i, materials[i], bounds, buffer.count, null, shadowCastingMode);
					}
				}
			}
		}
	}

	public void SetOffset()
	{
	}

	public void ReleaseInstances()
	{
		if (buffer != null)
		{
			buffer.Dispose();
			buffer = null;
		}
	}

	public void FlushLODInstances(List<PatchObject> instances)
	{
		using (FlushLodInstancesMarker.Auto())
		{
			if (instances.Count == 0)
			{
				ReleaseInstances();
				return;
			}
			if (buffer == null || buffer.count != instances.Count)
			{
				using (RecreateBufferMarker.Auto())
				{
					if (buffer != null)
					{
						buffer.Dispose();
					}
					buffer = new ComputeBuffer(instances.Count, 44);
				}
			}
			using (SetDataMarker.Auto())
			{
				buffer.SetData(instances);
			}
		}
	}

	public void Flush()
	{
		using (FlushMarker.Auto())
		{
			if (buffer != null)
			{
				buffer.Dispose();
				buffer = null;
			}
			if (data.objects.Count == 0)
			{
				return;
			}
			if (data.usingOffset)
			{
				using (FlushOffsetDataMarker.Auto())
				{
					List<PatchObject> list = new List<PatchObject>();
					for (int i = 0; i < data.objects.Count; i++)
					{
						PatchObject item = PrefabBrushUtility.NewPatchObject(data.objects.get_Item(i).Position + data.offset, data.objects.get_Item(i).Scale, data.objects.get_Item(i).Rotation, data.objects.get_Item(i).TerrainNormal);
						list.Add(item);
					}
					buffer = new ComputeBuffer(data.objects.Count, 44);
					buffer.SetData(list);
					return;
				}
			}
			using (RecreateBufferMarker.Auto())
			{
				buffer = new ComputeBuffer(data.objects.Count, 44);
			}
			using (SetDataMarker.Auto())
			{
				buffer.SetData(data.objects);
			}
		}
	}
}
