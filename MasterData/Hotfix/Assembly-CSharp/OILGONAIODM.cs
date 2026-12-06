using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Logic.Oversea;
using GF2.Message;
using GF2.SDK;
using Google.Protobuf.Collections;
using LogEngine;
using MICASDK;
using Playstation.SDKBridge;
using UnityEngine;

public class OILGONAIODM : Singleton<OILGONAIODM>
{
	public enum AEOPINNIDPI
	{
		Success,
		IsSellout
	}

	public struct ECNKEKAJBME
	{
		public uint MJBHKKOHIMM;

		public FPMEMJGMAJF JJKNCOLEFOO;

		public int LJIKGLFJAPD;

		public bool HMPHNJOPNEF;

		public static ECNKEKAJBME AJIDKOOKKKL(uint MJBHKKOHIMM, FPMEMJGMAJF JJKNCOLEFOO = null, int LJIKGLFJAPD = -1)
		{
			return new ECNKEKAJBME
			{
				LJIKGLFJAPD = LJIKGLFJAPD,
				MJBHKKOHIMM = MJBHKKOHIMM,
				JJKNCOLEFOO = JJKNCOLEFOO,
				HMPHNJOPNEF = false
			};
		}

		public static ECNKEKAJBME GKBAMNNFLIK(uint MJBHKKOHIMM, FPMEMJGMAJF JJKNCOLEFOO = null, JDJKFDGCPJN JIKMHHMOFHD = null)
		{
			return new ECNKEKAJBME
			{
				LJIKGLFJAPD = (((int?)JIKMHHMOFHD?.EPGNAMCNAKN) ?? (-1)),
				MJBHKKOHIMM = MJBHKKOHIMM,
				JJKNCOLEFOO = JJKNCOLEFOO,
				HMPHNJOPNEF = (JIKMHHMOFHD?.FPBDBBMMKPM ?? false)
			};
		}
	}

	[CompilerGenerated]
	private sealed class PKNKHJINKLB
	{
		public uint goods_id;

		public bool isDiscount;

		internal bool HFJHAEPPNEB(KHODDFICOIP s)
		{
			if (s.BBHADLCJJBB == goods_id)
			{
				if (!isDiscount)
				{
					return s.DCPBEECDLMM == 0;
				}
				return s.DCPBEECDLMM != 0;
			}
			return false;
		}

		public PKNKHJINKLB()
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

	[CompilerGenerated]
	private sealed class OEKBGOPFNBJ
	{
		public uint goods_id;

		public bool isDiscount;

		public OEKBGOPFNBJ()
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

		internal bool OKDFAJLOOOP(KHODDFICOIP s)
		{
			if (s.BBHADLCJJBB == goods_id)
			{
				if (!isDiscount)
				{
					return s.DCPBEECDLMM == 0;
				}
				return s.DCPBEECDLMM != 0;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class ECCHBNEGNGP
	{
		public uint goods_id;

		public FPMEMJGMAJF callback;

		public OILGONAIODM _003C_003E4__this;

		internal void OOGAANFCNAA(MDIANKNDDDP cmd)
		{
			if (cmd.MHLBFDCIHJG == goods_id && cmd.IDJKLDNOAAA == 0)
			{
				callback?.Invoke((cmd.FKDGELDHGHP == JJEDLOEMAKI.ODHDOKDEDHE.GIINHIBKIDA.Normal) ? (-1000001) : (-1000002));
				Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH(AFKDMDMGOAJ.MsgScStoreBuy, _003C_003E4__this.BKDMHPBJBBK);
				_003C_003E4__this.BKDMHPBJBBK = null;
			}
		}

		public ECCHBNEGNGP()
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

	[CompilerGenerated]
	private sealed class IONNJIMFJGE
	{
		public FPMEMJGMAJF callback;

		public OILGONAIODM _003C_003E4__this;

		public uint goods_id;

		public uint pay_type;

		public uint price;

		public uint buyNum;

		internal void HAKLCLLCIFI(int code)
		{
			if (code.PDGJBGCPCDD())
			{
				callback?.Invoke(code);
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
				_003C_003E4__this.FBBEJABHCOB(goods_id, pay_type, price, buyNum);
			}
			else
			{
				callback?.Invoke(code);
			}
		}

		public IONNJIMFJGE()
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

	[CompilerGenerated]
	private sealed class GCIIAIDPKGG
	{
		public FPMEMJGMAJF callback;

		public OILGONAIODM _003C_003E4__this;

		public uint goods_id;

		public uint pay_type;

		public uint price;

		public uint buyNum;

		public GCIIAIDPKGG()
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

		internal void HAKLCLLCIFI(int code)
		{
			if (code.PDGJBGCPCDD())
			{
				callback?.Invoke(code);
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
				_003C_003E4__this.FBBEJABHCOB(goods_id, pay_type, price, buyNum);
			}
		}
	}

	[CompilerGenerated]
	private sealed class MJGKBHOJLJI
	{
		public FPMEMJGMAJF callback;

		public List<HKJKHLJADLM> catchOrder;

		public OILGONAIODM _003C_003E4__this;

		public MJGKBHOJLJI()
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

		internal void MCFGIPCHGHI(int code)
		{
			if (!code.PDGJBGCPCDD())
			{
				return;
			}
			callback?.Invoke(code);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
			foreach (HKJKHLJADLM item in catchOrder)
			{
				LDLDDKKCPLH lDLDDKKCPLH = _003C_003E4__this.KBAOOIEIGHE(item.LBDGPDDJFGL);
				_003C_003E4__this.FBBEJABHCOB(item.LBDGPDDJFGL, item.KBNNPFBJMDN, lDLDDKKCPLH.HPMPLIADEDJ(item.KBNNPFBJMDN).EPGNAMCNAKN, item.BICEJEDAMEG);
			}
		}
	}

	public readonly uint DAAJLPEFGJF = 8u;

	public readonly uint ENEAGMKKPCN = 9u;

	public readonly uint MKBMADHAOKH = 10u;

	private const uint NMOGOCOAAHM = 113u;

	private const uint KHHHIHGNCDA = 2002u;

	private MapField<uint, uint> EDHEBHMIJIN = new MapField<uint, uint>();

	private MapField<uint, long> NKCEBIJKBAK = new MapField<uint, long>();

	private MapField<uint, long> KNIGEOLJOIE = new MapField<uint, long>();

	private MapField<uint, uint> PCLMPPLMAAP = new MapField<uint, uint>();

	private readonly MapField<uint, bool> GEJDFNNPKOF = new MapField<uint, bool>();

	private AGPMPDJCPGA KNDHGNDNEMF = new AGPMPDJCPGA();

	private MBJCAAAKCFH CMJAIHGMONJ = new MBJCAAAKCFH();

	private CEMEIDDNKAK GAGOHCHPEAP;

	private AJKNCHEJGEA JGHEPBNEBAL;

	private MapField<uint, long> MOKEKGEGCOD;

	private readonly Dictionary<uint, LDLDDKKCPLH> PFLELMJILFH = new Dictionary<uint, LDLDDKKCPLH>();

	private readonly Dictionary<uint, List<LDLDDKKCPLH>> KCJHJHLFCOP = new Dictionary<uint, List<LDLDDKKCPLH>>();

	[CompilerGenerated]
	private int KBBANIJCLFJ__BackingField;

	private readonly Dictionary<string, MFBEAGHDPJH> JBCCKCCANLD = new Dictionary<string, MFBEAGHDPJH>();

	private string FIHHBOFANPA = "_OpenStoreTime";

	private uint FPGGFNOMDGP;

	private string BFHAPOECBFN;

	private Action<MDIANKNDDDP> BKDMHPBJBBK;

	public readonly string ANIGEOBOGFJ = "Furniture_Red_Point_Key";

	private bool JEJAKJNHBPB;

	public MBJCAAAKCFH GNJPDACANBC => CMJAIHGMONJ;

	public int IAEDFCBCENG
	{
		[CompilerGenerated]
		get
		{
			return KBBANIJCLFJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KBBANIJCLFJ__BackingField = value;
		}
	}

	public long JELBLAHCHAI(uint IHCHOJFOAAJ)
	{
		if (KNIGEOLJOIE.ContainsKey(IHCHOJFOAAJ))
		{
			return KNIGEOLJOIE[IHCHOJFOAAJ];
		}
		return 0L;
	}

	private bool PLCOMFALHFA(uint LBDGPDDJFGL, bool GFDABLKFBKG)
	{
		if (!KNDHGNDNEMF.NDKHDOPPELK(LBDGPDDJFGL))
		{
			return false;
		}
		bool flag = KNDHGNDNEMF.LNHBGBEAHIP(LBDGPDDJFGL);
		if (GFDABLKFBKG == flag)
		{
			return false;
		}
		LDLDDKKCPLH lDLDDKKCPLH = ELPNKPBEDFN(LBDGPDDJFGL);
		if (lDLDDKKCPLH.NGIAOPAAMNG() || lDLDDKKCPLH.NABCGPPIHOL())
		{
			return false;
		}
		return true;
	}

	public void LDNJGIMCPKE(uint NNPFFDKABPH, List<LDLDDKKCPLH> JPFCMHEDDEJ)
	{
		if (JPFCMHEDDEJ == null)
		{
			return;
		}
		foreach (LDLDDKKCPLH item in OGIGHANCHMG(NNPFFDKABPH))
		{
			if (item.LCHEENAAGGA == NNPFFDKABPH && KLIOFJIOKHK(item.NDNLKANMBJF()))
			{
				JPFCMHEDDEJ.Add(item);
			}
		}
		JPFCMHEDDEJ.Sort(new HDPAFMLOEHO(IBILIBNFIFI: true));
	}

	public AEOPINNIDPI OBIKCIIJHNA(ECNKEKAJBME BLBAOLKJKLI, out LDLDDKKCPLH NLFIDFJFIHP, out KHODDFICOIP DMDBGJAAMOH, out string[] JPDDMOEAAAM)
	{
		PKNKHJINKLB CS_0024_003C_003E8__locals5 = new PKNKHJINKLB();
		if (KBEBLHEANKM.BAJCCPMCAIN())
		{
			return LCIAEMHMNDA(BLBAOLKJKLI, out NLFIDFJFIHP, out DMDBGJAAMOH, out JPDDMOEAAAM);
		}
		CS_0024_003C_003E8__locals5.goods_id = BLBAOLKJKLI.MJBHKKOHIMM;
		bool hMPHNJOPNEF = BLBAOLKJKLI.HMPHNJOPNEF;
		NLFIDFJFIHP = KBAOOIEIGHE(CS_0024_003C_003E8__locals5.goods_id);
		if (NLFIDFJFIHP.NGIAOPAAMNG())
		{
			JPDDMOEAAAM = null;
			DMDBGJAAMOH = null;
			return AEOPINNIDPI.IsSellout;
		}
		bool flag = ((NLFIDFJFIHP.LCHJEDDDPLP == 0) ? NLFIDFJFIHP.JOPFAHLGKHJ : (NLFIDFJFIHP.OLMPICICJNA == 0 && NLFIDFJFIHP.OBEKMJGNOBK));
		CS_0024_003C_003E8__locals5.isDiscount = hMPHNJOPNEF | flag;
		DMDBGJAAMOH = LKPKEOCIFAI.AILKEALDOHG.GetList().Find((KHODDFICOIP s) => s.BBHADLCJJBB == CS_0024_003C_003E8__locals5.goods_id && ((!CS_0024_003C_003E8__locals5.isDiscount) ? (s.DCPBEECDLMM == 0) : (s.DCPBEECDLMM != 0)));
		string text = NLFIDFJFIHP.GAFHLCJEKJE.ToString();
		if (BLBAOLKJKLI.LJIKGLFJAPD > 0)
		{
			text = BLBAOLKJKLI.LJIKGLFJAPD.ToString();
		}
		JPDDMOEAAAM = new string[11]
		{
			Singleton<AccountNetCmdHandler>.Instance.GetName(),
			Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString(),
			text,
			DMDBGJAAMOH.LNBOMMMIEAB,
			NLFIDFJFIHP.KJDBMBKHCMB(),
			KBEBLHEANKM.JMCMDBIOGOP() ? NLFIDFJFIHP.JNKJGPLPKNN : NLFIDFJFIHP.KJDBMBKHCMB(),
			"1",
			Singlet<PlatformLoginManager>.Instance.GetEXTRA,
			Singlet<PlatformLoginManager>.Instance.GetADChannelID,
			Singleton<AccountNetCmdHandler>.Instance.GetLevel().ToString(),
			DeviceInfoHelper.GetDistinctId()
		};
		ALJNCKOMCPD(JPDDMOEAAAM);
		return AEOPINNIDPI.Success;
	}

	public int HHOCDJJDHCN(int LCHEENAAGGA)
	{
		return (int)LKPKEOCIFAI.PLHJOBIOIGC.GetDataById(LCHEENAAGGA).NLCEOGLCJCH;
	}

	public bool DNPPKJJKIBD(uint NFJGKJEPKJG, uint IHCHOJFOAAJ)
	{
		EKHNDPAEPIH dataById = LKPKEOCIFAI.DAJPKNOHAMN.GetDataById(NFJGKJEPKJG);
		if (dataById == null)
		{
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			NCPKAGPBLCC dataById2 = LKPKEOCIFAI.EJDNALLPFHO.GetDataById(item);
			if (IHCHOJFOAAJ == dataById2.NDAEOMFGCGE && dataById2.MOJBCELMCFH <= num && num < dataById2.FAGLEFNDPLG)
			{
				return true;
			}
		}
		return false;
	}

	public long NECCOMHPBKC(uint DLLNHEHNJLO)
	{
		if (NKCEBIJKBAK.TryGetValue(DLLNHEHNJLO, out var value) && value != 0L)
		{
			return value - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		}
		return long.MaxValue;
	}

	public void BCFPBHNMAOC()
	{
		KNDHGNDNEMF.DOHDINJABKO();
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LFCNFNOEJFC>(AFKDMDMGOAJ.MsgScStoreHistoryUp, KCKHKFJENGO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GCGNAGBBNEJ>(AFKDMDMGOAJ.MsgScStoreBatchHistoryUp, DEMHJEJFENC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LKFGKCPOGMC>(AFKDMDMGOAJ.MsgScStore, ALOJKHGEBHN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KHGKJFAABPO>(AFKDMDMGOAJ.MsgScStoreGuarantee, KNLDJGELIGE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BLPBEPECBDG>(AFKDMDMGOAJ.MsgScStoreManualReset, PPLNKCHEGFP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ENKCOEEPNNN>(AFKDMDMGOAJ.MsgScMaylingUpdate, JEDDNALBLIO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MDIANKNDDDP>(AFKDMDMGOAJ.MsgScStoreBuy, KEKOLIPKGOB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JIAOALCLLJN>(AFKDMDMGOAJ.MsgScStoreBatchBuy, GDNMJMAAELM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KPNPGHHAPND>(AFKDMDMGOAJ.MsgScStoreLimitGoodUnlock, EHKOGDNGMNJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LPILJDNDCFB>(AFKDMDMGOAJ.MsgScStoreGetRechargeReward, MGJEEEGJDKG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LEJLECPHPOI>(AFKDMDMGOAJ.MsgScStorePushCondition, LFOMOGKOHIA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CLAFLBHCMLN>(AFKDMDMGOAJ.MsgScStoreCartGoodChange, GIGFMMHMHCG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JIDLJNJHMMI>(AFKDMDMGOAJ.MsgScStoreCartGoodSelected, GGAAMNALGGI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IOFBKFIHLEO>(AFKDMDMGOAJ.MsgScStoreCartBatchGoodSelected, PMABFFMAIPP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KGNFFODGFAE>(AFKDMDMGOAJ.MsgScStoreCartGoodBatchDel, JPDLCCNOKFI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35012u, IJPODGDABOP);
	}

	private int ICCGGMJHLJN(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		uint num = (uint)CBJNHMPKKCN.LCHDHKPOFMB;
		if (LKPKEOCIFAI.DAMPFBEGHME.GetDataById(num) == null)
		{
			return 0;
		}
		int num2 = PGCDLFJOLEL.OOCOIBFDPPE(ANIGEOBOGFJ + DIMDDAKHCEB.IIOGEMGGOGL(num));
		if (DNPPKJJKIBD(4u, num) && num2 == 0)
		{
			return 1;
		}
		return 0;
	}

	public void GMGEKOJCPDD(uint FCPGFIFHLFO)
	{
		LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO, ignoreEmpty: true);
		string text = DIMDDAKHCEB.ALBCIFMDGPG(FCPGFIFHLFO);
		PGCDLFJOLEL.JLMFMPLFJFL(ANIGEOBOGFJ + text, 1);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(text);
	}

	private void EKLIGKGBAMO()
	{
		LKPKEOCIFAI.DAMPFBEGHME.ForcePreLoadAll();
		foreach (AIGPGMOFHLN item in LKPKEOCIFAI.DAMPFBEGHME.GetList())
		{
			string jOKMLKMJMFD = DIMDDAKHCEB.IIOGEMGGOGL(item.IHCHOJFOAAJ);
			Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD, ICCGGMJHLJN, 0u, BPKBEEDKILM: false, item.IHCHOJFOAAJ);
		}
	}

	private string GAFMDCEAGHO(TimeSpan LFKBGHAIOAA)
	{
		if (LFKBGHAIOAA.Days <= 0)
		{
			if (LFKBGHAIOAA.Hours <= 0)
			{
				if (LFKBGHAIOAA.Minutes <= 0)
				{
					return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903562), LFKBGHAIOAA.Seconds);
				}
				return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(190001), LFKBGHAIOAA.Minutes, LFKBGHAIOAA.Seconds);
			}
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(190002), LFKBGHAIOAA.Hours, LFKBGHAIOAA.Minutes);
		}
		return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(106041), LFKBGHAIOAA.Days, LFKBGHAIOAA.Hours);
	}

	private void CBFOKBDCEBG(ECNKEKAJBME BLBAOLKJKLI)
	{
		ECCHBNEGNGP CS_0024_003C_003E8__locals9 = new ECCHBNEGNGP();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.goods_id = BLBAOLKJKLI.MJBHKKOHIMM;
		CS_0024_003C_003E8__locals9.callback = BLBAOLKJKLI.JJKNCOLEFOO;
		if (Singleton<AccountNetCmdHandler>.Instance.AAKHFCJBCFP(KOPMICJCOBG.StoreBuy, CS_0024_003C_003E8__locals9.goods_id))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(740001));
			CS_0024_003C_003E8__locals9.callback?.Invoke(-1000002);
			return;
		}
		if (LKPKEOCIFAI.MBKHPJMFDEC.KAHMOJOCOBO == 1)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(106306));
			return;
		}
		AEOPINNIDPI aEOPINNIDPI = OBIKCIIJHNA(BLBAOLKJKLI, out var _, out var _, out var JPDDMOEAAAM);
		if (aEOPINNIDPI == AEOPINNIDPI.IsSellout)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(60007));
			return;
		}
		if (BKDMHPBJBBK != null)
		{
			Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH(AFKDMDMGOAJ.MsgScStoreBuy, BKDMHPBJBBK);
		}
		BKDMHPBJBBK = (MDIANKNDDDP cmd) =>
		{
			if (cmd.MHLBFDCIHJG == CS_0024_003C_003E8__locals9.goods_id && cmd.IDJKLDNOAAA == 0)
			{
				CS_0024_003C_003E8__locals9.callback?.Invoke((cmd.FKDGELDHGHP == JJEDLOEMAKI.ODHDOKDEDHE.GIINHIBKIDA.Normal) ? (-1000001) : (-1000002));
				Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH(AFKDMDMGOAJ.MsgScStoreBuy, CS_0024_003C_003E8__locals9._003C_003E4__this.BKDMHPBJBBK);
				CS_0024_003C_003E8__locals9._003C_003E4__this.BKDMHPBJBBK = null;
			}
		};
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL(AFKDMDMGOAJ.MsgScStoreBuy, BKDMHPBJBBK);
		Singleton<OverseaManager>.Instance.POGAHCAHHCC(JPDDMOEAAAM);
	}

	private void FBBEJABHCOB(uint MJBHKKOHIMM, uint NPIFENAEEAC, uint LJIKGLFJAPD, uint INBEPFFJIJG)
	{
		if (!KBEBLHEANKM.LHPJEEKKJCE() || !KBEBLHEANKM.OKNPILEHHAG() || NPIFENAEEAC != 1)
		{
			return;
		}
		LDLDDKKCPLH lDLDDKKCPLH = KBAOOIEIGHE(MJBHKKOHIMM);
		if (lDLDDKKCPLH != null)
		{
			if (lDLDDKKCPLH.HNBNOGKEIIL.Exists((MPCAEBJJGFD i) => i.IMJMMNPMIEH == 101) && !Singleton<AccountNetCmdHandler>.Instance.LBOPNICDPMG())
			{
				string[] param = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
				Singlet<PlatformLoginManager>.Instance.StatsEvent("stdexhausted", param);
				Singleton<AccountNetCmdHandler>.Instance.KLKGFBMJMEF(LDPHPPDBCIP: true);
			}
			if (lDLDDKKCPLH.HNBNOGKEIIL.Exists((MPCAEBJJGFD i) => i.IMJMMNPMIEH == 12 || i.IMJMMNPMIEH == 45) && !Singleton<AccountNetCmdHandler>.Instance.AIBPGIFFPAI())
			{
				string[] param2 = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
				Singlet<PlatformLoginManager>.Instance.StatsEvent("stdstaminapurchase", param2);
				Singleton<AccountNetCmdHandler>.Instance.HDFLEMLBHMN(LBPOJDPOEGD: true);
			}
		}
		if (Singleton<AccountNetCmdHandler>.Instance.JOAAOIPIDOF())
		{
			int num = Singleton<AccountNetCmdHandler>.Instance.IJAPDNMHKBG();
			if (num >= 0)
			{
				num += (int)(LJIKGLFJAPD * INBEPFFJIJG);
				if (num >= 2000)
				{
					string[] param3 = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
					Singlet<PlatformLoginManager>.Instance.StatsEvent("stdspend2000", param3);
					Singleton<AccountNetCmdHandler>.Instance.AHOIICACLOC(-1);
				}
				else
				{
					Singleton<AccountNetCmdHandler>.Instance.AHOIICACLOC(num);
				}
			}
		}
		else if (Singleton<AccountNetCmdHandler>.Instance.IJAPDNMHKBG() != 0)
		{
			Singleton<AccountNetCmdHandler>.Instance.AHOIICACLOC(0);
		}
	}

	private void GGAAMNALGGI(JIDLJNJHMMI FJIJPJEHALB)
	{
		KNDHGNDNEMF.KLNGCBNGNEI(FJIJPJEHALB.MFBEFLKHIHE, FJIJPJEHALB.MOMJPJODJGC);
		Singleton<MessageSystemEx>.Instance.SendMessage(130008u, null, null);
	}

	private int OCGPABMIFJH()
	{
		long num = 0L;
		long num2 = 0L;
		List<LDLDDKKCPLH> list = (from LMOJOLOLOCJ in JAHGMBHBOMN(111u)
			where NFMCCHKFGFG(LMOJOLOLOCJ.MNHAHNPNCGH, LMOJOLOLOCJ.DPNEGCDHJHI)
			select LMOJOLOLOCJ).OrderBy((Func<LDLDDKKCPLH, int>)((LDLDDKKCPLH a) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF3*/;
		})).ThenBy((Func<LDLDDKKCPLH, uint>)((LDLDDKKCPLH a) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF7*/;
		})).ToList();
		if (list.Count > 0)
		{
			num = list.First().MNHAHNPNCGH;
			num2 = list.First().DPNEGCDHJHI;
		}
		long.TryParse(PlayerPrefs.GetString(NFJMAIPHPIM(111u)), out var result);
		uint num3 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num > 0 && num3 >= num && num3 < num2 && result != num)
		{
			return 1;
		}
		return 0;
	}

	public List<LDLDDKKCPLH> LDNJGIMCPKE(uint NNPFFDKABPH)
	{
		List<LDLDDKKCPLH> list = new List<LDLDDKKCPLH>(50);
		if (NNPFFDKABPH == 1011)
		{
			foreach (LDLDDKKCPLH item in OGIGHANCHMG(1005u))
			{
				if (item.MLJBDOFEPOG.FIPMIFJAMLE == EDICJCDNKOF.LobbySuit)
				{
					CICEIHNEBKK dataById = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(item.PMPFKPHJBBP);
					bool flag = DNPPKJJKIBD(1u, dataById.EJAINCBCOHJ);
					if ((item.LCHEENAAGGA == 1005 && KLIOFJIOKHK(item.NDNLKANMBJF())) & flag)
					{
						list.Add(item);
					}
				}
				if (item.MLJBDOFEPOG.FIPMIFJAMLE == EDICJCDNKOF.LobbyDetachableSuit)
				{
					bool flag2 = DNPPKJJKIBD(6u, item.MLJBDOFEPOG.IHCHOJFOAAJ);
					if ((item.LCHEENAAGGA == 1005 && KLIOFJIOKHK(item.NDNLKANMBJF())) & flag2)
					{
						list.Add(item);
					}
				}
			}
			list.Sort(new HDPAFMLOEHO(IBILIBNFIFI: true));
		}
		else
		{
			LDNJGIMCPKE(NNPFFDKABPH, list);
		}
		return list;
	}

	public bool EMHPMJEOEDK(uint FJPEDDJOIPP, uint HNCLCDEBPHP)
	{
		if (!GEJDFNNPKOF.ContainsKey(FJPEDDJOIPP))
		{
			LoggerHelper.Info($"[PushSystem] CheckPushCondition, {FJPEDDJOIPP}__false");
			return false;
		}
		if (HNCLCDEBPHP != 0 && GEJDFNNPKOF.ContainsKey(HNCLCDEBPHP))
		{
			LoggerHelper.Info($"[PushSystem] CheckPushCondition, Contain Close Condition{HNCLCDEBPHP}");
			return false;
		}
		LoggerHelper.Info($"[PushSystem] CheckPushCondition, {FJPEDDJOIPP}__{GEJDFNNPKOF[FJPEDDJOIPP]}");
		return GEJDFNNPKOF[FJPEDDJOIPP];
	}

	private void IPNNNGFGCDD()
	{
		LKPKEOCIFAI.HENHKMNDKJH.ForcePreLoadAll();
		foreach (CONDFODNIPL item in LKPKEOCIFAI.HENHKMNDKJH.GetList())
		{
			string jOKMLKMJMFD = DIMDDAKHCEB.KMOHCFBBLNB(item.HNIDJCFPKDO);
			Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD, LLAMDMJLKGM, 0u, BPKBEEDKILM: false, item.HNIDJCFPKDO);
		}
	}

	public bool IIIJKDBODKN(LDLDDKKCPLH KNJIBGLMBJP)
	{
		if (KNJIBGLMBJP.AOJLKMGGJCD() && KNJIBGLMBJP.LJIKGLFJAPD == 0 && !KNJIBGLMBJP.GENMNOEKGOE() && !KNJIBGLMBJP.NGIAOPAAMNG())
		{
			return !KNJIBGLMBJP.NABCGPPIHOL();
		}
		return false;
	}

	private void EHKOGDNGMNJ(KPNPGHHAPND FJIJPJEHALB)
	{
		KBAOOIEIGHE(FJIJPJEHALB.MFBEFLKHIHE)?.OCAJNHOAIGJ(FJIJPJEHALB.EBNEIHPKDCA);
	}

	public LDLDDKKCPLH IOCJKLHPBAJ(uint BBHADLCJJBB)
	{
		LDLDDKKCPLH lDLDDKKCPLH = KBAOOIEIGHE(BBHADLCJJBB);
		while (lDLDDKKCPLH != null && !lDLDDKKCPLH.LCKBADKOMOE)
		{
			lDLDDKKCPLH = KBAOOIEIGHE(lDLDDKKCPLH.LEEOJJADBJO);
		}
		return lDLDDKKCPLH;
	}

	public void BDEBDOPGBAP(uint LBDGPDDJFGL, int ONMNBCGFDLA)
	{
		KNDHGNDNEMF.JMFBCPBILII(LBDGPDDJFGL, ONMNBCGFDLA);
	}

	private void DEMHJEJFENC(GCGNAGBBNEJ FJIJPJEHALB)
	{
		foreach (LFCNFNOEJFC item in FJIJPJEHALB.OGMCBEFNFJC)
		{
			KCKHKFJENGO(item);
		}
	}

	public bool JBNMJLEICCM(PMFKKOLKOEO.LEAPIPKKACH DMLAAAJAFLL = null)
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			return true;
		}
		bool flag = false;
		if (KBEBLHEANKM.LHPJEEKKJCE() && Singleton<OverseaManager>.Instance.LMBKDOPMMJF())
		{
			flag = true;
			return true;
		}
		if (!flag)
		{
			PlaystationSDKBridge.IMEHFOJFKKB.OBBFGHGHGON(PlaystationSDKBridge.BMFIDNPKPBC.Ok, HOMJKCMHFCE.OEFJKLGKDEC(60087));
			return false;
		}
		return false;
	}

	public string GOEHHCNAMDM(TimeSpan LFKBGHAIOAA)
	{
		if (LFKBGHAIOAA.Days <= 0)
		{
			if (LFKBGHAIOAA.Hours <= 0)
			{
				if (LFKBGHAIOAA.Minutes <= 0)
				{
					return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903562), LFKBGHAIOAA.Seconds);
				}
				return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103145), LFKBGHAIOAA.Minutes);
			}
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260034), LFKBGHAIOAA.Hours);
		}
		return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260033), LFKBGHAIOAA.Days);
	}

	public void NGPKPCOMKJK(uint MJBHKKOHIMM, uint LJIKGLFJAPD, uint INBEPFFJIJG, uint[] AEGBDPPNNHC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IONNJIMFJGE CS_0024_003C_003E8__locals22 = new IONNJIMFJGE();
		CS_0024_003C_003E8__locals22.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals22._003C_003E4__this = this;
		CS_0024_003C_003E8__locals22.goods_id = MJBHKKOHIMM;
		CS_0024_003C_003E8__locals22.price = LJIKGLFJAPD;
		LDLDDKKCPLH lDLDDKKCPLH = KBAOOIEIGHE(CS_0024_003C_003E8__locals22.goods_id);
		if (lDLDDKKCPLH == null)
		{
			LoggerHelper.Error($"  {CS_0024_003C_003E8__locals22.goods_id}   商品不存在!");
			CS_0024_003C_003E8__locals22.callback?.Invoke(-1000002);
			return;
		}
		if (!KNNEEFFOGOM.FMIPCCHJBDL(CS_0024_003C_003E8__locals22.goods_id, out var NAFIFHCADIB))
		{
			PDOCNHDPILG.DLPJCGHFIBL(NAFIFHCADIB);
			CS_0024_003C_003E8__locals22.callback?.Invoke(-1000002);
			return;
		}
		CS_0024_003C_003E8__locals22.pay_type = lDLDDKKCPLH.LCHJEDDDPLP;
		DCNFPICEGED dCNFPICEGED = new DCNFPICEGED();
		dCNFPICEGED.MHLBFDCIHJG = CS_0024_003C_003E8__locals22.goods_id;
		if (AEGBDPPNNHC != null)
		{
			dCNFPICEGED.NHDHNPMPDPB.Add(AEGBDPPNNHC);
		}
		dCNFPICEGED.HGBCGAFFGLN = CS_0024_003C_003E8__locals22.price;
		CS_0024_003C_003E8__locals22.buyNum = (uint)Mathf.Max(1f, INBEPFFJIJG);
		dCNFPICEGED.JEKFBHGMKAB = CS_0024_003C_003E8__locals22.buyNum;
		dCNFPICEGED.IDJKLDNOAAA = CS_0024_003C_003E8__locals22.pay_type;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dCNFPICEGED, (int code) =>
		{
			if (code.PDGJBGCPCDD())
			{
				CS_0024_003C_003E8__locals22.callback?.Invoke(code);
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
				CS_0024_003C_003E8__locals22._003C_003E4__this.FBBEJABHCOB(CS_0024_003C_003E8__locals22.goods_id, CS_0024_003C_003E8__locals22.pay_type, CS_0024_003C_003E8__locals22.price, CS_0024_003C_003E8__locals22.buyNum);
			}
			else
			{
				CS_0024_003C_003E8__locals22.callback?.Invoke(code);
			}
		});
	}

	public int DJLHEKJOBGI()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Store))
		{
			return 0;
		}
		return MANBCBHLJLF();
	}

	private void JEDDNALBLIO(ENKCOEEPNNN FJIJPJEHALB)
	{
		if (FJIJPJEHALB.LGMGHANPOHD != null && FJIJPJEHALB.LGMGHANPOHD.BJOABHBFOCO != 0)
		{
			if (GAGOHCHPEAP == null || GAGOHCHPEAP.BJOABHBFOCO == 0)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.FirstPayLog, null, null);
				if (KBEBLHEANKM.LHPJEEKKJCE())
				{
					string[] param = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
					if (!KBEBLHEANKM.OKNPILEHHAG())
					{
						Singlet<PlatformLoginManager>.Instance.StatsEvent("first_purchase", param);
					}
					else
					{
						Singlet<PlatformLoginManager>.Instance.StatsEvent("stdrecharge", param);
					}
				}
			}
			if ((GAGOHCHPEAP == null || FJIJPJEHALB.LGMGHANPOHD.BJOABHBFOCO > GAGOHCHPEAP.BJOABHBFOCO) && KBEBLHEANKM.LHPJEEKKJCE())
			{
				if (!KBEBLHEANKM.OKNPILEHHAG())
				{
					string[] array = new string[6]
					{
						Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString(),
						FJIJPJEHALB.COJBKELKCPM,
						FJIJPJEHALB.JFDOOOPJLKG,
						FJIJPJEHALB.MFBEFLKHIHE.ToString(),
						null,
						null
					};
					KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(FJIJPJEHALB.MFBEFLKHIHE, ignoreEmpty: true);
					if (dataById != null)
					{
						array[4] = JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH);
					}
					array[5] = FJIJPJEHALB.DFLCFMGBANB;
					Singlet<PlatformLoginManager>.Instance.StatsEvent("purchase", array);
				}
				else
				{
					string[] param2 = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
					Singlet<PlatformLoginManager>.Instance.StatsEvent("rechargeplayer", param2);
				}
			}
		}
		GAGOHCHPEAP = FJIJPJEHALB.LGMGHANPOHD;
	}

	public void PKAFGCEIFMB(uint GELHLKOBOOJ)
	{
		CONDFODNIPL dataById = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(GELHLKOBOOJ, ignoreEmpty: true);
		if (dataById == null)
		{
			HALIBMEIGFH dataById2 = LKPKEOCIFAI.IHHMNNLBKKK.GetDataById(GELHLKOBOOJ, ignoreEmpty: true);
			if (dataById2 == null || dataById2.CBNANIEIDMO.Count <= 0)
			{
				return;
			}
			dataById = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(dataById2.CBNANIEIDMO[0]);
		}
		string text = DIMDDAKHCEB.KMOHCFBBLNB(dataById.HNIDJCFPKDO);
		PGCDLFJOLEL.JLMFMPLFJFL(ANIGEOBOGFJ + text, 1);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(text);
		if (dataById.EBGDFPKGDBA == 0)
		{
			return;
		}
		foreach (uint item in LKPKEOCIFAI.IHHMNNLBKKK.GetDataById(dataById.EBGDFPKGDBA).CBNANIEIDMO)
		{
			string text2 = DIMDDAKHCEB.KMOHCFBBLNB(item);
			PGCDLFJOLEL.JLMFMPLFJFL(ANIGEOBOGFJ + text2, 1);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(text2);
		}
	}

	public double IEFGENCIPPO()
	{
		if (GAGOHCHPEAP == null)
		{
			return 0.0;
		}
		return GAGOHCHPEAP.BJOABHBFOCO;
	}

	public MFBEAGHDPJH GKODIPMBEDL(uint DKIBFPLNBEC)
	{
		KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(DKIBFPLNBEC);
		if (dataById == null)
		{
			return null;
		}
		return GKODIPMBEDL(dataById.LCHEENAAGGA + "#" + DKIBFPLNBEC);
	}

	public void IAIHHGLGFAO(List<uint> NAMLGNJMMLF, uint LBDGPDDJFGL, bool BCCNOLCGEHK = false)
	{
		NAMLGNJMMLF.Clear();
		CEEBEMCOODL dataById = LKPKEOCIFAI.BPMFKMPEABO.GetDataById(LBDGPDDJFGL);
		EHNKCJFKNHE dataById2 = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(dataById.BJHIGAPDGBP[0], ignoreEmpty: true);
		if (dataById2 == null)
		{
			return;
		}
		foreach (uint item in dataById2.LGEEEPBGCFA)
		{
			foreach (uint item2 in LKPKEOCIFAI.DCCJMOKCKND.GetDataById(item).OFHDNCKBNJE)
			{
				if (!BCCNOLCGEHK || LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item2).HPIFEMHEEMJ != 1)
				{
					NAMLGNJMMLF.Add(item2);
				}
			}
		}
	}

	private void BNAAJLIHHFL(IKCJHEFAIEL FJIJPJEHALB)
	{
		if (FJIJPJEHALB.OOBMAFNFHCM.PFKHHCLLGDN != null)
		{
			foreach (KeyValuePair<uint, long> item in FJIJPJEHALB.OOBMAFNFHCM.PFKHHCLLGDN)
			{
				NKCEBIJKBAK[item.Key] = item.Value;
			}
		}
		if (FJIJPJEHALB.OOBMAFNFHCM.AHAJGMLIJFK == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, long> item2 in FJIJPJEHALB.OOBMAFNFHCM.AHAJGMLIJFK)
		{
			KNIGEOLJOIE[item2.Key] = item2.Value;
		}
	}

	public void ADCMFCCAMJK(uint MJBHKKOHIMM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CBFOKBDCEBG(ECNKEKAJBME.AJIDKOOKKKL(MJBHKKOHIMM, JJKNCOLEFOO));
	}

	public void NLMHHGFGBFP(List<HKJKHLJADLM> EGAIGOOFGAF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MJGKBHOJLJI CS_0024_003C_003E8__locals7 = new MJGKBHOJLJI();
		CS_0024_003C_003E8__locals7.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		AIAOJMLIFMB aIAOJMLIFMB = new AIAOJMLIFMB();
		bool flag = true;
		foreach (HKJKHLJADLM item in EGAIGOOFGAF)
		{
			LDLDDKKCPLH lDLDDKKCPLH = KBAOOIEIGHE(item.LBDGPDDJFGL);
			if (lDLDDKKCPLH == null)
			{
				LoggerHelper.Error($"  {item.LBDGPDDJFGL}   商品不存在!");
				flag = false;
				continue;
			}
			if (!KNNEEFFOGOM.FMIPCCHJBDL(item.LBDGPDDJFGL, out var NAFIFHCADIB))
			{
				PDOCNHDPILG.DLPJCGHFIBL(NAFIFHCADIB);
				continue;
			}
			DCNFPICEGED dCNFPICEGED = new DCNFPICEGED();
			dCNFPICEGED.MHLBFDCIHJG = item.LBDGPDDJFGL;
			if (item.AEGBDPPNNHC != null)
			{
				dCNFPICEGED.NHDHNPMPDPB.Add(item.AEGBDPPNNHC);
			}
			dCNFPICEGED.HGBCGAFFGLN = lDLDDKKCPLH.HPMPLIADEDJ(item.KBNNPFBJMDN).EPGNAMCNAKN;
			uint iMBDBDFDNLH = (uint)Mathf.Max(1f, item.BICEJEDAMEG);
			dCNFPICEGED.JEKFBHGMKAB = iMBDBDFDNLH;
			dCNFPICEGED.IDJKLDNOAAA = item.KBNNPFBJMDN;
			aIAOJMLIFMB.MHFGCKIMCNB.Add(dCNFPICEGED);
		}
		if (!flag)
		{
			return;
		}
		CS_0024_003C_003E8__locals7.catchOrder = new List<HKJKHLJADLM>(EGAIGOOFGAF);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aIAOJMLIFMB, (int code) =>
		{
			if (code.PDGJBGCPCDD())
			{
				CS_0024_003C_003E8__locals7.callback?.Invoke(code);
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
				foreach (HKJKHLJADLM item2 in CS_0024_003C_003E8__locals7.catchOrder)
				{
					LDLDDKKCPLH lDLDDKKCPLH2 = CS_0024_003C_003E8__locals7._003C_003E4__this.KBAOOIEIGHE(item2.LBDGPDDJFGL);
					CS_0024_003C_003E8__locals7._003C_003E4__this.FBBEJABHCOB(item2.LBDGPDDJFGL, item2.KBNNPFBJMDN, lDLDDKKCPLH2.HPMPLIADEDJ(item2.KBNNPFBJMDN).EPGNAMCNAKN, item2.BICEJEDAMEG);
				}
			}
		});
	}

	public void NMDBEIPJLHG(uint LBDGPDDJFGL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (KNDHGNDNEMF.NDKHDOPPELK(LBDGPDDJFGL))
		{
			LoggerHelper.Error($"[Store]商品({LBDGPDDJFGL})已经在购物心愿单里面了，请勿重复添加");
			return;
		}
		EHBGNCDLGMG eHBGNCDLGMG = new EHBGNCDLGMG();
		eHBGNCDLGMG.MFBEFLKHIHE = LBDGPDDJFGL;
		eHBGNCDLGMG.HHFGPPMJLCJ = true;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eHBGNCDLGMG, JJKNCOLEFOO);
	}

	private int JKFINIIMHMJ(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		uint num = (uint)CBJNHMPKKCN.LCHDHKPOFMB;
		if (LKPKEOCIFAI.AKFPNKIJMND.GetDataById(num) == null)
		{
			return 0;
		}
		int result = 0;
		int num2 = PGCDLFJOLEL.OOCOIBFDPPE(ANIGEOBOGFJ + DIMDDAKHCEB.ALBCIFMDGPG(num));
		if (DNPPKJJKIBD(5u, num) && num2 == 0)
		{
			result = 1;
		}
		return result;
	}

	public void IMKPKDJFHKB(uint DIFPDBHBDAA)
	{
		string text = DIMDDAKHCEB.DBOINMMAJLC(DIFPDBHBDAA);
		PGCDLFJOLEL.JLMFMPLFJFL(ANIGEOBOGFJ + text, 1);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(text);
	}

	public bool KLIOFJIOKHK(KHLHEMECDPM LIBJHDKCLGM)
	{
		if (!string.IsNullOrEmpty(LIBJHDKCLGM.FJEOEKHMPCC))
		{
			string[] array = LIBJHDKCLGM.FJEOEKHMPCC.Trim(';').Split('|');
			foreach (string text in array)
			{
				if (string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				string[] array2 = text.Split(',');
				bool flag = false;
				for (int j = 0; j < array2.Length; j++)
				{
					if (uint.TryParse(array2[j], out var result))
					{
						OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(result);
						uint num = PLNOKHGIEKN.HFKGKBDACPP((LGKMAACCKOO)dataById.PAPJDGEPNMB, dataById.IHCHOJFOAAJ);
						if (num != 0 && !Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC((uint)dataById.PAPJDGEPNMB, num))
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}
		return true;
	}

	public List<LDLDDKKCPLH> JAHGMBHBOMN(uint NNPFFDKABPH)
	{
		return OGIGHANCHMG(NNPFFDKABPH);
	}

	public bool NFMCCHKFGFG(long OHDJAKMIOHA, long IGFPAGIMALL)
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < OHDJAKMIOHA)
		{
			return false;
		}
		if (IGFPAGIMALL > 0 && num >= IGFPAGIMALL)
		{
			return false;
		}
		return true;
	}

	private void GIGFMMHMHCG(CLAFLBHCMLN FJIJPJEHALB)
	{
		if (FJIJPJEHALB.HHFGPPMJLCJ)
		{
			KNDHGNDNEMF.FKCFODHCLFA(FJIJPJEHALB.MFBEFLKHIHE, BBIDFCCAKMM: true);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(450074));
		}
		else
		{
			KNDHGNDNEMF.HALAJBJOJPG(FJIJPJEHALB.MFBEFLKHIHE);
		}
		KNDHGNDNEMF.LLPEHDIOHNN();
		Singleton<MessageSystemEx>.Instance.SendMessage(130007u, null, FJIJPJEHALB.HHFGPPMJLCJ);
	}

	public void DFCBJJPEPBK(uint MGAFECDCLGH)
	{
		CMJAIHGMONJ.DFCBJJPEPBK(MGAFECDCLGH);
	}

	private void ALOJKHGEBHN(LKFGKCPOGMC FJIJPJEHALB)
	{
		if (PlayerPrefs.HasKey(Singleton<AccountNetCmdHandler>.Instance.GetUID() + FIHHBOFANPA))
		{
			uint.TryParse(PlayerPrefs.GetString(Singleton<AccountNetCmdHandler>.Instance.GetUID() + FIHHBOFANPA), out FPGGFNOMDGP);
		}
		else
		{
			FPGGFNOMDGP = 0u;
		}
		HIEEPMPIBJD();
		EDHEBHMIJIN = FJIJPJEHALB.GPEFCCCFACL;
		NKCEBIJKBAK = FJIJPJEHALB.OOBMAFNFHCM.PFKHHCLLGDN;
		KNIGEOLJOIE = FJIJPJEHALB.OOBMAFNFHCM.AHAJGMLIJFK;
		PCLMPPLMAAP = FJIJPJEHALB.CPJHOOBMBAA;
		GAGOHCHPEAP = FJIJPJEHALB.LGMGHANPOHD;
		MOKEKGEGCOD = FJIJPJEHALB.OILALMFPLOI;
		foreach (KeyValuePair<uint, MFBEAGHDPJH> item in FJIJPJEHALB.KKCNHFMMJPK)
		{
			KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(item.Key);
			if (dataById != null)
			{
				JBCCKCCANLD.set_Item(dataById.OBMPCABEPHF + "#" + item.Key, item.Value);
			}
		}
		foreach (KHLHEMECDPM item2 in LKPKEOCIFAI.GFPDNAOJING.GetList())
		{
			LDLDDKKCPLH lDLDDKKCPLH = new LDLDDKKCPLH(item2, item2.OBMPCABEPHF);
			if (MOKEKGEGCOD.TryGetValue(item2.BJHIGAPDGBP, out var value))
			{
				lDLDDKKCPLH.OCAJNHOAIGJ(value);
			}
			PFLELMJILFH.set_Item(item2.BJHIGAPDGBP, lDLDDKKCPLH);
		}
		GEJDFNNPKOF.Clear();
		foreach (KeyValuePair<uint, bool> item3 in FJIJPJEHALB.EACJMOIPEIH)
		{
			GEJDFNNPKOF.Add(item3.Key, item3.Value);
		}
		foreach (KeyValuePair<uint, bool> item4 in FJIJPJEHALB.LCGGILNCANG)
		{
			KNDHGNDNEMF.FKCFODHCLFA(item4.Key, item4.Value);
		}
		CMJAIHGMONJ.LPGHBBNLIFA();
		Singleton<MessageSystemEx>.Instance.SendMessage(130004u, null);
	}

	public bool HIPMDAJJNJA(uint LBDGPDDJFGL)
	{
		return KNDHGNDNEMF.NDKHDOPPELK(LBDGPDDJFGL);
	}

	public void KBPALNLBFAF(uint LBDGPDDJFGL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!KNDHGNDNEMF.NDKHDOPPELK(LBDGPDDJFGL))
		{
			LoggerHelper.Error($"[Store]商品({LBDGPDDJFGL})不在购物心愿单里面了，无需移除");
			return;
		}
		EHBGNCDLGMG eHBGNCDLGMG = new EHBGNCDLGMG();
		eHBGNCDLGMG.MFBEFLKHIHE = LBDGPDDJFGL;
		eHBGNCDLGMG.HHFGPPMJLCJ = false;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eHBGNCDLGMG, JJKNCOLEFOO);
	}

	public MPCAEBJJGFD CFGDKFBIBBP(uint DLLNHEHNJLO)
	{
		PKPHAFMGFLC dataById = LKPKEOCIFAI.PLHJOBIOIGC.GetDataById(DLLNHEHNJLO);
		List<MPCAEBJJGFD> list = HOMJKCMHFCE.FKPHOLEIBBK(dataById.IHBFJJMOFCH);
		MPCAEBJJGFD mPCAEBJJGFD = new MPCAEBJJGFD();
		mPCAEBJJGFD.IMJMMNPMIEH = (int)dataById.HEONJDOOOHC;
		mPCAEBJJGFD.INBEPFFJIJG = list.get_Item(0).IMJMMNPMIEH;
		if (EDHEBHMIJIN.ContainsKey(DLLNHEHNJLO))
		{
			uint num = EDHEBHMIJIN[DLLNHEHNJLO];
			mPCAEBJJGFD.INBEPFFJIJG = list.Last().IMJMMNPMIEH;
			foreach (MPCAEBJJGFD item in list)
			{
				if (item.INBEPFFJIJG > num)
				{
					mPCAEBJJGFD.INBEPFFJIJG = item.IMJMMNPMIEH;
					return mPCAEBJJGFD;
				}
			}
		}
		return mPCAEBJJGFD;
	}

	public bool MGFJMHPDCBL(out LDLDDKKCPLH AEMNBFLDPLA)
	{
		uint num = BJIFBPHNPEP();
		AEMNBFLDPLA = null;
		foreach (LDLDDKKCPLH item in JAHGMBHBOMN(113u))
		{
			if (item != null && item.AOJLKMGGJCD() && item.MNHAHNPNCGH > num)
			{
				AEMNBFLDPLA = item;
				return true;
			}
		}
		return false;
	}

	private uint BJIFBPHNPEP()
	{
		return FPGGFNOMDGP;
	}

	private void IJPODGDABOP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PBOCAPDEOKF();
		Singleton<ELCLECKEIGP>.Instance.GDPNKKMOFEA();
	}

	public void EJBHNBPFOFN(uint NOCNOKBDFDD)
	{
		string text = DIMDDAKHCEB.OHHNIAJNPKG(NOCNOKBDFDD);
		PGCDLFJOLEL.JLMFMPLFJFL(ANIGEOBOGFJ + text, 1);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(text);
	}

	private void GDNMJMAAELM(JIAOALCLLJN FJIJPJEHALB)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1136u, this);
	}

	public void HIEEPMPIBJD()
	{
		PFLELMJILFH.Clear();
		KCJHJHLFCOP.Clear();
		JBCCKCCANLD.Clear();
		KNDHGNDNEMF.NIJCKENBIHJ();
		JGHEPBNEBAL?.OFCHJEBIIKP();
		JGHEPBNEBAL = null;
		CMJAIHGMONJ.HIEEPMPIBJD();
	}

	public bool GEGNMHGHCKA(uint LBDGPDDJFGL)
	{
		return KNDHGNDNEMF.LNHBGBEAHIP(LBDGPDDJFGL);
	}

	private void KNLDJGELIGE(KHGKJFAABPO FJIJPJEHALB)
	{
		PCLMPPLMAAP[FJIJPJEHALB.MFBEFLKHIHE] = FJIJPJEHALB.DLNMMODBIIJ;
	}

	private void PMABFFMAIPP(IOFBKFIHLEO FJIJPJEHALB)
	{
		for (int i = 0; i < FJIJPJEHALB.BJMMCPAIJHO.Count; i++)
		{
			KNDHGNDNEMF.KLNGCBNGNEI(FJIJPJEHALB.BJMMCPAIJHO[i], FJIJPJEHALB.MOMJPJODJGC);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(130008u, null, null);
	}

	public bool MPCIEECNKCH(uint HNEIMGDEOPF)
	{
		return KNDHGNDNEMF.MPCIEECNKCH(HNEIMGDEOPF);
	}

	private void KEKOLIPKGOB(MDIANKNDDDP FJIJPJEHALB)
	{
		if (FJIJPJEHALB.FKDGELDHGHP != JJEDLOEMAKI.ODHDOKDEDHE.GIINHIBKIDA.Normal)
		{
			return;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1136u, this);
		if (FJIJPJEHALB.IDJKLDNOAAA == 0)
		{
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
			{
				if (Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD)
				{
					Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
				}
				else if (Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().Count > 0)
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				}
			});
		}
		CMJAIHGMONJ.GKJKHJFOKIF(FJIJPJEHALB.MHLBFDCIHJG);
		LDLDDKKCPLH lDLDDKKCPLH = KBAOOIEIGHE(FJIJPJEHALB.MHLBFDCIHJG);
		if (lDLDDKKCPLH != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(130009u, this, lDLDDKKCPLH);
		}
	}

	public void CJNEAPGJKBL(uint MJBHKKOHIMM, FPMEMJGMAJF JJKNCOLEFOO = null, JDJKFDGCPJN JIKMHHMOFHD = null)
	{
		CBFOKBDCEBG(ECNKEKAJBME.GKBAMNNFLIK(MJBHKKOHIMM, JJKNCOLEFOO, JIKMHHMOFHD));
	}

	public void KKGDBADGJNM(uint KOKKEMABOMA)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (oIJFLKHENML.PAPJDGEPNMB == 169)
		{
			GMGEKOJCPDD((uint)oIJFLKHENML.FJOHFBDLKDH[0]);
		}
		else
		{
			PKAFGCEIFMB((uint)oIJFLKHENML.FJOHFBDLKDH[0]);
		}
	}

	public uint OJJDDDIDLMM(uint IHCHOJFOAAJ)
	{
		if (PCLMPPLMAAP.ContainsKey(IHCHOJFOAAJ))
		{
			return PCLMPPLMAAP[IHCHOJFOAAJ];
		}
		return 0u;
	}

	private void JPDLCCNOKFI(KGNFFODGFAE FJIJPJEHALB)
	{
		for (int i = 0; i < FJIJPJEHALB.BJMMCPAIJHO.Count; i++)
		{
			KNDHGNDNEMF.HALAJBJOJPG(FJIJPJEHALB.BJMMCPAIJHO[i]);
		}
		KNDHGNDNEMF.LLPEHDIOHNN();
		Singleton<MessageSystemEx>.Instance.SendMessage(130007u, null, null);
	}

	public bool IMMHCFCPLEN(PMFKKOLKOEO.LEAPIPKKACH DMLAAAJAFLL = null, bool KLILEAJMLNM = true)
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStorePanelV2, DMLAAAJAFLL);
			return true;
		}
		bool flag = false;
		if (KBEBLHEANKM.LHPJEEKKJCE() && Singleton<OverseaManager>.Instance.LMBKDOPMMJF())
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStorePanelV2, DMLAAAJAFLL);
			flag = true;
			return true;
		}
		if (!flag & KLILEAJMLNM)
		{
			PlaystationSDKBridge.IMEHFOJFKKB.OBBFGHGHGON(PlaystationSDKBridge.BMFIDNPKPBC.Ok, HOMJKCMHFCE.OEFJKLGKDEC(60087));
			return false;
		}
		return false;
	}

	public bool DHBDIEIPALD(out string MLIFPOFBLAD, out LDLDDKKCPLH AEMNBFLDPLA)
	{
		MLIFPOFBLAD = "";
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		long num2 = LKPKEOCIFAI.HJEOEEHIBHG.AKPNHLMALKF * 3600;
		long num3 = num2;
		AEMNBFLDPLA = null;
		foreach (LDLDDKKCPLH item in JAHGMBHBOMN(113u))
		{
			if (item != null && item.AOJLKMGGJCD() && !item.NGIAOPAAMNG())
			{
				long num4 = item.DPNEGCDHJHI - num;
				if (num4 > 0 && num4 < num3)
				{
					num3 = num4;
					AEMNBFLDPLA = item;
				}
			}
		}
		if (num3 < num2 && num3 > 0)
		{
			string text = NJLJGIPKOMP.GIEOIOIEIFO((uint)num3);
			if (text != null)
			{
				MLIFPOFBLAD = HOMJKCMHFCE.OEFJKLGKDEC(113045, text);
				return true;
			}
		}
		return false;
	}

	public bool ECLPOCIJHAE(LDLDDKKCPLH DMLAAAJAFLL)
	{
		return CMJAIHGMONJ.ECLPOCIJHAE(DMLAAAJAFLL);
	}

	public bool JEAKDGJKIBP(LDLDDKKCPLH KNJIBGLMBJP)
	{
		if (KNJIBGLMBJP.HNBNOGKEIIL.Count == 0)
		{
			return false;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KNJIBGLMBJP.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
		if (oIJFLKHENML == null)
		{
			return false;
		}
		return Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.Costume.GetHashCode(), (uint)oIJFLKHENML.FJOHFBDLKDH[0]) > 0;
	}

	private int LLAMDMJLKGM(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		uint num = (uint)CBJNHMPKKCN.LCHDHKPOFMB;
		CONDFODNIPL dataById = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(num);
		if (dataById == null)
		{
			return 0;
		}
		int num2 = 0;
		int num3 = PGCDLFJOLEL.OOCOIBFDPPE(ANIGEOBOGFJ + DIMDDAKHCEB.KMOHCFBBLNB(num));
		if (DNPPKJJKIBD(2u, num) && num3 == 0)
		{
			num2 = 1;
		}
		if (dataById.EBGDFPKGDBA != 0)
		{
			num2 = 0;
			foreach (uint item in LKPKEOCIFAI.IHHMNNLBKKK.GetDataById(dataById.EBGDFPKGDBA).CBNANIEIDMO)
			{
				int num4 = PGCDLFJOLEL.OOCOIBFDPPE(ANIGEOBOGFJ + DIMDDAKHCEB.KMOHCFBBLNB(item));
				if (DNPPKJJKIBD(2u, item) && num4 == 0)
				{
					num2++;
				}
			}
		}
		return num2;
	}

	public void BFMMGJDBIPO()
	{
		AMIFOLALMAD dataById = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(1005L);
		PMFKKOLKOEO.LEAPIPKKACH lEAPIPKKACH = new PMFKKOLKOEO.LEAPIPKKACH();
		lEAPIPKKACH.MICMKHPPDJB = dataById.JABNBEOGMJE;
		lEAPIPKKACH.IALKBGCDBPM = 1009u;
		lEAPIPKKACH.NINHHMJAJCI = dataById.GOEBBCOMNFP[0];
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreFurniturePanel, lEAPIPKKACH);
	}

	public LDLDDKKCPLH ELPNKPBEDFN(uint EONGALBBLOO)
	{
		return KBAOOIEIGHE(EONGALBBLOO);
	}

	public string NFJMAIPHPIM(uint KLCNCCJPEDJ)
	{
		return $"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_StoreSubRedDot_{KLCNCCJPEDJ}";
	}

	[CompilerGenerated]
	private bool JBGHECPHOJJ(LDLDDKKCPLH LMOJOLOLOCJ)
	{
		return NFMCCHKFGFG(LMOJOLOLOCJ.MNHAHNPNCGH, LMOJOLOLOCJ.DPNEGCDHJHI);
	}

	public bool KKDKGJFNFBB(uint LBDGPDDJFGL)
	{
		return KNDHGNDNEMF.JLPJOPBJMFJ(LBDGPDDJFGL);
	}

	private int MANBCBHLJLF()
	{
		foreach (uint item in LKPKEOCIFAI.ELPMJIAEALO.GetDataById(1L).BJHIGAPDGBP)
		{
			AMIFOLALMAD dataById = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(item);
			if (dataById == null)
			{
				continue;
			}
			foreach (uint item2 in dataById.OINKMJNEJLD)
			{
				if (LNNNPKDHHJG(item2) == 1)
				{
					return 1;
				}
			}
		}
		return 0;
	}

	public bool OJNKLFOLLEF(string DAGKDNMBOKK, string FEKDBLLCBHK)
	{
		BFHAPOECBFN = DAGKDNMBOKK + "_appearance_part_" + FEKDBLLCBHK;
		return GameSettingConfig.GetInt(BFHAPOECBFN) == 0;
	}

	public LDLDDKKCPLH KBAOOIEIGHE(uint IHCHOJFOAAJ)
	{
		if (PFLELMJILFH.ContainsKey(IHCHOJFOAAJ))
		{
			return PFLELMJILFH.get_Item(IHCHOJFOAAJ);
		}
		return null;
	}

	public bool KEBIEPFFFCH(uint LBDGPDDJFGL)
	{
		CEEBEMCOODL dataById = LKPKEOCIFAI.BPMFKMPEABO.GetDataById(LBDGPDDJFGL);
		EHNKCJFKNHE dataById2 = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(dataById.BJHIGAPDGBP[0], ignoreEmpty: true);
		if (dataById2 == null)
		{
			return true;
		}
		foreach (uint item in dataById2.LGEEEPBGCFA)
		{
			foreach (uint item2 in LKPKEOCIFAI.DCCJMOKCKND.GetDataById(item).OFHDNCKBNJE)
			{
				if (LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item2).HPIFEMHEEMJ != 1 && Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.ClothesPart.GetHashCode(), item2) == 0)
				{
					return false;
				}
			}
		}
		return true;
	}

	public void NGPKPCOMKJK(uint MJBHKKOHIMM, uint NPIFENAEEAC, uint LJIKGLFJAPD, uint INBEPFFJIJG, uint[] AEGBDPPNNHC = null, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GCIIAIDPKGG CS_0024_003C_003E8__locals19 = new GCIIAIDPKGG();
		CS_0024_003C_003E8__locals19.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.goods_id = MJBHKKOHIMM;
		CS_0024_003C_003E8__locals19.pay_type = NPIFENAEEAC;
		CS_0024_003C_003E8__locals19.price = LJIKGLFJAPD;
		if (KBAOOIEIGHE(CS_0024_003C_003E8__locals19.goods_id) == null)
		{
			LoggerHelper.Error($"  {CS_0024_003C_003E8__locals19.goods_id}   商品不存在!");
			return;
		}
		if (!KNNEEFFOGOM.FMIPCCHJBDL(CS_0024_003C_003E8__locals19.goods_id, out var NAFIFHCADIB))
		{
			PDOCNHDPILG.DLPJCGHFIBL(NAFIFHCADIB);
			return;
		}
		DCNFPICEGED dCNFPICEGED = new DCNFPICEGED();
		dCNFPICEGED.MHLBFDCIHJG = CS_0024_003C_003E8__locals19.goods_id;
		if (AEGBDPPNNHC != null)
		{
			dCNFPICEGED.NHDHNPMPDPB.Add(AEGBDPPNNHC);
		}
		dCNFPICEGED.HGBCGAFFGLN = CS_0024_003C_003E8__locals19.price;
		CS_0024_003C_003E8__locals19.buyNum = (uint)Mathf.Max(1f, INBEPFFJIJG);
		dCNFPICEGED.JEKFBHGMKAB = CS_0024_003C_003E8__locals19.buyNum;
		dCNFPICEGED.IDJKLDNOAAA = CS_0024_003C_003E8__locals19.pay_type;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dCNFPICEGED, (int code) =>
		{
			if (code.PDGJBGCPCDD())
			{
				CS_0024_003C_003E8__locals19.callback?.Invoke(code);
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
				CS_0024_003C_003E8__locals19._003C_003E4__this.FBBEJABHCOB(CS_0024_003C_003E8__locals19.goods_id, CS_0024_003C_003E8__locals19.pay_type, CS_0024_003C_003E8__locals19.price, CS_0024_003C_003E8__locals19.buyNum);
			}
		});
	}

	public AEOPINNIDPI LCIAEMHMNDA(ECNKEKAJBME BLBAOLKJKLI, out LDLDDKKCPLH NLFIDFJFIHP, out KHODDFICOIP DMDBGJAAMOH, out string[] JPDDMOEAAAM)
	{
		OEKBGOPFNBJ CS_0024_003C_003E8__locals5 = new OEKBGOPFNBJ();
		CS_0024_003C_003E8__locals5.goods_id = BLBAOLKJKLI.MJBHKKOHIMM;
		bool hMPHNJOPNEF = BLBAOLKJKLI.HMPHNJOPNEF;
		NLFIDFJFIHP = KBAOOIEIGHE(CS_0024_003C_003E8__locals5.goods_id);
		OverseaManager.StoreInfoOversea storeInfoOversea = NLFIDFJFIHP.GKENPJEOBPA();
		if (NLFIDFJFIHP.NGIAOPAAMNG())
		{
			JPDDMOEAAAM = null;
			DMDBGJAAMOH = null;
			return AEOPINNIDPI.IsSellout;
		}
		bool flag = ((NLFIDFJFIHP.LCHJEDDDPLP == 0) ? NLFIDFJFIHP.JOPFAHLGKHJ : (NLFIDFJFIHP.OLMPICICJNA == 0 && NLFIDFJFIHP.OBEKMJGNOBK));
		CS_0024_003C_003E8__locals5.isDiscount = hMPHNJOPNEF | flag;
		DMDBGJAAMOH = LKPKEOCIFAI.AILKEALDOHG.GetList().Find((KHODDFICOIP s) => s.BBHADLCJJBB == CS_0024_003C_003E8__locals5.goods_id && ((!CS_0024_003C_003E8__locals5.isDiscount) ? (s.DCPBEECDLMM == 0) : (s.DCPBEECDLMM != 0)));
		string text = NLFIDFJFIHP.GAFHLCJEKJE.ToString();
		if (BLBAOLKJKLI.LJIKGLFJAPD > 0)
		{
			text = BLBAOLKJKLI.LJIKGLFJAPD.ToString();
		}
		JPDDMOEAAAM = new string[12]
		{
			Singleton<AccountNetCmdHandler>.Instance.GetName(),
			Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString(),
			text,
			DMDBGJAAMOH.LNBOMMMIEAB,
			NLFIDFJFIHP.KJDBMBKHCMB(),
			NLFIDFJFIHP.KJDBMBKHCMB(),
			(storeInfoOversea == null) ? "1" : storeInfoOversea.price,
			Singlet<PlatformLoginManager>.Instance.GetEXTRA,
			Singlet<PlatformLoginManager>.Instance.GetADChannelID,
			Singleton<AccountNetCmdHandler>.Instance.GetLevel().ToString(),
			(storeInfoOversea == null) ? "" : storeInfoOversea.razerPackageCode,
			(storeInfoOversea == null) ? "" : storeInfoOversea.currencyCode
		};
		ALJNCKOMCPD(JPDDMOEAAAM);
		return AEOPINNIDPI.Success;
	}

	public void BJLKBDLHAGE(bool IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH)
		{
			if (DIAEGGLNEGO())
			{
				GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_MonthCardOverdueHint", 1);
			}
		}
		else
		{
			GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_MonthCardOverdueHint", 0);
		}
	}

	public void LPGHBBNLIFA()
	{
		ILFFDJNIDOK.LPGHBBNLIFA();
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Store", NEHIMNFAPNE);
		KNDHGNDNEMF.LPGHBBNLIFA();
		KNDHGNDNEMF.PMLDIIGMKLI();
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LFCNFNOEJFC>(AFKDMDMGOAJ.MsgScStoreHistoryUp, KCKHKFJENGO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GCGNAGBBNEJ>(AFKDMDMGOAJ.MsgScStoreBatchHistoryUp, DEMHJEJFENC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LKFGKCPOGMC>(AFKDMDMGOAJ.MsgScStore, ALOJKHGEBHN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KHGKJFAABPO>(AFKDMDMGOAJ.MsgScStoreGuarantee, KNLDJGELIGE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IKCJHEFAIEL>(AFKDMDMGOAJ.MsgScStoreRefreshUp, BNAAJLIHHFL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BLPBEPECBDG>(AFKDMDMGOAJ.MsgScStoreManualReset, PPLNKCHEGFP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ENKCOEEPNNN>(AFKDMDMGOAJ.MsgScMaylingUpdate, JEDDNALBLIO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MDIANKNDDDP>(AFKDMDMGOAJ.MsgScStoreBuy, KEKOLIPKGOB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JIAOALCLLJN>(AFKDMDMGOAJ.MsgScStoreBatchBuy, GDNMJMAAELM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KPNPGHHAPND>(AFKDMDMGOAJ.MsgScStoreLimitGoodUnlock, EHKOGDNGMNJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LPILJDNDCFB>(AFKDMDMGOAJ.MsgScStoreGetRechargeReward, MGJEEEGJDKG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LEJLECPHPOI>(AFKDMDMGOAJ.MsgScStorePushCondition, LFOMOGKOHIA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CLAFLBHCMLN>(AFKDMDMGOAJ.MsgScStoreCartGoodChange, GIGFMMHMHCG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JIDLJNJHMMI>(AFKDMDMGOAJ.MsgScStoreCartGoodSelected, GGAAMNALGGI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IOFBKFIHLEO>(AFKDMDMGOAJ.MsgScStoreCartBatchGoodSelected, PMABFFMAIPP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KGNFFODGFAE>(AFKDMDMGOAJ.MsgScStoreCartGoodBatchDel, JPDLCCNOKFI);
		Singleton<MessageSystemEx>.Instance.AddListener(35012u, IJPODGDABOP);
	}

	private void KCKHKFJENGO(LFCNFNOEJFC FJIJPJEHALB)
	{
		MFBEAGHDPJH value = FJIJPJEHALB.OAEKDPPHBAH;
		LDLDDKKCPLH lDLDDKKCPLH = KBAOOIEIGHE(FJIJPJEHALB.BJHIGAPDGBP);
		if (lDLDDKKCPLH != null)
		{
			JBCCKCCANLD.set_Item(lDLDDKKCPLH.LCHEENAAGGA + "#" + FJIJPJEHALB.BJHIGAPDGBP, value);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(130004u, null);
	}

	public void NKCBNFJGOGL(uint LBDGPDDJFGL, bool GFDABLKFBKG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (PLCOMFALHFA(LBDGPDDJFGL, GFDABLKFBKG))
		{
			FBHKHEBMJGL dKMPBDOFJNA = new FBHKHEBMJGL
			{
				MFBEFLKHIHE = LBDGPDDJFGL
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
	}

	public void MMBCFMKAKAH(uint KMAEHLLIODO)
	{
		string text = DIMDDAKHCEB.EGGFHEFNBHI(KMAEHLLIODO);
		PGCDLFJOLEL.JLMFMPLFJFL(ANIGEOBOGFJ + text, 1);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(text);
	}

	public void PBOCAPDEOKF()
	{
		if (!JEJAKJNHBPB)
		{
			JEJAKJNHBPB = true;
			HNICAKBBJEJ();
			KBMAMJPIICK();
			IPNNNGFGCDD();
			EKLIGKGBAMO();
			JMOCDFIGMOC();
			Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("FurnitureStoreRoot");
		}
		else
		{
			Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("FurnitureStoreRoot");
		}
	}

	public void BGGEILMNFNL(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OGHHBHJHHKD dKMPBDOFJNA = new OGHHBHJHHKD();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void ANGLGHAECBN(uint IHCHOJFOAAJ)
	{
		string text = DIMDDAKHCEB.IIOGEMGGOGL(IHCHOJFOAAJ);
		PGCDLFJOLEL.JLMFMPLFJFL(ANIGEOBOGFJ + text, 1);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(text);
	}

	private void PPLNKCHEGFP(BLPBEPECBDG FJIJPJEHALB)
	{
		EDHEBHMIJIN = FJIJPJEHALB.GPEFCCCFACL;
	}

	public void PNALCCADLEG(LDLDDKKCPLH DMLAAAJAFLL)
	{
		CMJAIHGMONJ.PNALCCADLEG(DMLAAAJAFLL);
	}

	private List<LDLDDKKCPLH> OGIGHANCHMG(uint NNPFFDKABPH)
	{
		if (KCJHJHLFCOP.TryGetValue(NNPFFDKABPH, out var value))
		{
			return value;
		}
		AHCAKHPDHFF dataById = LKPKEOCIFAI.KLIAADNFOLL.GetDataById(NNPFFDKABPH, ignoreEmpty: true);
		if (dataById != null)
		{
			value = new List<LDLDDKKCPLH>(dataById.BJHIGAPDGBP.Count);
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				LDLDDKKCPLH lDLDDKKCPLH = ELPNKPBEDFN(item);
				if (lDLDDKKCPLH != null && lDLDDKKCPLH.LCHEENAAGGA == NNPFFDKABPH)
				{
					value.Add(lDLDDKKCPLH);
				}
			}
		}
		else
		{
			value = new List<LDLDDKKCPLH>();
		}
		value.Sort((LDLDDKKCPLH goods1, LDLDDKKCPLH goods2) =>
		{
			int num = goods1.HDLBLNMJEIF.CompareTo(goods2.HDLBLNMJEIF);
			return (num == 0) ? goods1.IHCHOJFOAAJ.CompareTo(goods2.IHCHOJFOAAJ) : num;
		});
		KCJHJHLFCOP.Add(NNPFFDKABPH, value);
		return value;
	}

	public void NGPKPCOMKJK(uint MJBHKKOHIMM, uint NPIFENAEEAC, uint INBEPFFJIJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LDLDDKKCPLH lDLDDKKCPLH = KBAOOIEIGHE(MJBHKKOHIMM);
		uint num = 0u;
		num = ((NPIFENAEEAC != 0) ? lDLDDKKCPLH.IFANALMEKFA : lDLDDKKCPLH.GAFHLCJEKJE);
		NGPKPCOMKJK(MJBHKKOHIMM, NPIFENAEEAC, num, INBEPFFJIJG, null, JJKNCOLEFOO);
	}

	private int EIBHJAAPBIJ(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		uint iHCHOJFOAAJ = (uint)CBJNHMPKKCN.LCHDHKPOFMB;
		int num = PGCDLFJOLEL.OOCOIBFDPPE(ANIGEOBOGFJ + DIMDDAKHCEB.EGGFHEFNBHI(iHCHOJFOAAJ));
		if (DNPPKJJKIBD(6u, iHCHOJFOAAJ) && num == 0)
		{
			return 1;
		}
		return 0;
	}

	public bool EHHKEEFGEBM()
	{
		LDLDDKKCPLH lDLDDKKCPLH = KBAOOIEIGHE(DAAJLPEFGJF);
		if (lDLDDKKCPLH == null)
		{
			return false;
		}
		KDPAGOKLCAH kDPAGOKLCAH = Singleton<AccountNetCmdHandler>.Instance.BMCMJCACAKM((uint)lDLDDKKCPLH.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
		if (kDPAGOKLCAH == null)
		{
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (kDPAGOKLCAH.CDBNNOBMGMK < num)
		{
			return false;
		}
		int num2 = NJLJGIPKOMP.NKENDDOBFLL(kDPAGOKLCAH.CDBNNOBMGMK - num);
		CFGJFMNHKLD dataById = LKPKEOCIFAI.ILGNFMPHBPM.GetDataById(lDLDDKKCPLH.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
		if (dataById == null)
		{
			return false;
		}
		if (num2 > dataById.GHNLJPJPKCC)
		{
			return false;
		}
		return true;
	}

	private int OGLMFLDKIEL(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		uint num = (uint)CBJNHMPKKCN.LCHDHKPOFMB;
		if (LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(num) == null)
		{
			return 0;
		}
		int num2 = PGCDLFJOLEL.OOCOIBFDPPE(ANIGEOBOGFJ + DIMDDAKHCEB.OHHNIAJNPKG(num));
		if (DNPPKJJKIBD(1u, num) && num2 == 0)
		{
			return 1;
		}
		return 0;
	}

	public void GEFPKEPPIGD(LDLDDKKCPLH KNJIBGLMBJP, Action HGFBEMABCAM)
	{
		if (HKKFOKILNDE.KPAENLPKAOF(KNJIBGLMBJP.IHCHOJFOAAJ))
		{
			HKKFOKILNDE.HAJOGOCPIGE(KNJIBGLMBJP.IHCHOJFOAAJ, HGFBEMABCAM);
		}
		else
		{
			HGFBEMABCAM();
		}
	}

	private int NEHIMNFAPNE(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		return DJLHEKJOBGI();
	}

	public void IPOKCGADAJF()
	{
		FPGGFNOMDGP = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		PlayerPrefs.SetString(Singleton<AccountNetCmdHandler>.Instance.GetUID() + FIHHBOFANPA, FPGGFNOMDGP.ToString());
	}

	public void IFBKMKBPLLI()
	{
		AMIFOLALMAD dataById = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(1007L);
		PMFKKOLKOEO.LEAPIPKKACH lEAPIPKKACH = new PMFKKOLKOEO.LEAPIPKKACH();
		lEAPIPKKACH.MICMKHPPDJB = dataById.JABNBEOGMJE;
		lEAPIPKKACH.IALKBGCDBPM = 1007u;
		lEAPIPKKACH.NINHHMJAJCI = dataById.GOEBBCOMNFP[0];
		lEAPIPKKACH.CHPNOENFLAB = 1u;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreFurniturePanel, lEAPIPKKACH);
	}

	public MFBEAGHDPJH GKODIPMBEDL(string IHCHOJFOAAJ)
	{
		if (JBCCKCCANLD.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return null;
	}

	private void LFOMOGKOHIA(LEJLECPHPOI FJIJPJEHALB)
	{
		if (GEJDFNNPKOF.ContainsKey(FJIJPJEHALB.AMAINBNGKAK))
		{
			GEJDFNNPKOF[FJIJPJEHALB.AMAINBNGKAK] = true;
		}
		else
		{
			GEJDFNNPKOF.Add(FJIJPJEHALB.AMAINBNGKAK, value: true);
		}
	}

	public void FPENJGLDMPE()
	{
		AMIFOLALMAD dataById = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(1011L);
		PMFKKOLKOEO.LEAPIPKKACH lEAPIPKKACH = new PMFKKOLKOEO.LEAPIPKKACH();
		lEAPIPKKACH.MICMKHPPDJB = dataById.JABNBEOGMJE;
		lEAPIPKKACH.IALKBGCDBPM = 1011u;
		lEAPIPKKACH.NINHHMJAJCI = dataById.GOEBBCOMNFP[0];
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreFurniturePanel, lEAPIPKKACH);
	}

	private void MGJEEEGJDKG(LPILJDNDCFB FJIJPJEHALB)
	{
		GAGOHCHPEAP.AGNPPFAKKBI.Add(FJIJPJEHALB.BJHIGAPDGBP);
	}

	private void HNICAKBBJEJ()
	{
		LKPKEOCIFAI.AKBPJDNDBLC.ForcePreLoadAll();
		foreach (CNMMKFNGAMN item in LKPKEOCIFAI.AKBPJDNDBLC.GetList())
		{
			if (item.BBHADLCJJBB != 0)
			{
				string jOKMLKMJMFD = DIMDDAKHCEB.DBOINMMAJLC(item.IHCHOJFOAAJ);
				Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD, LNGEJOAJOHC, 0u, BPKBEEDKILM: false, item.IHCHOJFOAAJ);
			}
		}
	}

	private int LNGEJOAJOHC(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		uint num = (uint)CBJNHMPKKCN.LCHDHKPOFMB;
		if (LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(num) == null)
		{
			return 0;
		}
		int num2 = PGCDLFJOLEL.OOCOIBFDPPE(ANIGEOBOGFJ + DIMDDAKHCEB.DBOINMMAJLC(num));
		if (DNPPKJJKIBD(3u, num) && num2 == 0)
		{
			return 1;
		}
		return 0;
	}

	public bool ANJBNGKBLOG(uint LBDGPDDJFGL)
	{
		return KNDHGNDNEMF.NFKHEHNIKDF(LBDGPDDJFGL);
	}

	public void AEGDPBMGKKA()
	{
		GameSettingConfig.SetInt(BFHAPOECBFN, 1);
	}

	public int LNNNPKDHHJG(uint DLLNHEHNJLO)
	{
		switch (DLLNHEHNJLO)
		{
		case 102u:
			return IFOBAKEDNIE();
		case 111u:
			OCGPABMIFJH();
			break;
		}
		if (!JAHGMBHBOMN(DLLNHEHNJLO).Exists(IIIJKDBODKN))
		{
			return 0;
		}
		return 1;
	}

	public bool DIAEGGLNEGO()
	{
		if (GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_MonthCardOverdueHint") != 0)
		{
			return false;
		}
		return EHHKEEFGEBM();
	}

	public uint MBGDGJBDCAC(int IDJKLDNOAAA)
	{
		double num = 0.0;
		foreach (KHLHEMECDPM item in LKPKEOCIFAI.GFPDNAOJING.GetList())
		{
			if (item.IDJKLDNOAAA == IDJKLDNOAAA)
			{
				JBCCKCCANLD.TryGetValue($"{item.OBMPCABEPHF}#{item.BJHIGAPDGBP}", out var value);
				if (value != null)
				{
					num += (double)value.JINKPHMFNAN;
				}
			}
		}
		return (uint)num;
	}

	public bool ECLPOCIJHAE(uint LBDGPDDJFGL)
	{
		return CMJAIHGMONJ.ECLPOCIJHAE(LBDGPDDJFGL);
	}

	private void KBMAMJPIICK()
	{
		LKPKEOCIFAI.KPOFKNJGCFK.ForcePreLoadAll();
		foreach (CICEIHNEBKK item in LKPKEOCIFAI.KPOFKNJGCFK.GetList())
		{
			if (item.BBHADLCJJBB != 0)
			{
				string jOKMLKMJMFD = DIMDDAKHCEB.OHHNIAJNPKG(item.EJAINCBCOHJ);
				Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD, OGLMFLDKIEL, 0u, BPKBEEDKILM: false, item.EJAINCBCOHJ);
			}
		}
		AHCAKHPDHFF dataById = LKPKEOCIFAI.KLIAADNFOLL.GetDataById(1005L);
		if (dataById == null)
		{
			return;
		}
		foreach (uint item2 in dataById.BJHIGAPDGBP)
		{
			KHLHEMECDPM dataById2 = LKPKEOCIFAI.GFPDNAOJING.GetDataById(item2);
			if (dataById2.FIPMIFJAMLE == EDICJCDNKOF.LobbyDetachableSuit && DNPPKJJKIBD(6u, dataById2.IHCHOJFOAAJ))
			{
				string jOKMLKMJMFD2 = DIMDDAKHCEB.EGGFHEFNBHI(dataById2.IHCHOJFOAAJ);
				Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD2, EIBHJAAPBIJ, 0u, BPKBEEDKILM: false, dataById2.IHCHOJFOAAJ);
			}
		}
	}

	public void DCDPPHCHLBH(uint GOKKOCDHCGC, bool BLHNANEHGND, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FHCEFMJEEAM fHCEFMJEEAM = new FHCEFMJEEAM();
		fHCEFMJEEAM.LKOFFGEAJNJ = GOKKOCDHCGC;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fHCEFMJEEAM, JJKNCOLEFOO);
	}

	public void NGPKPCOMKJK(uint MJBHKKOHIMM, uint[] AEGBDPPNNHC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NGPKPCOMKJK(MJBHKKOHIMM, KBAOOIEIGHE(MJBHKKOHIMM).LJIKGLFJAPD, 1u, AEGBDPPNNHC, JJKNCOLEFOO);
	}

	public string GKAKKFBHHDO(long JIOKLLGBMKC)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		TimeSpan lFKBGHAIOAA = new TimeSpan(0, 0, (int)(JIOKLLGBMKC - num));
		return GAFMDCEAGHO(lFKBGHAIOAA);
	}

	public void NKCBNFJGOGL(List<uint> KBBPAHNHHLC, bool GFDABLKFBKG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ELPPCNKLMLC eLPPCNKLMLC = new ELPPCNKLMLC();
		eLPPCNKLMLC.MOMJPJODJGC = GFDABLKFBKG;
		for (int i = 0; i < KBBPAHNHHLC.Count; i++)
		{
			uint num = KBBPAHNHHLC.get_Item(i);
			if (PLCOMFALHFA(num, GFDABLKFBKG))
			{
				eLPPCNKLMLC.BJMMCPAIJHO.Add(num);
			}
		}
		if (eLPPCNKLMLC.BJMMCPAIJHO.Count > 0)
		{
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eLPPCNKLMLC, JJKNCOLEFOO);
		}
		else
		{
			JJKNCOLEFOO?.Invoke(-1000002);
		}
	}

	public bool BBIMJPLPMPE(uint DLLNHEHNJLO)
	{
		if (NKCEBIJKBAK.TryGetValue(DLLNHEHNJLO, out var value))
		{
			return value == 0;
		}
		return false;
	}

	public bool IPNBMGJLDKO(LDLDDKKCPLH KNJIBGLMBJP)
	{
		foreach (uint item in LKPKEOCIFAI.PFCLPIBLOFE.GetDataById(1L).BJHIGAPDGBP)
		{
			FOJHPAKEMGD dataById = LKPKEOCIFAI.GHKKHBMCDKO.GetDataById(item);
			if (dataById.FPLAAHCJOOB == KNJIBGLMBJP.IHCHOJFOAAJ)
			{
				uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				return num > dataById.MACDBCOMCLN && num < dataById.LKHOJFPFBAF;
			}
		}
		return false;
	}

	public bool GOOHMFFIJOI(uint DLLNHEHNJLO)
	{
		return LKPKEOCIFAI.PLHJOBIOIGC.GetDataById(DLLNHEHNJLO).NLCEOGLCJCH == EJOLJOPPKKH.Blackmarket;
	}

	public bool JFIBHPECFCO(LDLDDKKCPLH KNJIBGLMBJP)
	{
		if (KNJIBGLMBJP.HNBNOGKEIIL.Count == 0)
		{
			return false;
		}
		OIJFLKHENML oIJFLKHENML = null;
		for (int i = 0; i < KNJIBGLMBJP.HNBNOGKEIIL.Count; i++)
		{
			OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(KNJIBGLMBJP.HNBNOGKEIIL.get_Item(i).IMJMMNPMIEH);
			if (oIJFLKHENML2 != null && oIJFLKHENML2.PAPJDGEPNMB == 13)
			{
				oIJFLKHENML = oIJFLKHENML2;
				break;
			}
		}
		if (oIJFLKHENML == null)
		{
			return false;
		}
		return Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.Costume.GetHashCode(), (uint)oIJFLKHENML.FJOHFBDLKDH[0]) > 0;
	}

	public void NGPKPCOMKJK(uint MJBHKKOHIMM, uint INBEPFFJIJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NGPKPCOMKJK(MJBHKKOHIMM, KBAOOIEIGHE(MJBHKKOHIMM).LJIKGLFJAPD, INBEPFFJIJG, null, JJKNCOLEFOO);
	}

	public string BGCAHOKIMLP(uint DLLNHEHNJLO)
	{
		long num = long.MaxValue;
		if (NKCEBIJKBAK.TryGetValue(DLLNHEHNJLO, out var value))
		{
			num = value - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			TimeSpan timeSpan = TimeSpan.FromSeconds(num);
			int num2 = timeSpan.Days / 30;
			int num3 = timeSpan.Days;
			if (num2 > 0)
			{
				num3 = timeSpan.Days % (num2 * 30);
			}
			int hours = timeSpan.Hours;
			int minutes = timeSpan.Minutes;
			if (num2 >= 1)
			{
				return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(106038), num2, num3, hours);
			}
			if (num3 >= 1)
			{
				return $"{num3:D2}天{hours:D2}时{minutes:D2}分后刷新";
			}
			if (hours < 0 || minutes < 0)
			{
				return HOMJKCMHFCE.OEFJKLGKDEC(60012);
			}
			return $"{hours:D2}时{minutes:D2}分后刷新";
		}
		return null;
	}

	private int IFOBAKEDNIE()
	{
		uint iHCHOJFOAAJ = 10u;
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(iHCHOJFOAAJ);
		if (lDLDDKKCPLH == null)
		{
			return 0;
		}
		string[] array = lDLDDKKCPLH.NDNLKANMBJF().FNDOJCFLIBC.Split(',');
		uint result = 0u;
		if (array.Length != 0)
		{
			string[] array2 = array[0].Split(':');
			if (array2.Length != 0)
			{
				uint.TryParse(array2[0], out result);
			}
		}
		long num = 0L;
		if (result != 0)
		{
			EEMFKFAFAHK eEMFKFAFAHK = Singleton<EEDEOLNDCFF>.Instance.GJPKECJDIBM(result);
			if (eEMFKFAFAHK != null && eEMFKFAFAHK.FFFCOPAFPOO != null)
			{
				foreach (long item in eEMFKFAFAHK.FFFCOPAFPOO.FHDHKCANPLA)
				{
					num += item;
				}
			}
		}
		long.TryParse(PlayerPrefs.GetString(Singleton<OILGONAIODM>.Instance.NFJMAIPHPIM(102u)), out var result2);
		if (num > 0 && result2 != num)
		{
			return 1;
		}
		return 0;
	}

	private static void ALJNCKOMCPD(string[] JPDDMOEAAAM)
	{
	}

	public List<LDLDDKKCPLH> KJJJGJBCHAL(uint NNPFFDKABPH, uint CHNCGNJPPOH)
	{
		List<LDLDDKKCPLH> list = new List<LDLDDKKCPLH>(50);
		foreach (LDLDDKKCPLH item in OGIGHANCHMG(NNPFFDKABPH))
		{
			if (item.LCHEENAAGGA == NNPFFDKABPH && item.ONJLNMHLJIM == CHNCGNJPPOH && KLIOFJIOKHK(item.NDNLKANMBJF()))
			{
				list.Add(item);
			}
		}
		list.Sort(new HDPAFMLOEHO());
		return list;
	}

	private void JMOCDFIGMOC()
	{
		LKPKEOCIFAI.AKFPNKIJMND.ForcePreLoadAll();
		foreach (LEHLFIHMDPK item in LKPKEOCIFAI.AKFPNKIJMND.GetList())
		{
			if (item.BBHADLCJJBB != 0)
			{
				string jOKMLKMJMFD = DIMDDAKHCEB.ALBCIFMDGPG(item.ONFNKGIOIAH);
				Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD, JKFINIIMHMJ, 0u, BPKBEEDKILM: false, item.ONFNKGIOIAH);
			}
		}
	}
}
