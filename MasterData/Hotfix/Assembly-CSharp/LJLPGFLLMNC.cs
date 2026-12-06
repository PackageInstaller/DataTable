using System;
using System.Collections.Generic;
using LogEngine;
using UnityEngine;

public class LJLPGFLLMNC
{
	private Dictionary<Type, int> OBPKJALOKEN;

	public void OOGLEBGMADC<T>(T GIANBBJADPH)
	{
		Type type = GIANBBJADPH.GetType();
		OOGLEBGMADC(type);
	}

	public void DLKGHFNBBEP()
	{
		OBPKJALOKEN?.Clear();
	}

	public void JOBCIFKDCAJ<T>()
	{
		Type typeFromHandle = typeof(T);
		JOBCIFKDCAJ(typeFromHandle);
	}

	public void JOBCIFKDCAJ<T>(T GIANBBJADPH)
	{
		Type type = GIANBBJADPH.GetType();
		JOBCIFKDCAJ(type);
	}

	public void OOGLEBGMADC<T>()
	{
		Type typeFromHandle = typeof(T);
		OOGLEBGMADC(typeFromHandle);
	}

	public LJLPGFLLMNC()
	{
		OBPKJALOKEN = new Dictionary<Type, int>(10);
	}

	public void OOGLEBGMADC(Type JJHIEGJDPCP)
	{
		if (OBPKJALOKEN.TryGetValue(JJHIEGJDPCP, out var value))
		{
			if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.TestDzOperationCounterTest))
			{
				LoggerHelper.Error($"AddCount key = {JJHIEGJDPCP} count = {value + 1}");
			}
			OBPKJALOKEN.set_Item(JJHIEGJDPCP, value + 1);
		}
		else
		{
			if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.TestDzOperationCounterTest))
			{
				LoggerHelper.Error($"AddCount key = {JJHIEGJDPCP} count = {1}");
			}
			OBPKJALOKEN.Add(JJHIEGJDPCP, 1);
		}
	}

	public bool PIGBKLHFGHF(Type JJHIEGJDPCP)
	{
		if (!OBPKJALOKEN.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return false;
		}
		return value > 0;
	}

	public bool PIGBKLHFGHF<T>(T GIANBBJADPH)
	{
		return PIGBKLHFGHF(GIANBBJADPH.GetType());
	}

	public bool PIGBKLHFGHF<T>()
	{
		Type typeFromHandle = typeof(T);
		return PIGBKLHFGHF(typeFromHandle);
	}

	public void JOBCIFKDCAJ(Type JJHIEGJDPCP)
	{
		if (OBPKJALOKEN.TryGetValue(JJHIEGJDPCP, out var value))
		{
			if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.TestDzOperationCounterTest))
			{
				LoggerHelper.Error($"RemoveCount key = {JJHIEGJDPCP} count = {value - 1}");
			}
			OBPKJALOKEN.set_Item(JJHIEGJDPCP, Mathf.Max(0, value - 1));
		}
	}
}
