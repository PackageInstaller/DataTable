using System;
using System.Collections.Generic;

public class GHPAIMFKNDG
{
	private static readonly GHPAIMFKNDG EJIPFLGMOAG = new GHPAIMFKNDG();

	private readonly Dictionary<Type, HOOECKGLHMD> DEHAIJDEGFJ = new Dictionary<Type, HOOECKGLHMD>();

	public T JCHGNBBGDJO<T>() where T : HOOECKGLHMD
	{
		if (!DEHAIJDEGFJ.TryGetValue(typeof(T), out var value))
		{
			return default;
		}
		return (T)value;
	}

	public void JEKAPBCHDAD<T>() where T : HOOECKGLHMD, new()
	{
		DEHAIJDEGFJ.Add(typeof(T), new T());
	}

	public static T GMBACJEEACH<T>() where T : HOOECKGLHMD
	{
		return EJIPFLGMOAG.JCHGNBBGDJO<T>();
	}

	public T CFEKDIEIMEL<T>() where T : HOOECKGLHMD, new()
	{
		Type typeFromHandle = typeof(T);
		if (DEHAIJDEGFJ.TryGetValue(typeFromHandle, out var value))
		{
			return (T)value;
		}
		T val = new T();
		DEHAIJDEGFJ.Add(typeFromHandle, val);
		return val;
	}

	public static void HBADCEFODGB<T>() where T : HOOECKGLHMD, new()
	{
		EJIPFLGMOAG.JEKAPBCHDAD<T>();
	}
}
