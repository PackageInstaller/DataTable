using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

public class BLBHGGAEKLB<T> where T : new()
{
	private readonly Stack<T> FPNGIMLPIBK = new Stack<T>();

	private readonly UnityAction<T> LFCOPCIEJMO;

	private readonly UnityAction<T> IMJPDOACIHL;

	[CompilerGenerated]
	private int KDFDGDGICFN__BackingField;

	public int CPNIPIACOML
	{
		[CompilerGenerated]
		get
		{
			return KDFDGDGICFN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KDFDGDGICFN__BackingField = value;
		}
	}

	public int CMAPNAOCOPB => CPNIPIACOML - PFLIAGFMJGB;

	public int PFLIAGFMJGB => FPNGIMLPIBK.Count;

	public T GMBACJEEACH()
	{
		T val;
		if (FPNGIMLPIBK.Count == 0)
		{
			val = new T();
			CPNIPIACOML++;
		}
		else
		{
			val = FPNGIMLPIBK.Pop();
		}
		if (LFCOPCIEJMO != null)
		{
			LFCOPCIEJMO(val);
		}
		return val;
	}

	public BLBHGGAEKLB(UnityAction<T> MHPGMPHPBHH, UnityAction<T> IPEOJKKNCHC)
	{
		LFCOPCIEJMO = MHPGMPHPBHH;
		IMJPDOACIHL = IPEOJKKNCHC;
	}

	public void GCOIBHGFMOC(T FEEFMPNHIOM)
	{
		if (FPNGIMLPIBK.Count > 0 && (object)FPNGIMLPIBK.Peek() == (object)FEEFMPNHIOM)
		{
			Debug.LogError("Internal error. Trying to destroy object that is already released to pool.");
		}
		if (IMJPDOACIHL != null)
		{
			IMJPDOACIHL(FEEFMPNHIOM);
		}
		FPNGIMLPIBK.Push(FEEFMPNHIOM);
	}
}
