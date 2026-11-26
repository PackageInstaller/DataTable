using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace VirtualTexture;

public class VTFeedbackHelper
{
	private Camera _mainCamera;

	private Transform _mainNode;

	private Rect _worldBounds;

	private int _pageSize;

	private Material _downSampleMaterial;

	private RenderTexture _downSampleRT;

	private RenderTargetIdentifier _downSampleIdentifier;

	private VTConfigs _configs;

	private VTFeedbackConfigs _feedbackConfigs;

	private VTObject _feedbackObj;

	private VTInitFeedbackSystem _initSystem;

	private VTFeedbackProcessSystem _processSystem;

	private VTFeedbackProcessData _processData;

	private bool _processSystemInitialized;

	public VTFeedbackProcessSystem ProcessSystem => _processSystem;

	public VTFeedbackProcessData ProcessData => _processData;

	public VTFeedbackHelper(VTConfigs configs, VTFeedbackConfigs feedbackConfigs)
	{
		_configs = configs;
		_feedbackConfigs = feedbackConfigs;
		_downSampleMaterial = new Material(_feedbackConfigs.DownSampleShader)
		{
			hideFlags = HideFlags.DontSave
		};
		_initSystem = new VTInitFeedbackSystem(configs, feedbackConfigs);
	}

	public void SetWorldBounds(Rect bounds, int pagePerSector, int sectorSize)
	{
		_worldBounds = bounds;
		_pageSize = sectorSize / pagePerSector;
	}

	public bool CheckCamera(Camera camera)
	{
		if (null == _mainCamera)
		{
			_mainCamera = Camera.main;
			_mainNode = _mainCamera.transform;
		}
		if (_mainCamera == camera)
		{
			SetCameraPosition(_mainNode.position);
			return true;
		}
		return false;
	}

	public void Dispose()
	{
		if (null != _downSampleRT)
		{
			_downSampleRT.Release();
			_downSampleRT = null;
		}
		if (null != _downSampleMaterial)
		{
			Object.DestroyImmediate(_downSampleMaterial, allowDestroyingAssets: false);
			_downSampleMaterial = null;
		}
		_initSystem?.Dispose();
		_initSystem = null;
		_feedbackObj = null;
		_processSystem = null;
		_processData = null;
		_processSystemInitialized = false;
	}

	public void RegistFeedbackObj(VTObject feedbackObj)
	{
		_feedbackObj = feedbackObj;
		feedbackObj?.SetFeedbackConfigs(_feedbackConfigs);
	}

	public void SetCameraPosition(float3 cameraWorldPos)
	{
		float2 float5 = new float2(cameraWorldPos.x - _worldBounds.xMin, cameraWorldPos.z - _worldBounds.yMin);
		int indirectionSize = _configs.IndirectionSize;
		int num = (int)(float5.x / (float)_pageSize);
		int num2 = (int)(float5.y / (float)_pageSize);
		num %= indirectionSize;
		_ = num2 % indirectionSize;
	}

	public void SetupRT(RenderTextureDescriptor cameraTextureDescriptor)
	{
		cameraTextureDescriptor.depthBufferBits = 0;
		if (_feedbackConfigs.DownSampleMode == VTDownSampleMode.Downsample8x8)
		{
			cameraTextureDescriptor.width = cameraTextureDescriptor.width + 7 >> 3;
			cameraTextureDescriptor.height = cameraTextureDescriptor.height + 7 >> 3;
		}
		else
		{
			cameraTextureDescriptor.width = cameraTextureDescriptor.width + 3 >> 2;
			cameraTextureDescriptor.height = cameraTextureDescriptor.height + 3 >> 2;
		}
		CreateDownSampleRT(cameraTextureDescriptor);
	}

	public void SetUpVTParam(ScriptableRenderContext context, CommandBuffer cmd)
	{
		cmd.SetGlobalVector("_feedbackPrm", new float4(_configs.TileSize * _configs.ITTileNum, _configs.ITTileNum, _configs.MaxMip, 0f));
		cmd.SetGlobalFloat("_VTMipScale", _configs.MipScale);
	}

	private void CreateDownSampleRT(RenderTextureDescriptor desc)
	{
		if (null != _downSampleRT)
		{
			if (_downSampleRT.width == desc.width && _downSampleRT.height == desc.height)
			{
				return;
			}
			_downSampleRT.Release();
		}
		_downSampleRT = new RenderTexture(desc);
		_downSampleRT.Create();
		_downSampleIdentifier = new RenderTargetIdentifier(_downSampleRT);
		InitializeProcessSystem(desc.width * desc.height);
		if (_processData != null)
		{
			_processData.DownSampleRT = _downSampleRT;
		}
	}

	private void InitializeProcessSystem(int dataNum)
	{
		if (_processSystemInitialized || _feedbackObj == null)
		{
			return;
		}
		VTConfigs configs = _feedbackObj.Configs;
		if (configs == null)
		{
			return;
		}
		VTData data = configs.Data;
		if (data != null)
		{
			VTPhysicalTable physicalTable = _feedbackObj.PhysicalTable;
			if (physicalTable != null)
			{
				_initSystem.InitFeedbackProcessData(data, physicalTable, dataNum);
				_processData = _initSystem.ProcessData;
				_processSystem = new VTFeedbackProcessSystem(_processData);
				_processSystemInitialized = true;
			}
		}
	}

	public void DownSampleRT(ScriptableRenderContext context, CommandBuffer cmd, RenderTargetIdentifier feedbackIdentifier)
	{
		if (!(null == _downSampleRT) && _processSystem != null)
		{
			if (_feedbackConfigs.DownSampleMode == VTDownSampleMode.Downsample8x8)
			{
				_downSampleMaterial.EnableKeyword("DOWNSAMPLE_8X8");
				_downSampleMaterial.SetInt("_FrameIndex", Time.frameCount & 0x3F);
			}
			else
			{
				_downSampleMaterial.DisableKeyword("DOWNSAMPLE_8X8");
				_downSampleMaterial.SetInt("_FrameIndex", Time.frameCount & 0xF);
			}
			cmd.SetRenderTarget(_downSampleIdentifier, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
			cmd.Blit(feedbackIdentifier, _downSampleIdentifier, _downSampleMaterial);
			if (_processData.GpuDeduplicateInitialized && _feedbackConfigs.UseGPUDeduplication)
			{
				_processSystem.DispatchGPUDeduplicate(cmd);
			}
			context.ExecuteCommandBuffer(cmd);
			cmd.Clear();
			if (_processData.GpuDeduplicateInitialized && _feedbackConfigs.UseGPUDeduplication)
			{
				_processSystem.RequestGPUDeduplicateReadback();
			}
			else
			{
				AsyncGPUReadback.Request(_downSampleRT, 0, TextureFormat.RGBA32, OnReadback);
			}
		}
	}

	private void OnReadbackMipBucketsWithCounter(AsyncGPUReadbackRequest request)
	{
		_processSystem?.OnReadbackMipBucketsWithCounter(request);
	}

	private void OnReadback(AsyncGPUReadbackRequest request)
	{
		_processSystem?.OnReadback(request);
	}
}
