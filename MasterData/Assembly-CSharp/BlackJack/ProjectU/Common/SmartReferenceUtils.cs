using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public static class SmartReferenceUtils
{
	private class SmartRefDesc : IDisposable
	{
		private Type _0024vwA;

		private int _0024VwA;

		private List<ISmartRef> _0024wwA = new List<ISmartRef>();

		private List<byte> _0024WwA = new List<byte>();

		private Dictionary<int, int> _0024xwA = new Dictionary<int, int>();

		private int _0024XwA;

		private const byte _0024ywA = 1;

		private const byte _0024YwA = 0;

		public int GrowGranularity
		{
			set
			{
				_0024VwA = value;
			}
		}

		public SmartRefDesc(Type _1, int _1 = 64, int _1 = -1)
		{
			_0024vwA = _1;
			_0024VwA = _1;
			if (_0024vwA != null)
			{
				_0024Ypb(_1);
			}
		}

		private void _0024Ypb(int _1)
		{
			for (int i = 0; i < _1; i++)
			{
				object obj = Activator.CreateInstance(_0024vwA);
				if (obj != null && obj is ISmartRef)
				{
					int count = _0024wwA.Count;
					_0024wwA.Add(obj as ISmartRef);
					_0024WwA.Add(1);
					_0024xwA.Add(obj.GetHashCode(), count);
				}
			}
		}

		public ISmartRef _0024zpb()
		{
			ISmartRef smartRef = null;
			do
			{
				if (_0024XwA < _0024WwA.Count)
				{
					if (_0024WwA.get_Item(_0024XwA) == 1)
					{
						_0024WwA.set_Item(_0024XwA, (byte)0);
						smartRef = _0024wwA.get_Item(_0024XwA);
						smartRef._0024fEd();
						_0024XwA = (_0024XwA + 1) % _0024wwA.Count;
					}
					else
					{
						for (int num = (_0024XwA + 1) % _0024wwA.Count; num != _0024XwA; num = (num + 1) % _0024wwA.Count)
						{
							if (_0024WwA.get_Item(num) == 1)
							{
								_0024WwA.set_Item(num, (byte)0);
								smartRef = _0024wwA.get_Item(num);
								smartRef._0024fEd();
								_0024XwA = (num + 1) % _0024wwA.Count;
							}
						}
					}
				}
				if (smartRef == null && _0024VwA > 0)
				{
					_0024XwA = _0024wwA.Count;
					_0024Ypb(_0024VwA);
				}
			}
			while (smartRef == null && _0024VwA > 0);
			return smartRef;
		}

		public void _0024Zpb(ISmartRef _1)
		{
			if (_1 != null)
			{
				int hashCode = _1.GetHashCode();
				if (_0024xwA.ContainsKey(hashCode))
				{
					_0024WwA.set_Item(_0024xwA.get_Item(hashCode), (byte)1);
				}
			}
		}

		public void Dispose()
		{
			for (int i = 0; i < _0024wwA.Count; i++)
			{
				_0024wwA.get_Item(i).Dispose();
				GC.SuppressFinalize(_0024wwA.get_Item(i));
			}
			_0024wwA.Clear();
			_0024WwA.Clear();
			_0024xwA.Clear();
		}
	}

	private const int _0024twA = 64;

	private static object _0024TwA = new object();

	private static Dictionary<Type, SmartRefDesc> _0024uwA = new Dictionary<Type, SmartRefDesc>();

	private static Dictionary<int, Type> _0024UwA = new Dictionary<int, Type>();

	public static void _0024tpb<T>(int _1, int _1 = 16) where T : ISmartRef
	{
		if (_1 > 0)
		{
			Type typeFromHandle = typeof(T);
			if (!_0024uwA.ContainsKey(typeFromHandle))
			{
				SmartRefDesc smartRefDesc = null;
				smartRefDesc = new SmartRefDesc(typeFromHandle, _1, _1);
				_0024uwA.Add(typeFromHandle, smartRefDesc);
			}
		}
	}

	public static void _0024Tpb<T>(int _1, int _1 = 16) where T : ISmartRef
	{
		lock (_0024TwA)
		{
			_0024tpb<T>(_1, _1);
		}
	}

	public static void _0024upb<T>(int _1) where T : ISmartRef
	{
		Type typeFromHandle = typeof(T);
		SmartRefDesc value = null;
		if (_0024uwA.TryGetValue(typeFromHandle, out value))
		{
			value.GrowGranularity = _1;
		}
	}

	public static void _0024Upb<T>(int _1) where T : ISmartRef
	{
		lock (_0024TwA)
		{
			_0024upb<T>(_1);
		}
	}

	public static T _0024vpb<T>() where T : ISmartRef
	{
		Type typeFromHandle = typeof(T);
		if (typeFromHandle != null)
		{
			SmartRefDesc value = null;
			if (!_0024uwA.ContainsKey(typeFromHandle))
			{
				_0024tpb<T>(64);
			}
			if (_0024uwA.TryGetValue(typeFromHandle, out value))
			{
				ISmartRef smartRef = value._0024zpb();
				if (smartRef != null)
				{
					int hashCode = smartRef.GetHashCode();
					if (!_0024UwA.ContainsKey(hashCode))
					{
						_0024UwA.Add(hashCode, typeFromHandle);
					}
				}
				return (T)smartRef;
			}
		}
		return default;
	}

	public static T _0024Vpb<T>() where T : ISmartRef
	{
		lock (_0024TwA)
		{
			return _0024vpb<T>();
		}
	}

	public static void _0024wpb(ISmartRef _1)
	{
		if (_1 != null)
		{
			int hashCode = _1.GetHashCode();
			Type value = null;
			if (_0024UwA.TryGetValue(hashCode, out value))
			{
				_0024uwA.get_Item(value)._0024Zpb(_1);
			}
		}
	}

	public static void _0024Wpb(ISmartRef _1)
	{
		lock (_0024TwA)
		{
			_0024wpb(_1);
		}
	}

	public static void _0024xpb<T>() where T : ISmartRef
	{
		Type typeFromHandle = typeof(T);
		if (typeFromHandle != null)
		{
			SmartRefDesc value = null;
			if (_0024uwA.TryGetValue(typeFromHandle, out value))
			{
				value.Dispose();
				GC.SuppressFinalize(value);
				_0024uwA.Remove(typeFromHandle);
			}
		}
	}

	public static void _0024Xpb<T>() where T : ISmartRef
	{
		lock (_0024TwA)
		{
			_0024xpb<T>();
		}
	}

	public static void _0024ypb()
	{
		foreach (KeyValuePair<Type, SmartRefDesc> item in _0024uwA)
		{
			item.Value.Dispose();
			GC.SuppressFinalize(item.Value);
			_0024uwA.Clear();
		}
	}
}
