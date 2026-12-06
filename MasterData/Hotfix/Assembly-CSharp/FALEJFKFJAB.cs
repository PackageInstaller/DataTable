using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;
using LogEngine;

public class FALEJFKFJAB
{
	public const int NPDJGHMDJEF = 3;

	[CompilerGenerated]
	private uint OMBJFPELLFA__BackingField;

	public readonly List<uint> ELOEFPBIGNP = new List<uint>();

	public readonly Dictionary<uint, AJMAMPJGHDA> BGHMKINCFNF = new Dictionary<uint, AJMAMPJGHDA>(4);

	public readonly LIMBDEPPAPB[] MNBJCAKADAP = new LIMBDEPPAPB[3];

	public readonly Dictionary<KPNIDJECOML, int> CKJFLAGPEJK = new Dictionary<KPNIDJECOML, int>(16);

	public readonly Dictionary<KPNIDJECOML, int> KKIDJCKNJGL = new Dictionary<KPNIDJECOML, int>(16);

	public readonly Dictionary<KPNIDJECOML, int> CMLGLMLKAID = new Dictionary<KPNIDJECOML, int>(32);

	public readonly Dictionary<KPNIDJECOML, int> AKOHGPLLCHG = new Dictionary<KPNIDJECOML, int>(16);

	public readonly global::OCKAAAOJGID<uint> DIALLPLKAPJ = new global::OCKAAAOJGID<uint>();

	public uint NJPHIOHJBJJ
	{
		[CompilerGenerated]
		get
		{
			return OMBJFPELLFA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OMBJFPELLFA__BackingField = value;
		}
	}

	public AJMAMPJGHDA CPBCCELOMJJ => BGHMKINCFNF.get_Item(NJPHIOHJBJJ);

	public void OHACFLBAABL()
	{
		KKIDJCKNJGL.Clear();
	}

	public void DNKJMALBFCO(RepeatedField<uint> EGEPAPIPAOE)
	{
		ELOEFPBIGNP.Clear();
		foreach (uint item in EGEPAPIPAOE)
		{
			ELOEFPBIGNP.Add(item);
		}
	}

	private void MNGIAALEDGG()
	{
		RepeatedField<NJEDNGHNLKB> repeatedField = CPBCCELOMJJ?.GOIGHHDIENL?.GOOJKACKHMK?.JDHPLLHFJOB;
		if (repeatedField == null)
		{
			return;
		}
		foreach (NJEDNGHNLKB item in repeatedField)
		{
			if (item == null || item.LPPNHNIELOA == 0)
			{
				continue;
			}
			float num = ((float?)item.PEHCALJNMGF?.FGJNLDPGLHB * FMKAKHAGAKA.KJAJPNBIDKD) ?? 0f;
			float num2 = ((float?)item.PEHCALJNMGF?.ODKBLGEPPDD * FMKAKHAGAKA.KJAJPNBIDKD) ?? 0f;
			if (num <= 0f || num2 <= 0f)
			{
				continue;
			}
			IJJCGHOAMOD dataById = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(item.LPPNHNIELOA);
			if (dataById == null || dataById.CBFPNKJJKLB == 0)
			{
				continue;
			}
			FEFLNFPDAKK dataById2 = LKPKEOCIFAI.DFHEMHCEMCP.GetDataById(dataById.CBFPNKJJKLB);
			if (dataById2?.NOMENHIKNNL?.OMLJOLDNBOE == null)
			{
				continue;
			}
			uint num3 = ((dataById.HPFPHIKHJDO == 0) ? 1u : dataById.HPFPHIKHJDO);
			MAKNBBCPLMP dataById3 = LKPKEOCIFAI.LJAFJDAHGJK.GetDataById(num3);
			if (dataById3 == null)
			{
				continue;
			}
			float eOMNKKLHHGN = num / num2 * 100f;
			foreach (uint item2 in dataById3.BJHIGAPDGBP)
			{
				AOHIOLJFJNL dataById4 = LKPKEOCIFAI.GBDNILCIOGC.GetDataById(item2);
				if (dataById4 != null && FMDCHNMOJJI(dataById4.NPJDNDKOGMG, eOMNKKLHHGN))
				{
					FCCLIGGKCLJ(dataById2.NOMENHIKNNL, (int)dataById4.FJGECCEGDEG);
				}
			}
		}
	}

	private void AEMLOKLFFDC(AKCLPOGBPOE FOKCCMBPPMC)
	{
		if (FOKCCMBPPMC.GMGEDDECHJL != 0)
		{
			GKELJHHJBNI(FOKCCMBPPMC.GMGEDDECHJL);
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Player);
			return;
		}
		using List<uint>.Enumerator enumerator = ELOEFPBIGNP.GetEnumerator();
		if (enumerator.MoveNext())
		{
			uint current = enumerator.Current;
			GKELJHHJBNI(current);
		}
	}

	public void HICADOPHMHN()
	{
		CMLGLMLKAID.Clear();
		for (int i = 0; i < MNBJCAKADAP.Length; i++)
		{
			LIMBDEPPAPB lIMBDEPPAPB = MNBJCAKADAP[i];
			if (!lIMBDEPPAPB.AFFJPPPMDLD)
			{
				continue;
			}
			KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(lIMBDEPPAPB.LPPNHNIELOA);
			if (dataById == null || dataById.CBFPNKJJKLB == 0)
			{
				continue;
			}
			MMADDGJMDOH dataById2 = LKPKEOCIFAI.CDHEJEEJLFM.GetDataById(dataById.CBFPNKJJKLB);
			if (dataById2?.NOMENHIKNNL?.OMLJOLDNBOE != null)
			{
				int num = Math.Min(dataById2.NOMENHIKNNL.OMLJOLDNBOE.Count, dataById2.NOMENHIKNNL.DNKINNAGKKE.Count);
				for (int j = 0; j < num; j++)
				{
					KPNIDJECOML key = (KPNIDJECOML)dataById2.NOMENHIKNNL.OMLJOLDNBOE[j];
					CMLGLMLKAID.TryGetValue(key, out var value);
					CMLGLMLKAID.set_Item(key, value + dataById2.NOMENHIKNNL.DNKINNAGKKE[j]);
				}
			}
		}
	}

	[CompilerGenerated]
	private bool CLFEPIMACHM(uint GLMHFKJLMDP)
	{
		return GLMHFKJLMDP == NJPHIOHJBJJ;
	}

	private void FCCLIGGKCLJ(BNCGODHBJKK HJJFAFPGAKA, int AIJFCOCOIDE)
	{
		if (HJJFAFPGAKA?.OMLJOLDNBOE == null || HJJFAFPGAKA.DNKINNAGKKE == null)
		{
			return;
		}
		int num = Math.Min(HJJFAFPGAKA.OMLJOLDNBOE.Count, HJJFAFPGAKA.DNKINNAGKKE.Count);
		for (int i = 0; i < num; i++)
		{
			KPNIDJECOML kPNIDJECOML = (KPNIDJECOML)HJJFAFPGAKA.OMLJOLDNBOE[i];
			int iDPNPHKPLCG = HJJFAFPGAKA.DNKINNAGKKE[i];
			int num2 = OJOFMKEJNNG(kPNIDJECOML, iDPNPHKPLCG, AIJFCOCOIDE);
			if (num2 != 0)
			{
				AKOHGPLLCHG.TryGetValue(kPNIDJECOML, out var value);
				AKOHGPLLCHG.set_Item(kPNIDJECOML, value + num2);
			}
		}
	}

	private void MEECBPKDIIF()
	{
		for (int i = 0; i < MNBJCAKADAP.Length; i++)
		{
			LIMBDEPPAPB lIMBDEPPAPB = MNBJCAKADAP[i];
			if (!lIMBDEPPAPB.AFFJPPPMDLD || lIMBDEPPAPB.FGJNLDPGLHB <= 0 || lIMBDEPPAPB.ODKBLGEPPDD <= 0)
			{
				continue;
			}
			KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(lIMBDEPPAPB.LPPNHNIELOA);
			if (dataById == null || dataById.CBFPNKJJKLB == 0)
			{
				continue;
			}
			MMADDGJMDOH dataById2 = LKPKEOCIFAI.CDHEJEEJLFM.GetDataById(dataById.CBFPNKJJKLB);
			if (dataById2?.NOMENHIKNNL?.OMLJOLDNBOE == null)
			{
				continue;
			}
			uint num = ((dataById.HPFPHIKHJDO == 0) ? 1u : dataById.HPFPHIKHJDO);
			FAJCNDCKCCA dataById3 = LKPKEOCIFAI.KCEMLCBOLPA.GetDataById(num);
			if (dataById3 == null)
			{
				continue;
			}
			float eOMNKKLHHGN = (float)lIMBDEPPAPB.FGJNLDPGLHB / (float)lIMBDEPPAPB.ODKBLGEPPDD * 100f;
			foreach (uint item in dataById3.BJHIGAPDGBP)
			{
				AFGHFJBCMNJ dataById4 = LKPKEOCIFAI.DDAELCMFCIE.GetDataById(item);
				if (dataById4 != null && FMDCHNMOJJI(dataById4.NPJDNDKOGMG, eOMNKKLHHGN))
				{
					FPPLKMOEGDI(dataById2.NOMENHIKNNL, dataById4.FJGECCEGDEG);
				}
			}
		}
	}

	public bool KEAGMKGPILN(GLHJJIHKCFG AHIMLLJCLLP)
	{
		if (AHIMLLJCLLP == null)
		{
			LoggerHelper.Error("[DarKovPlayer] AddHumanoid 传入 null");
			return false;
		}
		AJMAMPJGHDA aJMAMPJGHDA = new AJMAMPJGHDA(AHIMLLJCLLP);
		uint num = aJMAMPJGHDA.OMPKIALFHKL;
		if (BGHMKINCFNF.ContainsKey(num))
		{
			BGHMKINCFNF.set_Item(num, aJMAMPJGHDA);
		}
		else
		{
			BGHMKINCFNF.Add(num, aJMAMPJGHDA);
			ELOEFPBIGNP.Add(num);
		}
		DIALLPLKAPJ.KPOBJBNKLJP(num);
		return true;
	}

	public (int Durability, int MaxDurability) CDPJBLLOELI()
	{
		return (Durability: CPBCCELOMJJ.GOIGHHDIENL?.FGJNLDPGLHB ?? 0, MaxDurability: CPBCCELOMJJ.GOIGHHDIENL?.ODKBLGEPPDD ?? 0);
	}

	private void FPPLKMOEGDI(BNCGODHBJKK HJJFAFPGAKA, JHCFGJPMEPJ JPOFMKKLNHO)
	{
		if (HJJFAFPGAKA?.OMLJOLDNBOE == null || JPOFMKKLNHO?.OMLJOLDNBOE == null || JPOFMKKLNHO.DNKINNAGKKE == null)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>(HJJFAFPGAKA.OMLJOLDNBOE.Count);
		int num = Math.Min(HJJFAFPGAKA.OMLJOLDNBOE.Count, HJJFAFPGAKA.DNKINNAGKKE.Count);
		for (int i = 0; i < num; i++)
		{
			dictionary.set_Item(HJJFAFPGAKA.OMLJOLDNBOE[i], HJJFAFPGAKA.DNKINNAGKKE[i]);
		}
		int num2 = Math.Min(JPOFMKKLNHO.OMLJOLDNBOE.Count, JPOFMKKLNHO.DNKINNAGKKE.Count);
		for (int j = 0; j < num2; j++)
		{
			int num3 = (int)JPOFMKKLNHO.OMLJOLDNBOE[j];
			if (dictionary.TryGetValue(num3, out var value))
			{
				KPNIDJECOML kPNIDJECOML = (KPNIDJECOML)num3;
				int num4 = OJOFMKEJNNG(kPNIDJECOML, value, (int)JPOFMKKLNHO.DNKINNAGKKE[j]);
				if (num4 != 0)
				{
					AKOHGPLLCHG.TryGetValue(kPNIDJECOML, out var value2);
					AKOHGPLLCHG.set_Item(kPNIDJECOML, value2 + num4);
				}
			}
		}
	}

	public void KPPHHEOIEHK()
	{
		CKJFLAGPEJK.Clear();
		uint num = LKPKEOCIFAI.PBKDJDIEMAG.ADJNKFMJJDD;
		if (num == 0)
		{
			return;
		}
		MapField<int, int> mapField = LKPKEOCIFAI.BHCFFGJEHOI.GetDataById(num)?.NOMENHIKNNL;
		if (mapField == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in mapField)
		{
			KPNIDJECOML key = (KPNIDJECOML)item.Key;
			CKJFLAGPEJK.TryGetValue(key, out var value);
			CKJFLAGPEJK.set_Item(key, value + item.Value);
		}
	}

	public void GKELJHHJBNI(uint DKAMKHHDOLB)
	{
		NJPHIOHJBJJ = DKAMKHHDOLB;
	}

	public bool CADFFGPHLNC(out int MFKPKHGPOCK)
	{
		MFKPKHGPOCK = ELOEFPBIGNP.FindIndex((uint GLMHFKJLMDP) => GLMHFKJLMDP == NJPHIOHJBJJ);
		return MFKPKHGPOCK >= 0;
	}

	private static int OJOFMKEJNNG(KPNIDJECOML PAPJDGEPNMB, int IDPNPHKPLCG, int AIJFCOCOIDE)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ > 4)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000a: Stack underflow*/ > 4)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000a: Unknown opcode: 0xCE*/;
		}
		if (/*Error near IL_001f: Stack underflow*/ <= /*Error near IL_001f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public List<AJMAMPJGHDA> DCAPFGJLHCI()
	{
		List<AJMAMPJGHDA> list = new List<AJMAMPJGHDA>();
		foreach (uint item in ELOEFPBIGNP)
		{
			if (BGHMKINCFNF.TryGetValue(item, out var value))
			{
				list.Add(value);
			}
		}
		return list;
	}

	public void EMFDDFLLNPA(IList<NJEDNGHNLKB> FJCKKPPFOEF)
	{
		for (int i = 0; i < MNBJCAKADAP.Length; i++)
		{
			MNBJCAKADAP[i] = default;
		}
		if (FJCKKPPFOEF != null)
		{
			int num = ((FJCKKPPFOEF.Count < MNBJCAKADAP.Length) ? FJCKKPPFOEF.Count : MNBJCAKADAP.Length);
			for (int j = 0; j < num; j++)
			{
				KEHGBMHMFFC((ECDONPBMFOL)j, FJCKKPPFOEF.get_Item(j));
			}
		}
	}

	private static LIMBDEPPAPB KIGHBHCIIFB(NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null || OIAPNLFMIFI.LPPNHNIELOA == 0)
		{
			return default;
		}
		LIMBDEPPAPB result = new LIMBDEPPAPB
		{
			MEGFONCMLPG = OIAPNLFMIFI.MEGFONCMLPG,
			LPPNHNIELOA = OIAPNLFMIFI.LPPNHNIELOA,
			PLOJGEPEHHL = OIAPNLFMIFI.PLOJGEPEHHL
		};
		if (OIAPNLFMIFI.NKPBLBNDFCH == NJEDNGHNLKB.AKKNLMLJNLD.WeaponExtra)
		{
			HEKAMPMHNIM hEKAMPMHNIM = OIAPNLFMIFI.PEHCALJNMGF;
			if (hEKAMPMHNIM != null)
			{
				result.FGJNLDPGLHB = (int)((float)hEKAMPMHNIM.FGJNLDPGLHB * FMKAKHAGAKA.KJAJPNBIDKD);
				result.ODKBLGEPPDD = (int)((float)hEKAMPMHNIM.ODKBLGEPPDD * FMKAKHAGAKA.KJAJPNBIDKD);
			}
		}
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
		if (dataById == null)
		{
			LoggerHelper.Error($"[DarKovPlayer] 装备槽找不到 EsItem cfgId={OIAPNLFMIFI.LPPNHNIELOA}");
		}
		else
		{
			result.FENDEFKPEFH = dataById;
		}
		return result;
	}

	public bool HHFHMFNDLAG(int MFKPKHGPOCK, out uint GLMHFKJLMDP, out AJMAMPJGHDA DFJAEEODCFH)
	{
		GLMHFKJLMDP = 0u;
		DFJAEEODCFH = null;
		if (MFKPKHGPOCK < 0 || MFKPKHGPOCK >= ELOEFPBIGNP.Count)
		{
			return false;
		}
		GLMHFKJLMDP = ELOEFPBIGNP.get_Item(MFKPKHGPOCK);
		return BGHMKINCFNF.TryGetValue(GLMHFKJLMDP, out DFJAEEODCFH);
	}

	public void KEHGBMHMFFC(ECDONPBMFOL LIIAEDJDEMG, NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (LIIAEDJDEMG >= ECDONPBMFOL.Head && (int)LIIAEDJDEMG < MNBJCAKADAP.Length)
		{
			MNBJCAKADAP[(int)LIIAEDJDEMG] = KIGHBHCIIFB(OIAPNLFMIFI);
		}
	}

	public LIMBDEPPAPB HIDIMBBFEOF(ECDONPBMFOL LIIAEDJDEMG)
	{
		if (LIIAEDJDEMG < ECDONPBMFOL.Head || (int)LIIAEDJDEMG >= MNBJCAKADAP.Length)
		{
			return default;
		}
		return MNBJCAKADAP[(int)LIIAEDJDEMG];
	}

	public bool PNDBHDDDGEK()
	{
		return CPBCCELOMJJ.JPEPGCHBBKD;
	}

	public void BJNDCMFPHAE()
	{
		AKOHGPLLCHG.Clear();
		MEECBPKDIIF();
		MNGIAALEDGG();
	}

	private void JFGONPNIAGH()
	{
		BGHMKINCFNF.Clear();
		ELOEFPBIGNP.Clear();
		foreach (GLHJJIHKCFG item in DMAIBPDOCDD.MHLBKMBMMJI.CEHFLNFNONE.PJDLMKNBJGL)
		{
			AJMAMPJGHDA aJMAMPJGHDA = new AJMAMPJGHDA(item);
			if (BGHMKINCFNF.ContainsKey(aJMAMPJGHDA.OMPKIALFHKL))
			{
				BGHMKINCFNF.set_Item(aJMAMPJGHDA.OMPKIALFHKL, aJMAMPJGHDA);
				continue;
			}
			BGHMKINCFNF.Add(aJMAMPJGHDA.OMPKIALFHKL, aJMAMPJGHDA);
			ELOEFPBIGNP.Add(aJMAMPJGHDA.OMPKIALFHKL);
		}
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Player);
		for (int i = 0; i < MNBJCAKADAP.Length; i++)
		{
			MNBJCAKADAP[i] = default;
		}
	}

	public (uint, uint) FEPLOKHMEBC(int IMGDAMBHIND)
	{
		if (!HHFHMFNDLAG(IMGDAMBHIND, out var _, out var DFJAEEODCFH) || DFJAEEODCFH == null)
		{
			return (0u, 0u);
		}
		HKOGKDLBHCO hKOGKDLBHCO = DFJAEEODCFH.GOIGHHDIENL?.CAPOIBMIJAF;
		if (hKOGKDLBHCO?.HHCCPINIOMA == null)
		{
			return (0u, 0u);
		}
		return (hKOGKDLBHCO.HHCCPINIOMA.NJDOHPDMNOG, hKOGKDLBHCO.HHCCPINIOMA.EJDPDLJHBNN);
	}

	public void IPIPCMINMCD(AKCLPOGBPOE FOKCCMBPPMC)
	{
		JFGONPNIAGH();
		AEMLOKLFFDC(FOKCCMBPPMC);
	}

	private static bool FMDCHNMOJJI(RepeatedField<int> FMDDONDECMJ, float EOMNKKLHHGN)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0005: Stack underflow*/ >= -1)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Unknown opcode: 0xE9*/;
		}
		if (/*Error near IL_0022: Stack underflow*/ > /*Error near IL_0022: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 32;
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}
}
