using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class MultiComputeBuffer
{
	public const int MaxBufferNum = 5;

	private const int SafeDelay = 2;

	public string Name = "";

	private List<ComputeBuffer> _buffers;

	private int _bufferIndex = -1;

	private HashSet<int> _requestSet = new HashSet<int>(5);

	private Dictionary<int, int> _requestFrameMap = new Dictionary<int, int>();

	private GraphicsFence[] _fences;

	private bool bufferDirty;

	public ComputeBuffer Current
	{
		get
		{
			if (_bufferIndex < 0 || _bufferIndex >= _buffers.Count)
			{
				return null;
			}
			return _buffers.get_Item(_bufferIndex);
		}
	}

	public void Init(int bufferNum)
	{
		Release();
		if (_buffers == null)
		{
			_buffers = new List<ComputeBuffer>(bufferNum);
		}
		else
		{
			_buffers.Capacity = bufferNum;
			_buffers.Clear();
		}
		_fences = new GraphicsFence[bufferNum];
		bufferDirty = false;
		for (int i = 0; i < bufferNum; i++)
		{
			_buffers.Add(null);
		}
	}

	public void Release()
	{
		if (_buffers == null)
		{
			return;
		}
		for (int i = 0; i < _buffers.Count; i++)
		{
			if (_buffers.get_Item(i) != null)
			{
				_buffers.get_Item(i).Dispose();
			}
		}
		_buffers.Clear();
		_requestSet.Clear();
		_requestFrameMap.Clear();
		_fences = null;
		_bufferIndex = -1;
	}

	public ComputeBuffer TryNext(int num, int stride, ComputeBufferType t, ComputeBufferMode m = ComputeBufferMode.Immutable, bool checkSafety = false, bool forceRecreate = false)
	{
		if (_buffers == null || _buffers.Count <= 0)
		{
			Init(5);
		}
		int bufferIndex = _bufferIndex;
		_bufferIndex = (_bufferIndex + 1) % _buffers.Count;
		if ((!forceRecreate & checkSafety) && _requestSet.Contains(_bufferIndex))
		{
			bool flag = true;
			if (_requestFrameMap.TryGetValue(_bufferIndex, out var value) && Time.frameCount - value < 2)
			{
				try
				{
					flag = _fences[_bufferIndex].passed;
				}
				catch
				{
					_requestSet.Remove(_bufferIndex);
					_requestFrameMap.Remove(_bufferIndex);
				}
			}
			if (!flag)
			{
				_requestFrameMap.TryGetValue(_bufferIndex, out var _);
				_bufferIndex = bufferIndex;
				return null;
			}
			_requestSet.Remove(_bufferIndex);
			_requestFrameMap.Remove(_bufferIndex);
		}
		_buffers.set_Item(_bufferIndex, InternalTryGenBuffer(_buffers.get_Item(_bufferIndex), num, stride, t, m, forceRecreate));
		return _buffers.get_Item(_bufferIndex);
	}

	private static ComputeBuffer InternalTryGenBuffer(ComputeBuffer buffer, int num, int stride, ComputeBufferType t, ComputeBufferMode m = ComputeBufferMode.Immutable, bool forceRecreate = false)
	{
		if (buffer != null && ((buffer.count < num) | forceRecreate))
		{
			buffer.Dispose();
			buffer = null;
		}
		if (buffer == null)
		{
			buffer = new ComputeBuffer(num, stride, t, m);
		}
		return buffer;
	}

	public void MarkDirty()
	{
		bufferDirty = true;
	}

	public void RequestCmdReadback(CommandBuffer cmd, bool force = false)
	{
		if (force || bufferDirty)
		{
			ComputeBuffer current = Current;
			if (current != null)
			{
				bufferDirty = false;
				_requestSet.Add(_bufferIndex);
				_requestFrameMap.set_Item(_bufferIndex, Time.frameCount);
				_fences[_bufferIndex] = cmd.CreateGraphicsFence(GraphicsFenceType.AsyncQueueSynchronisation, SynchronisationStageFlags.ComputeProcessing);
			}
		}
	}
}
