using System;
using System.Collections.Generic;

namespace Framework.Network;

public class BufferPool : IDisposable
{
	private readonly List<BufferObject> _freePool = new List<BufferObject>();

	private readonly List<BufferObject> _usingPool = new List<BufferObject>();

	public int Count => _usingPool.Count;

	public BufferObject this[int index]
	{
		get
		{
			if (index >= _usingPool.Count)
			{
				return null;
			}
			return _usingPool.get_Item(index);
		}
	}

	public void Dispose()
	{
		_freePool.Clear();
		_usingPool.Clear();
	}

	public void Reset()
	{
		for (int i = 0; i < _usingPool.Count; i++)
		{
			_freePool.Add(_usingPool.get_Item(i));
		}
		_usingPool.Clear();
	}

	public BufferObject TakeOne()
	{
		int count = _freePool.Count;
		BufferObject bufferObject;
		if (count != 0)
		{
			bufferObject = _freePool.get_Item(count - 1);
			_freePool.RemoveAt(count - 1);
		}
		else
		{
			bufferObject = new BufferObject();
		}
		_usingPool.Add(bufferObject);
		bufferObject.Length = 0;
		bufferObject.Desc = string.Empty;
		bufferObject.Submitted = false;
		return bufferObject;
	}

	public void Recycle(BufferObject bufObject)
	{
		_usingPool.Remove(bufObject);
		if (_freePool.Contains(bufObject))
		{
			Debug.LogError("Add duplicated buf object");
		}
		else
		{
			_freePool.Add(bufObject);
		}
	}
}
