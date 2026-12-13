using System;
using System.Collections.Generic;

public static class BasicTypeMethodUtility
{
	private delegate bool TryParseDelegate<T>(string _1, out T _1);

	private delegate T BinocularOperationDelegate<T>(T _1, T _1);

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
			Add = (byte b, byte b2) => (byte)(b + b2),
			Minus = (byte b, byte b2) => (byte)(b - b2),
			Multiply = (byte b, byte b2) => (byte)(b * b2),
			Devide = (byte b, byte b2) => (byte)(b / b2),
			TryParse = byte.TryParse
		};
		m_methodHolderMap.Add(typeof(byte), value);
		MethodHolder<short> value2 = new MethodHolder<short>
		{
			Add = (short num, short num2) => (short)(num + num2),
			Minus = (short num, short num2) => (short)(num - num2),
			Multiply = (short num, short num2) => (short)(num * num2),
			Devide = (short num, short num2) => (short)(num / num2),
			TryParse = short.TryParse
		};
		m_methodHolderMap.Add(typeof(short), value2);
		MethodHolder<int> value3 = new MethodHolder<int>
		{
			Add = (int num, int num2) => num + num2,
			Minus = (int num, int num2) => num - num2,
			Multiply = (int num, int num2) => num * num2,
			Devide = (int num, int num2) => num / num2,
			TryParse = int.TryParse
		};
		m_methodHolderMap.Add(typeof(int), value3);
		MethodHolder<float> value4 = new MethodHolder<float>
		{
			Add = (float num, float num2) => num + num2,
			Minus = (float num, float num2) => num - num2,
			Multiply = (float num, float num2) => num * num2,
			Devide = (float num, float num2) => num / num2,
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
			TryParse = delegate(string text, out string reference)
			{
				reference = text;
				return true;
			}
		};
		m_methodHolderMap.Add(typeof(string), value6);
	}

	public static T Add<T>(T _1, T _1)
	{
		Type typeFromHandle = typeof(T);
		if (m_methodHolderMap.TryGetValue(typeFromHandle, out var value) && value is MethodHolder<T> { Add: not null } methodHolder)
		{
			return methodHolder.Add(_1, _1);
		}
		Debug.LogError("Not Match Add Method");
		return default;
	}

	public static T Minus<T>(T _1, T _1)
	{
		Type typeFromHandle = typeof(T);
		if (m_methodHolderMap.TryGetValue(typeFromHandle, out var value) && value is MethodHolder<T> { Minus: not null } methodHolder)
		{
			return methodHolder.Minus(_1, _1);
		}
		Debug.LogError("Not Match Minus Method");
		return default;
	}

	public static T Multiply<T>(T _1, T _1)
	{
		Type typeFromHandle = typeof(T);
		if (m_methodHolderMap.TryGetValue(typeFromHandle, out var value) && value is MethodHolder<T> { Multiply: not null } methodHolder)
		{
			return methodHolder.Multiply(_1, _1);
		}
		Debug.LogError("Not Match Multiply Method");
		return default;
	}

	public static T Devide<T>(T _1, T _1)
	{
		Type typeFromHandle = typeof(T);
		if (m_methodHolderMap.TryGetValue(typeFromHandle, out var value) && value is MethodHolder<T> { Devide: not null } methodHolder)
		{
			return methodHolder.Devide(_1, _1);
		}
		Debug.LogError("Not Match Devide Method");
		return default;
	}

	public static bool TryParse<T>(string _1, out T _1)
	{
		Type typeFromHandle = typeof(T);
		if (m_methodHolderMap.TryGetValue(typeFromHandle, out var value) && value is MethodHolder<T> { TryParse: not null } methodHolder)
		{
			return methodHolder.TryParse(_1, out _1);
		}
		_1 = default;
		return false;
	}
}
