using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UI._3DModel.CollectionRoom;
using UnityEngine;

public class OCOKBDONLOK : Singleton<OCOKBDONLOK>
{
	[CompilerGenerated]
	private sealed class PDPAPDANFBD
	{
		public EHHOIKPPCHM itemData;

		public PDPAPDANFBD()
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

		internal int CNCMLLMKCMF(MFIGHDBBMCJ arg)
		{
			if (!Singleton<OCOKBDONLOK>.Instance.AHFJGHKCOEB(itemData.GCOIMLPPGIH).FODBJDFHHJC)
			{
				return 0;
			}
			return 1;
		}

		internal int JNJOJIAFACG(MFIGHDBBMCJ arg)
		{
			if (!Singleton<OCOKBDONLOK>.Instance.ICKJCAGKHFN(itemData.OEEJMMKLOLE).FODBJDFHHJC)
			{
				return 0;
			}
			return 1;
		}
	}

	private NDICICOELBD PMEKPKHCLKG;

	private Dictionary<uint, Dictionary<uint, GPDKGJNAOKO>> EIFKIIECAKM = new Dictionary<uint, Dictionary<uint, GPDKGJNAOKO>>();

	private Dictionary<uint, GPDKGJNAOKO> IGCJIBMMNGC = new Dictionary<uint, GPDKGJNAOKO>();

	private RepeatedField<uint> OOKFONPLDBK = new RepeatedField<uint>();

	[CompilerGenerated]
	private RepeatedField<uint> JFDGEODGCFC__BackingField;

	[CompilerGenerated]
	private uint JCJLJGDBAFG__BackingField;

	[CompilerGenerated]
	private long PPEMOBAPEAH__BackingField;

	public List<CLNDGHLOHNP> ELAEOJPAJAF = new List<CLNDGHLOHNP>();

	public List<CLNDGHLOHNP> MEEOCHPFKFL = new List<CLNDGHLOHNP>();

	public const string BOIKJJGPPOA = "Handmade";

	private List<EHHOIKPPCHM> DGALNCOEBDL = new List<EHHOIKPPCHM>();

	public Dictionary<uint, JNOAAKJPKJL> NOPCPHANHJF;

	public NDICICOELBD KBDHOPPAJHG => PMEKPKHCLKG;

	public Dictionary<uint, GPDKGJNAOKO> HCOOEBEGNDK => IGCJIBMMNGC;

	public RepeatedField<uint> ONFCFNKGCBA => OOKFONPLDBK;

	public uint BDBLIFFMHNC => PMEKPKHCLKG?.MFBBLNDDNGC ?? 0;

	public uint OPLJIBBDCDE => PMEKPKHCLKG?.OPLJIBBDCDE ?? 0;

	public uint OOPCDMFNNIE => PMEKPKHCLKG?.OOPCDMFNNIE ?? 0;

	public bool CEACAKHIHKN
	{
		get
		{
			for (uint num = 1u; num <= JDFDGIIJIJL; num++)
			{
				if (JFOHCHJKKKG(num))
				{
					return true;
				}
			}
			return false;
		}
	}

	public RepeatedField<uint> EKJCMIJMLDO
	{
		[CompilerGenerated]
		get
		{
			return JFDGEODGCFC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JFDGEODGCFC__BackingField = value;
		}
	}

	public uint HANEODGLNDF
	{
		[CompilerGenerated]
		get
		{
			return JCJLJGDBAFG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JCJLJGDBAFG__BackingField = value;
		}
	}

	public long JDFDGIIJIJL
	{
		[CompilerGenerated]
		get
		{
			return PPEMOBAPEAH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PPEMOBAPEAH__BackingField = value;
		}
	}

	public List<EHHOIKPPCHM> PHGIHMLDDHF => DGALNCOEBDL;

	private void PKEOFDKMMBD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!JJMDJGJNBFB() || IHIJNGMLPPK == null || IHIJNGMLPPK.PGLIFEADPLM == null)
		{
			return;
		}
		uint num = (uint)IHIJNGMLPPK.PGLIFEADPLM;
		if (HOMJKCMHFCE.OMFPOKKFHHO(num).PAPJDGEPNMB == 132)
		{
			GMNFDMJBOGC(num);
			if (PGCDLFJOLEL.LJKDKLIKALA("Handmade" + num))
			{
				return;
			}
			PGCDLFJOLEL.JLMFMPLFJFL("Handmade" + num, 1);
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Recreationdeck");
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KKNPMFFIBLA>(AFKDMDMGOAJ.MsgScHandmadeData, DBHENCNCMIB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CDPPFOGBICB>(AFKDMDMGOAJ.MsgScSetHandmadeData, KAEBKJFBCLK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EDPNGCHJPJM>(AFKDMDMGOAJ.MsgScSetHandmadeWallPaper, MHAMLICPFOL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OIJFHIONFHK>(AFKDMDMGOAJ.MsgScSetHandmadeCompart, PMHMHHEPMOK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OGFLOFOGAEI>(AFKDMDMGOAJ.MsgScHandmadeScoreUpdate, EFJPKOIKEDJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JAHIGEEMKAA>(AFKDMDMGOAJ.MsgScHandmadeClaimReward, AFIOJALFAKA);
		MODICEEOPPK();
	}

	public CNMMKFNGAMN CKFFIHFAHIA(uint KOKKEMABOMA)
	{
		LKPKEOCIFAI.AKBPJDNDBLC.ForcePreLoadAll();
		foreach (CNMMKFNGAMN item in LKPKEOCIFAI.AKBPJDNDBLC.GetList())
		{
			if (item.OIAPNLFMIFI == KOKKEMABOMA)
			{
				return item;
			}
		}
		return null;
	}

	public string LIDGHKPHOMP(uint PHGCEEHHLEB, int LLHOLOLDGHL)
	{
		for (int i = 0; i < LKPKEOCIFAI.DNEAOOPFCCN.Count; i++)
		{
			IMJMMDHCCAC dataByIndex = LKPKEOCIFAI.DNEAOOPFCCN.GetDataByIndex(i);
			if (dataByIndex.PAPJDGEPNMB == PHGCEEHHLEB && dataByIndex.LLHOLOLDGHL == LLHOLOLDGHL)
			{
				return JPKBLHJDOAI.MEKONCAOKFG(dataByIndex.LOFOELMBDBM);
			}
		}
		return string.Empty;
	}

	public bool DNKLCCDCDNN()
	{
		if (!EGJPIFDBFJK())
		{
			return false;
		}
		return CEACAKHIHKN;
	}

	public bool IKPHDKGCNAO()
	{
		LKPKEOCIFAI.KLEDGHPGDFA.ForcePreLoadAll();
		foreach (FADCCCMEAGF item in LKPKEOCIFAI.KLEDGHPGDFA.GetList())
		{
			if (PGCDLFJOLEL.OOCOIBFDPPE("Handmade" + item.IHCHOJFOAAJ) == 1 && item.IHCHOJFOAAJ != LKPKEOCIFAI.PIBEGEOMEJF.KNEAHGFHHEF)
			{
				return true;
			}
		}
		return false;
	}

	public CLNDGHLOHNP FPGJLCJDFEK()
	{
		return PPCMCDGGMCE(ELAEOJPAJAF, AMGCDEHKJPB: true);
	}

	private unsafe void OBCHDOFBGGJ()
	{
		DGALNCOEBDL?.Clear();
		DGALNCOEBDL = new List<EHHOIKPPCHM>();
		List<EHHOIKPPCHM> list = new List<EHHOIKPPCHM>();
		Dictionary<uint, EHHOIKPPCHM> dictionary = new Dictionary<uint, EHHOIKPPCHM>();
		LKPKEOCIFAI.AKBPJDNDBLC.ForcePreLoadAll();
		foreach (CNMMKFNGAMN item in LKPKEOCIFAI.AKBPJDNDBLC.GetList())
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.OIAPNLFMIFI);
			if (dataById == null || dataById.FJOHFBDLKDH.Count <= 0 || dataById.FJOHFBDLKDH[0] != item.IHCHOJFOAAJ)
			{
				int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(item.OIAPNLFMIFI, MDNIILLFDAD: false, 0L);
				if (num != 0 && HOMJKCMHFCE.LCKCNCHCODK(item.IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.Handmade))
				{
					EHHOIKPPCHM eHHOIKPPCHM = new EHHOIKPPCHM(item, num);
					bool fODBJDFHHJC = PGCDLFJOLEL.OOCOIBFDPPE("Handmade" + eHHOIKPPCHM.HLBEMDFFEFE.IHCHOJFOAAJ, 1) == 1;
					eHHOIKPPCHM.FODBJDFHHJC = fODBJDFHHJC;
					list.Add(eHHOIKPPCHM);
					dictionary.Add(eHHOIKPPCHM.GCOIMLPPGIH, eHHOIKPPCHM);
				}
			}
		}
		foreach (KeyValuePair<uint, GPDKGJNAOKO> item2 in HCOOEBEGNDK)
		{
			if (dictionary.TryGetValue(item2.Value.MMABGJHKGAM, out var value))
			{
				value.GCJGMEPNDLK();
			}
		}
		DGALNCOEBDL = ((IEnumerable<EHHOIKPPCHM>)list).OrderBy((Func<EHHOIKPPCHM, int>)((EHHOIKPPCHM o) =>
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0008: Stack underflow*/ > (int)checked((ushort)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0008: Read out of bounds.*/;
		})).ThenByDescending((Func<EHHOIKPPCHM, int>)((EHHOIKPPCHM o) =>
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0008: Stack underflow*/ > (nint)(*(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		})).ThenBy((Func<EHHOIKPPCHM, uint>)((EHHOIKPPCHM o) =>
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0008: Stack underflow*/ > *(int*)(nint)/*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ != /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		}))
			.ToList();
	}

	public bool JFOHCHJKKKG(uint JJDBINEHHEK)
	{
		if (MEEOCHPFKFL == null || MEEOCHPFKFL.Count == 0 || JJDBINEHHEK > MEEOCHPFKFL.Count)
		{
			return false;
		}
		CLNDGHLOHNP cLNDGHLOHNP = MEEOCHPFKFL.get_Item((int)(JJDBINEHHEK - 1));
		if (!KCCMPMGDHHC(JJDBINEHHEK, EKJCMIJMLDO))
		{
			return cLNDGHLOHNP.OOPCDMFNNIE <= OOPCDMFNNIE;
		}
		return false;
	}

	public EHHOIKPPCHM GLHIMIIJCPH(uint DIFPDBHBDAA, uint MJEDPCANPAK)
	{
		List<uint> list = new List<uint>();
		foreach (EHHOIKPPCHM item in DGALNCOEBDL)
		{
			if (item.OEEJMMKLOLE == 0)
			{
				continue;
			}
			foreach (HGOCGFLJGEH item2 in Singleton<ELCLECKEIGP>.Instance.LPDNFJKONPM(DIFPDBHBDAA, item.OEEJMMKLOLE))
			{
				if (MJEDPCANPAK == item2.FGGOFDJBDKM)
				{
					list.Add(item.OEEJMMKLOLE);
					break;
				}
			}
		}
		foreach (EHHOIKPPCHM item3 in DGALNCOEBDL)
		{
			if (item3.GCOIMLPPGIH == DIFPDBHBDAA && !list.Contains(item3.OEEJMMKLOLE))
			{
				return item3;
			}
		}
		return null;
	}

	public void LPBGBEDPBAI(uint KOKKEMABOMA)
	{
		if (HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA).PAPJDGEPNMB == 133 && KOKKEMABOMA != LKPKEOCIFAI.PIBEGEOMEJF.KNEAHGFHHEF)
		{
			PGCDLFJOLEL.JLMFMPLFJFL("Handmade" + KOKKEMABOMA, 1);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Recreationdeck");
		}
	}

	public CLNDGHLOHNP MLHBKLMPMGL()
	{
		for (int i = 0; i < MEEOCHPFKFL.Count; i++)
		{
			CLNDGHLOHNP cLNDGHLOHNP = MEEOCHPFKFL.get_Item(i);
			if (!KCCMPMGDHHC(cLNDGHLOHNP.IHCHOJFOAAJ))
			{
				return cLNDGHLOHNP;
			}
		}
		return null;
	}

	public CLNDGHLOHNP NEIPLPGNIEF(CLNDGHLOHNP FCFJGGLPJNF, bool GNNMPHMIFFF)
	{
		return INPDHAKBFPE(MEEOCHPFKFL, FCFJGGLPJNF, GNNMPHMIFFF);
	}

	public CLNDGHLOHNP PDHODDBNKBN(CLNDGHLOHNP FCFJGGLPJNF, bool GNNMPHMIFFF)
	{
		return INPDHAKBFPE(ELAEOJPAJAF, FCFJGGLPJNF, GNNMPHMIFFF);
	}

	private void KAEBKJFBCLK(CDPPFOGBICB BPNAMLNEDMJ)
	{
	}

	public string JJMPDBONEPP(int NLNIODAMACF)
	{
		JPKBLHJDOAI jPKBLHJDOAI = LKPKEOCIFAI.MFNNNDONHEB.GetDataById(NLNIODAMACF, ignoreEmpty: true)?.LOFOELMBDBM;
		if (jPKBLHJDOAI == null)
		{
			return string.Empty;
		}
		return JPKBLHJDOAI.MEKONCAOKFG(jPKBLHJDOAI);
	}

	public bool ANDGHMIDOBB(bool KOFCAHCNGBC = false)
	{
		LKPKEOCIFAI.AKBPJDNDBLC.ForcePreLoadAll();
		foreach (CNMMKFNGAMN item in LKPKEOCIFAI.AKBPJDNDBLC.GetList())
		{
			if ((!KOFCAHCNGBC || item.PAPJDGEPNMB == 1) && item.JDPLBAMGNAN == 0 && Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(item.OIAPNLFMIFI, MDNIILLFDAD: false, 0L) != 0)
			{
				string mDODOCLDJJO = "Handmade" + item.OIAPNLFMIFI;
				if (!PGCDLFJOLEL.LJKDKLIKALA(mDODOCLDJJO))
				{
					return true;
				}
				if (PGCDLFJOLEL.OOCOIBFDPPE(mDODOCLDJJO) == 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void IHEBBDEOPPD(uint KOKKEMABOMA)
	{
		if (PHGIHMLDDHF == null || PHGIHMLDDHF.Count == 0)
		{
			return;
		}
		foreach (EHHOIKPPCHM item in PHGIHMLDDHF)
		{
			if (item.MPHHMBBAMOB > 0 && item.HLBEMDFFEFE.IHCHOJFOAAJ == KOKKEMABOMA)
			{
				item.FODBJDFHHJC = false;
				if (PGCDLFJOLEL.OOCOIBFDPPE("Handmade" + item.JDCOBDCNKLP.OIAPNLFMIFI) == 1)
				{
					PGCDLFJOLEL.JLMFMPLFJFL("Handmade" + item.JDCOBDCNKLP.OIAPNLFMIFI, 0);
				}
			}
		}
	}

	public void OJOCGGBAAEA(uint EFKPCFMGLBF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JANLKOLFCPM jANLKOLFCPM = new JANLKOLFCPM();
		jANLKOLFCPM.MFBBLNDDNGC = EFKPCFMGLBF;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jANLKOLFCPM, JJKNCOLEFOO);
	}

	public void KMKDKIBDJLG()
	{
		using List<EHHOIKPPCHM>.Enumerator enumerator = PHGIHMLDDHF.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PDPAPDANFBD CS_0024_003C_003E8__locals8 = new PDPAPDANFBD();
			CS_0024_003C_003E8__locals8.itemData = enumerator.Current;
			if (CS_0024_003C_003E8__locals8.itemData.OEEJMMKLOLE != 0)
			{
				Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(DIMDDAKHCEB.LKGLLBNHDIO(CS_0024_003C_003E8__locals8.itemData.JDCOBDCNKLP.PAPJDGEPNMB, CS_0024_003C_003E8__locals8.itemData.OEEJMMKLOLE), (MFIGHDBBMCJ arg) => Singleton<OCOKBDONLOK>.Instance.ICKJCAGKHFN(CS_0024_003C_003E8__locals8.itemData.OEEJMMKLOLE).FODBJDFHHJC ? 1 : 0);
			}
			else
			{
				Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(DIMDDAKHCEB.LKGLLBNHDIO(CS_0024_003C_003E8__locals8.itemData.JDCOBDCNKLP.PAPJDGEPNMB, CS_0024_003C_003E8__locals8.itemData.GCOIMLPPGIH), (MFIGHDBBMCJ arg) => Singleton<OCOKBDONLOK>.Instance.AHFJGHKCOEB(CS_0024_003C_003E8__locals8.itemData.GCOIMLPPGIH).FODBJDFHHJC ? 1 : 0);
			}
		}
	}

	private void PMHMHHEPMOK(OIJFHIONFHK BPNAMLNEDMJ)
	{
		PMEKPKHCLKG.MFBBLNDDNGC = BPNAMLNEDMJ.MFBBLNDDNGC;
		Singleton<JAFOLEPKFME>.Instance.LCCKMHPJABB(BPNAMLNEDMJ.MFBBLNDDNGC);
	}

	public string AFCGNLGOJCA(uint MICLJJNHJEA)
	{
		return MICLJJNHJEA switch
		{
			1u => HOMJKCMHFCE.OEFJKLGKDEC(810094), 
			2u => HOMJKCMHFCE.OEFJKLGKDEC(810095), 
			3u => HOMJKCMHFCE.OEFJKLGKDEC(810096), 
			_ => HOMJKCMHFCE.OEFJKLGKDEC(810094), 
		};
	}

	private void AFIOJALFAKA(JAHIGEEMKAA BPNAMLNEDMJ)
	{
		CNGFHEJIBNA(BPNAMLNEDMJ.EKJCMIJMLDO);
	}

	public bool KCCMPMGDHHC(uint JJDBINEHHEK)
	{
		return KCCMPMGDHHC(JJDBINEHHEK, EKJCMIJMLDO);
	}

	private void GMNFDMJBOGC(uint KOKKEMABOMA)
	{
		Singleton<JAFOLEPKFME>.Instance.HOPLMAKLCFM();
		int mPHHMBBAMOB = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(KOKKEMABOMA, MDNIILLFDAD: false, 0L);
		foreach (EHHOIKPPCHM item in PHGIHMLDDHF)
		{
			if (item.GCOIMLPPGIH.Equals(KOKKEMABOMA))
			{
				item.MPHHMBBAMOB = mPHHMBBAMOB;
				break;
			}
		}
	}

	private void CNGFHEJIBNA(RepeatedField<uint> CAMBMCFKNCL)
	{
		EKJCMIJMLDO = CAMBMCFKNCL;
		ELAEOJPAJAF = new List<CLNDGHLOHNP>();
		LKPKEOCIFAI.JJJNBBDINGF.ForcePreLoadAll();
		JDFDGIIJIJL = LKPKEOCIFAI.JJJNBBDINGF.Count;
		MEEOCHPFKFL = LKPKEOCIFAI.JJJNBBDINGF.GetList();
		MEEOCHPFKFL = MEEOCHPFKFL.OrderBy((CLNDGHLOHNP x) => x.BJHIGAPDGBP).ToList();
		foreach (CLNDGHLOHNP item in MEEOCHPFKFL)
		{
			if (JFOHCHJKKKG(item.BJHIGAPDGBP) || KCCMPMGDHHC(item.BJHIGAPDGBP))
			{
				HANEODGLNDF = item.BJHIGAPDGBP;
			}
			if (item.IGPIACEHHHP)
			{
				ELAEOJPAJAF.Add(item);
			}
		}
	}

	public void HIEEPMPIBJD()
	{
		PMEKPKHCLKG = null;
		EIFKIIECAKM?.Clear();
		IGCJIBMMNGC?.Clear();
		OOKFONPLDBK?.Clear();
		EKJCMIJMLDO?.Clear();
		ELAEOJPAJAF?.Clear();
		HANEODGLNDF = 0u;
		JDFDGIIJIJL = 0L;
		MEEOCHPFKFL?.Clear();
	}

	public GPDKGJNAOKO KOHNAPBDBJD(uint OEFOFOENJAE)
	{
		if (OEFOFOENJAE == 0)
		{
			return null;
		}
		if (IGCJIBMMNGC != null && IGCJIBMMNGC.TryGetValue(OEFOFOENJAE, out var value))
		{
			return value;
		}
		return null;
	}

	private CLNDGHLOHNP PPCMCDGGMCE(List<CLNDGHLOHNP> NIOABBOEJCH, bool AMGCDEHKJPB = false)
	{
		int num = 0;
		for (int i = 0; i < NIOABBOEJCH.Count; i++)
		{
			CLNDGHLOHNP cLNDGHLOHNP = NIOABBOEJCH.get_Item(i);
			bool flag = HANEODGLNDF > cLNDGHLOHNP.BJHIGAPDGBP;
			if (AMGCDEHKJPB)
			{
				flag = HANEODGLNDF >= cLNDGHLOHNP.BJHIGAPDGBP;
			}
			if (flag)
			{
				num = i + 1;
			}
		}
		if (num >= NIOABBOEJCH.Count)
		{
			num = NIOABBOEJCH.Count - 1;
		}
		return NIOABBOEJCH.get_Item(num);
	}

	public bool EGJPIFDBFJK()
	{
		bool flag = Singleton<KCCEOAPFOEH>.Instance.FAKIDMEIPPK(10211u);
		bool flag2 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.HandmadeRoom);
		return flag & flag2;
	}

	public EHHOIKPPCHM BPCFNDOHCFF(uint KOKKEMABOMA)
	{
		for (int i = 0; i < DGALNCOEBDL.Count; i++)
		{
			EHHOIKPPCHM eHHOIKPPCHM = DGALNCOEBDL.get_Item(i);
			if (eHHOIKPPCHM.HLBEMDFFEFE.IHCHOJFOAAJ == KOKKEMABOMA)
			{
				return eHHOIKPPCHM;
			}
		}
		return null;
	}

	public void HEJADEBFGOL()
	{
		LKPKEOCIFAI.KLEDGHPGDFA.ForcePreLoadAll();
		foreach (FADCCCMEAGF item in LKPKEOCIFAI.KLEDGHPGDFA.GetList())
		{
			if (PGCDLFJOLEL.OOCOIBFDPPE("Handmade" + item.IHCHOJFOAAJ) == 1)
			{
				PGCDLFJOLEL.JLMFMPLFJFL("Handmade" + item.IHCHOJFOAAJ, 0);
			}
		}
	}

	public void NPNLGGBPPOH(RepeatedField<NKONNFBHNPD> LBBCJLGNJKI)
	{
		foreach (uint item in Singleton<JAFOLEPKFME>.Instance.NGNOGMOAOKE)
		{
			DAFJBIAPLNJ dAFJBIAPLNJ = Singleton<JAFOLEPKFME>.Instance.DDADDHHOIML(item);
			if (dAFJBIAPLNJ == null)
			{
				continue;
			}
			EHHOIKPPCHM eHHOIKPPCHM = new EHHOIKPPCHM(LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(dAFJBIAPLNJ.GCOIMLPPGIH), 1, item);
			bool fODBJDFHHJC = PGCDLFJOLEL.OOCOIBFDPPE("Handmade" + eHHOIKPPCHM.HLBEMDFFEFE.IHCHOJFOAAJ + eHHOIKPPCHM.OEEJMMKLOLE, 1) == 1;
			eHHOIKPPCHM.FODBJDFHHJC = fODBJDFHHJC;
			foreach (NKONNFBHNPD item2 in LBBCJLGNJKI)
			{
				if (item2.ACIBPBNJPFD == item)
				{
					eHHOIKPPCHM.GCGGNLDIAKE();
				}
			}
			DGALNCOEBDL.Add(eHHOIKPPCHM);
		}
		KMKDKIBDJLG();
	}

	public void OEMIEOCKPLK(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EEJLAFIONHB dKMPBDOFJNA = new EEJLAFIONHB();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void OADCGABLHFG(RepeatedField<uint> PDIFEKCMJNP)
	{
		EIFKIIECAKM.Clear();
		IGCJIBMMNGC.Clear();
		OOKFONPLDBK = PDIFEKCMJNP;
		foreach (uint item in PDIFEKCMJNP)
		{
			GPDKGJNAOKO gPDKGJNAOKO = new GPDKGJNAOKO(item);
			IGCJIBMMNGC.set_Item(item, gPDKGJNAOKO);
			if (!EIFKIIECAKM.ContainsKey(gPDKGJNAOKO.IPEKHAONMNO))
			{
				EIFKIIECAKM.Add(gPDKGJNAOKO.IPEKHAONMNO, new Dictionary<uint, GPDKGJNAOKO>());
			}
			if (!EIFKIIECAKM.get_Item(gPDKGJNAOKO.IPEKHAONMNO).ContainsKey(gPDKGJNAOKO.CBGMJKOMMPB))
			{
				EIFKIIECAKM.get_Item(gPDKGJNAOKO.IPEKHAONMNO).Add(gPDKGJNAOKO.CBGMJKOMMPB, gPDKGJNAOKO);
				continue;
			}
			Debug.LogError($"mylog:{EIFKIIECAKM.get_Item(gPDKGJNAOKO.IPEKHAONMNO).get_Item(gPDKGJNAOKO.CBGMJKOMMPB).KGKGMBEKGAO} 重复位置 {gPDKGJNAOKO.KGKGMBEKGAO}");
			EIFKIIECAKM.get_Item(gPDKGJNAOKO.IPEKHAONMNO).set_Item(gPDKGJNAOKO.CBGMJKOMMPB, gPDKGJNAOKO);
		}
	}

	public JNOAAKJPKJL IDKJOKAEBIE(uint KOKKEMABOMA)
	{
		if (NOPCPHANHJF == null)
		{
			NOPCPHANHJF = new Dictionary<uint, JNOAAKJPKJL>();
		}
		if (!NOPCPHANHJF.ContainsKey(KOKKEMABOMA))
		{
			LKPKEOCIFAI.AKBPJDNDBLC.ForcePreLoadAll();
			List<CNMMKFNGAMN> list = LKPKEOCIFAI.AKBPJDNDBLC.GetList();
			JNOAAKJPKJL jNOAAKJPKJL = null;
			foreach (CNMMKFNGAMN item in list)
			{
				if (item.OIAPNLFMIFI == KOKKEMABOMA)
				{
					jNOAAKJPKJL = new JNOAAKJPKJL(item, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(item.OIAPNLFMIFI, MDNIILLFDAD: false, 0L));
					NOPCPHANHJF.Add(jNOAAKJPKJL.HFECNFHCGGM, jNOAAKJPKJL);
					break;
				}
			}
			return jNOAAKJPKJL;
		}
		return NOPCPHANHJF.get_Item(KOKKEMABOMA);
	}

	public void LHKBAGPNINN(RepeatedField<uint> IKFDAONOKLM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GCNMDKPGDON gCNMDKPGDON = new GCNMDKPGDON();
		gCNMDKPGDON.PCILPNCKCPP.AddRange(IKFDAONOKLM);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gCNMDKPGDON, JJKNCOLEFOO);
	}

	private void DBHENCNCMIB(KKNPMFFIBLA BPNAMLNEDMJ)
	{
		CBJFHHKBFEI(BPNAMLNEDMJ.ONGIJBPKOLF);
		CGAICNLHOAN(BPNAMLNEDMJ.ONGIJBPKOLF.NDHDOOMPOGJ, BPNAMLNEDMJ.AHECBGOILFI);
		NPNLGGBPPOH(BPNAMLNEDMJ.OLNKDEBFBDK);
	}

	private unsafe bool KCCMPMGDHHC(uint JJDBINEHHEK, RepeatedField<uint> MKEOLDGOINF)
	{
		//IL_002c: Expected Obj, but got F4
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0026: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			_ = (double)/*Error near IL_0008: Stack underflow*/;
			if ((int)(float)null != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0015: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0018: Stack underflow*/ < 5)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001f: Stack underflow*/ <= /*Error near IL_0018: ldloca 49 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0024: Stack underflow*/ < /*Error near IL_0024: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0028: Stack underflow*/ != (short)2)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_002b: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			Unsafe.Write((void*)(nint)/*Error near IL_002c: Stack underflow*/, /*Error near IL_002c: Stack underflow*/);
			if (/*Error near IL_002e: Stack underflow*/ == /*Error near IL_002e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_002e: Read out of bounds.*/;
		}
		Unsafe.Write((void*)(nint)/*Error near IL_002c: Stack underflow*/, (object)(float)/*Error near IL_002b: Stack underflow*/);
		if (/*Error near IL_002e: Stack underflow*/ == /*Error near IL_002e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_002e: Read out of bounds.*/;
	}

	public void KGCGDHJAJNM()
	{
		if (PHGIHMLDDHF == null || PHGIHMLDDHF.Count == 0)
		{
			return;
		}
		foreach (EHHOIKPPCHM item in PHGIHMLDDHF)
		{
			if (item.MPHHMBBAMOB > 0)
			{
				item.FODBJDFHHJC = false;
				if (PGCDLFJOLEL.OOCOIBFDPPE("Handmade" + item.JDCOBDCNKLP.OIAPNLFMIFI) == 1)
				{
					PGCDLFJOLEL.JLMFMPLFJFL("Handmade" + item.JDCOBDCNKLP.OIAPNLFMIFI, 0);
				}
			}
		}
	}

	public void FBJMOHNKNHJ(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		foreach (GPDKGJNAOKO value in IGCJIBMMNGC.Values)
		{
			repeatedField.Add(value.GMLPDEGJOFB());
		}
	}

	private CLNDGHLOHNP INPDHAKBFPE(List<CLNDGHLOHNP> NIOABBOEJCH, CLNDGHLOHNP FCFJGGLPJNF, bool GNNMPHMIFFF)
	{
		int num = NIOABBOEJCH.IndexOf(FCFJGGLPJNF);
		if (num < 0)
		{
			return null;
		}
		if (GNNMPHMIFFF)
		{
			num++;
			if (num >= NIOABBOEJCH.Count)
			{
				Debug.LogError($"mylog:错误等级：{num}");
				num %= NIOABBOEJCH.Count;
			}
		}
		else
		{
			num--;
			if (num < 0)
			{
				Debug.LogError($"mylog:错误等级：{num}");
				num += NIOABBOEJCH.Count;
			}
		}
		return NIOABBOEJCH.get_Item(num);
	}

	public CLNDGHLOHNP PCIODLAPLIH()
	{
		CLNDGHLOHNP result = LKPKEOCIFAI.JJJNBBDINGF.GetDataById(1L);
		foreach (CLNDGHLOHNP item in MEEOCHPFKFL)
		{
			if (item.CFPDINLKEEA <= PMEKPKHCLKG.OOPCDMFNNIE)
			{
				result = item;
				continue;
			}
			break;
		}
		return result;
	}

	public EHHOIKPPCHM AHFJGHKCOEB(uint GCOIMLPPGIH)
	{
		foreach (EHHOIKPPCHM item in DGALNCOEBDL)
		{
			if (item.GCOIMLPPGIH == GCOIMLPPGIH)
			{
				return item;
			}
		}
		return null;
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, PKEOFDKMMBD);
	}

	public void MGKFJKIMBJO(List<uint> AABBMDLMBLL)
	{
		KBDHOPPAJHG.NDHDOOMPOGJ.Clear();
		KBDHOPPAJHG.NDHDOOMPOGJ.AddRange(AABBMDLMBLL);
		OADCGABLHFG(new RepeatedField<uint> { AABBMDLMBLL });
		OBCHDOFBGGJ();
	}

	public bool BFHJMMDNIGA(uint DIFPDBHBDAA)
	{
		CNMMKFNGAMN dataById = LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(DIFPDBHBDAA);
		if (dataById == null)
		{
			return false;
		}
		return Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(dataById.OIAPNLFMIFI, MDNIILLFDAD: false, 0L) > 0;
	}

	public void FPFBHJCPCKC(uint OHALKMECEIG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JPFJJLEDOPI jPFJJLEDOPI = new JPFJJLEDOPI();
		jPFJJLEDOPI.OPLJIBBDCDE = OHALKMECEIG;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jPFJJLEDOPI, JJKNCOLEFOO);
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KKNPMFFIBLA>(AFKDMDMGOAJ.MsgScHandmadeData, DBHENCNCMIB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CDPPFOGBICB>(AFKDMDMGOAJ.MsgScSetHandmadeData, KAEBKJFBCLK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EDPNGCHJPJM>(AFKDMDMGOAJ.MsgScSetHandmadeWallPaper, MHAMLICPFOL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OIJFHIONFHK>(AFKDMDMGOAJ.MsgScSetHandmadeCompart, PMHMHHEPMOK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OGFLOFOGAEI>(AFKDMDMGOAJ.MsgScHandmadeScoreUpdate, EFJPKOIKEDJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JAHIGEEMKAA>(AFKDMDMGOAJ.MsgScHandmadeClaimReward, AFIOJALFAKA);
		BKLNOBHICGJ();
	}

	public void CGAICNLHOAN(RepeatedField<uint> AABBMDLMBLL, RepeatedField<uint> BFNAHKCNKIC, uint HKGLBNBKOKC = 0u, uint MBIGBMGNEAE = 0u)
	{
		OADCGABLHFG(AABBMDLMBLL);
		if (HKGLBNBKOKC != 0 && PMEKPKHCLKG != null)
		{
			PMEKPKHCLKG.MFBBLNDDNGC = HKGLBNBKOKC;
		}
		if (MBIGBMGNEAE != 0 && PMEKPKHCLKG != null)
		{
			PMEKPKHCLKG.OPLJIBBDCDE = MBIGBMGNEAE;
		}
		OBCHDOFBGGJ();
		LDMMKEONPHB(BFNAHKCNKIC);
		if (null != MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB && null != MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager)
		{
			MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.DAAMKNPDBNE();
		}
	}

	private void EFJPKOIKEDJ(OGFLOFOGAEI BPNAMLNEDMJ)
	{
		PMEKPKHCLKG.OOPCDMFNNIE = BPNAMLNEDMJ.BIMMGGPPNJC;
		foreach (CLNDGHLOHNP item in MEEOCHPFKFL)
		{
			if (JFOHCHJKKKG(item.BJHIGAPDGBP) || KCCMPMGDHHC(item.BJHIGAPDGBP))
			{
				HANEODGLNDF = item.BJHIGAPDGBP;
			}
		}
	}

	public bool JJMDJGJNBFB()
	{
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.HandmadeRoom);
	}

	public string KEGLINCFMAJ(uint MICLJJNHJEA)
	{
		return MICLJJNHJEA switch
		{
			1u => HOMJKCMHFCE.OEFJKLGKDEC(800238), 
			2u => HOMJKCMHFCE.OEFJKLGKDEC(800237), 
			3u => HOMJKCMHFCE.OEFJKLGKDEC(800236), 
			_ => HOMJKCMHFCE.OEFJKLGKDEC(800238), 
		};
	}

	public EHHOIKPPCHM ICKJCAGKHFN(uint ALNDEPBGIJC)
	{
		foreach (EHHOIKPPCHM item in DGALNCOEBDL)
		{
			if (item.OEEJMMKLOLE == ALNDEPBGIJC)
			{
				return item;
			}
		}
		return null;
	}

	public string LHLDIOICJLL(uint MICLJJNHJEA)
	{
		return MICLJJNHJEA switch
		{
			1u => HOMJKCMHFCE.OEFJKLGKDEC(800235), 
			2u => HOMJKCMHFCE.OEFJKLGKDEC(800234), 
			3u => HOMJKCMHFCE.OEFJKLGKDEC(800233), 
			_ => HOMJKCMHFCE.OEFJKLGKDEC(800235), 
		};
	}

	public void CGPBDEGOBAL(IList<uint> AABBMDLMBLL, IList<uint> KOLAMCBPDGN, IList<NKONNFBHNPD> GFCOCONPKNK, IList<ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH> DBGFPDPEFNC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ALPGMFELLNJ aLPGMFELLNJ = new ALPGMFELLNJ();
		aLPGMFELLNJ.NDHDOOMPOGJ.AddRange(AABBMDLMBLL);
		aLPGMFELLNJ.AHECBGOILFI.AddRange(KOLAMCBPDGN);
		aLPGMFELLNJ.OLNKDEBFBDK.AddRange(GFCOCONPKNK);
		aLPGMFELLNJ.GKKOMFKDAKI.AddRange(DBGFPDPEFNC);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aLPGMFELLNJ, JJKNCOLEFOO);
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, PKEOFDKMMBD);
	}

	public List<GPDKGJNAOKO> PMDJJNPAIPB(uint DIFPDBHBDAA)
	{
		List<GPDKGJNAOKO> list = new List<GPDKGJNAOKO>();
		if (null != MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB)
		{
			foreach (KeyValuePair<uint, AEALEEPCNCO> item in MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomObjManager.GGCKNHPMDEH)
			{
				GPDKGJNAOKO gPDKGJNAOKO = item.Value.GPDKGJNAOKO;
				if (gPDKGJNAOKO.MMABGJHKGAM == DIFPDBHBDAA)
				{
					list.Add(gPDKGJNAOKO);
				}
			}
			return list;
		}
		foreach (KeyValuePair<uint, GPDKGJNAOKO> item2 in IGCJIBMMNGC)
		{
			if (item2.Value.MMABGJHKGAM == DIFPDBHBDAA)
			{
				list.Add(item2.Value);
			}
		}
		return list;
	}

	private void MHAMLICPFOL(EDPNGCHJPJM BPNAMLNEDMJ)
	{
		PMEKPKHCLKG.OPLJIBBDCDE = BPNAMLNEDMJ.OPLJIBBDCDE;
		Singleton<JAFOLEPKFME>.Instance.EFNINAIMOOF(BPNAMLNEDMJ.OPLJIBBDCDE);
	}

	public bool NJDMPAIDLJC()
	{
		if (!EGJPIFDBFJK())
		{
			return false;
		}
		if (!CEACAKHIHKN && !ANDGHMIDOBB(KOFCAHCNGBC: true))
		{
			return IKPHDKGCNAO();
		}
		return true;
	}

	public List<int> HKFMGHEMMND(uint PHGCEEHHLEB)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < LKPKEOCIFAI.DNEAOOPFCCN.Count; i++)
		{
			IMJMMDHCCAC dataByIndex = LKPKEOCIFAI.DNEAOOPFCCN.GetDataByIndex(i);
			if (dataByIndex.PAPJDGEPNMB == PHGCEEHHLEB)
			{
				int item = (int)dataByIndex.LLHOLOLDGHL;
				list.Add(item);
			}
		}
		return list;
	}

	public void CBJFHHKBFEI(NDICICOELBD GFOFAFBDNJA)
	{
		PMEKPKHCLKG = GFOFAFBDNJA;
		CNGFHEJIBNA(PMEKPKHCLKG.EKJCMIJMLDO);
	}

	private void LDMMKEONPHB(RepeatedField<uint> BFNAHKCNKIC)
	{
		foreach (uint item in BFNAHKCNKIC)
		{
			uint num = item >> 16;
			foreach (EHHOIKPPCHM item2 in DGALNCOEBDL)
			{
				if (item2.GCOIMLPPGIH == num)
				{
					item2.GCGGNLDIAKE();
				}
			}
		}
	}
}
