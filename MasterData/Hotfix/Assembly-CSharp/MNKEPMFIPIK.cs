using System;
using System.Collections.Generic;

public class MNKEPMFIPIK : NNMDFGDHBIO
{
	private Dictionary<uint, List<HIHIFAFGBPG>> OCFBFNACMAG = new Dictionary<uint, List<HIHIFAFGBPG>>();

	private Dictionary<uint, int> IGEBCCHDMJJ = new Dictionary<uint, int>();

	private readonly HashSet<uint> IBIOMNDBNGI = new HashSet<uint>();

	public global::OCKAAAOJGID<uint> NKFAMBHNFIA = new global::OCKAAAOJGID<uint>();

	private static HIHIFAFGBPG DKMHHEJKPKD(int JFDBEBMJNEE)
	{
		HIHIFAFGBPG result = HIHIFAFGBPG.KCACOICILOO;
		result.JFDBEBMJNEE = JFDBEBMJNEE;
		return result;
	}

	private int FDDJEDDBCGN(HOPJKOJOIEB CGFFFIAHOBO)
	{
		int val = CGFFFIAHOBO?.CGEIPFNNNGC?.Count ?? 0;
		return Math.Max(Math.Max(0, CGFFFIAHOBO?.BNGGGICOKPO ?? 0), val);
	}

	public void LGENMBFOAKN(uint GGMPCHAPOFM, HOPJKOJOIEB JNOCANCELEN)
	{
		if (JNOCANCELEN == null || JNOCANCELEN.CGEIPFNNNGC == null)
		{
			OCFBFNACMAG.set_Item(GGMPCHAPOFM, new List<HIHIFAFGBPG>());
			IGEBCCHDMJJ.set_Item(GGMPCHAPOFM, 0);
			return;
		}
		if (JNOCANCELEN.BNGGGICOKPO <= 0 && JNOCANCELEN.CGEIPFNNNGC.Count == 0)
		{
			EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
			if (eFCOCGGDIFI != null && eFCOCGGDIFI.HJHMJBEOHGP == GGMPCHAPOFM && FMLKCFEPLFL(GGMPCHAPOFM) > 0)
			{
				return;
			}
		}
		OCFBFNACMAG.TryGetValue(GGMPCHAPOFM, out var value);
		List<HIHIFAFGBPG> value2 = PGGPPFCFKJP(JNOCANCELEN, value, ENICFHFGHLO(GGMPCHAPOFM));
		OCFBFNACMAG.set_Item(GGMPCHAPOFM, value2);
		IGEBCCHDMJJ.set_Item(GGMPCHAPOFM, FDDJEDDBCGN(JNOCANCELEN));
		if (DMAIBPDOCDD.DDIEJIKCEEN.NJNAICOMIBM(GGMPCHAPOFM, out var DKCCIKDMMLJ))
		{
			DKCCIKDMMLJ.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.RefreshServerBagData));
		}
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Poi);
	}

	public void FGKAGCBOBBG(uint GGMPCHAPOFM)
	{
		if (OCFBFNACMAG.Remove(GGMPCHAPOFM))
		{
			IGEBCCHDMJJ.Remove(GGMPCHAPOFM);
			NKFAMBHNFIA.KPOBJBNKLJP(GGMPCHAPOFM);
		}
	}

	public List<HIHIFAFGBPG> IPCMKEAENFD(uint GGMPCHAPOFM)
	{
		OCFBFNACMAG.TryGetValue(GGMPCHAPOFM, out var value);
		return value;
	}

	private static void OJHAENCAIEO(HIHIFAFGBPG OEDJAIAEONJ, Dictionary<long, HIHIFAFGBPG> HJIDMDEFNJI, bool HMKMCMENIFB, out HIHIFAFGBPG PLDNADKNAIA)
	{
		PLDNADKNAIA = OEDJAIAEONJ;
		if (HJIDMDEFNJI.TryGetValue(OEDJAIAEONJ.FJLPDJOIEAI, out var value))
		{
			PLDNADKNAIA.DCNCKLOKFJM = value.DCNCKLOKFJM;
			PLDNADKNAIA.NGFPEAGCMGB = value.NGFPEAGCMGB;
		}
		else
		{
			PLDNADKNAIA.DCNCKLOKFJM = (HMKMCMENIFB ? JCGNEDCDKPI.Revealed : JCGNEDCDKPI.Unknown);
			PLDNADKNAIA.NGFPEAGCMGB = 0f;
		}
	}

	public override void HFDIIEGCJFF()
	{
		OCFBFNACMAG.Clear();
		IGEBCCHDMJJ.Clear();
		IBIOMNDBNGI.Clear();
	}

	public int FMLKCFEPLFL(uint GGMPCHAPOFM)
	{
		if (!IGEBCCHDMJJ.TryGetValue(GGMPCHAPOFM, out var value))
		{
			return 0;
		}
		return value;
	}

	private static Dictionary<long, HIHIFAFGBPG> FNNOLPALCEK(List<HIHIFAFGBPG> PGPNDJEEAIF)
	{
		Dictionary<long, HIHIFAFGBPG> dictionary = new Dictionary<long, HIHIFAFGBPG>();
		if (PGPNDJEEAIF == null)
		{
			return dictionary;
		}
		for (int i = 0; i < PGPNDJEEAIF.Count; i++)
		{
			HIHIFAFGBPG value = PGPNDJEEAIF.get_Item(i);
			if (value.AFFJPPPMDLD && value.FJLPDJOIEAI > 0)
			{
				dictionary.set_Item(value.FJLPDJOIEAI, value);
			}
		}
		return dictionary;
	}

	public void DIGANPJONKC(uint GGMPCHAPOFM)
	{
		if (GGMPCHAPOFM != 0)
		{
			IBIOMNDBNGI.Add(GGMPCHAPOFM);
		}
	}

	public override void DMACILDKJIL()
	{
	}

	public bool ENICFHFGHLO(uint GGMPCHAPOFM)
	{
		if (GGMPCHAPOFM != 0)
		{
			return IBIOMNDBNGI.Contains(GGMPCHAPOFM);
		}
		return false;
	}

	private List<HIHIFAFGBPG> PGGPPFCFKJP(HOPJKOJOIEB CGFFFIAHOBO, List<HIHIFAFGBPG> PPLMAJJHJMG, bool HMKMCMENIFB)
	{
		List<HIHIFAFGBPG> list = new List<HIHIFAFGBPG>();
		if (CGFFFIAHOBO == null || CGFFFIAHOBO.CGEIPFNNNGC == null)
		{
			return list;
		}
		Dictionary<long, HIHIFAFGBPG> hJIDMDEFNJI = FNNOLPALCEK(PPLMAJJHJMG);
		for (int i = 0; i < CGFFFIAHOBO.CGEIPFNNNGC.Count; i++)
		{
			JIBNNNKHFIB jIBNNNKHFIB = CGFFFIAHOBO.CGEIPFNNNGC[i];
			if (jIBNNNKHFIB == null || jIBNNNKHFIB.BBIPLPPPFFN == null)
			{
				list.Add(DKMHHEJKPKD(i));
				continue;
			}
			HIHIFAFGBPG PLDNADKNAIA = JCFBEKBMEJI.AFHDFIAFOOI.NGOCFBCBFBJ(jIBNNNKHFIB.BBIPLPPPFFN);
			if (!PLDNADKNAIA.AFFJPPPMDLD)
			{
				list.Add(DKMHHEJKPKD(i));
				continue;
			}
			PLDNADKNAIA.JFDBEBMJNEE = i;
			OJHAENCAIEO(PLDNADKNAIA, hJIDMDEFNJI, HMKMCMENIFB, out PLDNADKNAIA);
			list.Add(PLDNADKNAIA);
		}
		return list;
	}

	public override void BIAFEHHDHEF()
	{
	}

	public void DMFPFIPFKNM(uint GGMPCHAPOFM, List<HIHIFAFGBPG> KBCLEDBADHK)
	{
		OCFBFNACMAG.set_Item(GGMPCHAPOFM, KBCLEDBADHK);
		if (!IGEBCCHDMJJ.ContainsKey(GGMPCHAPOFM))
		{
			IGEBCCHDMJJ.set_Item(GGMPCHAPOFM, KBCLEDBADHK?.Count ?? 0);
			if (DMAIBPDOCDD.DDIEJIKCEEN.NJNAICOMIBM(GGMPCHAPOFM, out var DKCCIKDMMLJ))
			{
				DKCCIKDMMLJ.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.RefreshServerBagData));
			}
		}
	}
}
