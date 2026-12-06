using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Events;

public class OHHPIIJNKAH<T> : CGDNNIPFMCJ.BEHNAHJDJIH where T : ACBGLJFICDH
{
	private readonly Stack<T> FPNGIMLPIBK = new Stack<T>();

	private readonly UnityAction<T, GPHNGNDLJBD> LFCOPCIEJMO;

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

	public OHHPIIJNKAH(UnityAction<T, GPHNGNDLJBD> MHPGMPHPBHH, UnityAction<T> IPEOJKKNCHC, bool FEIOEFAAIEB = true, UnityAction<T> EPBGMMNINKM = null)
	{
		LFCOPCIEJMO = MHPGMPHPBHH;
		IMJPDOACIHL = IPEOJKKNCHC;
		AOHIHPLCCAN = FEIOEFAAIEB;
		DFBGEOBBFLJ = EPBGMMNINKM;
	}

	private T GMBACJEEACH(GPHNGNDLJBD MBGNAOPMGKG)
	{
		T val;
		if (FPNGIMLPIBK.Count == 0)
		{
			val = ACBGLJFICDH.HGPBMBBLMDP<T>(MBGNAOPMGKG);
			CPNIPIACOML++;
		}
		else
		{
			val = FPNGIMLPIBK.Pop();
		}
		if (LFCOPCIEJMO != null)
		{
			LFCOPCIEJMO(val, MBGNAOPMGKG);
		}
		return val;
	}

	private void GCOIBHGFMOC(T FEEFMPNHIOM)
	{
		if (IMJPDOACIHL != null)
		{
			IMJPDOACIHL(FEEFMPNHIOM);
		}
		FPNGIMLPIBK.Push(FEEFMPNHIOM);
	}

	public T1 NEDAHPKNLFL<T1>(GPHNGNDLJBD MBGNAOPMGKG) where T1 : class
	{
		return GMBACJEEACH(MBGNAOPMGKG) as T1;
	}

	public void PAALJGMPJPF<T1>(T1 OIAPNLFMIFI) where T1 : ACBGLJFICDH
	{
		GCOIBHGFMOC(OIAPNLFMIFI as T);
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
}
