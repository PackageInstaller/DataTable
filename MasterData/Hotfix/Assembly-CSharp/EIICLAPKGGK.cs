using System;
using System.Collections.Generic;
using Google.Protobuf;
using Sirenix.Utilities;
using UnityEngine;

public class EIICLAPKGGK<T> : JKHAHIFBEIO where T : IMessage
{
	private readonly HashSet<Action<T>> BAGFIFOMEOC = new HashSet<Action<T>>();

	private readonly HashSet<Action<T>> MLPCEJPOCCE = new HashSet<Action<T>>();

	private Type PAPJDGEPNMB;

	public Type HAEBHBFGACH()
	{
		return PAPJDGEPNMB;
	}

	public EIICLAPKGGK()
	{
		PAPJDGEPNMB = typeof(T);
	}

	public bool ACICCCDGLIF()
	{
		return BAGFIFOMEOC.Count <= 0;
	}

	public void AIBANLGPMHI(ushort NFOHGCDNEBN, IMessage DKMPBDOFJNA)
	{
		MLPCEJPOCCE.Clear();
		MLPCEJPOCCE.AddRange(BAGFIFOMEOC);
		foreach (Action<T> item in MLPCEJPOCCE)
		{
			try
			{
				item((T)DKMPBDOFJNA);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex);
				Debug.LogError(ex.StackTrace);
			}
		}
		MLPCEJPOCCE.Clear();
	}

	public void NIJCKENBIHJ()
	{
		BAGFIFOMEOC.Clear();
		MLPCEJPOCCE.Clear();
	}

	public void HKDJHDEHFAH(Action<T> KIEJJIILIIG)
	{
		BAGFIFOMEOC.Remove(KIEJJIILIIG);
	}

	public void HBADCEFODGB(Action<T> MGBCKFCODLG)
	{
		BAGFIFOMEOC.Add(MGBCKFCODLG);
	}
}
