using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class GAPFLBNHGHO : MHENBDMLMAE
{
	private List<COGIONIMADL> FEGEDDDLOBM = new List<COGIONIMADL>();

	private Dictionary<int, NKHLABCOKNA> CKBHHDOAIFE = new Dictionary<int, NKHLABCOKNA>();

	[CompilerGenerated]
	private readonly ANAGGJJMDGH JMDHKKPAJKP__BackingField = new ANAGGJJMDGH((string reason) =>
	{
		NKPCJIMOOLG.NHADPLDNKPF(reason);
	});

	private ONGPJFMEBNA BFHFLPELKGP;

	public bool BCEKCAJLEKH;

	public int PLOJGEPEHHL => FEGEDDDLOBM.Count;

	public ANAGGJJMDGH OMHFAOBNNBJ
	{
		[CompilerGenerated]
		get
		{
			return JMDHKKPAJKP__BackingField;
		}
	}

	public COGIONIMADL IBFGDJBKDDO(long FDJILAAJAHE)
	{
		foreach (COGIONIMADL item in FEGEDDDLOBM)
		{
			if (item.BBAGJIDGKCG(out OEHOEIKKKMH HHHHEGDKIIM) && HHHHEGDKIIM.GGCNAAFDMME == FDJILAAJAHE)
			{
				return item;
			}
		}
		return null;
	}

	public void LDLOOKIHCMO(COGIONIMADL GMGPMCNGMBJ)
	{
		FEGEDDDLOBM.Add(GMGPMCNGMBJ);
	}

	public bool CHBHOPHEGHL()
	{
		return BFHFLPELKGP.CHBHOPHEGHL;
	}

	public bool ECFBFKKDBDK<T>(uint IKBNCMCILJP) where T : class
	{
		for (int i = 0; i < FEGEDDDLOBM.Count; i++)
		{
			if (FEGEDDDLOBM.get_Item(i).BBAGJIDGKCG(out T _) && FEGEDDDLOBM.get_Item(i).CNMNOFMOAHG > IKBNCMCILJP)
			{
				return true;
			}
		}
		return false;
	}

	public bool FMLEICMBGAA(int JFDBEBMJNEE, out int LDGPODHKEJA, out int EEDPIDDJKGL)
	{
		LDGPODHKEJA = -1;
		EEDPIDDJKGL = -1;
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= FEGEDDDLOBM.Count)
		{
			return false;
		}
		for (int num = JFDBEBMJNEE; num >= 0; num--)
		{
			if (FEGEDDDLOBM.get_Item(num).BBAGJIDGKCG(out AEJDGEIBGBK HHICDJBNIBM))
			{
				return false;
			}
			if (FEGEDDDLOBM.get_Item(num).BBAGJIDGKCG(out COAKJOFKDEN DEEIBINHEFP))
			{
				LDGPODHKEJA = num;
				for (int i = JFDBEBMJNEE; i < FEGEDDDLOBM.Count; i++)
				{
					if (FEGEDDDLOBM.get_Item(i).BBAGJIDGKCG(out DEEIBINHEFP))
					{
						return false;
					}
					if (FEGEDDDLOBM.get_Item(i).BBAGJIDGKCG(out HHICDJBNIBM))
					{
						EEDPIDDJKGL = i;
						return true;
					}
				}
				break;
			}
		}
		return LDGPODHKEJA != -1;
	}

	public void EGGFCMAOKOK(IList<FGDOJGLHJJA> JPFCMHEDDEJ)
	{
		for (int i = 0; i < FEGEDDDLOBM.Count; i++)
		{
			if (FEGEDDDLOBM.get_Item(i).BBAGJIDGKCG(out COAKJOFKDEN DEEIBINHEFP))
			{
				JPFCMHEDDEJ.Add(new FGDOJGLHJJA
				{
					IEBJBCIMBDM = DEEIBINHEFP.GGCNAAFDMME,
					KKKCENBMFKI = DEEIBINHEFP.KKKCENBMFKI
				});
			}
		}
	}

	public void Start()
	{
		BFHFLPELKGP.PADJHECFOCO(this);
	}

	public void ELOIOHGEOKB(ONGPJFMEBNA FOKCCMBPPMC)
	{
		BFHFLPELKGP = FOKCCMBPPMC;
	}

	public COGIONIMADL GNFGONNAFOA(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < FEGEDDDLOBM.Count)
		{
			return FEGEDDDLOBM.get_Item(JFDBEBMJNEE);
		}
		return null;
	}

	public void PCNEAIBPCEB(long FDJILAAJAHE, List<COGIONIMADL> JPFCMHEDDEJ, int INLLLLLKLDA, int BCNKIMADGBP)
	{
		JPFCMHEDDEJ.Clear();
		BCNKIMADGBP = Math.Min(BCNKIMADGBP, FEGEDDDLOBM.Count);
		INLLLLLKLDA = Math.Max(0, INLLLLLKLDA);
		if (INLLLLLKLDA > BCNKIMADGBP)
		{
			return;
		}
		for (int i = INLLLLLKLDA; i < BCNKIMADGBP; i++)
		{
			COGIONIMADL cOGIONIMADL = FEGEDDDLOBM.get_Item(i);
			if (!cOGIONIMADL.BBAGJIDGKCG(out OEHOEIKKKMH HHHHEGDKIIM))
			{
				continue;
			}
			if (HHHHEGDKIIM.GGCNAAFDMME == FDJILAAJAHE)
			{
				NKHLABCOKNA nKHLABCOKNA = NLOHPJAKHBI(cOGIONIMADL);
				if (nKHLABCOKNA == null || !FKMFKJHEBJL.LAMGAPAFOLM(nKHLABCOKNA.FOJAPDMNOAP))
				{
					JPFCMHEDDEJ.Add(cOGIONIMADL);
				}
			}
			else if (JPFCMHEDDEJ.Count > 0)
			{
				NKHLABCOKNA nKHLABCOKNA2 = NLOHPJAKHBI(cOGIONIMADL);
				if (nKHLABCOKNA2 != null && !IKLOPGBMBPM.CICLMKMPGBJ(nKHLABCOKNA2))
				{
					break;
				}
			}
		}
	}

	public void FDPMPHOJGCN(long FDJILAAJAHE, List<COGIONIMADL> JPFCMHEDDEJ, int INLLLLLKLDA = 0)
	{
		JPFCMHEDDEJ.Clear();
		for (int i = INLLLLLKLDA; i < FEGEDDDLOBM.Count; i++)
		{
			COGIONIMADL cOGIONIMADL = FEGEDDDLOBM.get_Item(i);
			if (cOGIONIMADL.BBAGJIDGKCG(out OEHOEIKKKMH HHHHEGDKIIM) && HHHHEGDKIIM.GGCNAAFDMME == FDJILAAJAHE)
			{
				JPFCMHEDDEJ.Add(cOGIONIMADL);
			}
		}
	}

	public void Clear()
	{
		OMHFAOBNNBJ.NIJCKENBIHJ();
		FEGEDDDLOBM.Clear();
		CKBHHDOAIFE.Clear();
		BFHFLPELKGP = null;
	}

	public void FANGKENIJCK()
	{
		BFHFLPELKGP.FANGKENIJCK();
		OMHFAOBNNBJ.NIJCKENBIHJ();
		FEGEDDDLOBM.Clear();
	}

	public void ACJNBHNFGIN<T>(List<COGIONIMADL> JPFCMHEDDEJ) where T : class
	{
		JPFCMHEDDEJ.Clear();
		foreach (COGIONIMADL item in FEGEDDDLOBM)
		{
			if (item.BBAGJIDGKCG(out T _))
			{
				JPFCMHEDDEJ.Add(item);
			}
		}
	}

	public void ACJNBHNFGIN<T>(List<COGIONIMADL> JPFCMHEDDEJ, int INLLLLLKLDA, int BCNKIMADGBP) where T : class
	{
		JPFCMHEDDEJ.Clear();
		BCNKIMADGBP = Math.Min(BCNKIMADGBP, FEGEDDDLOBM.Count);
		INLLLLLKLDA = Math.Max(0, INLLLLLKLDA);
		if (INLLLLLKLDA > BCNKIMADGBP)
		{
			return;
		}
		for (int i = INLLLLLKLDA; i < BCNKIMADGBP; i++)
		{
			COGIONIMADL cOGIONIMADL = FEGEDDDLOBM.get_Item(i);
			if (cOGIONIMADL.BBAGJIDGKCG(out T _))
			{
				JPFCMHEDDEJ.Add(cOGIONIMADL);
			}
		}
	}

	public bool EGKEGCHJFNJ<T>(int INLLLLLKLDA) where T : class
	{
		for (int i = INLLLLLKLDA; i < FEGEDDDLOBM.Count; i++)
		{
			if (FEGEDDDLOBM.get_Item(i).BBAGJIDGKCG(out T _))
			{
				return true;
			}
		}
		return false;
	}

	public bool JNPFBDEHCHB(int FBGJMPKEDBG, out NKHLABCOKNA BJNGHCLFJAL)
	{
		return CKBHHDOAIFE.TryGetValue(FBGJMPKEDBG, out BJNGHCLFJAL);
	}

	public NKHLABCOKNA NLOHPJAKHBI(COGIONIMADL KMAIIBOHJAM)
	{
		if (KMAIIBOHJAM.BBAGJIDGKCG(out OEHOEIKKKMH HHHHEGDKIIM))
		{
			if (!CKBHHDOAIFE.TryGetValue(HHHHEGDKIIM.IMEHFOJFKKB.GPNEDNDNELJ, out var value))
			{
				value = new NKHLABCOKNA(HHHHEGDKIIM.IMEHFOJFKKB, KMAIIBOHJAM.CMGGLHPABHK.GGCNAAFDMME, KMAIIBOHJAM.BNFMIPDHKBK);
				CKBHHDOAIFE.Add(HHHHEGDKIIM.IMEHFOJFKKB.GPNEDNDNELJ, value);
			}
			value.ODJIFEFPLIO = OMHFAOBNNBJ.NBJIDJJMNCG(KMAIIBOHJAM, out var _);
			return value;
		}
		throw new Exception("预期外的消息类型！");
	}

	public void Update()
	{
		BFHFLPELKGP.Update();
	}

	public override string ToString()
	{
		return $"PlayingSection.count = {PLOJGEPEHHL} {BFHFLPELKGP}";
	}
}
