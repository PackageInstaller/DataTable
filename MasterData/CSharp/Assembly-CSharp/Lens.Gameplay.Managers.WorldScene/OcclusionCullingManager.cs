using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Managers.WorldScene;

public class OcclusionCullingManager<TKey> where TKey : unmanaged, IEquatable<TKey>
{
	private struct FrameCullingData
	{
		public DynamicHiz<TKey> _dynamicHiz;

		public bool HasValidResult;
	}

	private const int FrameBufferCount = 3;

	private FrameCullingData[] _frameBuffer;

	private int _currentFrameIndex;

	private int _maxEntityCount;

	private bool _initialized;

	private int _frameCount;

	public static bool EnableDynamicHiz
	{
		get
		{
			return DynamicHiz<TKey>.EnableDynamicHiz;
		}
		set
		{
			DynamicHiz<TKey>.EnableDynamicHiz = value;
		}
	}

	public bool IsInitialized => _initialized;

	public void Initialize(int maxEntityCount)
	{
		_maxEntityCount = maxEntityCount;
		_frameBuffer = new FrameCullingData[3];
		for (int i = 0; i < 3; i++)
		{
			_frameBuffer[i] = new FrameCullingData
			{
				_dynamicHiz = new DynamicHiz<TKey>(),
				HasValidResult = false
			};
			_frameBuffer[i]._dynamicHiz.Initialize(maxEntityCount);
		}
		_currentFrameIndex = 0;
		_frameCount = 0;
		_initialized = true;
	}

	public void Update(Dictionary<TKey, Bounds> entities)
	{
		if (_initialized && DynamicHiz<TKey>.EnableDynamicHiz && entities != null && entities.Count > 0)
		{
			if (entities.Count > _maxEntityCount)
			{
				int maxEntityCount = Math.Max(entities.Count, _maxEntityCount * 2);
				Dispose();
				Initialize(maxEntityCount);
			}
			_frameBuffer[_currentFrameIndex].HasValidResult = true;
			_frameBuffer[_currentFrameIndex]._dynamicHiz.DispatchOnly(ref entities);
			_currentFrameIndex = (_currentFrameIndex + 1) % 3;
			_frameCount++;
		}
	}

	public bool GetCullResults(out NativeArray<TKey> entityIDs, out NativeArray<bool> cullResults, out int count)
	{
		int currentFrameIndex = _currentFrameIndex;
		if (!_initialized || _frameCount < 3 || !_frameBuffer[currentFrameIndex].HasValidResult)
		{
			entityIDs = default;
			cullResults = default;
			count = 0;
			return false;
		}
		cullResults = _frameBuffer[currentFrameIndex]._dynamicHiz.CompleteCullingAndGetResults();
		entityIDs = _frameBuffer[currentFrameIndex]._dynamicHiz.GetEntityIDs();
		count = _frameBuffer[currentFrameIndex]._dynamicHiz.ActiveEntityCount;
		return true;
	}

	public void Dispose()
	{
		_initialized = false;
		_frameCount = 0;
		if (_frameBuffer != null)
		{
			AsyncGPUReadback.WaitAllRequests();
			for (int i = 0; i < 3; i++)
			{
				_frameBuffer[i]._dynamicHiz?.Dispose();
				_frameBuffer[i]._dynamicHiz = null;
			}
			_frameBuffer = null;
		}
	}

	public void DrawHizDebugAABBs()
	{
		if (_initialized && _frameBuffer != null)
		{
			_frameBuffer[_currentFrameIndex]._dynamicHiz?.DrawHizDebugAABBs();
		}
	}
}
