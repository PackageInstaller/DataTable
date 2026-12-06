using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal sealed class KBGAOOBPHBM : ENBCNMFMLEM, IDisposable
{
	private readonly LAOFCHGLIJE MNEODOOAINF;

	private readonly FILBJFEGLHE LOCOPFKAMLB;

	private readonly List<BANFNEDDEKC> LMNBHABHAPG = new List<BANFNEDDEKC>();

	private int NPILEECJMMH;

	[CompilerGenerated]
	private readonly BPFHHIAFMNM BPIDOPKGMCK__BackingField;

	[CompilerGenerated]
	private BIKKOGPIPOI NFBDFAKGNPB__BackingField = BIKKOGPIPOI.KCACOICILOO;

	public BPFHHIAFMNM BFPDEPBEOAK
	{
		[CompilerGenerated]
		get
		{
			return BPIDOPKGMCK__BackingField;
		}
	}

	public bool GNMCNKMNPBO => true;

	public BIKKOGPIPOI EFFKDAMLJAK
	{
		[CompilerGenerated]
		get
		{
			return NFBDFAKGNPB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NFBDFAKGNPB__BackingField = value;
		}
	}

	public IReadOnlyList<BANFNEDDEKC> FMFEDNIIJKP => LMNBHABHAPG;

	public MLJMBAEDINK JKBOINOLJAF
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public event Action DMHBIJDDLPH;

	public event Action<BDIKAMILMMF> BEHPELIEDGO;

	public bool NNGLBDHFJOE()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void NPDMGKJOMDO()
	{
		MNEODOOAINF.MPCNKJNKGOL(LOCOPFKAMLB.GJNEHOJGGBA ?? new List<HIHIFAFGBPG>(), LOCOPFKAMLB.FEOHJKIIAIF);
		PHGDBHECONN();
	}

	public KBGAOOBPHBM(LAOFCHGLIJE FPGEFLMBLHH, FILBJFEGLHE BLBAOLKJKLI)
	{
		MNEODOOAINF = FPGEFLMBLHH ?? throw new ArgumentNullException("model");
		LOCOPFKAMLB = BLBAOLKJKLI ?? throw new ArgumentNullException("param");
		BPIDOPKGMCK__BackingField = ((BLBAOLKJKLI.BFPDEPBEOAK == BPFHHIAFMNM.Filtered) ? BPFHHIAFMNM.Filtered : BPFHHIAFMNM.Standard);
		GIJDFLPCLKG();
	}

	private BIKKOGPIPOI EAGKNDLCJBA()
	{
		List<HIHIFAFGBPG> list = MNEODOOAINF.GCLMOCACKOK();
		int num = Math.Max(MNEODOOAINF.PPKCOOADPDG, list.Count);
		List<JFONFHECFLH> list2 = new List<JFONFHECFLH>(num);
		for (int i = 0; i < num; i++)
		{
			HIHIFAFGBPG oEDJAIAEONJ = ((i < list.Count) ? list.get_Item(i) : HIHIFAFGBPG.KCACOICILOO);
			list2.Add(new JFONFHECFLH(list2.Count, i, oEDJAIAEONJ));
		}
		return new BIKKOGPIPOI(list2, num, NPILEECJMMH);
	}

	public void BMDBLDNCHEK(PJGJFGLPGBP FLJLLILPOHI, bool GGDEDHHKGPD)
	{
	}

	private static bool HLOOCMJNJML(HIHIFAFGBPG OIAPNLFMIFI, LGKMAACCKOO CDIPFANGEPI)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OIAPNLFMIFI.KOKKEMABOMA);
		if (dataById != null)
		{
			return dataById.PAPJDGEPNMB == (int)CDIPFANGEPI;
		}
		return false;
	}

	private BIKKOGPIPOI EDHKEOGNLFC(LGKMAACCKOO CDIPFANGEPI)
	{
		List<HIHIFAFGBPG> list = MNEODOOAINF.GCLMOCACKOK();
		int num = Math.Max(MNEODOOAINF.PPKCOOADPDG, list.Count);
		List<JFONFHECFLH> list2 = new List<JFONFHECFLH>(num);
		for (int i = 0; i < num; i++)
		{
			HIHIFAFGBPG hIHIFAFGBPG = ((i < list.Count) ? list.get_Item(i) : HIHIFAFGBPG.KCACOICILOO);
			if (!hIHIFAFGBPG.AFFJPPPMDLD || hIHIFAFGBPG.DCNCKLOKFJM == JCGNEDCDKPI.Empty || HLOOCMJNJML(hIHIFAFGBPG, CDIPFANGEPI))
			{
				list2.Add(new JFONFHECFLH(list2.Count, i, hIHIFAFGBPG));
			}
		}
		return new BIKKOGPIPOI(list2, list2.Count, NPILEECJMMH);
	}

	public bool LPKGOMMPKNJ(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD, bool LCJIOMGHFNF, out EFLAOGDCAFB LALDIAJMAIA)
	{
		LALDIAJMAIA = EFLAOGDCAFB.KODJBHJJPDI;
		return false;
	}

	public void OOBMAFNFHCM()
	{
		MNEODOOAINF.BFGDLCJNHGK();
		PHGDBHECONN();
	}

	public void Dispose()
	{
	}

	public void IEMPBEBGNEE()
	{
	}

	public void ENGADFKMDHK(EFBEAHLFGJL MOCNOCHBIGD)
	{
	}

	private void GIJDFLPCLKG()
	{
		LMNBHABHAPG.Clear();
		LMNBHABHAPG.Add(new BANFNEDDEKC(0, BOGLNCMNGGG: true, LGKMAACCKOO.None));
		if (BFPDEPBEOAK != BPFHHIAFMNM.Filtered || LOCOPFKAMLB.ABBMKGJFCMM?.OINJGJLHJBD == null)
		{
			return;
		}
		HashSet<LGKMAACCKOO> hashSet = new HashSet<LGKMAACCKOO>();
		IReadOnlyList<LGKMAACCKOO> readOnlyList = LOCOPFKAMLB.ABBMKGJFCMM.OINJGJLHJBD;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (hashSet.Add(readOnlyList.get_Item(i)))
			{
				LMNBHABHAPG.Add(new BANFNEDDEKC(LMNBHABHAPG.Count, BOGLNCMNGGG: false, readOnlyList.get_Item(i)));
			}
		}
	}

	private void PHGDBHECONN()
	{
		EFFKDAMLJAK = ((NPILEECJMMH <= 0 || NPILEECJMMH >= LMNBHABHAPG.Count) ? EAGKNDLCJBA() : EDHKEOGNLFC(LMNBHABHAPG.get_Item(NPILEECJMMH).LDDHHGFEBBI));
		DMHBIJDDLPH?.Invoke();
	}

	public void IDOFOLKMKNE(int MBNIFPEAMBL)
	{
		int num = ((MBNIFPEAMBL >= 0 && MBNIFPEAMBL < LMNBHABHAPG.Count) ? MBNIFPEAMBL : 0);
		if (NPILEECJMMH != num)
		{
			NPILEECJMMH = num;
			PHGDBHECONN();
		}
	}
}
