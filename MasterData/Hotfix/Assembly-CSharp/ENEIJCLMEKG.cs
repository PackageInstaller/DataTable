using System;
using System.Collections.Generic;
using UnityEngine;

public class ENEIJCLMEKG
{
	private Dictionary<Type, int> OBPKJALOKEN;

	private readonly Dictionary<(Type, ulong), int> AOIEEGPEIGB = new Dictionary<(Type, ulong), int>();

	public bool PIGBKLHFGHF(Type JJHIEGJDPCP)
	{
		if (!OBPKJALOKEN.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return false;
		}
		return value > 0;
	}

	public void OOGLEBGMADC<T>(T GIANBBJADPH)
	{
		Type type = GIANBBJADPH.GetType();
		OOGLEBGMADC(type);
	}

	public void JOBCIFKDCAJ<T>()
	{
		Type typeFromHandle = typeof(T);
		JOBCIFKDCAJ(typeFromHandle);
	}

	public bool PIGBKLHFGHF<T>()
	{
		Type typeFromHandle = typeof(T);
		return PIGBKLHFGHF(typeFromHandle);
	}

	public void JOBCIFKDCAJ<T>(T GIANBBJADPH)
	{
		Type type = GIANBBJADPH.GetType();
		JOBCIFKDCAJ(type);
	}

	public void DLKGHFNBBEP()
	{
		OBPKJALOKEN?.Clear();
		AOIEEGPEIGB.Clear();
	}

	public bool PIGBKLHFGHF(Type JJHIEGJDPCP, ulong CMJDCPKEEFP)
	{
		if (CMJDCPKEEFP == 0L)
		{
			return PIGBKLHFGHF(JJHIEGJDPCP);
		}
		if (AOIEEGPEIGB.TryGetValue((JJHIEGJDPCP, CMJDCPKEEFP), out var value))
		{
			return value > 0;
		}
		return false;
	}

	public void OOGLEBGMADC<T>()
	{
		Type typeFromHandle = typeof(T);
		OOGLEBGMADC(typeFromHandle);
	}

	public void OOGLEBGMADC(Type JJHIEGJDPCP)
	{
		if (OBPKJALOKEN.TryGetValue(JJHIEGJDPCP, out var value))
		{
			OBPKJALOKEN.set_Item(JJHIEGJDPCP, value + 1);
		}
		else
		{
			OBPKJALOKEN.Add(JJHIEGJDPCP, 1);
		}
	}

	public void JOBCIFKDCAJ(Type JJHIEGJDPCP)
	{
		if (OBPKJALOKEN.TryGetValue(JJHIEGJDPCP, out var value))
		{
			OBPKJALOKEN.set_Item(JJHIEGJDPCP, Mathf.Max(0, value - 1));
		}
	}

	public void OOGLEBGMADC(Type JJHIEGJDPCP, ulong CMJDCPKEEFP)
	{
		OOGLEBGMADC(JJHIEGJDPCP);
		if (CMJDCPKEEFP != 0L)
		{
			(Type, ulong) key = (JJHIEGJDPCP, CMJDCPKEEFP);
			AOIEEGPEIGB.TryGetValue(key, out var value);
			AOIEEGPEIGB.set_Item(key, value + 1);
		}
	}

	public bool PIGBKLHFGHF<T>(T GIANBBJADPH)
	{
		return PIGBKLHFGHF(GIANBBJADPH.GetType());
	}

	public void JOBCIFKDCAJ(Type JJHIEGJDPCP, ulong CMJDCPKEEFP)
	{
		JOBCIFKDCAJ(JJHIEGJDPCP);
		if (CMJDCPKEEFP == 0L)
		{
			return;
		}
		(Type, ulong) key = (JJHIEGJDPCP, CMJDCPKEEFP);
		if (AOIEEGPEIGB.TryGetValue(key, out var value))
		{
			if (value <= 1)
			{
				AOIEEGPEIGB.Remove(key);
			}
			else
			{
				AOIEEGPEIGB.set_Item(key, value - 1);
			}
		}
	}

	public ENEIJCLMEKG()
	{
		OBPKJALOKEN = new Dictionary<Type, int>(10);
	}
}
