using System;
using System.Collections;
using System.Collections.Generic;

namespace UniRx;

public sealed class CompositeDisposable : ICollection<IDisposable>, IEnumerable<IDisposable>, IEnumerable, IDisposable, ICancelable
{
	private readonly object _gate;

	private bool _disposed;

	private List<IDisposable> _disposables;

	private int _count;

	private const int SHRINK_THRESHOLD = 64;

	public int Count => _count;

	public bool IsReadOnly => false;

	public bool IsDisposed => _disposed;

	public CompositeDisposable()
	{
		_gate = new object();
		base._002Ector();
		_disposables = new List<IDisposable>();
	}

	public CompositeDisposable(int capacity)
	{
		_gate = new object();
		base._002Ector();
		if (capacity < 0)
		{
			throw new ArgumentOutOfRangeException("capacity");
		}
		_disposables = new List<IDisposable>(capacity);
	}

	public CompositeDisposable(params IDisposable[] disposables)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < (int)(sbyte)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: starg 98 (out-of-bounds)*/;
		if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ > /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0015: Invalid calli metadata token*/;
	}

	public CompositeDisposable(IEnumerable<IDisposable> disposables)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < (int)(sbyte)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: starg 98 (out-of-bounds)*/;
		if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ > /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0015: Invalid calli metadata token*/;
	}

	public void Add(IDisposable item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		bool flag = false;
		lock (_gate)
		{
			flag = _disposed;
			if (!_disposed)
			{
				_disposables.Add(item);
				_count++;
			}
		}
		if (flag)
		{
			item.Dispose();
		}
	}

	public bool Remove(IDisposable item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		bool flag = false;
		lock (_gate)
		{
			if (!_disposed)
			{
				int num = _disposables.IndexOf(item);
				if (num >= 0)
				{
					flag = true;
					_disposables.set_Item(num, (IDisposable)null);
					_count--;
					if (_disposables.Capacity > 64 && _count < _disposables.Capacity / 2)
					{
						List<IDisposable> disposables = _disposables;
						_disposables = new List<IDisposable>(_disposables.Capacity / 2);
						foreach (IDisposable item2 in disposables)
						{
							if (item2 != null)
							{
								_disposables.Add(item2);
							}
						}
					}
				}
			}
		}
		if (flag)
		{
			item.Dispose();
		}
		return flag;
	}

	public void Dispose()
	{
		IDisposable[] array = null;
		lock (_gate)
		{
			if (!_disposed)
			{
				_disposed = true;
				array = _disposables.ToArray();
				_disposables.Clear();
				_count = 0;
			}
		}
		if (array != null)
		{
			IDisposable[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i]?.Dispose();
			}
		}
	}

	public void Clear()
	{
		IDisposable[] array = null;
		lock (_gate)
		{
			array = _disposables.ToArray();
			_disposables.Clear();
			_count = 0;
		}
		IDisposable[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i]?.Dispose();
		}
	}

	public bool Contains(IDisposable item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		lock (_gate)
		{
			return _disposables.Contains(item);
		}
	}

	public void CopyTo(IDisposable[] array, int arrayIndex)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (arrayIndex < 0 || arrayIndex >= array.Length)
		{
			throw new ArgumentOutOfRangeException("arrayIndex");
		}
		lock (_gate)
		{
			List<IDisposable> list = new List<IDisposable>();
			foreach (IDisposable disposable in _disposables)
			{
				if (disposable != null)
				{
					list.Add(disposable);
				}
			}
			Array.Copy(list.ToArray(), 0, array, arrayIndex, array.Length - arrayIndex);
		}
	}

	public IEnumerator<IDisposable> GetEnumerator()
	{
		List<IDisposable> list = new List<IDisposable>();
		lock (_gate)
		{
			foreach (IDisposable disposable in _disposables)
			{
				if (disposable != null)
				{
					list.Add(disposable);
				}
			}
		}
		return list.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
