using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace VirtualTexture;

public class VTIndirectionSystem : IDisposable
{
	private const int MAX_RENDER_BATCH = 1024;

	private const int MAX_GPU_PAGE_UPDATES = 4096;

	private const string profilerTag = "[VT] Indirection.Update";

	private static readonly int s_VirtualTextureUVTransform = Shader.PropertyToID("_VirtualTextureUVTransform");

	private static readonly int s_PageUpdateDataID = Shader.PropertyToID("_PageUpdateData");

	private static readonly int s_PageCountID = Shader.PropertyToID("_PageCount");

	private static readonly int s_DataOffsetID = Shader.PropertyToID("_DataOffset");

	private static readonly int s_IndirectionSizeID = Shader.PropertyToID("_IndirectionSize");

	private static readonly int s_CurrentMipID = Shader.PropertyToID("_CurrentMip");

	private static readonly int s_IndirectionRTID = Shader.PropertyToID("_IndirectionRT");

	private static readonly int s_MipSizeID = Shader.PropertyToID("_MipSize");

	private VTConfigs _configs;

	private VTData _data;

	private NativeArray<int> _flatBucketData;

	private NativeArray<int> _flatBucketCounts;

	private NativeArray<int> _nonEmptyBucketKeys;

	private NativeArray<int> _nonEmptyBucketCount;

	private int _bucketCapacity;

	private NativeQueue<IndirectUpdateEntry> _pendingUpdates;

	private int _maxMip;

	private int[] _bucketTraversalOrder;

	private Matrix4x4[] _renderPageTBS;

	private Vector4[] _renderPageData;

	private Material _renderPageMat;

	private MaterialPropertyBlock _block;

	private JobHandle _lastJobHandle;

	private NativeArray<int> _tempPageIndices;

	private NativeArray<float4> _tempRenderPageData;

	private NativeArray<float4> _tempRenderPageTBS;

	private ComputeShader _indirectionUpdateShader;

	private int _updateKernelIndex;

	private ComputeBuffer _pageUpdateBuffer;

	private bool _useComputeShader;

	private NativeArray<IndirectPageUpdateGPU> _gpuUpdateData;

	private NativeArray<int> _gpuUpdateCount;

	private NativeArray<int> _mipPageCounts;

	private NativeArray<int> _mipStartOffsets;

	private NativeArray<DrawMeshRenderData> _drawMeshRenderData;

	private NativeArray<MipRenderRange> _mipRenderRanges;

	private NativeArray<int> _drawMeshOutputCount;

	public VTIndirectionSystem(VTConfigs configs, VTData data)
	{
		_configs = configs;
		_data = data;
		_maxMip = configs.MaxMip + 1;
		_bucketCapacity = Mathf.Max(256, 1 << Mathf.Max(0, (_maxMip - 1) * 2));
		int num = _maxMip * _maxMip;
		int length = num * _bucketCapacity;
		_flatBucketData = new NativeArray<int>(length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		_flatBucketCounts = new NativeArray<int>(num, Allocator.Persistent);
		_nonEmptyBucketKeys = new NativeArray<int>(num, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		_nonEmptyBucketCount = new NativeArray<int>(1, Allocator.Persistent);
		_pendingUpdates = new NativeQueue<IndirectUpdateEntry>(Allocator.Persistent);
		InitBucketTraversalOrder();
		int length2 = 4096;
		_tempPageIndices = new NativeArray<int>(length2, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		_tempRenderPageData = new NativeArray<float4>(length2, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		_tempRenderPageTBS = new NativeArray<float4>(length2, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		InitComputeShader(configs);
		InitDrawMeshJobData();
		InitMat(configs.RenderPageShader);
	}

	private void InitDrawMeshJobData()
	{
		_drawMeshRenderData = new NativeArray<DrawMeshRenderData>(4096, Allocator.Persistent);
		_mipRenderRanges = new NativeArray<MipRenderRange>(_maxMip, Allocator.Persistent);
		_drawMeshOutputCount = new NativeArray<int>(1, Allocator.Persistent);
	}

	private void InitComputeShader(VTConfigs configs)
	{
		_indirectionUpdateShader = configs.IndirectionUpdateShader;
		_useComputeShader = configs.UseComputeShader && _indirectionUpdateShader != null;
		if (_useComputeShader)
		{
			_updateKernelIndex = _indirectionUpdateShader.FindKernel("UpdateIndirection");
			int stride = Marshal.SizeOf<IndirectPageUpdateGPU>();
			_pageUpdateBuffer = new ComputeBuffer(4096, stride);
			_gpuUpdateData = new NativeArray<IndirectPageUpdateGPU>(4096, Allocator.Persistent);
			_gpuUpdateCount = new NativeArray<int>(1, Allocator.Persistent);
			int length = _maxMip * _maxMip;
			_mipPageCounts = new NativeArray<int>(length, Allocator.Persistent);
			_mipStartOffsets = new NativeArray<int>(length, Allocator.Persistent);
		}
	}

	private void InitMat(Shader shader)
	{
		_renderPageMat = new Material(shader);
		_renderPageMat.enableInstancing = true;
		_block = new MaterialPropertyBlock();
		ClearIT();
	}

	private void InitBucketTraversalOrder()
	{
		int num = _maxMip * _maxMip;
		_bucketTraversalOrder = new int[num];
		int num2 = 0;
		for (int i = 0; i < _maxMip; i++)
		{
			for (int num3 = _maxMip - 1; num3 >= 0; num3--)
			{
				int num4 = i * _maxMip + num3;
				_bucketTraversalOrder[num2++] = num4;
			}
		}
	}

	private void ClearIT()
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get();
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		Vector4[] values = new Vector4[1] { Vector4.one };
		materialPropertyBlock.SetVectorArray(s_VirtualTextureUVTransform, values);
		Matrix4x4[] matrices = new Matrix4x4[1] { Matrix4x4.identity };
		commandBuffer.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		RenderTexture indirectionRT = _data.IndirectionData.IndirectionRT;
		for (int i = 0; i < indirectionRT.mipmapCount; i++)
		{
			commandBuffer.SetRenderTarget(indirectionRT, i);
			commandBuffer.ClearRenderTarget(clearDepth: false, clearColor: true, Color.white);
			commandBuffer.DrawMeshInstanced(VTUtils.fullscreenMesh, 0, _renderPageMat, 0, matrices, 1, materialPropertyBlock);
		}
		Graphics.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	public bool BindFinalizer(VTTextureObject texObj)
	{
		VTIndirectionData indirectionData = _data.IndirectionData;
		Mipmap[] mips = indirectionData.Mips;
		PageTableAllocator allocator = indirectionData.Allocator;
		uint num = uint.MaxValue;
		num = allocator?.Alloc(texObj.PageX, texObj.PageY) ?? texObj.Offsets[0];
		if (num == uint.MaxValue)
		{
			return false;
		}
		for (int i = 0; i < mips.Length && i <= texObj.MaxMip; i++)
		{
			texObj.Offsets[i] = MortonCode.GetMipAddress(num, i);
			texObj.Configs.MaxValidOffsetIndex = i;
			BindMipmapFinalizer(mips[i], texObj, texObj.Offsets[i]);
		}
		return true;
	}

	private void BindMipmapFinalizer(Mipmap mipmap, VTTextureObject texObj, uint offset)
	{
		bool value = texObj.MaxMip == mipmap.mipLevel;
		int num = texObj.PageX >> (int)mipmap.mipLevel;
		int num2 = texObj.PageY >> (int)mipmap.mipLevel;
		int num3 = num * num2;
		int texObjIndex = _data.AddTexObj(texObj);
		NativeArray<VTPageData> pageDataArray = _data.GetPageDataArray();
		_data.GetTileDataArray();
		for (int i = 0; i < num3; i++)
		{
			int num4 = i + (int)offset;
			int num5 = mipmap.pageDataOffset + num4;
			MortonCode.Decode((uint)i, out var x, out var y);
			if (pageDataArray.get_Item(num5).tileIndex >= 0)
			{
				UnbindPageTile(num5, resetLoadFlag: true);
			}
			_data.SetPageTexObjInfo(num5, texObjIndex, (int)x, (int)y);
			_data.SetPageAlwaysInCache(num5, value);
			_data.SetPageLoadFlag(num5, LoadFlag.FLAG_NONE);
		}
	}

	public void UnbindFinalizer(VTTextureObject texObj)
	{
		VTIndirectionData indirectionData = _data.IndirectionData;
		Mipmap[] mips = indirectionData.Mips;
		indirectionData.Allocator?.Free(texObj.Offsets[0]);
		for (int i = 0; i <= texObj.MaxValidOffsetIndex; i++)
		{
			uint offset = texObj.Offsets[i];
			UnbindMipmapFinalizer(mips[i], texObj, offset);
		}
	}

	private void UnbindMipmapFinalizer(Mipmap mipmap, VTTextureObject texObj, uint offset)
	{
		int num = texObj.PageX >> (int)mipmap.mipLevel;
		int num2 = texObj.PageY >> (int)mipmap.mipLevel;
		int num3 = num * num2;
		_data.GetTileDataArray();
		int texObjIndex = texObj.TexObjIndex;
		_data.RemoveTexObj(texObjIndex);
		for (int i = 0; i < num3; i++)
		{
			int num4 = i + (int)offset;
			int num5 = mipmap.pageDataOffset + num4;
			VTPageData pageData = _data.GetPageData(num5);
			int tileIndex = pageData.tileIndex;
			VTTextureObject texObj2 = _data.GetTexObj(pageData.texObjIndex);
			if (texObj2 != null && texObj2.Finalizer != null)
			{
				texObj2.Finalizer.Cancel(num5);
			}
			UnbindPageTile(num5, resetLoadFlag: true);
			_data.SetPageTexObjInfo(num5, -1, int.MaxValue, int.MaxValue);
			_data.SetPageLoadFlag(num5, LoadFlag.FLAG_IGNORE);
			if (tileIndex >= 0)
			{
				_data.PhysicalTable?.MoveToFront(tileIndex);
			}
		}
	}

	private void UnbindPageTile(int pageIndex, bool resetLoadFlag)
	{
		VTPageData pageData = _data.GetPageData(pageIndex);
		int tileIndex = pageData.tileIndex;
		if (tileIndex >= 0)
		{
			TileData data = _data.GetTileDataArray().get_Item(tileIndex);
			data.cachePageIndex = -1;
			_data.SetTileData(tileIndex, data);
			pageData.tileIndex = -1;
			if (resetLoadFlag)
			{
				pageData.loadFlag = LoadFlag.FLAG_NONE;
			}
			pageData.cachedMip = -1f;
			_data.SetPageData(pageIndex, pageData);
		}
	}

	public int GetPageIndex(int x, int y, int mip)
	{
		return _data.IndirectionData.GetPageIndex(x, y, mip);
	}

	public int FindValidParent(int childPageIndex)
	{
		return _data.IndirectionData.FindValidParent(childPageIndex, _data.GetPageDataArray());
	}

	public NativeQueue<IndirectUpdateEntry>.ParallelWriter GetPendingUpdatesWriter()
	{
		return _pendingUpdates.AsParallelWriter();
	}

	public NativeQueue<IndirectUpdateEntry> GetPendingUpdates()
	{
		return _pendingUpdates;
	}

	public JobHandle ProcessPendingUpdatesJobified(JobHandle dependency = default(JobHandle))
	{
		ProcessPendingUpdatesJob jobData = new ProcessPendingUpdatesJob
		{
			PendingUpdates = _pendingUpdates,
			PageData = _data.GetPageDataArray(),
			BucketCounts = _flatBucketCounts,
			BucketData = _flatBucketData,
			NonEmptyBucketKeys = _nonEmptyBucketKeys,
			NonEmptyBucketCount = _nonEmptyBucketCount,
			MaxMip = _maxMip,
			BucketCapacity = _bucketCapacity
		};
		_lastJobHandle = jobData.Schedule(dependency);
		return _lastJobHandle;
	}

	public void ProcessPendingUpdates()
	{
		IndirectUpdateEntry item;
		while (_pendingUpdates.TryDequeue(out item))
		{
			VTPageData pageData = _data.GetPageData(item.PageIndex);
			uint num = (uint)(1 << item.TargetMip);
			if ((pageData.mipMask & num) == 0)
			{
				pageData.mipMask |= num;
				_data.SetPageData(item.PageIndex, pageData);
				AddToBucket(item.PageIndex, item.PageMip, item.TargetMip);
			}
		}
	}

	private void AddToBucket(int pageIndex, int pageMip, int targetMip)
	{
		if (targetMip < 0 || targetMip >= _maxMip || pageMip < 0 || pageMip >= _maxMip)
		{
			return;
		}
		int num = targetMip * _maxMip + pageMip;
		int num2 = num * _bucketCapacity;
		int num3 = _flatBucketCounts.get_Item(num);
		if (num3 >= _bucketCapacity)
		{
			return;
		}
		_flatBucketData.set_Item(num2 + num3, pageIndex);
		_flatBucketCounts.set_Item(num, num3 + 1);
		if (num3 == 0)
		{
			int num4 = _nonEmptyBucketCount.get_Item(0);
			if (num4 < _nonEmptyBucketKeys.Length)
			{
				_nonEmptyBucketKeys.set_Item(num4, num);
				_nonEmptyBucketCount.set_Item(0, num4 + 1);
			}
		}
	}

	public void AddIndirectUpdatePage(int pageIndex, int targetMip)
	{
		VTPageData pageData = _data.GetPageData(pageIndex);
		uint num = (uint)(1 << targetMip);
		if ((pageData.mipMask & num) == 0)
		{
			pageData.mipMask |= num;
			_data.SetPageData(pageIndex, pageData);
			int mip = pageData.mip;
			AddToBucket(pageIndex, mip, targetMip);
		}
	}

	public void AddIndirectUpdatePageByMorton(int pageMip, int mortonID, int targetMip)
	{
		uint num = (uint)(1 << targetMip);
		VTPageData pageDataByMorton = _data.GetPageDataByMorton(pageMip, mortonID);
		if ((pageDataByMorton.mipMask & num) == 0)
		{
			pageDataByMorton.mipMask |= num;
			_data.SetPageDataByMorton(pageMip, mortonID, pageDataByMorton);
			AddToBucket(pageDataByMorton.index, pageMip, targetMip);
		}
	}

	public CommandBuffer UpdateIndirectTexture(CommandBuffer cmd, bool executeImmediately = true)
	{
		_lastJobHandle.Complete();
		int num = _nonEmptyBucketCount.get_Item(0);
		if (num == 0)
		{
			return null;
		}
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			int index = _nonEmptyBucketKeys.get_Item(i);
			num2 += _flatBucketCounts.get_Item(index);
		}
		if (num2 == 0)
		{
			ClearBuckets();
			return null;
		}
		if (_useComputeShader)
		{
			return UpdateIndirectTextureWithComputeShader(cmd, num2, executeImmediately);
		}
		return UpdateIndirectTextureWithDrawMesh(cmd, executeImmediately);
	}

	private CommandBuffer UpdateIndirectTextureWithComputeShader(CommandBuffer cmd, int totalPageCount, bool executeImmediately)
	{
		new PrepareIndirectUpdateJob
		{
			BucketData = _flatBucketData,
			BucketCounts = _flatBucketCounts,
			MaxMip = _maxMip,
			BucketCapacity = _bucketCapacity,
			TileData = _data.GetTileDataArray(),
			PageData = _data.GetPageDataArray(),
			OutputData = _gpuUpdateData,
			OutputCount = _gpuUpdateCount,
			MipPageCounts = _mipPageCounts,
			MipStartOffsets = _mipStartOffsets
		}.Schedule().Complete();
		int num = _gpuUpdateCount.get_Item(0);
		if (num == 0)
		{
			ClearBuckets();
			return null;
		}
		_pageUpdateBuffer.SetData(_gpuUpdateData, 0, 0, num);
		if (cmd == null)
		{
			cmd = CommandBufferPool.Get();
		}
		cmd.BeginSample("[VT] Indirection.Update");
		RenderTexture indirectionRT = _data.IndirectionData.IndirectionRT;
		cmd.SetComputeBufferParam(_indirectionUpdateShader, _updateKernelIndex, s_PageUpdateDataID, _pageUpdateBuffer);
		cmd.SetComputeIntParam(_indirectionUpdateShader, s_IndirectionSizeID, _configs.IndirectionSize);
		for (int i = 0; i < _maxMip && i <= 0; i++)
		{
			cmd.SetComputeTextureParam(rt: new RenderTargetIdentifier(indirectionRT, i), computeShader: _indirectionUpdateShader, kernelIndex: _updateKernelIndex, nameID: s_IndirectionRTID);
			cmd.SetComputeIntParam(_indirectionUpdateShader, s_CurrentMipID, i);
			for (int num2 = _maxMip - 1; num2 >= 0; num2--)
			{
				int index = i * _maxMip + num2;
				int num3 = _mipPageCounts.get_Item(index);
				if (num3 != 0)
				{
					int val = _mipStartOffsets.get_Item(index);
					cmd.SetComputeIntParam(_indirectionUpdateShader, s_PageCountID, num3);
					cmd.SetComputeIntParam(_indirectionUpdateShader, s_DataOffsetID, val);
					int val2 = _configs.IndirectionSize >> i;
					cmd.SetComputeIntParam(_indirectionUpdateShader, s_MipSizeID, val2);
					int threadGroupsX = (num3 + 63) / 64;
					cmd.DispatchCompute(_indirectionUpdateShader, _updateKernelIndex, threadGroupsX, 1, 1);
				}
			}
		}
		cmd.EndSample("[VT] Indirection.Update");
		ClearBuckets();
		if (executeImmediately)
		{
			Graphics.ExecuteCommandBuffer(cmd);
			cmd.Clear();
			return null;
		}
		CommandBuffer result = cmd;
		cmd = null;
		return result;
	}

	private CommandBuffer UpdateIndirectTextureWithDrawMesh(CommandBuffer cmd, bool executeImmediately)
	{
		new PrepareDrawMeshUpdateJob
		{
			BucketData = _flatBucketData,
			BucketCounts = _flatBucketCounts,
			MaxMip = _maxMip,
			BucketCapacity = _bucketCapacity,
			TileData = _data.GetTileDataArray(),
			PageData = _data.GetPageDataArray(),
			RenderData = _drawMeshRenderData,
			MipRenderRanges = _mipRenderRanges,
			OutputCount = _drawMeshOutputCount
		}.Schedule().Complete();
		if (_drawMeshOutputCount.get_Item(0) == 0)
		{
			ClearBuckets();
			return null;
		}
		if (_block == null)
		{
			_block = new MaterialPropertyBlock();
		}
		if (cmd == null)
		{
			cmd = CommandBufferPool.Get();
		}
		cmd.BeginSample("[VT] Indirection.Update");
		cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		if (_renderPageTBS == null)
		{
			_renderPageTBS = new Matrix4x4[1024];
			_renderPageData = new Vector4[1024];
			for (int i = 0; i < 1024; i++)
			{
				_renderPageTBS[i] = Matrix4x4.identity;
			}
		}
		int num = 0;
		RenderTexture indirectionRT = _data.IndirectionData.IndirectionRT;
		Mipmap[] mips = _data.IndirectionData.Mips;
		for (int j = 0; j < _maxMip; j++)
		{
			MipRenderRange mipRenderRange = _mipRenderRanges.get_Item(j);
			if (mipRenderRange.count == 0)
			{
				continue;
			}
			Mipmap mipmap = mips[j];
			cmd.SetRenderTarget(indirectionRT, mipmap.mipLevel);
			int num2;
			for (int k = 0; k < mipRenderRange.count; k += num2)
			{
				num2 = Mathf.Min(1024, mipRenderRange.count - k);
				int num3 = mipRenderRange.startIndex + k;
				for (int l = 0; l < num2; l++)
				{
					DrawMeshRenderData drawMeshRenderData = _drawMeshRenderData.get_Item(num3 + l);
					_renderPageData[l] = new Vector4(drawMeshRenderData.physX, drawMeshRenderData.physY, drawMeshRenderData.physMip, drawMeshRenderData.physDepth);
					_renderPageTBS[l].m03 = drawMeshRenderData.ndcPosX;
					_renderPageTBS[l].m13 = drawMeshRenderData.ndcPosY;
					_renderPageTBS[l].m00 = drawMeshRenderData.scaleX;
					_renderPageTBS[l].m11 = drawMeshRenderData.scaleY;
				}
				_block.SetVectorArray(s_VirtualTextureUVTransform, _renderPageData);
				cmd.DrawMeshInstanced(VTUtils.fullscreenMesh, 0, _renderPageMat, 0, _renderPageTBS, num2, _block);
				num++;
			}
		}
		cmd.EndSample("[VT] Indirection.Update");
		ClearBuckets();
		if (executeImmediately)
		{
			Graphics.ExecuteCommandBuffer(cmd);
			cmd.Clear();
			return null;
		}
		CommandBuffer result = cmd;
		cmd = null;
		return result;
	}

	private void ClearBuckets()
	{
		int num = _nonEmptyBucketCount.get_Item(0);
		for (int i = 0; i < num; i++)
		{
			int index = _nonEmptyBucketKeys.get_Item(i);
			_flatBucketCounts.set_Item(index, 0);
		}
		_nonEmptyBucketCount.set_Item(0, 0);
	}

	public void AfterExecute()
	{
	}

	public void Dispose()
	{
		_lastJobHandle.Complete();
		_configs = null;
		_data = null;
		_renderPageTBS = null;
		_renderPageData = null;
		if (_renderPageMat != null)
		{
			UnityEngine.Object.DestroyImmediate(_renderPageMat);
			_renderPageMat = null;
		}
		_block = null;
		_bucketTraversalOrder = null;
		if (_flatBucketData.IsCreated)
		{
			_flatBucketData.Dispose();
		}
		if (_flatBucketCounts.IsCreated)
		{
			_flatBucketCounts.Dispose();
		}
		if (_nonEmptyBucketKeys.IsCreated)
		{
			_nonEmptyBucketKeys.Dispose();
		}
		if (_nonEmptyBucketCount.IsCreated)
		{
			_nonEmptyBucketCount.Dispose();
		}
		if (_pendingUpdates.IsCreated)
		{
			_pendingUpdates.Dispose();
		}
		if (_tempPageIndices.IsCreated)
		{
			_tempPageIndices.Dispose();
		}
		if (_tempRenderPageData.IsCreated)
		{
			_tempRenderPageData.Dispose();
		}
		if (_tempRenderPageTBS.IsCreated)
		{
			_tempRenderPageTBS.Dispose();
		}
		if (_pageUpdateBuffer != null)
		{
			_pageUpdateBuffer.Release();
			_pageUpdateBuffer = null;
		}
		if (_gpuUpdateData.IsCreated)
		{
			_gpuUpdateData.Dispose();
		}
		if (_gpuUpdateCount.IsCreated)
		{
			_gpuUpdateCount.Dispose();
		}
		if (_mipPageCounts.IsCreated)
		{
			_mipPageCounts.Dispose();
		}
		if (_mipStartOffsets.IsCreated)
		{
			_mipStartOffsets.Dispose();
		}
		if (_drawMeshRenderData.IsCreated)
		{
			_drawMeshRenderData.Dispose();
		}
		if (_mipRenderRanges.IsCreated)
		{
			_mipRenderRanges.Dispose();
		}
		if (_drawMeshOutputCount.IsCreated)
		{
			_drawMeshOutputCount.Dispose();
		}
	}
}
