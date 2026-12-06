using System.Collections.Generic;
using UnityEngine;

internal class ELJJJOBCDNJ : ACBGLJFICDH
{
	private List<string> KBDNCBAAOBL = new List<string>();

	public override string BJHIGAPDGBP => "InitMessageWindow";

	public override void IOBOFNIBBHM(MMKGLALANDI JPOCADNPBHI)
	{
		if (KBDNCBAAOBL.Count > 0)
		{
			JPOCADNPBHI.BMAHFCFBKPA(this, KBDNCBAAOBL.get_Item(0));
		}
	}

	protected override void EPAEMFLAKDN()
	{
		if (!LNKLGJANIII(MINCEENPJJJ.Arg1))
		{
			FJLDOCFDGON(HILPMNCFCDD<string>(MINCEENPJJJ.Arg1));
		}
		if (!LNKLGJANIII(MINCEENPJJJ.Arg2))
		{
			FJLDOCFDGON(HILPMNCFCDD<string>(MINCEENPJJJ.Arg2));
		}
		if (!LNKLGJANIII(MINCEENPJJJ.Arg3))
		{
			FJLDOCFDGON(HILPMNCFCDD<string>(MINCEENPJJJ.Arg3));
		}
		if (!LNKLGJANIII(MINCEENPJJJ.Arg4))
		{
			FJLDOCFDGON(HILPMNCFCDD<string>(MINCEENPJJJ.Arg4));
		}
		if (!LNKLGJANIII(MINCEENPJJJ.Arg5))
		{
			FJLDOCFDGON(HILPMNCFCDD<string>(MINCEENPJJJ.Arg5));
		}
		if (!LNKLGJANIII(MINCEENPJJJ.Arg6))
		{
			FJLDOCFDGON(HILPMNCFCDD<string>(MINCEENPJJJ.Arg6));
		}
		if (KBDNCBAAOBL.Count <= 0)
		{
			Debug.LogError(FADEOMNNLEI("Not set data in this command"));
		}
	}

	public override void MLPLHOKHBLE(KFLHJODDAMO KABEFJGNOMD)
	{
		KABEFJGNOMD.COICFJGIJMP.ACNNEIDEMEK(KBDNCBAAOBL);
		KABEFJGNOMD.COICFJGIJMP.MODMDEEDHKF(KABEFJGNOMD.HFHHKHIGFJG.EAOMKDJPILG.HNKAOIJFNPJ);
	}

	private void FJLDOCFDGON(string LOFOELMBDBM)
	{
		if (KBDNCBAAOBL.Contains(LOFOELMBDBM))
		{
			Debug.LogError(FADEOMNNLEI(LOFOELMBDBM + " is duplicated. You cannot use the same message windows name more than once."));
		}
		else
		{
			KBDNCBAAOBL.Add(LOFOELMBDBM);
		}
	}
}
