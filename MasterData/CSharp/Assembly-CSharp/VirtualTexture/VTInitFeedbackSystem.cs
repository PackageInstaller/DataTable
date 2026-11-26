using System;
using UnityEngine;

namespace VirtualTexture;

public class VTInitFeedbackSystem : IDisposable
{
	private VTConfigs _configs;

	private VTFeedbackConfigs _feedbackConfigs;

	private VTFeedbackProcessData _processData;

	private ComputeShader _deduplicateShader;

	private int _deduplicateKernelIndex;

	private int _clearKernelIndex;

	private int _clearCounterKernelIndex;

	private int _totalPages;

	private int _bufferCapacity;

	public VTFeedbackProcessData ProcessData => _processData;

	public VTInitFeedbackSystem(VTConfigs configs, VTFeedbackConfigs feedbackConfigs)
	{
		_configs = configs;
		_feedbackConfigs = feedbackConfigs;
	}

	public void InitFeedbackProcessData(VTData vtData, VTPhysicalTable physicalTable, int dataNum)
	{
		_processData = new VTFeedbackProcessData();
		_processData.Initialize(_configs, _feedbackConfigs, physicalTable, vtData.GetPageDataArray(), vtData.GetTileDataArray(), vtData.GetMipOffsets(), vtData.LayerIndex);
		InitGPUDeduplicate(dataNum, vtData);
		vtData.FeedbackProcessData = _processData;
	}

	private void InitGPUDeduplicate(int dataNum, VTData vtData)
	{
		if (!(_feedbackConfigs.DeduplicateShader == null) && _feedbackConfigs.UseGPUDeduplication && vtData.GetMipOffsets().IsCreated)
		{
			_deduplicateShader = UnityEngine.Object.Instantiate(_feedbackConfigs.DeduplicateShader);
			_deduplicateKernelIndex = _deduplicateShader.FindKernel("DeduplicatePages");
			_clearKernelIndex = _deduplicateShader.FindKernel("ClearVisitedFlags");
			_clearCounterKernelIndex = _deduplicateShader.FindKernel("ClearOutputCounter");
			_totalPages = CalculateTotalPages(vtData.IndirectionSize, vtData.MaxMip);
			_bufferCapacity = dataNum + 1;
			_processData.InitGPUBuffers(_bufferCapacity, _totalPages, vtData.GetMipOffsets(), _deduplicateShader, _deduplicateKernelIndex, _clearKernelIndex, _clearCounterKernelIndex);
		}
	}

	public static int CalculateTotalPages(int indirectionSize, int maxMip)
	{
		int num = 0;
		for (int i = 0; i <= maxMip; i++)
		{
			int num2 = indirectionSize >> i;
			num += num2 * num2;
		}
		return num;
	}

	public void Dispose()
	{
		if (_processData != null)
		{
			_processData.Dispose();
			_processData = null;
		}
		DisposeGPUDeduplicate();
	}

	private void DisposeGPUDeduplicate()
	{
		if (_deduplicateShader != null)
		{
			UnityEngine.Object.DestroyImmediate(_deduplicateShader, allowDestroyingAssets: false);
			_deduplicateShader = null;
		}
	}
}
