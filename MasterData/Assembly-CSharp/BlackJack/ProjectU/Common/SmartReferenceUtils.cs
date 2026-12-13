using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public static class SmartReferenceUtils
{
	private class SmartRefDesc : IDisposable
	{
		private Type _0024myA;

		private int _0024MyA;

		private List<ISmartRef> _0024nyA = new List<ISmartRef>();

		private List<byte> _0024NyA = new List<byte>();

		private Dictionary<int, int> _0024oyA = new Dictionary<int, int>();

		private int _0024OyA;

		private const byte _0024pyA = 1;

		private const byte _0024PyA = 0;

		public int GrowGranularity
		{
			set
			{
				_0024MyA = value;
			}
		}

		public SmartRefDesc(Type _1, int _1 = 64, int _1 = -1)
		{
			_0024myA = _1;
			_0024MyA = _1;
			if (_0024myA != null)
			{
				_0024cPb(_1);
			}
		}

		private void _0024cPb(int _1)
		{
			for (int i = 0; i < _1; i++)
			{
				object obj = Activator.CreateInstance(_0024myA);
				if (obj != null && obj is ISmartRef)
				{
					int count = _0024nyA.Count;
					_0024nyA.Add(obj as ISmartRef);
					_0024NyA.Add(1);
					_0024oyA.Add(obj.GetHashCode(), count);
				}
			}
		}

		public ISmartRef _0024CPb()
		{
			ISmartRef smartRef = null;
			do
			{
				if (_0024OyA < _0024NyA.Count)
				{
					if (_0024NyA.get_Item(_0024OyA) == 1)
					{
						_0024NyA.set_Item(_0024OyA, (byte)0);
						smartRef = _0024nyA.get_Item(_0024OyA);
						smartRef._0024hjd();
						_0024OyA = (_0024OyA + 1) % _0024nyA.Count;
					}
					else
					{
						for (int num = (_0024OyA + 1) % _0024nyA.Count; num != _0024OyA; num = (num + 1) % _0024nyA.Count)
						{
							if (_0024NyA.get_Item(num) == 1)
							{
								_0024NyA.set_Item(num, (byte)0);
								smartRef = _0024nyA.get_Item(num);
								smartRef._0024hjd();
								_0024OyA = (num + 1) % _0024nyA.Count;
							}
						}
					}
				}
				if (smartRef == null && _0024MyA > 0)
				{
					_0024OyA = _0024nyA.Count;
					_0024cPb(_0024MyA);
				}
			}
			while (smartRef == null && _0024MyA > 0);
			return smartRef;
		}

		public void _0024dPb(ISmartRef _1)
		{
			if (_1 != null)
			{
				int hashCode = _1.GetHashCode();
				if (_0024oyA.ContainsKey(hashCode))
				{
					_0024NyA.set_Item(_0024oyA.get_Item(hashCode), (byte)1);
				}
			}
		}

		public void Dispose()
		{
			for (int i = 0; i < _0024nyA.Count; i++)
			{
				_0024nyA.get_Item(i).Dispose();
				GC.SuppressFinalize(_0024nyA.get_Item(i));
			}
			_0024nyA.Clear();
			_0024NyA.Clear();
			_0024oyA.Clear();
		}
	}

	private const int _0024kyA = 64;

	private static object _0024KyA = new object();

	private static Dictionary<Type, SmartRefDesc> _0024lyA = new Dictionary<Type, SmartRefDesc>();

	private static Dictionary<int, Type> _0024LyA = new Dictionary<int, Type>();

	public static void _0024Wpb<T>(int _1, int _1 = 16) where T : ISmartRef
	{
		if (_1 > 0)
		{
			Type typeFromHandle = typeof(T);
			if (!_0024lyA.ContainsKey(typeFromHandle))
			{
				SmartRefDesc smartRefDesc = null;
				smartRefDesc = new SmartRefDesc(typeFromHandle, _1, _1);
				_0024lyA.Add(typeFromHandle, smartRefDesc);
			}
		}
	}

	public static void _0024xpb<T>(int _1, int _1 = 16) where T : ISmartRef
	{
		lock (_0024KyA)
		{
			_0024Wpb<T>(_1, _1);
		}
	}

	public static void _0024Xpb<T>(int _1) where T : ISmartRef
	{
		Type typeFromHandle = typeof(T);
		SmartRefDesc value = null;
		if (_0024lyA.TryGetValue(typeFromHandle, out value))
		{
			value.GrowGranularity = _1;
		}
	}

	public static void _0024ypb<T>(int _1) where T : ISmartRef
	{
		lock (_0024KyA)
		{
			_0024Xpb<T>(_1);
		}
	}

	public static T _0024Ypb<T>() where T : ISmartRef
	{
		Type typeFromHandle = typeof(T);
		if (typeFromHandle != null)
		{
			SmartRefDesc value = null;
			if (!_0024lyA.ContainsKey(typeFromHandle))
			{
				_0024Wpb<T>(64);
			}
			if (_0024lyA.TryGetValue(typeFromHandle, out value))
			{
				ISmartRef smartRef = value._0024CPb();
				if (smartRef != null)
				{
					int hashCode = smartRef.GetHashCode();
					if (!_0024LyA.ContainsKey(hashCode))
					{
						_0024LyA.Add(hashCode, typeFromHandle);
					}
				}
				return (T)smartRef;
			}
		}
		return default;
	}

	public static T _0024zpb<T>() where T : ISmartRef
	{
		lock (_0024KyA)
		{
			return _0024Ypb<T>();
		}
	}

	public static void _0024Zpb(ISmartRef _1)
	{
		if (_1 != null)
		{
			int hashCode = _1.GetHashCode();
			Type value = null;
			if (_0024LyA.TryGetValue(hashCode, out value))
			{
				_0024lyA.get_Item(value)._0024dPb(_1);
			}
		}
	}

	public static void _0024aPb(ISmartRef _1)
	{
		lock (_0024KyA)
		{
			_0024Zpb(_1);
		}
	}

	public static void _0024APb<T>() where T : ISmartRef
	{
		Type typeFromHandle = typeof(T);
		if (typeFromHandle != null)
		{
			SmartRefDesc value = null;
			if (_0024lyA.TryGetValue(typeFromHandle, out value))
			{
				value.Dispose();
				GC.SuppressFinalize(value);
				_0024lyA.Remove(typeFromHandle);
			}
		}
	}

	public static void _0024bPb<T>() where T : ISmartRef
	{
		lock (_0024KyA)
		{
			_0024APb<T>();
		}
	}

	public static void _0024BPb()
	{
		foreach (KeyValuePair<Type, SmartRefDesc> item in _0024lyA)
		{
			item.Value.Dispose();
			GC.SuppressFinalize(item.Value);
			_0024lyA.Clear();
		}
	}
}
