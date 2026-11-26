using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using Runtime.Geometry;
using Runtime.Tools;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

namespace Rendering.Debugging;

public class FoliageBatchPreviewPass : ScriptableRenderPass
{
	private class BatchPreviewInstance : IObjectPool
	{
		public Matrix4x4[] matrices = new Matrix4x4[1023];

		private Material instanceMaterial;

		public int validCount { get; private set; }

		public FFoliagePreviewConfig config { get; private set; }

		public Material RenderMaterial
		{
			get
			{
				if (!(instanceMaterial == null))
				{
					return instanceMaterial;
				}
				return config.material;
			}
		}

		public void OnPoolCreate()
		{
		}

		public void OnPoolInitialize()
		{
		}

		public BatchPreviewInstance Initialize(FFoliagePreviewConfig _config)
		{
			config = _config;
			validCount = config.count;
			if (!_config.material.enableInstancing)
			{
				instanceMaterial = new Material(_config.material)
				{
					enableInstancing = true,
					hideFlags = HideFlags.HideAndDontSave
				};
			}
			for (int i = 0; i < config.count; i++)
			{
				GDiskOriented sampleDisk = config.sampleDisk;
				float2 value = ULowDiscrepancySequences.Hammersley2D((uint)i, (uint)config.count);
				float y = (ULowDiscrepancySequences.Halton((uint)i, 1u) * 2f - 1f) * config.yawRandom * (MathF.PI * 2f);
				quaternion quaternion2 = quaternion.Euler(0f, y, 0f);
				float num = 1f + (ULowDiscrepancySequences.Halton((uint)i, 2u) * 2f - 1f) * config.scaleRandom;
				Vector3 s = Vector3.one * num;
				matrices[i] = Matrix4x4.TRS(sampleDisk.GetPoint(value.to3xz()), quaternion2, s);
			}
			return this;
		}

		public void OnPoolRecycle()
		{
			if (!(instanceMaterial == null))
			{
				UnityEngine.Object.DestroyImmediate(instanceMaterial);
				instanceMaterial = null;
			}
		}
	}

	private List<BatchPreviewInstance> m_Instances = new List<BatchPreviewInstance>();

	public FoliageBatchPreviewPass Setup(FFoliagePreviewConfig[] _previews)
	{
		m_Instances.Traversal(Runtime.Tools.ObjectPool<BatchPreviewInstance>.Recycle);
		m_Instances.Clear();
		if (_previews == null)
		{
			return this;
		}
		for (int i = 0; i < _previews.Length; i++)
		{
			FFoliagePreviewConfig config = _previews[i];
			if (config.Valid)
			{
				BatchPreviewInstance item = Runtime.Tools.ObjectPool<BatchPreviewInstance>.Spawn().Initialize(config);
				m_Instances.Add(item);
			}
		}
		return this;
	}

	public override void Execute(ScriptableRenderContext _context, ref RenderingData _renderingData)
	{
		if (m_Instances.Count != 0)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get("FoliageBatchPreviewPass");
			for (int i = 0; i < m_Instances.Count; i++)
			{
				BatchPreviewInstance batchPreviewInstance = m_Instances.get_Item(i);
				FFoliagePreviewConfig config = batchPreviewInstance.config;
				int validCount = batchPreviewInstance.validCount;
				commandBuffer.DrawMeshInstanced(config.mesh, 0, batchPreviewInstance.RenderMaterial, 0, batchPreviewInstance.matrices, validCount);
			}
			_context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}
	}

	public void Cleanup()
	{
		m_Instances.Traversal(Runtime.Tools.ObjectPool<BatchPreviewInstance>.Recycle);
		m_Instances.Clear();
	}
}
