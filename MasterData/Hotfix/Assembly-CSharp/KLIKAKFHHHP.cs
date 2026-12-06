using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class KLIKAKFHHHP
{
	private const int FFFKCCIAELM = 3600;

	private uint BBADBPKMNDA;

	private uint LJNOBPMNHKL;

	private uint HGNAPAADCKO;

	private uint KBNIEDDCOJK;

	private uint NCIHFPMLLCM;

	private bool OPAKDKLAHNA;

	private uint ANKICIEFOMD;

	private uint PPNNAHBNFHD;

	private bool KCDIHCHJIAF;

	private ulong CJDEOMOKGLN;

	private uint AGJLNGLNALB;

	private uint BJHPGMCKCHP;

	private uint KGANGNHKCJC;

	private Dictionary<KGKLCFEOLPC, uint> JFLJBFLODEO = new Dictionary<KGKLCFEOLPC, uint>();

	private bool JNBOIOILECE;

	private Dictionary<LNABAMMIJIL, Dictionary<uint, bool>> GNBMBKADNJD = new Dictionary<LNABAMMIJIL, Dictionary<uint, bool>>();

	private MHJLIKCPLAK CLIIIJNJHED;

	private int HHPNOFHBFEA;

	public uint HADLJHNHFNC => BBADBPKMNDA;

	public uint OGEKMBHDCCN
	{
		get
		{
			if (LJNOBPMNHKL != 0)
			{
				return Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(LJNOBPMNHKL);
			}
			return 0u;
		}
	}

	public uint PAIMJHFJEGI => HGNAPAADCKO;

	public bool AHNDMGMLFEM => KCDIHCHJIAF;

	public uint CKMPOKINHMJ => KBNIEDDCOJK;

	public uint FNIJFEJOJLH => NCIHFPMLLCM;

	public uint OJFHKMNPENK => ANKICIEFOMD;

	public MHJLIKCPLAK KLCKEEDOBPO => CLIIIJNJHED;

	public bool PFLLKFGHNPK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: starg 181 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public bool KJFPMCDKKFP(uint PHJPELDPDIF)
	{
		return PFFEHNLGLAG(LNABAMMIJIL.TypeVoucher, PHJPELDPDIF);
	}

	public void HPPALNBBILL(bool MEMLNFPCICK)
	{
		OPAKDKLAHNA = MEMLNFPCICK;
	}

	public uint LIEEHILCFDA()
	{
		LAPHOCNKJFP dataById = LKPKEOCIFAI.LCKCEDAJEGM.GetDataById(CLIIIJNJHED.CJBFOMICCDN);
		if (dataById == null)
		{
			LoggerHelper.Error($"累计积分奖励不存在，请检查配表，积分奖励groupId: {CLIIIJNJHED.CJBFOMICCDN}");
			return 0u;
		}
		for (int num = dataById.BJHIGAPDGBP.Count - 1; num >= 0; num--)
		{
			KOKAKOFIFFO dataById2 = LKPKEOCIFAI.BELLGAOIHCL.GetDataById(dataById.BJHIGAPDGBP[num]);
			if (dataById2.EGPHPDPKBGL <= KBNIEDDCOJK && !LABEIMIAFAG(dataById2.IHCHOJFOAAJ))
			{
				return dataById2.IHCHOJFOAAJ;
			}
		}
		return DNBEIGKGABG();
	}

	public uint NEDHHKICCNC(KGKLCFEOLPC BHDAAOBGHBD)
	{
		if (JFLJBFLODEO.TryGetValue(BHDAAOBGHBD, out var value))
		{
			return value;
		}
		return 0u;
	}

	public void HIEEPMPIBJD()
	{
	}

	public void FHNHFIKBCFE(uint GLMHFKJLMDP)
	{
		LJNOBPMNHKL = GLMHFKJLMDP;
	}

	public void JOCAEJGINAJ(KGKLCFEOLPC BHDAAOBGHBD)
	{
		if (JFLJBFLODEO.ContainsKey(BHDAAOBGHBD))
		{
			JFLJBFLODEO.set_Item(BHDAAOBGHBD, 0u);
		}
	}

	public bool PFFEHNLGLAG(LNABAMMIJIL PAPJDGEPNMB, uint IHCHOJFOAAJ)
	{
		if (PAPJDGEPNMB == LNABAMMIJIL.TypeShare)
		{
			return JNBOIOILECE;
		}
		if (GNBMBKADNJD.TryGetValue(PAPJDGEPNMB, out var value) && value.TryGetValue(IHCHOJFOAAJ, out var value2))
		{
			return value2;
		}
		return false;
	}

	public void KCACIMOOCMA()
	{
		JNBOIOILECE = true;
	}

	private void NAOHCEFDFLA(LNABAMMIJIL EBCPIOGLCMP, OOOEMMGBDKL CBJNHMPKKCN)
	{
		if (EBCPIOGLCMP == LNABAMMIJIL.TypeShare)
		{
			JNBOIOILECE = CBJNHMPKKCN.HJBFPJDHBNK;
			return;
		}
		if (!GNBMBKADNJD.TryGetValue(EBCPIOGLCMP, out var value))
		{
			value = new Dictionary<uint, bool>();
			GNBMBKADNJD.Add(EBCPIOGLCMP, value);
		}
		value.Clear();
		foreach (KeyValuePair<uint, bool> item in CBJNHMPKKCN.HLNALBCBBIP)
		{
			value.Add(item.Key, item.Value);
		}
	}

	public bool LABEIMIAFAG(uint IHCHOJFOAAJ)
	{
		return PFFEHNLGLAG(LNABAMMIJIL.TypeTotalScore, IHCHOJFOAAJ);
	}

	public void HLBCOAKIFOB(uint INBEPFFJIJG)
	{
		KGANGNHKCJC = INBEPFFJIJG;
	}

	public long HEGNNAHOGHM()
	{
		return Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(BBADBPKMNDA)?.INGKKACELNO ?? 0;
	}

	public void IECKEAGDHAO(ulong DFEOLOMNKLF)
	{
		CJDEOMOKGLN = DFEOLOMNKLF;
		Singleton<MessageSystemEx>.Instance.SendMessage(AFJBEEJGGLM.OnBossHpChanged, null, null);
		AGJLNGLNALB = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
	}

	public void MMLHJMNELBO()
	{
		KCDIHCHJIAF = false;
	}

	public uint DNBEIGKGABG()
	{
		LAPHOCNKJFP dataById = LKPKEOCIFAI.LCKCEDAJEGM.GetDataById(CLIIIJNJHED.CJBFOMICCDN);
		if (dataById == null)
		{
			LoggerHelper.Error($"累计积分奖励不存在，请检查配表，积分奖励groupId: {CLIIIJNJHED.CJBFOMICCDN}");
			return 0u;
		}
		for (int num = dataById.BJHIGAPDGBP.Count - 1; num >= 0; num--)
		{
			KOKAKOFIFFO dataById2 = LKPKEOCIFAI.BELLGAOIHCL.GetDataById(dataById.BJHIGAPDGBP[num]);
			if (dataById2.EGPHPDPKBGL <= KBNIEDDCOJK)
			{
				return dataById2.IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	public void PEALCIPFOLH(CGNKNKPPJLK GLJCEGGBFHC)
	{
		if (HGNAPAADCKO < GLJCEGGBFHC.JPHBINHCMEL)
		{
			KCDIHCHJIAF = true;
		}
		LJNOBPMNHKL = GLJCEGGBFHC.NHDMAFCHFIK;
		HGNAPAADCKO = GLJCEGGBFHC.IIBEIBFGFAK;
		KBNIEDDCOJK = GLJCEGGBFHC.LPCLHAAFECG;
		NCIHFPMLLCM = GLJCEGGBFHC.EPHCFNCBDAP;
		ANKICIEFOMD = GLJCEGGBFHC.OJFHKMNPENK;
		KGANGNHKCJC = GLJCEGGBFHC.DBBDIEGFMAK;
		foreach (KeyValuePair<uint, OOOEMMGBDKL> item in GLJCEGGBFHC.CDLGLPAMBLK)
		{
			uint key = item.Key;
			NAOHCEFDFLA((LNABAMMIJIL)key, item.Value);
		}
		HPPALNBBILL(Singleton<AGGGDPHMFMI>.Instance.PIKMNEDMNAK(BBADBPKMNDA));
	}

	public ulong FOLFALAPPAC()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num - AGJLNGLNALB > 3600)
		{
			GFJCJCMLKBH gFJCJCMLKBH = new GFJCJCMLKBH();
			gFJCJCMLKBH.KPHCPDGPJBC = BBADBPKMNDA;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gFJCJCMLKBH);
			AGJLNGLNALB = num;
		}
		return CJDEOMOKGLN;
	}

	public uint MJOCPNFALPD()
	{
		LAPHOCNKJFP dataById = LKPKEOCIFAI.LCKCEDAJEGM.GetDataById(CLIIIJNJHED.CJBFOMICCDN);
		if (dataById == null || dataById.BJHIGAPDGBP.Count <= 0)
		{
			LoggerHelper.Error($"累计积分奖励不存在，请检查配表，积分奖励groupId: {CLIIIJNJHED.CJBFOMICCDN}");
			return 0u;
		}
		uint result = dataById.BJHIGAPDGBP[dataById.BJHIGAPDGBP.Count - 1];
		for (int num = dataById.BJHIGAPDGBP.Count - 1; num >= 0; num--)
		{
			KOKAKOFIFFO dataById2 = LKPKEOCIFAI.BELLGAOIHCL.GetDataById(dataById.BJHIGAPDGBP[num]);
			if (dataById2.EGPHPDPKBGL <= KBNIEDDCOJK)
			{
				break;
			}
			result = dataById2.IHCHOJFOAAJ;
		}
		return result;
	}

	public ulong HCLPPJAGOKB()
	{
		return CLIIIJNJHED.BCHMLIFGHKA;
	}

	public bool JGKFHCJLNGF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: starg 181 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public bool NHIIBPFNHBP()
	{
		return OPAKDKLAHNA;
	}

	public void PCKEBNOPPMA(uint CFPDINLKEEA)
	{
		KBNIEDDCOJK = CFPDINLKEEA;
	}

	public void BGPPLNPPDNF(uint CFPDINLKEEA)
	{
		BJHPGMCKCHP = CFPDINLKEEA;
	}

	public uint BILCKKLCHJO()
	{
		uint num = MECJBIFBNHK() / 3600;
		KCJOPGJEPAG dataById = LKPKEOCIFAI.AEFKKBMHFJJ.GetDataById(CLIIIJNJHED.FKFPPADFNOP);
		if (dataById == null)
		{
			return 0u;
		}
		for (int num2 = dataById.BJHIGAPDGBP.Count - 1; num2 >= 0; num2--)
		{
			OOKDHKGILDA dataById2 = LKPKEOCIFAI.LFMBJIPJBMP.GetDataById(dataById.BJHIGAPDGBP[num2]);
			if (dataById2.EAFGFACGJOP <= num)
			{
				return dataById2.IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	public void OOHGENDEFEH(LNABAMMIJIL EBCPIOGLCMP, IEnumerable<uint> JMPAMAHIFAE)
	{
		if (EBCPIOGLCMP == LNABAMMIJIL.TypeShare)
		{
			JNBOIOILECE = true;
			return;
		}
		if (!GNBMBKADNJD.TryGetValue(EBCPIOGLCMP, out var value))
		{
			value = new Dictionary<uint, bool>();
			GNBMBKADNJD.Add(EBCPIOGLCMP, value);
		}
		foreach (uint item in JMPAMAHIFAE)
		{
			if (value.ContainsKey(item))
			{
				value.set_Item(item, true);
			}
			else
			{
				value.Add(item, value: true);
			}
		}
	}

	public void OFAKMOILEBE(KGKLCFEOLPC BHDAAOBGHBD, uint INBEPFFJIJG)
	{
		if (JFLJBFLODEO.ContainsKey(BHDAAOBGHBD))
		{
			JFLJBFLODEO.set_Item(BHDAAOBGHBD, INBEPFFJIJG);
		}
		else
		{
			JFLJBFLODEO.Add(BHDAAOBGHBD, INBEPFFJIJG);
		}
	}

	public bool OLPLGBLGLOI()
	{
		if (CLIIIJNJHED.OEKCBFBBABG <= HGNAPAADCKO)
		{
			return true;
		}
		return false;
	}

	public KLIKAKFHHHP(uint BBADBPKMNDA)
	{
		this.BBADBPKMNDA = BBADBPKMNDA;
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (uint.TryParse(dataById.NEFPHCKAMHC, out var result))
		{
			CLIIIJNJHED = LKPKEOCIFAI.PJPGADFPBHN.GetDataById(result);
		}
		else
		{
			LoggerHelper.Error("活动参数错误，other_param2 = " + dataById.NEFPHCKAMHC + " 不是代表世界boss期数，请检查配置");
		}
		HHPNOFHBFEA = 0;
	}

	public uint MECJBIFBNHK()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(BBADBPKMNDA);
		if (aBODIJCIPCF == null || aBODIJCIPCF.INGKKACELNO > num)
		{
			return 0u;
		}
		return num - (uint)(int)aBODIJCIPCF.INGKKACELNO;
	}

	public void BNDOIOKMDNJ(uint PLBJLNMMDCI)
	{
		ANKICIEFOMD = PLBJLNMMDCI;
	}

	public void NKKIHBBDIFC(uint BFGAJGKDJEJ)
	{
		NCIHFPMLLCM = BFGAJGKDJEJ;
	}

	public uint BLOKCALBNAF()
	{
		return KGANGNHKCJC;
	}

	public uint GDNOONMNBAJ()
	{
		if (HGNAPAADCKO == 0)
		{
			return 0u;
		}
		OJNEHPBJOMA dataById = LKPKEOCIFAI.MBNMAAKDPEP.GetDataById(CLIIIJNJHED.PJNEHDNBLOL);
		if (dataById == null)
		{
			return 0u;
		}
		for (int num = dataById.BJHIGAPDGBP.Count - 1; num >= 0; num--)
		{
			LIHCODLJIHA dataById2 = LKPKEOCIFAI.HLBEBDAMFFM.GetDataById(dataById.BJHIGAPDGBP[num]);
			if (dataById2.EGPHPDPKBGL <= HGNAPAADCKO)
			{
				return dataById2.IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	public uint IEFHGFGFMFC()
	{
		OJNEHPBJOMA dataById = LKPKEOCIFAI.MBNMAAKDPEP.GetDataById(CLIIIJNJHED.PJNEHDNBLOL);
		if (dataById == null)
		{
			LoggerHelper.Error($"[Debug]无效的DpsScoreRewardGroup配置。期数：{CLIIIJNJHED.IHCHOJFOAAJ}");
			return 0u;
		}
		for (int num = dataById.BJHIGAPDGBP.Count - 1; num >= 0; num--)
		{
			LIHCODLJIHA dataById2 = LKPKEOCIFAI.HLBEBDAMFFM.GetDataById(dataById.BJHIGAPDGBP[num]);
			if (dataById2.EGPHPDPKBGL <= BJHPGMCKCHP)
			{
				return dataById2.IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	public uint KPNEGCKGCKA()
	{
		uint num = MECJBIFBNHK() / 3600;
		KCJOPGJEPAG dataById = LKPKEOCIFAI.AEFKKBMHFJJ.GetDataById(CLIIIJNJHED.FKFPPADFNOP);
		if (dataById == null)
		{
			return 0u;
		}
		for (int num2 = dataById.BJHIGAPDGBP.Count - 1; num2 >= 0; num2--)
		{
			OOKDHKGILDA dataById2 = LKPKEOCIFAI.LFMBJIPJBMP.GetDataById(dataById.BJHIGAPDGBP[num2]);
			if (dataById2.EAFGFACGJOP <= num)
			{
				return dataById2.GICFPAGICGE;
			}
		}
		return LKPKEOCIFAI.LFMBJIPJBMP.GetDataById(dataById.BJHIGAPDGBP[0]).GICFPAGICGE;
	}
}
