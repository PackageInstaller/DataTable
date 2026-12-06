using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Events;

public class KKFDPMGGGEB<T> : CIOJINGFKPP.BHILGAOGCLO where T : CJPBKHCEOHB
{
	private readonly Stack<T> FPNGIMLPIBK = new Stack<T>();

	private readonly UnityAction<T> LFCOPCIEJMO;

	private readonly UnityAction<T> IMJPDOACIHL;

	private readonly UnityAction<T> DFBGEOBBFLJ;

	private readonly bool AOHIHPLCCAN = true;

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

	public void PAALJGMPJPF<T1>(T1 OIAPNLFMIFI) where T1 : CJPBKHCEOHB
	{
		GCOIBHGFMOC(OIAPNLFMIFI as T);
	}

	public T1 NEDAHPKNLFL<T1>() where T1 : class
	{
		return GMBACJEEACH() as T1;
	}

	public void BGEOHDGJPOC()
	{
		foreach (T item in FPNGIMLPIBK)
		{
			if (DFBGEOBBFLJ != null)
			{
				DFBGEOBBFLJ(item);
			}
		}
		FPNGIMLPIBK.Clear();
	}

	public KKFDPMGGGEB(UnityAction<T> MHPGMPHPBHH, UnityAction<T> IPEOJKKNCHC, bool FEIOEFAAIEB = true, UnityAction<T> EPBGMMNINKM = null)
	{
		LFCOPCIEJMO = MHPGMPHPBHH;
		IMJPDOACIHL = IPEOJKKNCHC;
		AOHIHPLCCAN = FEIOEFAAIEB;
		DFBGEOBBFLJ = EPBGMMNINKM;
	}

	private void GCOIBHGFMOC(T FEEFMPNHIOM)
	{
		if (IMJPDOACIHL != null)
		{
			IMJPDOACIHL(FEEFMPNHIOM);
		}
		FPNGIMLPIBK.Push(FEEFMPNHIOM);
	}

	private T GMBACJEEACH()
	{
		T val;
		if (FPNGIMLPIBK.Count == 0)
		{
			val = LJPNCGEALGD.CPHAJOBJLKL<T>();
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
}
