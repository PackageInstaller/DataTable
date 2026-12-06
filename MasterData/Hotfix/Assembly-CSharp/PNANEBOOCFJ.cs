using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public abstract class PNANEBOOCFJ<T> : OEAGIBBDLKP where T : class, NDMEFIEPICG
{
	[CompilerGenerated]
	private bool PFGJFAMGNLL__BackingField;

	public bool GLBFHMAHIOA;

	[CompilerGenerated]
	private readonly T[] GNHAFPAMNLL__BackingField;

	private readonly BLGADEKLELK DOELOLPEPAN;

	private int KMFHLJJDFJB;

	private readonly HashSet<(T, int)> BDFCOLAPMEF = new HashSet<(T, int)>();

	private readonly HashSet<int> BMPEEOGNBIB = new HashSet<int>();

	private bool BDFHDEPJCGB;

	private float NPDBEOPOKEE;

	private int DECIIENCJNM;

	private readonly PDPOANLINBL KIDJCHGPDLB = new PDPOANLINBL();

	private float CDMIAOFBDMH;

	private bool GPFEPGDPNCG;

	private readonly global::NNGAJBJFMID<T> NLPFHNLNHFD = new global::NNGAJBJFMID<T>();

	public bool JHPBPHNNDNB
	{
		[CompilerGenerated]
		get
		{
			return PFGJFAMGNLL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PFGJFAMGNLL__BackingField = value;
		}
	}

	public bool NPOHMLBCFBN
	{
		get
		{
			if (GLBFHMAHIOA)
			{
				return BDFHDEPJCGB;
			}
			return false;
		}
	}

	public T[] OEJMCBJKCPO
	{
		[CompilerGenerated]
		get
		{
			return GNHAFPAMNLL__BackingField;
		}
	}

	public uint NAKNOBCJGGE
	{
		get
		{
			if (DOELOLPEPAN != null)
			{
				return DOELOLPEPAN.DECAHODEMEC;
			}
			return 0u;
		}
	}

	public bool IEDGOOKHOJJ => NLPFHNLNHFD.IEDGOOKHOJJ;

	public void HEMFGMIPNJM()
	{
		DECIIENCJNM = 0;
		BDFHDEPJCGB = false;
		NPDBEOPOKEE = 0f;
		GLBFHMAHIOA = false;
		CDMIAOFBDMH = 0f;
		GPFEPGDPNCG = false;
	}

	protected bool OCKGAKBIJOF(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= OEJMCBJKCPO.Length)
		{
			return false;
		}
		return OEJMCBJKCPO[JFDBEBMJNEE] != null;
	}

	public void KPODEDMCDEI(float PHLIBECGKMO)
	{
		if (DOELOLPEPAN is NOIBENINIII nOIBENINIII)
		{
			nOIBENINIII.GDJMINFENFG();
		}
		bool hGALAFKONKA = DOELOLPEPAN == null || DOELOLPEPAN.IICLBAHAHAP;
		if (GLBFHMAHIOA)
		{
			ONKDLCEDHLC(hGALAFKONKA, PHLIBECGKMO);
			return;
		}
		BDFHDEPJCGB = false;
		NPDBEOPOKEE = 0f;
		if (!LMIPJELEKAO(ref PHLIBECGKMO, out var MANBMCLDGGB, out var HOKDGFABHGI))
		{
			return;
		}
		KMFHLJJDFJB++;
		List<global::NNGAJBJFMID<T>.GFDMHHNOIHC> fGFHAJONKFJ = NLPFHNLNHFD.FGFHAJONKFJ;
		for (int i = 0; i < fGFHAJONKFJ.Count; i++)
		{
			global::NNGAJBJFMID<T>.GFDMHHNOIHC AKOPIEPIMGE = fGFHAJONKFJ.get_Item(i);
			bool flag = AKOPIEPIMGE.IGIDACAHJMJ == FAPGAHMFBAD.EveryFrame;
			if ((MANBMCLDGGB || flag) && HDAEKGAKDGL(in AKOPIEPIMGE, hGALAFKONKA))
			{
				HEKHPDNAFMB(AKOPIEPIMGE.ALGOJEBBBGM, flag ? HOKDGFABHGI : PHLIBECGKMO);
			}
		}
		KMFHLJJDFJB--;
	}

	public PNANEBOOCFJ(uint NLLMELHCOKN, BLGADEKLELK DKCCIKDMMLJ)
	{
		GNHAFPAMNLL__BackingField = new T[NLLMELHCOKN];
		DOELOLPEPAN = DKCCIKDMMLJ;
	}

	public void GCOIBHGFMOC()
	{
		for (int num = OEJMCBJKCPO.Length - 1; num >= 0; num--)
		{
			if (OEJMCBJKCPO[num] != null)
			{
				try
				{
					OEJMCBJKCPO[num].GCOIBHGFMOC();
				}
				catch (Exception ex)
				{
					ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
				}
			}
		}
		for (int num2 = OEJMCBJKCPO.Length - 1; num2 >= 0; num2--)
		{
			OEJMCBJKCPO[num2] = null;
		}
		NLPFHNLNHFD.NIJCKENBIHJ();
	}

	public void ABDJHMBFMBN(bool DOPNDNCHIAB)
	{
		JHPBPHNNDNB = DOPNDNCHIAB;
	}

	public void DJGIEFHKCNL<TCom, TArg0, TArg1, TArg2>(Action<TCom, TArg0, TArg1, TArg2> EKKHGACDHMG, TArg0 EEFOLGDBFGN, TArg1 AJHOHMNKFJH, TArg2 MHKAFCPGLBK)
	{
		T[] array = OEJMCBJKCPO;
		foreach (T val in array)
		{
			if (val == null || !val.JHPBPHNNDNB)
			{
				continue;
			}
			try
			{
				if (val is TCom arg)
				{
					EKKHGACDHMG(arg, EEFOLGDBFGN, AJHOHMNKFJH, MHKAFCPGLBK);
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
	}

	public void EEOPEAFLOCC()
	{
		T[] array = OEJMCBJKCPO;
		for (int i = 0; i < array.Length; i++)
		{
			array[i]?.LPGHBBNLIFA();
		}
		array = OEJMCBJKCPO;
		for (int i = 0; i < array.Length; i++)
		{
			array[i]?.OBAPCDIOEOH();
		}
	}

	public void DFHMICABFCG(int KHKDIAMAGGA)
	{
		KIDJCHGPDLB.NAJPKLLCJNM(KHKDIAMAGGA);
		CDMIAOFBDMH = 0f;
		GPFEPGDPNCG = false;
	}

	protected T HFDJAMHIMAA(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= OEJMCBJKCPO.Length)
		{
			return null;
		}
		return OEJMCBJKCPO[JFDBEBMJNEE];
	}

	public void DJGIEFHKCNL<TCom, TArg0>(Action<TCom, TArg0> EKKHGACDHMG, TArg0 EEFOLGDBFGN)
	{
		T[] array = OEJMCBJKCPO;
		foreach (T val in array)
		{
			if (val == null || !val.JHPBPHNNDNB)
			{
				continue;
			}
			try
			{
				if (val is TCom arg)
				{
					EKKHGACDHMG(arg, EEFOLGDBFGN);
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
	}

	public void GGIBDDDELEI(uint OHIEAEDCIGB, uint CPMIKNACCMH, BOEFODNBNIH GPFGOBALKKM = BOEFODNBNIH.All)
	{
		List<global::NNGAJBJFMID<T>.GFDMHHNOIHC> gBMHCPCIPAJ = NLPFHNLNHFD.GBMHCPCIPAJ;
		if (GLBFHMAHIOA)
		{
			if (GPFGOBALKKM != BOEFODNBNIH.SpreadOnly && CPMIKNACCMH != 0 && DOELOLPEPAN is NOIBENINIII { HCGBDHCOGDF: not false, NPNJFEFMCEN: { } nPNJFEFMCEN })
			{
				nPNJFEFMCEN.AICGDHBOOMO(OHIEAEDCIGB, CPMIKNACCMH);
			}
		}
		else
		{
			if (CPMIKNACCMH == 0 || gBMHCPCIPAJ.Count == 0)
			{
				return;
			}
			bool hGALAFKONKA = DOELOLPEPAN == null || DOELOLPEPAN.IICLBAHAHAP;
			KMFHLJJDFJB++;
			for (int i = 0; i < gBMHCPCIPAJ.Count; i++)
			{
				global::NNGAJBJFMID<T>.GFDMHHNOIHC AKOPIEPIMGE = gBMHCPCIPAJ.get_Item(i);
				bool flag = AKOPIEPIMGE.IGIDACAHJMJ == FAPGAHMFBAD.SpreadInSeqWindow;
				bool num;
				if (GPFGOBALKKM != BOEFODNBNIH.Immediate)
				{
					if (GPFGOBALKKM != BOEFODNBNIH.SpreadOnly)
					{
						goto IL_00a5;
					}
					num = !flag;
				}
				else
				{
					num = flag;
				}
				if (num)
				{
					continue;
				}
				goto IL_00a5;
				IL_00a5:
				if (HDAEKGAKDGL(in AKOPIEPIMGE, hGALAFKONKA))
				{
					try
					{
						AKOPIEPIMGE.HGHBNPOAOEP.AICGDHBOOMO(OHIEAEDCIGB, CPMIKNACCMH);
					}
					catch (Exception ex)
					{
						ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
					}
				}
			}
			KMFHLJJDFJB--;
		}
	}

	private bool HDAEKGAKDGL(in global::NNGAJBJFMID<T>.GFDMHHNOIHC AKOPIEPIMGE, bool HGALAFKONKA)
	{
		if (OEJMCBJKCPO[AKOPIEPIMGE.JGHOMMNALCB] == AKOPIEPIMGE.NBEKCGLKCBC && AKOPIEPIMGE.NBEKCGLKCBC.JHPBPHNNDNB)
		{
			if (!HGALAFKONKA)
			{
				return !AKOPIEPIMGE.NBEKCGLKCBC.PJJLABIIHGN;
			}
			return true;
		}
		return false;
	}

	protected void BBLFBNKGGFJ(int JFDBEBMJNEE)
	{
		if (OEJMCBJKCPO[JFDBEBMJNEE] != null)
		{
			if (KMFHLJJDFJB > 0)
			{
				BMPEEOGNBIB.Add(JFDBEBMJNEE);
				return;
			}
			OEJMCBJKCPO[JFDBEBMJNEE].GCOIBHGFMOC();
			OEJMCBJKCPO[JFDBEBMJNEE] = null;
			NLPFHNLNHFD.GNCHLMIOCBK(JFDBEBMJNEE);
		}
	}

	private bool MEBOMLLHFIG()
	{
		if (NLPFHNLNHFD.CPIIMGCJPKE && DOELOLPEPAN is NOIBENINIII nOIBENINIII)
		{
			return !nOIBENINIII.ILBCCJGNAGL;
		}
		return false;
	}

	private string KBDENOMEOOE()
	{
		string text = null;
		T[] array = OEJMCBJKCPO;
		foreach (T val in array)
		{
			if (val is IHHDDGOALON { KOOGAIKFNBN: false })
			{
				text = ((text == null) ? val.GetType().Name : (text + ", " + val.GetType().Name));
			}
		}
		return text ?? "<none>";
	}

	public void LPGHBBNLIFA()
	{
	}

	public void OBEBPHAEFGE()
	{
		if (DECIIENCJNM > 0)
		{
			DECIIENCJNM--;
		}
		if (DECIIENCJNM <= 0)
		{
			GLBFHMAHIOA = false;
		}
	}

	public void BFEGDDBFJJK()
	{
		T[] array = OEJMCBJKCPO;
		for (int i = 0; i < array.Length; i++)
		{
			array[i]?.ABDJHMBFMBN(DOPNDNCHIAB: false);
		}
	}

	protected T KDKIIMDDIBM(T AAKDAINNPBB, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= OEJMCBJKCPO.Length)
		{
			ICGIBJMKKJL.HCACLDKOOCC("{0}组件超出组件数组范围", AAKDAINNPBB.GetType().Name);
			return null;
		}
		if (OEJMCBJKCPO[JFDBEBMJNEE] != null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("{0}组件存在重复添加或者残留", AAKDAINNPBB.GetType().Name);
		}
		if (KMFHLJJDFJB > 0)
		{
			BDFCOLAPMEF.Add((AAKDAINNPBB, JFDBEBMJNEE));
			return AAKDAINNPBB;
		}
		OEJMCBJKCPO[JFDBEBMJNEE] = AAKDAINNPBB;
		NLPFHNLNHFD.HBADCEFODGB(AAKDAINNPBB, JFDBEBMJNEE);
		return AAKDAINNPBB;
	}

	private static void HEKHPDNAFMB(KHGLMFEDMKD OHLLHOPBMBI, float PHLIBECGKMO)
	{
		try
		{
			OHLLHOPBMBI.FGEMEAAKNNJ(PHLIBECGKMO);
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}

	private bool LMIPJELEKAO(ref float PHLIBECGKMO, out bool MANBMCLDGGB, out float HOKDGFABHGI)
	{
		MANBMCLDGGB = KIDJCHGPDLB.DNGKFEIIPPF();
		HOKDGFABHGI = PHLIBECGKMO;
		if (!MANBMCLDGGB)
		{
			CDMIAOFBDMH += PHLIBECGKMO;
			if (MEBOMLLHFIG())
			{
				return true;
			}
			GPFEPGDPNCG = true;
			return false;
		}
		if (CDMIAOFBDMH > 0f)
		{
			PHLIBECGKMO += CDMIAOFBDMH;
			CDMIAOFBDMH = 0f;
		}
		if (GPFEPGDPNCG)
		{
			HOKDGFABHGI = PHLIBECGKMO;
		}
		GPFEPGDPNCG = false;
		return true;
	}

	public void DJGIEFHKCNL<TCom>(Action<TCom> EKKHGACDHMG)
	{
		T[] array = OEJMCBJKCPO;
		foreach (T val in array)
		{
			if (val == null || !val.JHPBPHNNDNB)
			{
				continue;
			}
			try
			{
				if (val is TCom obj)
				{
					EKKHGACDHMG(obj);
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
	}

	public void ODHNMKLDBDF()
	{
		if (GLBFHMAHIOA)
		{
			return;
		}
		bool hGALAFKONKA = DOELOLPEPAN == null || DOELOLPEPAN.IICLBAHAHAP;
		KMFHLJJDFJB++;
		List<global::NNGAJBJFMID<T>.GFDMHHNOIHC> dFJJBJGDPGP = NLPFHNLNHFD.DFJJBJGDPGP;
		for (int i = 0; i < dFJJBJGDPGP.Count; i++)
		{
			global::NNGAJBJFMID<T>.GFDMHHNOIHC AKOPIEPIMGE = dFJJBJGDPGP.get_Item(i);
			if (HDAEKGAKDGL(in AKOPIEPIMGE, hGALAFKONKA))
			{
				try
				{
					AKOPIEPIMGE.DAMFJEFKJAO.HIIHJLINEFP();
				}
				catch (Exception ex)
				{
					ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
				}
			}
		}
		KMFHLJJDFJB--;
		JFJHPKBENNK();
	}

	protected void NDIFLIFBMGF(int JFDBEBMJNEE, bool NMBFAHLNFFF)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < OEJMCBJKCPO.Length)
		{
			OEJMCBJKCPO[JFDBEBMJNEE].ABDJHMBFMBN(NMBFAHLNFFF);
		}
	}

	private void ONKDLCEDHLC(bool HGALAFKONKA, float PHLIBECGKMO)
	{
		bool flag = true;
		T[] array = OEJMCBJKCPO;
		foreach (T val in array)
		{
			if (val is IHHDDGOALON iHHDDGOALON)
			{
				if ((HGALAFKONKA || !val.PJJLABIIHGN) && val is KHGLMFEDMKD kHGLMFEDMKD)
				{
					kHGLMFEDMKD.FGEMEAAKNNJ(PHLIBECGKMO);
				}
				if (!iHHDDGOALON.KOOGAIKFNBN)
				{
					flag = false;
				}
			}
		}
		if (!flag)
		{
			NPDBEOPOKEE += PHLIBECGKMO;
			if (NPDBEOPOKEE >= NOPECNBKLGJ.IMEHFOJFKKB.EAIBMHPLOCJ)
			{
				flag = true;
				ICGIBJMKKJL.HCACLDKOOCC("[DeathUpdate] 死亡表现超过保护时间 {0:F1}s 仍未完成,强制收场。未完成组件: {1}", NPDBEOPOKEE, KBDENOMEOOE());
			}
		}
		if (flag)
		{
			BDFHDEPJCGB = true;
		}
	}

	private void JFJHPKBENNK()
	{
		foreach (var item in BDFCOLAPMEF)
		{
			OEJMCBJKCPO[item.Item2] = item.Item1;
			NLPFHNLNHFD.HBADCEFODGB(item.Item1, item.Item2);
			item.Item1.LPGHBBNLIFA();
			item.Item1.OBAPCDIOEOH();
		}
		BDFCOLAPMEF.Clear();
		foreach (int item2 in BMPEEOGNBIB)
		{
			OEJMCBJKCPO[item2].GCOIBHGFMOC();
			OEJMCBJKCPO[item2] = null;
			NLPFHNLNHFD.GNCHLMIOCBK(item2);
		}
		BMPEEOGNBIB.Clear();
	}

	public void DJGIEFHKCNL<TCom, TArg0, TArg1>(Action<TCom, TArg0, TArg1> EKKHGACDHMG, TArg0 EEFOLGDBFGN, TArg1 AJHOHMNKFJH)
	{
		T[] array = OEJMCBJKCPO;
		foreach (T val in array)
		{
			if (val == null || !val.JHPBPHNNDNB)
			{
				continue;
			}
			try
			{
				if (val is TCom arg)
				{
					EKKHGACDHMG(arg, EEFOLGDBFGN, AJHOHMNKFJH);
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
	}

	public void GLKMHAJNPFO()
	{
		DECIIENCJNM++;
		GLBFHMAHIOA = true;
	}

	public void DJGIEFHKCNL<TCom, TArg0, TArg1, TArg2, TArg3>(Action<TCom, TArg0, TArg1, TArg2, TArg3> EKKHGACDHMG, TArg0 EEFOLGDBFGN, TArg1 AJHOHMNKFJH, TArg2 MHKAFCPGLBK, TArg3 KBPOAHCNKOE)
	{
		T[] array = OEJMCBJKCPO;
		foreach (T val in array)
		{
			if (val == null || !val.JHPBPHNNDNB)
			{
				continue;
			}
			try
			{
				if (val is TCom arg)
				{
					EKKHGACDHMG(arg, EEFOLGDBFGN, AJHOHMNKFJH, MHKAFCPGLBK, KBPOAHCNKOE);
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
	}
}
