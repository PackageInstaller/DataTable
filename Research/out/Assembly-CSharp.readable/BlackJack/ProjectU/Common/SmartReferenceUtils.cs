using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public static class SmartReferenceUtils
{
	private class SmartRefDesc : IDisposable
	{
		private Type _0024JYA;

		private int _0024kYA;

		private List<ISmartRef> _0024KYA = new List<ISmartRef>();

		private List<byte> _0024lYA = new List<byte>();

		private Dictionary<int, int> _0024LYA = new Dictionary<int, int>();

		private int _0024mYA;

		private const byte _0024MYA = 1;

		private const byte _0024nYA = 0;

		public int GrowGranularity
		{
			set
			{
				_0024kYA = value;
			}
		}

		public SmartRefDesc(Type p1, int p2 = 64, int p3 = -1)
		{
			_0024JYA = p1;
			_0024kYA = p3;
			if (_0024JYA != null)
			{
				_0024Jqb(p2);
			}
		}

		private void _0024Jqb(int p1)
		{
			for (int i = 0; i < p1; i++)
			{
				object obj = Activator.CreateInstance(_0024JYA);
				if (obj != null && obj is ISmartRef)
				{
					int count = _0024KYA.Count;
					_0024KYA.Add(obj as ISmartRef);
					_0024lYA.Add(1);
					_0024LYA.Add(obj.GetHashCode(), count);
				}
			}
		}

		public ISmartRef _0024kqb()
		{
			ISmartRef smartRef = null;
			do
			{
				if (_0024mYA < _0024lYA.Count)
				{
					if (_0024lYA.get_Item(_0024mYA) == 1)
					{
						_0024lYA.set_Item(_0024mYA, (byte)0);
						smartRef = _0024KYA.get_Item(_0024mYA);
						smartRef._0024jkd();
						_0024mYA = (_0024mYA + 1) % _0024KYA.Count;
					}
					else
					{
						for (int num = (_0024mYA + 1) % _0024KYA.Count; num != _0024mYA; num = (num + 1) % _0024KYA.Count)
						{
							if (_0024lYA.get_Item(num) == 1)
							{
								_0024lYA.set_Item(num, (byte)0);
								smartRef = _0024KYA.get_Item(num);
								smartRef._0024jkd();
								_0024mYA = (num + 1) % _0024KYA.Count;
							}
						}
					}
				}
				if (smartRef == null && _0024kYA > 0)
				{
					_0024mYA = _0024KYA.Count;
					_0024Jqb(_0024kYA);
				}
			}
			while (smartRef == null && _0024kYA > 0);
			return smartRef;
		}

		public void _0024Kqb(ISmartRef p1)
		{
			if (p1 != null)
			{
				int hashCode = p1.GetHashCode();
				if (_0024LYA.ContainsKey(hashCode))
				{
					_0024lYA.set_Item(_0024LYA.get_Item(hashCode), (byte)1);
				}
			}
		}

		public void Dispose()
		{
			for (int i = 0; i < _0024KYA.Count; i++)
			{
				_0024KYA.get_Item(i).Dispose();
				GC.SuppressFinalize(_0024KYA.get_Item(i));
			}
			_0024KYA.Clear();
			_0024lYA.Clear();
			_0024LYA.Clear();
		}
	}

	private const int _0024HYA = 64;

	private static object _0024iYA = new object();

	private static Dictionary<Type, SmartRefDesc> _0024IYA = new Dictionary<Type, SmartRefDesc>();

	private static Dictionary<int, Type> _0024jYA = new Dictionary<int, Type>();

	public static void _0024eqb<T>(int p1, int p2 = 16) where T : ISmartRef
	{
		if (p1 > 0)
		{
			Type typeFromHandle = typeof(T);
			if (!_0024IYA.ContainsKey(typeFromHandle))
			{
				SmartRefDesc smartRefDesc = null;
				smartRefDesc = new SmartRefDesc(typeFromHandle, p1, p2);
				_0024IYA.Add(typeFromHandle, smartRefDesc);
			}
		}
	}

	public static void _0024Eqb<T>(int p1, int p2 = 16) where T : ISmartRef
	{
		lock (_0024iYA)
		{
			_0024eqb<T>(p1, p2);
		}
	}

	public static void _0024fqb<T>(int p1) where T : ISmartRef
	{
		Type typeFromHandle = typeof(T);
		SmartRefDesc value = null;
		if (_0024IYA.TryGetValue(typeFromHandle, out value))
		{
			value.GrowGranularity = p1;
		}
	}

	public static void _0024Fqb<T>(int p1) where T : ISmartRef
	{
		lock (_0024iYA)
		{
			_0024fqb<T>(p1);
		}
	}

	public static T _0024gqb<T>() where T : ISmartRef
	{
		Type typeFromHandle = typeof(T);
		if (typeFromHandle != null)
		{
			SmartRefDesc value = null;
			if (!_0024IYA.ContainsKey(typeFromHandle))
			{
				_0024eqb<T>(64);
			}
			if (_0024IYA.TryGetValue(typeFromHandle, out value))
			{
				ISmartRef smartRef = value._0024kqb();
				if (smartRef != null)
				{
					int hashCode = smartRef.GetHashCode();
					if (!_0024jYA.ContainsKey(hashCode))
					{
						_0024jYA.Add(hashCode, typeFromHandle);
					}
				}
				return (T)smartRef;
			}
		}
		return default;
	}

	public static T _0024Gqb<T>() where T : ISmartRef
	{
		lock (_0024iYA)
		{
			return _0024gqb<T>();
		}
	}

	public static void _0024hqb(ISmartRef p1)
	{
		if (p1 != null)
		{
			int hashCode = p1.GetHashCode();
			Type value = null;
			if (_0024jYA.TryGetValue(hashCode, out value))
			{
				_0024IYA.get_Item(value)._0024Kqb(p1);
			}
		}
	}

	public static void _0024Hqb(ISmartRef p1)
	{
		lock (_0024iYA)
		{
			_0024hqb(p1);
		}
	}

	public static void _0024iqb<T>() where T : ISmartRef
	{
		Type typeFromHandle = typeof(T);
		if (typeFromHandle != null)
		{
			SmartRefDesc value = null;
			if (_0024IYA.TryGetValue(typeFromHandle, out value))
			{
				value.Dispose();
				GC.SuppressFinalize(value);
				_0024IYA.Remove(typeFromHandle);
			}
		}
	}

	public static void _0024Iqb<T>() where T : ISmartRef
	{
		lock (_0024iYA)
		{
			_0024iqb<T>();
		}
	}

	public static void _0024jqb()
	{
		foreach (KeyValuePair<Type, SmartRefDesc> item in _0024IYA)
		{
			item.Value.Dispose();
			GC.SuppressFinalize(item.Value);
			_0024IYA.Clear();
		}
	}
}
