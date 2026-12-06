using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class NGGEOGHOAMJ
{
	[CompilerGenerated]
	private sealed class LBEPCAICMMG
	{
		public Func<IBCPBDJJIII, bool> checkSkip;

		internal bool GMMAJONCEAN(OKMMHFIAJCK x)
		{
			return checkSkip(x.MDIGJKCMJOO);
		}

		public LBEPCAICMMG()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private readonly List<OKMMHFIAJCK> FDCGPEFGDAA = new List<OKMMHFIAJCK>();

	private readonly List<OKMMHFIAJCK> FFIGLKJPCAN = new List<OKMMHFIAJCK>();

	private readonly List<OKMMHFIAJCK> LGNKCMMOFGJ = new List<OKMMHFIAJCK>();

	internal bool EBJAOEJNLKB => FFIGLKJPCAN.Count > 0;

	internal bool KDGDGAELGDH
	{
		get
		{
			FMGNHGNFHEM();
			return FFIGLKJPCAN.Exists((OKMMHFIAJCK x) => x.MDIGJKCMJOO.DJHHFAMNNKE());
		}
	}

	internal bool IJEKBMJGFIP
	{
		get
		{
			FMGNHGNFHEM();
			return FFIGLKJPCAN.Exists((OKMMHFIAJCK x) => x.MDIGJKCMJOO.JDPOLIKMJHA());
		}
	}

	internal bool LGOHHLJIHPB
	{
		get
		{
			FMGNHGNFHEM();
			return FFIGLKJPCAN.Exists((OKMMHFIAJCK x) => x.MDIGJKCMJOO.LGOHHLJIHPB());
		}
	}

	internal bool MBPJCLJFKBB
	{
		get
		{
			FMGNHGNFHEM();
			return FFIGLKJPCAN.Exists((OKMMHFIAJCK x) => x.MDIGJKCMJOO.HILHKAPLEEK());
		}
	}

	internal void NIJCKENBIHJ()
	{
		FICJMDBLMIP(FDCGPEFGDAA);
		FICJMDBLMIP(FFIGLKJPCAN);
	}

	internal void KADNFNPADPD(OKMMHFIAJCK IPGDKGJKDNO)
	{
		IBCPBDJJIII iBCPBDJJIII = IPGDKGJKDNO.MDIGJKCMJOO;
		if (iBCPBDJJIII == IBCPBDJJIII.NoWait)
		{
			FDCGPEFGDAA.Add(IPGDKGJKDNO);
		}
		else
		{
			FFIGLKJPCAN.Add(IPGDKGJKDNO);
		}
	}

	public void FJOCMMNDKMC(KFLHJODDAMO KABEFJGNOMD)
	{
		IDCJEFGNGKJ(KABEFJGNOMD, (IBCPBDJJIII x) => x.LIJOAOJALPC());
	}

	private void FMGNHGNFHEM()
	{
		LGNKCMMOFGJ.Clear();
		foreach (OKMMHFIAJCK item in FFIGLKJPCAN)
		{
			if (item is IHPELMMAHMM iHPELMMAHMM && !iHPELMMAHMM.FMGNHGNFHEM())
			{
				LGNKCMMOFGJ.Add(item);
			}
		}
		if (LGNKCMMOFGJ.Count <= 0)
		{
			return;
		}
		foreach (OKMMHFIAJCK item2 in LGNKCMMOFGJ)
		{
			JJPONLIDOIB(item2);
		}
		LGNKCMMOFGJ.Clear();
	}

	public void CCOCDGFBIMA(KFLHJODDAMO KABEFJGNOMD)
	{
		IDCJEFGNGKJ(KABEFJGNOMD, (IBCPBDJJIII x) => x.EIJKDBLJOLO());
	}

	private void IDCJEFGNGKJ(KFLHJODDAMO KABEFJGNOMD, Func<IBCPBDJJIII, bool> IJOKEBMGOBK, Type PAPJDGEPNMB = null, string LOFOELMBDBM = "")
	{
		LBEPCAICMMG CS_0024_003C_003E8__locals3 = new LBEPCAICMMG();
		CS_0024_003C_003E8__locals3.checkSkip = IJOKEBMGOBK;
		if (!FFIGLKJPCAN.Exists((OKMMHFIAJCK x) => CS_0024_003C_003E8__locals3.checkSkip(x.MDIGJKCMJOO)))
		{
			return;
		}
		foreach (OKMMHFIAJCK item in new List<OKMMHFIAJCK>(FFIGLKJPCAN))
		{
			if (!CS_0024_003C_003E8__locals3.checkSkip(item.MDIGJKCMJOO) || (!string.IsNullOrEmpty(LOFOELMBDBM) && (!(item is NCDKOHLJIPH nCDKOHLJIPH) || !(nCDKOHLJIPH.MOLMKCBPIAH == LOFOELMBDBM)) && (!(item is LMAMHBFIKOB lMAMHBFIKOB) || !(lMAMHBFIKOB.MOLMKCBPIAH == LOFOELMBDBM)) && (!(item is PBINHGHLLLJ pBINHGHLLLJ) || !(pBINHGHLLLJ.MOLMKCBPIAH == LOFOELMBDBM)) && (!(item is MNAKGPBMBPB mNAKGPBMBPB) || !(mNAKGPBMBPB.MOLMKCBPIAH == LOFOELMBDBM))))
			{
				continue;
			}
			if (item is OMDCCKLOHJH oMDCCKLOHJH)
			{
				if (PAPJDGEPNMB != null)
				{
					if (PAPJDGEPNMB.IsInstanceOfType(oMDCCKLOHJH))
					{
						oMDCCKLOHJH.POMKIPKGIOE(KABEFJGNOMD, this);
					}
				}
				else
				{
					oMDCCKLOHJH.POMKIPKGIOE(KABEFJGNOMD, this);
				}
			}
			else
			{
				Debug.LogErrorFormat("command {0} is not skippable effect", item.BJHIGAPDGBP);
			}
		}
	}

	public void NDKIIAFCDHG(KFLHJODDAMO KABEFJGNOMD)
	{
		IDCJEFGNGKJ(KABEFJGNOMD, (IBCPBDJJIII x) => x.BGJLAEEOFPF());
	}

	private void FICJMDBLMIP(List<OKMMHFIAJCK> JPFCMHEDDEJ)
	{
		foreach (OKMMHFIAJCK item in JPFCMHEDDEJ)
		{
			IFOCKJKPINH(item);
		}
		JPFCMHEDDEJ.Clear();
	}

	public void HJBHOLHDOOF(KFLHJODDAMO KABEFJGNOMD, Type PAPJDGEPNMB = null, string LOFOELMBDBM = "")
	{
		IDCJEFGNGKJ(KABEFJGNOMD, (IBCPBDJJIII x) => x.CHNPMKAMKOE(), PAPJDGEPNMB, LOFOELMBDBM);
	}

	private void IFOCKJKPINH(OKMMHFIAJCK IPGDKGJKDNO)
	{
		if (IPGDKGJKDNO is OMDCCKLOHJH oMDCCKLOHJH)
		{
			oMDCCKLOHJH.AEOAGCEGMOL();
		}
	}

	internal void JJPONLIDOIB(OKMMHFIAJCK IPGDKGJKDNO)
	{
		IFOCKJKPINH(IPGDKGJKDNO);
		IBCPBDJJIII iBCPBDJJIII = IPGDKGJKDNO.MDIGJKCMJOO;
		if (iBCPBDJJIII == IBCPBDJJIII.NoWait)
		{
			FDCGPEFGDAA.Remove(IPGDKGJKDNO);
		}
		else
		{
			FFIGLKJPCAN.Remove(IPGDKGJKDNO);
		}
	}
}
