using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;
using VirtualTexture;

public class FeedbackRenderPass : ScriptableRenderPass
{
	private readonly Material _feedbackMaterial;

	private RenderTexture _feedbackRT;

	private readonly string _profilerTag;

	private RenderTargetIdentifier _rtIdentifier;

	private Vector4 _downSamplePrm;

	private Shader _downSampleShader;

	private Material _downSampleMaterial;

	private RenderTexture _downSampleRT;

	private RenderTargetIdentifier _downSampleIdentifier;

	private ShaderTagId _targetPassTag;

	private FilteringSettings _filteringSettings;

	private const int _feedbackNum = 5;

	private NativeArray<Color32>[] _feedbackArrs;

	private AsyncGPUReadbackRequest[] _requests;

	private bool[] _signs;

	private int _readbackIndex = -1;

	private int _waitingIndex = -1;

	private Dictionary<int, (uint4, int)> _dataMap;

	private NativeParallelHashSet<uint> _feedbackKeys;

	private NativeList<uint4> _feedbackPages;

	private NativeList<uint4> _pageBucketsNear;

	private NativeList<uint4> _pageBucketsMid;

	private NativeList<uint4> _pageBucketsFar;

	private NativeList<uint4> _pageBucketsFarthest;

	private int2 _cameraPageIndex;

	private VTConfigs _vtConfigs;

	private bool _useDistanceBucket = true;

	public FeedbackRenderPass(Material feedbackMaterial, Shader downSampleShader, string profilerTag = "VTFeedbackPass")
	{
		_feedbackMaterial = feedbackMaterial;
		_profilerTag = profilerTag;
		_targetPassTag = new ShaderTagId("VTFeedbackPass");
		_filteringSettings = new FilteringSettings(RenderQueueRange.all);
		_downSampleShader = downSampleShader;
		_downSampleMaterial = new Material(_downSampleShader)
		{
			hideFlags = HideFlags.DontSave
		};
	}

	public void SetVTConfigs(VTConfigs configs)
	{
		_vtConfigs = configs;
	}

	public void SetCameraPosition(float3 cameraWorldPos, Rect worldBounds, int indirectionSize, int pageNumPerSector = 1, float sectorSize = 1f)
	{
		float2 float5 = new float2((cameraWorldPos.x - worldBounds.xMin) / worldBounds.width, (cameraWorldPos.z - worldBounds.yMin) / worldBounds.height);
		int num = (int)(float5.x * (worldBounds.width / sectorSize));
		int num2 = (int)(float5.y * (worldBounds.height / sectorSize));
		int x = pageNumPerSector * num % indirectionSize;
		int y = pageNumPerSector * num2 % indirectionSize;
		_cameraPageIndex = new int2(x, y);
	}

	public void SetDistanceBucketEnabled(bool enabled)
	{
		_useDistanceBucket = enabled;
	}

	private void UpdateRT(ref RenderingData renderingData)
	{
		if (null == _feedbackRT)
		{
			RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor.msaaSamples = 1;
			cameraTargetDescriptor.autoGenerateMips = false;
			cameraTargetDescriptor.useMipMap = false;
			cameraTargetDescriptor.colorFormat = RenderTextureFormat.ARGB32;
			cameraTargetDescriptor.sRGB = false;
			_feedbackRT = new RenderTexture(cameraTargetDescriptor);
			_feedbackRT.Create();
			_rtIdentifier = new RenderTargetIdentifier(_feedbackRT);
			cameraTargetDescriptor.width >>= 2;
			cameraTargetDescriptor.height >>= 2;
			cameraTargetDescriptor.depthBufferBits = 0;
			_downSampleRT = new RenderTexture(cameraTargetDescriptor);
			_downSampleRT.Create();
			_downSampleIdentifier = new RenderTargetIdentifier(_downSampleRT);
			_downSamplePrm.Set(1f / (float)_feedbackRT.width, 1f / (float)_feedbackRT.height, 0.25f, 0.25f);
			int num = cameraTargetDescriptor.width * cameraTargetDescriptor.height;
			_feedbackArrs = new NativeArray<Color32>[5];
			_requests = new AsyncGPUReadbackRequest[5];
			_signs = new bool[5];
			for (int i = 0; i < 5; i++)
			{
				_feedbackArrs[i] = new NativeArray<Color32>(num, Allocator.Persistent);
				_signs[i] = false;
			}
			_feedbackKeys = new NativeParallelHashSet<uint>(num, Allocator.Persistent);
			_feedbackPages = new NativeList<uint4>(num, Allocator.Persistent);
		}
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		if (_feedbackMaterial == null)
		{
			Debug.LogError("Feedback材质为空，跳过渲染");
		}
		else if (VTManager.IsValid)
		{
			ref CameraData cameraData = ref renderingData.cameraData;
			if (cameraData.cameraType == CameraType.Game)
			{
				CommandBuffer commandBuffer = CommandBufferPool.Get(_profilerTag);
				UpdateRT(ref renderingData);
				commandBuffer.SetRenderTarget(_rtIdentifier);
				commandBuffer.ClearRenderTarget(clearDepth: true, clearColor: true, Color.white);
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				_filteringSettings.layerMask = cameraData.camera.cullingMask;
				DrawingSettings drawingSettings = new DrawingSettings(_targetPassTag, new SortingSettings(cameraData.camera));
				RenderStateBlock stateBlock = new RenderStateBlock(RenderStateMask.Nothing);
				context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref _filteringSettings, ref stateBlock);
				_downSampleMaterial.SetTexture("_SourceTex", _feedbackRT);
				_downSampleMaterial.SetVector("_SourceTex_TexelSize", _downSamplePrm);
				_downSampleMaterial.SetInt("_FrameIndex", Time.frameCount & 0xF);
				commandBuffer.SetRenderTarget(_downSampleIdentifier, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
				commandBuffer.Blit(_rtIdentifier, _downSampleIdentifier, _downSampleMaterial);
				context.ExecuteCommandBuffer(commandBuffer);
				CommandBufferPool.Release(commandBuffer);
				SubmitAsyncReadback();
			}
		}
	}

	private void UnpackPage(Color32 pixel, out uint4 page)
	{
		uint r = pixel.r;
		uint g = pixel.g;
		byte b = pixel.b;
		uint a = pixel.a;
		uint num = (uint)b >> 4;
		uint num2 = (uint)(b & 0xF);
		page.x = r | (num2 << 8);
		page.y = g | (num << 8);
		uint w = a >> 4;
		uint num3 = (page.z = a & 0xF);
		page.w = w;
		page.x >>= (int)num3;
		page.y >>= (int)num3;
	}

	private void OnReadbackTest(AsyncGPUReadbackRequest request)
	{
		_waitingIndex = (_waitingIndex + 1) % _feedbackArrs.Length;
		_signs[_waitingIndex] = false;
		if (request.hasError)
		{
			Debug.LogError("Feedback RT回读失败：");
			return;
		}
		NativeArray<Color32> data = request.GetData<Color32>();
		if (_dataMap == null)
		{
			_dataMap = new Dictionary<int, (uint4, int)>(_feedbackArrs[0].Length);
		}
		else
		{
			_dataMap.Clear();
		}
		Dictionary<int, (uint4, int)> dataMap = _dataMap;
		for (int i = 0; i < data.Length; i++)
		{
			Color32 color = data.get_Item(i);
			if (color.a == byte.MaxValue)
			{
				continue;
			}
			int key = (color.r << 24) | (color.g << 16) | (color.b << 8) | color.a;
			if (dataMap.TryGetValue(key, out var value))
			{
				value.Item2++;
				dataMap.set_Item(key, value);
				continue;
			}
			UnpackPage(color, out var page);
			if (page.x < 0 || page.y < 0)
			{
				Debug.LogError($"{Time.frameCount} invalid page {page} from {color}");
				continue;
			}
			int item = 1;
			dataMap.set_Item(key, (page, item));
		}
		foreach (KeyValuePair<int, (uint4, int)> item2 in dataMap)
		{
			VTManager.Inst.ProcessFeedback(item2.Value.Item1);
		}
	}

	private void OnReadback(AsyncGPUReadbackRequest request)
	{
		if (_feedbackArrs == null)
		{
			return;
		}
		_waitingIndex = (_waitingIndex + 1) % _feedbackArrs.Length;
		_signs[_waitingIndex] = false;
		if (request.hasError)
		{
			Debug.LogError("Feedback RT回读失败：");
			return;
		}
		_feedbackKeys.Clear();
		if (_useDistanceBucket)
		{
			_pageBucketsNear.Clear();
			_pageBucketsMid.Clear();
			_pageBucketsFar.Clear();
			_pageBucketsFarthest.Clear();
		}
		else
		{
			_feedbackPages.Clear();
		}
		NativeArray<Color32> data = request.GetData<Color32>();
		if (_useDistanceBucket && _vtConfigs != null)
		{
			IJobParallelForExtensions.Schedule(new VTPackFeedbackJobWithDistance
			{
				Colors = data,
				KeysWriter = _feedbackKeys.AsParallelWriter(),
				PageBucketsNear = _pageBucketsNear.AsParallelWriter(),
				PageBucketsMid = _pageBucketsMid.AsParallelWriter(),
				PageBucketsFar = _pageBucketsFar.AsParallelWriter(),
				PageBucketsFarthest = _pageBucketsFarthest.AsParallelWriter(),
				CameraPageIndex = _cameraPageIndex,
				MaxMip = _vtConfigs.MaxMip
			}, data.Length, data.Length / 64).Complete();
		}
		else
		{
			IJobParallelForExtensions.Schedule(new VTPackFeedbackJob
			{
				Colors = data,
				KeysWriter = _feedbackKeys.AsParallelWriter(),
				PagesWriter = _feedbackPages.AsParallelWriter()
			}, data.Length, data.Length / 64).Complete();
		}
		if (_useDistanceBucket)
		{
			ProcessBucketByPriority();
			return;
		}
		for (int i = 0; i < _feedbackPages.Length; i++)
		{
			VTManager.Inst.ProcessFeedback(_feedbackPages.get_Item(i));
		}
	}

	private void ProcessBucketByPriority()
	{
		ProcessBucket(_pageBucketsNear);
		ProcessBucket(_pageBucketsMid);
		ProcessBucket(_pageBucketsFar);
		ProcessBucket(_pageBucketsFarthest);
	}

	private void ProcessBucket(NativeList<uint4> pages)
	{
		for (int i = 0; i < pages.Length; i++)
		{
			VTManager.Inst.ProcessFeedback(pages.get_Item(i));
		}
	}

	private void SubmitAsyncReadback()
	{
		int num = (_readbackIndex + 1) % _feedbackArrs.Length;
		if (!_signs[num])
		{
			_signs[num] = true;
			_readbackIndex = num;
			AsyncGPUReadback.Request(_downSampleRT, 0, TextureFormat.RGBA32, OnReadback);
		}
	}

	public override void OnCameraCleanup(CommandBuffer cmd)
	{
	}

	public void Dispose()
	{
		if (_feedbackRT != null)
		{
			_feedbackRT.Release();
			Object.DestroyImmediate(_feedbackRT, allowDestroyingAssets: false);
			_downSampleRT.Release();
			Object.DestroyImmediate(_downSampleRT, allowDestroyingAssets: false);
		}
		if (_feedbackArrs != null)
		{
			for (int i = 0; i < _feedbackArrs.Length; i++)
			{
				_feedbackArrs[i].Dispose();
			}
			_feedbackArrs = null;
		}
		if (_feedbackKeys.IsCreated)
		{
			_feedbackKeys.Dispose();
		}
		if (_feedbackPages.IsCreated)
		{
			_feedbackPages.Dispose();
		}
		if (_pageBucketsNear.IsCreated)
		{
			_pageBucketsNear.Dispose();
		}
		if (_pageBucketsMid.IsCreated)
		{
			_pageBucketsMid.Dispose();
		}
		if (_pageBucketsFar.IsCreated)
		{
			_pageBucketsFar.Dispose();
		}
		if (_pageBucketsFarthest.IsCreated)
		{
			_pageBucketsFarthest.Dispose();
		}
	}
}
