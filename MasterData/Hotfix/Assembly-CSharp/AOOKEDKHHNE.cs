using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class AOOKEDKHHNE
{
	[CompilerGenerated]
	private int JCGBCAHINGO__BackingField;

	[CompilerGenerated]
	private int PFHMFNPLEDG__BackingField;

	[CompilerGenerated]
	private float DHNAALDBMKD__BackingField;

	[CompilerGenerated]
	private int BALDEEHMODO__BackingField;

	[CompilerGenerated]
	private float EPEEACLLJKO__BackingField;

	[CompilerGenerated]
	private long IKHOEGIBHNG__BackingField;

	[CompilerGenerated]
	private uint NGANIBNDKBO__BackingField;

	public Dictionary<uint, int> IMEPAHJKDBN = new Dictionary<uint, int>();

	public Dictionary<uint, int> JPLCCEAMKEF = new Dictionary<uint, int>();

	public KNCEDPFHIBK GDLANICBNJH;

	public List<GFIFOILKABH> BKBOJJGDJMC;

	[CompilerGenerated]
	private KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP BEEABECNFNP__BackingField;

	public int FJDFPOBBIID
	{
		[CompilerGenerated]
		get
		{
			return JCGBCAHINGO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JCGBCAHINGO__BackingField = value;
		}
	}

	public int KHDOMIMNGLK
	{
		[CompilerGenerated]
		get
		{
			return PFHMFNPLEDG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PFHMFNPLEDG__BackingField = value;
		}
	}

	public float HGOAKGNCBKP
	{
		[CompilerGenerated]
		get
		{
			return DHNAALDBMKD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DHNAALDBMKD__BackingField = value;
		}
	}

	public int EFIOENINICL
	{
		[CompilerGenerated]
		get
		{
			return BALDEEHMODO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BALDEEHMODO__BackingField = value;
		}
	}

	public float OJNLBIBFPPD
	{
		[CompilerGenerated]
		get
		{
			return EPEEACLLJKO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EPEEACLLJKO__BackingField = value;
		}
	}

	public long KIBCPEMIPII
	{
		[CompilerGenerated]
		get
		{
			return IKHOEGIBHNG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IKHOEGIBHNG__BackingField = value;
		}
	}

	public uint BHCPLFPBBBL
	{
		[CompilerGenerated]
		get
		{
			return NGANIBNDKBO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NGANIBNDKBO__BackingField = value;
		}
	}

	public KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP MMDABBJGEAC
	{
		[CompilerGenerated]
		get
		{
			return BEEABECNFNP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BEEABECNFNP__BackingField = value;
		}
	}

	public void HJJBHOFFPPM(KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP CNIAKPFKFJF)
	{
		MMDABBJGEAC = CNIAKPFKFJF;
		EJJKNHGDALD aICJPBBKBLP = DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>();
		MPMFKFDPKNM(aICJPBBKBLP);
		CMLEIDLFPEO();
	}

	private int KNCONLNNDEP(GFIFOILKABH MDLJCPCEJCM, GFIFOILKABH JNMGEKPDOCF)
	{
		if (MDLJCPCEJCM.CHBHOPHEGHL != JNMGEKPDOCF.CHBHOPHEGHL)
		{
			return MDLJCPCEJCM.CHBHOPHEGHL.CompareTo(JNMGEKPDOCF.CHBHOPHEGHL);
		}
		return MDLJCPCEJCM.BJJDGJBHGNC.CompareTo(JNMGEKPDOCF.BJJDGJBHGNC);
	}

	public void PKBKGFGNFBL()
	{
		EJJKNHGDALD eJJKNHGDALD = DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>();
		if (GDLANICBNJH == null)
		{
			GDLANICBNJH = new KNCEDPFHIBK(eJJKNHGDALD);
		}
		else
		{
			GDLANICBNJH.IOHAAJNLMNN(eJJKNHGDALD);
		}
		MMDABBJGEAC = eJJKNHGDALD.MMDABBJGEAC;
		MPMFKFDPKNM(eJJKNHGDALD);
		LJJIBHHCCMN(eJJKNHGDALD);
		Singleton<GKIBAODEDHB>.Instance.KHDOMIMNGLK = KHDOMIMNGLK;
		CMLEIDLFPEO();
		BKBOJJGDJMC = eJJKNHGDALD.GPODPILMPAC;
		BKBOJJGDJMC.Sort(KNCONLNNDEP);
		Singleton<GKIBAODEDHB>.Instance.FNIOHCBMLJJ(eJJKNHGDALD.GCJPJIEABIH);
		if (eJJKNHGDALD.CNDDLNOCGGD != null)
		{
			Singleton<GKIBAODEDHB>.Instance.BKGLAJBNEGB(eJJKNHGDALD.CNDDLNOCGGD);
		}
		uint? num = BKBOJJGDJMC.FirstOrDefault()?.BJJDGJBHGNC;
		if (num.HasValue)
		{
			ENDBHHFNNCA(num.Value);
		}
	}

	public void JNBGAMDEIJO(int JFDBEBMJNEE)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(EJJKNHGDALD.PBHMMCKPDMH))
		{
			foreach (GFIFOILKABH item in BKBOJJGDJMC)
			{
				if (LKPKEOCIFAI.CEDDDADLFOO.GetDataById((int)item.BJJDGJBHGNC).NAFGBCMLMKL == JFDBEBMJNEE)
				{
					ENDBHHFNNCA(item.BJJDGJBHGNC);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneExploreQuestDialog, this);
					break;
				}
			}
			return;
		}
		IOCMAIHBBPM dataById = LKPKEOCIFAI.FPJJNNELKBC.GetDataById(EJJKNHGDALD.PBHMMCKPDMH);
		if (dataById != null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(dataById.BFMLOLHOLPC.EFBNCCHMFCE);
		}
		else
		{
			ICGIBJMKKJL.HCACLDKOOCC("{0} 没有找到配置", EJJKNHGDALD.PBHMMCKPDMH);
		}
	}

	public void CMLEIDLFPEO()
	{
		KIBCPEMIPII = ODCOIAKIDED.OHLMGCHHGKF((int)MMDABBJGEAC, 4);
	}

	public AOOKEDKHHNE()
	{
		PKBKGFGNFBL();
	}

	public bool HJHMIHPAPJK(uint JIIPEPEMJPO)
	{
		for (int i = 0; i < BKBOJJGDJMC.Count; i++)
		{
			if (BKBOJJGDJMC.get_Item(i).BJJDGJBHGNC == JIIPEPEMJPO && BKBOJJGDJMC.get_Item(i).CHBHOPHEGHL)
			{
				return true;
			}
		}
		return false;
	}

	public void LJJIBHHCCMN(EJJKNHGDALD AICJPBBKBLP)
	{
		if (AICJPBBKBLP.MIILBLCEIFN == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("info?.WeeklyInfo?.MapRecord为空");
			KHDOMIMNGLK = 0;
			HGOAKGNCBKP = 0f;
			return;
		}
		float num = 0f;
		foreach (CACGJCOJEBI item in AICJPBBKBLP.MIILBLCEIFN)
		{
			num += (float)item.FMGBEOFMIDM;
		}
		uint num2 = 0u;
		LKPKEOCIFAI.IEFIELMJMHN.ForcePreLoadAll();
		foreach (KCHHBJBMPMF item2 in LKPKEOCIFAI.IEFIELMJMHN.GetList())
		{
			EFIOENINICL = Math.Max((int)item2.KJCIKGFCDEP, EFIOENINICL);
			if ((float)item2.KMOKIHPCHLI <= num)
			{
				num2 = ((item2.KJCIKGFCDEP > num2) ? item2.KJCIKGFCDEP : num2);
			}
		}
		if (num2 >= EFIOENINICL)
		{
			HGOAKGNCBKP = 1f;
		}
		else
		{
			uint num3 = LKPKEOCIFAI.IEFIELMJMHN.GetDataById(num2).KMOKIHPCHLI;
			uint num4 = LKPKEOCIFAI.IEFIELMJMHN.GetDataById(num2 + 1).KMOKIHPCHLI - num3;
			float num5 = num - (float)num3;
			HGOAKGNCBKP = num5 / (float)num4;
		}
		KHDOMIMNGLK = (int)num2;
	}

	public void ENDBHHFNNCA(uint LMKIHIJFJOL)
	{
		BHCPLFPBBBL = LMKIHIJFJOL;
		APCNMHNNPCK dataById = LKPKEOCIFAI.CEDDDADLFOO.GetDataById((int)LMKIHIJFJOL);
		FJDFPOBBIID = (int)dataById.NAFGBCMLMKL;
	}

	private void MPMFKFDPKNM(EJJKNHGDALD AICJPBBKBLP)
	{
		if (AICJPBBKBLP.GCJPJIEABIH == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("info?.WeeklyInfo?.RewardRecord为空");
			OJNLBIBFPPD = 0f;
			return;
		}
		float num = 0f;
		float num2 = 0f;
		IHPHEHGDGIB dataById = LKPKEOCIFAI.NOMDPEKBLPH.GetDataById((long)MMDABBJGEAC);
		IMEPAHJKDBN.Clear();
		JPLCCEAMKEF.Clear();
		foreach (KeyValuePair<uint, int> item in AICJPBBKBLP.GCJPJIEABIH)
		{
			DDCBKGMAOOF dataById2 = LKPKEOCIFAI.CNDIEKNBDJA.GetDataById(item.Key);
			if (dataById2 != null)
			{
				if (!IMEPAHJKDBN.ContainsKey(dataById2.FLJJLKNIEMC))
				{
					IMEPAHJKDBN.Add(dataById2.FLJJLKNIEMC, 0);
				}
				if (dataById.CMKKMLNGLIA.Contains(dataById2.KJAMBGNNONE))
				{
					num += (float)(int)(item.Value * dataById2.DEFOAMHMDLH);
					IMEPAHJKDBN.get_Item(dataById2.FLJJLKNIEMC) += item.Value;
				}
			}
		}
		if (dataById != null)
		{
			foreach (DDCBKGMAOOF item2 in LKPKEOCIFAI.CNDIEKNBDJA.GetList())
			{
				if (dataById.CMKKMLNGLIA.Contains(item2.KJAMBGNNONE))
				{
					if (!JPLCCEAMKEF.ContainsKey(item2.FLJJLKNIEMC))
					{
						JPLCCEAMKEF.Add(item2.FLJJLKNIEMC, 0);
					}
					JPLCCEAMKEF.get_Item(item2.FLJJLKNIEMC) += (int)item2.BNILCAFJPPH;
					num2 += (float)(int)(item2.OHFFKFNEOPP * item2.DEFOAMHMDLH);
				}
			}
		}
		OJNLBIBFPPD = (int)Math.Floor(num / num2 * 100f);
	}
}
