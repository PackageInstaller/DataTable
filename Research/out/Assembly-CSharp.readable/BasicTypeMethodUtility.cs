using System;
using System.Collections.Generic;

public static class BasicTypeMethodUtility
{
	private delegate bool TryParseDelegate<T>(string p1, out T p2);

	private delegate T BinocularOperationDelegate<T>(T p1, T p2);

	private class MethodHolder
	{
	}

	private class MethodHolder<T> : MethodHolder
	{
		public BinocularOperationDelegate<T> Add;

		public BinocularOperationDelegate<T> Minus;

		public BinocularOperationDelegate<T> Multiply;

		public BinocularOperationDelegate<T> Devide;

		public TryParseDelegate<T> TryParse;
	}

	private static Dictionary<Type, MethodHolder> m_methodHolderMap;

	static BasicTypeMethodUtility()
	{
		m_methodHolderMap = new Dictionary<Type, MethodHolder>();
		MethodHolder<byte> value = new MethodHolder<byte>
		{
			Add = (byte p1, byte p2) => (byte)(p1 + p2),
			Minus = (byte p1, byte p2) => (byte)(p1 - p2),
			Multiply = (byte p1, byte p2) => (byte)(p1 * p2),
			Devide = (byte p1, byte p2) => (byte)(p1 / p2),
			TryParse = byte.TryParse
		};
		m_methodHolderMap.Add(typeof(byte), value);
		MethodHolder<short> value2 = new MethodHolder<short>
		{
			Add = (short p1, short p2) => (short)(p1 + p2),
			Minus = (short p1, short p2) => (short)(p1 - p2),
			Multiply = (short p1, short p2) => (short)(p1 * p2),
			Devide = (short p1, short p2) => (short)(p1 / p2),
			TryParse = short.TryParse
		};
		m_methodHolderMap.Add(typeof(short), value2);
		MethodHolder<int> value3 = new MethodHolder<int>
		{
			Add = (int p1, int p2) => p1 + p2,
			Minus = (int p1, int p2) => p1 - p2,
			Multiply = (int p1, int p2) => p1 * p2,
			Devide = (int p1, int p2) => p1 / p2,
			TryParse = int.TryParse
		};
		m_methodHolderMap.Add(typeof(int), value3);
		MethodHolder<float> value4 = new MethodHolder<float>
		{
			Add = (float p1, float p2) => p1 + p2,
			Minus = (float p1, float p2) => p1 - p2,
			Multiply = (float p1, float p2) => p1 * p2,
			Devide = (float p1, float p2) => p1 / p2,
			TryParse = float.TryParse
		};
		m_methodHolderMap.Add(typeof(float), value4);
		MethodHolder<bool> value5 = new MethodHolder<bool>
		{
			TryParse = bool.TryParse
		};
		m_methodHolderMap.Add(typeof(bool), value5);
		MethodHolder<string> value6 = new MethodHolder<string>
		{
			TryParse = delegate(string p1, out string p2)
			{
				p2 = p1;
				return true;
			}
		};
		m_methodHolderMap.Add(typeof(string), value6);
	}

	public static T Add<T>(T p1, T p2)
	{
		Type typeFromHandle = typeof(T);
		if (m_methodHolderMap.TryGetValue(typeFromHandle, out var value) && value is MethodHolder<T> { Add: not null } methodHolder)
		{
			return methodHolder.Add(p1, p2);
		}
		Debug.LogError("Not Match Add Method");
		return default;
	}

	public static T Minus<T>(T p1, T p2)
	{
		Type typeFromHandle = typeof(T);
		if (m_methodHolderMap.TryGetValue(typeFromHandle, out var value) && value is MethodHolder<T> { Minus: not null } methodHolder)
		{
			return methodHolder.Minus(p1, p2);
		}
		Debug.LogError("Not Match Minus Method");
		return default;
	}

	public static T Multiply<T>(T p1, T p2)
	{
		Type typeFromHandle = typeof(T);
		if (m_methodHolderMap.TryGetValue(typeFromHandle, out var value) && value is MethodHolder<T> { Multiply: not null } methodHolder)
		{
			return methodHolder.Multiply(p1, p2);
		}
		Debug.LogError("Not Match Multiply Method");
		return default;
	}

	public static T Devide<T>(T p1, T p2)
	{
		Type typeFromHandle = typeof(T);
		if (m_methodHolderMap.TryGetValue(typeFromHandle, out var value) && value is MethodHolder<T> { Devide: not null } methodHolder)
		{
			return methodHolder.Devide(p1, p2);
		}
		Debug.LogError("Not Match Devide Method");
		return default;
	}

	public static bool TryParse<T>(string p1, out T p2)
	{
		Type typeFromHandle = typeof(T);
		if (m_methodHolderMap.TryGetValue(typeFromHandle, out var value) && value is MethodHolder<T> { TryParse: not null } methodHolder)
		{
			return methodHolder.TryParse(p1, out p2);
		}
		p2 = default;
		return false;
	}
}
