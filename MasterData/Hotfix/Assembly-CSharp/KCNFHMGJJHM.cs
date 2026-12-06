using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using ProtoObject;

public sealed class KCNFHMGJJHM : Singleton<KCNFHMGJJHM>
{
	public enum NNIMKCEIGBM
	{
		Sp = 4,
		S = 3,
		A = 2,
		B = 1,
		None = 0
	}

	[CompilerGenerated]
	private sealed class EEGHODCJDKI
	{
		public bool descendingOrder;

		public EEGHODCJDKI()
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

		internal int IDCJOLDOFDC(NGKADABBKCO l, NGKADABBKCO r)
		{
			if (descendingOrder)
			{
				return (int)(r.OCIDOHDCKOC - l.OCIDOHDCKOC);
			}
			return (int)(l.OCIDOHDCKOC - r.OCIDOHDCKOC);
		}
	}

	private readonly MapField<IPJEBGDPLAL, JJNLKHHCPKL> ODBINLGPMJB = new MapField<IPJEBGDPLAL, JJNLKHHCPKL>();

	private readonly MapField<IPJEBGDPLAL, JJNLKHHCPKL> CJLEBINEAKO = new MapField<IPJEBGDPLAL, JJNLKHHCPKL>();

	private void NFLMCBBOIFG(LOIEJCHPLEC CNGAIEHIAGM)
	{
		foreach (KeyValuePair<uint, JJNLKHHCPKL> item in CNGAIEHIAGM.OMKDHIICPAA)
		{
			IPJEBGDPLAL key = (IPJEBGDPLAL)item.Key;
			JJNLKHHCPKL value = item.Value;
			CJLEBINEAKO.Add(key, value.Clone());
			ODBINLGPMJB.Add(key, value);
		}
	}

	public uint GNGLOGNENCG(uint PAPNJOHELJJ)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(PAPNJOHELJJ);
		return GNGLOGNENCG((IPJEBGDPLAL)dataById.PAPJDGEPNMB, PAPNJOHELJJ);
	}

	private void PHKHPFHFKEO(BKNLMMIKLJH EINBBLDAPBF)
	{
		IPJEBGDPLAL key = (IPJEBGDPLAL)EINBBLDAPBF.NLCEOGLCJCH;
		uint key2 = EINBBLDAPBF.GICFPAGICGE;
		uint value = EINBBLDAPBF.FMGBEOFMIDM;
		if (!ODBINLGPMJB.ContainsKey(key))
		{
			ODBINLGPMJB[key] = new JJNLKHHCPKL();
		}
		if (!CJLEBINEAKO.ContainsKey(key))
		{
			CJLEBINEAKO[key] = new JJNLKHHCPKL();
		}
		ODBINLGPMJB[key].GNFCOGGNDKE.TryGetValue(key2, out var value2);
		CJLEBINEAKO[key].GNFCOGGNDKE[key2] = value2;
		ODBINLGPMJB[key].GNFCOGGNDKE[key2] = value;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LOIEJCHPLEC>(AFKDMDMGOAJ.MsgScSimCombatResourceInfo, NFLMCBBOIFG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BKNLMMIKLJH>(AFKDMDMGOAJ.MsgScSimCombatResourceUpdate, PHKHPFHFKEO);
		Singleton<MessageSystemEx>.Instance.AddListener(667u, KAPKMHKPAOF);
	}

	public List<uint> BJKJKOANIMC(uint PAPNJOHELJJ)
	{
		List<uint> list = new List<uint>();
		OBNDPEFMLBD dataById = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(PAPNJOHELJJ);
		if (dataById == null)
		{
			LoggerHelper.Error($"simCombatResourceId:{PAPNJOHELJJ}  simCombatResourceData is null");
			return null;
		}
		if (dataById.JBHBOPPCCAK.Count != 2)
		{
			LoggerHelper.Error($"simCombatResourceId:{PAPNJOHELJJ}  simCombatResourceData.cash_group_id.Count != 2");
			return null;
		}
		uint mECCPIKNOKP = dataById.JBHBOPPCCAK[1];
		List<NGKADABBKCO> list2 = HJBGGOEBIAH(mECCPIKNOKP);
		NNIMKCEIGBM nNIMKCEIGBM = IFEPABCOBPB(PAPNJOHELJJ);
		foreach (NGKADABBKCO item in list2)
		{
			if ((long)item.HBAJGBJBAAD > (long)nNIMKCEIGBM)
			{
				continue;
			}
			foreach (KeyValuePair<uint, uint> item2 in item.EKKFPCDLFFP)
			{
				list.Add(item2.Key);
			}
		}
		return list;
	}

	public uint MPGCPNLCHJJ(IPJEBGDPLAL FHHHHHIMABG, uint PAPNJOHELJJ)
	{
		if (!CJLEBINEAKO.ContainsKey(FHHHHHIMABG))
		{
			return 0u;
		}
		CJLEBINEAKO[FHHHHHIMABG].GNFCOGGNDKE.TryGetValue(PAPNJOHELJJ, out var value);
		return value;
	}

	public static NNIMKCEIGBM CHOKIPANFBO(uint JDALNHMGLMJ, long CFPDINLKEEA)
	{
		AGGEMAPOHCO dataById = LKPKEOCIFAI.OJCNIEEJMPM.GetDataById(JDALNHMGLMJ);
		if (dataById == null)
		{
			return NNIMKCEIGBM.None;
		}
		int i;
		for (i = 0; i < dataById.CFPDINLKEEA.Length && CFPDINLKEEA >= dataById.CFPDINLKEEA[i]; i++)
		{
		}
		return (NNIMKCEIGBM)i;
	}

	public List<NGKADABBKCO> HJBGGOEBIAH(uint MECCPIKNOKP, bool BOPNBMDPCFB = true)
	{
		EEGHODCJDKI CS_0024_003C_003E8__locals2 = new EEGHODCJDKI();
		CS_0024_003C_003E8__locals2.descendingOrder = BOPNBMDPCFB;
		List<NGKADABBKCO> list = new List<NGKADABBKCO>();
		KKEDKPEFFHM dataById = LKPKEOCIFAI.BHGFFDBJFMA.GetDataById(MECCPIKNOKP);
		if (dataById == null)
		{
			return null;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			NGKADABBKCO dataById2 = LKPKEOCIFAI.KFOALMADJNO.GetDataById(item);
			list.Add(dataById2);
		}
		list.Sort((NGKADABBKCO l, NGKADABBKCO r) => (int)(CS_0024_003C_003E8__locals2.descendingOrder ? (r.OCIDOHDCKOC - l.OCIDOHDCKOC) : (l.OCIDOHDCKOC - r.OCIDOHDCKOC)));
		return list;
	}

	public uint NJHPPIIOCBE(uint PAPNJOHELJJ)
	{
		return MPGCPNLCHJJ(IPJEBGDPLAL.CashStage, PAPNJOHELJJ);
	}

	public NNIMKCEIGBM AKMCEHCCDNF(IPJEBGDPLAL FHHHHHIMABG, uint PAPNJOHELJJ)
	{
		uint pLBJLNMMDCI = MPGCPNLCHJJ(FHHHHHIMABG, PAPNJOHELJJ);
		return EFAOMHAPEKM(pLBJLNMMDCI, PAPNJOHELJJ);
	}

	public long KDMHBLFOMHC(uint PAPNJOHELJJ)
	{
		OBNDPEFMLBD dataById = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(PAPNJOHELJJ);
		if (dataById.JBHBOPPCCAK.Count == 0)
		{
			return 0L;
		}
		KHBOOABEOGJ dataById2 = LKPKEOCIFAI.OPLCJNEJGDI.GetDataById(dataById.JBHBOPPCCAK[0]);
		IDOKMKAAFBL iDOKMKAAFBL = Singleton<OGNDAJIEOHA>.Instance.NBIBKCPKFHF<IDOKMKAAFBL>();
		List<AMPKFGEEPJM> PLDNADKNAIA = new List<AMPKFGEEPJM>();
		long PLBJLNMMDCI = 0L;
		iDOKMKAAFBL?.GLKNIPMLGDK(StageSide.Player2, ref PLDNADKNAIA);
		DMKJIJPKKJL(dataById2.CEOICIIJGNG, PLDNADKNAIA, ref PLBJLNMMDCI);
		DMKJIJPKKJL(dataById2.FGJPLGAPHDM, PLDNADKNAIA, ref PLBJLNMMDCI);
		DMKJIJPKKJL(dataById2.ANFBEELJJLL, PLDNADKNAIA, ref PLBJLNMMDCI);
		DMKJIJPKKJL(dataById2.JIDIPGMLNNM, PLDNADKNAIA, ref PLBJLNMMDCI);
		DMKJIJPKKJL(dataById2.LBAMLKGMGGD, PLDNADKNAIA, ref PLBJLNMMDCI);
		return PLBJLNMMDCI;
	}

	public NNIMKCEIGBM EFAOMHAPEKM(uint PLBJLNMMDCI, uint PAPNJOHELJJ)
	{
		NNIMKCEIGBM result = NNIMKCEIGBM.None;
		OBNDPEFMLBD dataById = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(PAPNJOHELJJ);
		if (dataById == null)
		{
			LoggerHelper.Error($"simCombatResourceId:{PAPNJOHELJJ}  simCombatResourceData is null");
			return result;
		}
		if (dataById.JBHBOPPCCAK.Count != 2)
		{
			LoggerHelper.Error($"simCombatResourceId:{PAPNJOHELJJ}  simCombatResourceData.cash_group_id.Count != 2");
			return result;
		}
		uint mECCPIKNOKP = dataById.JBHBOPPCCAK[1];
		foreach (NGKADABBKCO item in HJBGGOEBIAH(mECCPIKNOKP))
		{
			if (PLBJLNMMDCI >= item.DEKOOBFMHFD)
			{
				return (NNIMKCEIGBM)item.OCIDOHDCKOC;
			}
		}
		return result;
	}

	public static NNIMKCEIGBM HFDGCIINBIM(uint NPHEJKLNCPH, long CFPDINLKEEA)
	{
		BIMHNPFDLLC dataById = LKPKEOCIFAI.CILKOPPBDIP.GetDataById(NPHEJKLNCPH, ignoreEmpty: true);
		if (dataById == null)
		{
			return NNIMKCEIGBM.None;
		}
		int i;
		for (i = 0; i < dataById.CFPDINLKEEA.Length && CFPDINLKEEA >= dataById.CFPDINLKEEA[i]; i++)
		{
		}
		return (NNIMKCEIGBM)i;
	}

	public NNIMKCEIGBM IFEPABCOBPB(uint PAPNJOHELJJ)
	{
		return EFAOMHAPEKM(IPJEBGDPLAL.CashStage, PAPNJOHELJJ);
	}

	public long IMKDMFJHMLA(uint PAPNJOHELJJ)
	{
		OBNDPEFMLBD dataById = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(PAPNJOHELJJ);
		if (dataById.JBHBOPPCCAK.Count == 0)
		{
			return 0L;
		}
		long num = long.MaxValue;
		foreach (NGKADABBKCO item in LKPKEOCIFAI.KFOALMADJNO.GetList())
		{
			if (item.BIHLIIBIOGJ == dataById.JBHBOPPCCAK[1])
			{
				num = ((item.DNFOLBANAFI < num) ? item.DNFOLBANAFI : num);
			}
		}
		return num;
	}

	public NNIMKCEIGBM EFAOMHAPEKM(uint PAPNJOHELJJ)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(PAPNJOHELJJ);
		uint pLBJLNMMDCI = GNGLOGNENCG((IPJEBGDPLAL)dataById.PAPJDGEPNMB, PAPNJOHELJJ);
		return EFAOMHAPEKM(pLBJLNMMDCI, PAPNJOHELJJ);
	}

	public long IDFIHDNEEKO(uint JFELMEJOBHJ)
	{
		KANPPIMFNGK dataById = LKPKEOCIFAI.KNKKICKJGDI.GetDataById(JFELMEJOBHJ);
		if (dataById == null)
		{
			return 0L;
		}
		uint num = dataById.LIBLKGEACBI;
		BEFANNEEEME dataById2 = LKPKEOCIFAI.ICLIMAPLMGB.GetDataById(num);
		if (dataById2 == null)
		{
			return 0L;
		}
		IDOKMKAAFBL iDOKMKAAFBL = Singleton<OGNDAJIEOHA>.Instance.NBIBKCPKFHF<IDOKMKAAFBL>();
		List<AMPKFGEEPJM> PLDNADKNAIA = new List<AMPKFGEEPJM>();
		long PLBJLNMMDCI = 0L;
		iDOKMKAAFBL?.GLKNIPMLGDK(StageSide.Player2, ref PLDNADKNAIA);
		DMKJIJPKKJL(dataById2.CEOICIIJGNG, PLDNADKNAIA, ref PLBJLNMMDCI);
		DMKJIJPKKJL(dataById2.FGJPLGAPHDM, PLDNADKNAIA, ref PLBJLNMMDCI);
		DMKJIJPKKJL(dataById2.ANFBEELJJLL, PLDNADKNAIA, ref PLBJLNMMDCI);
		DMKJIJPKKJL(dataById2.JIDIPGMLNNM, PLDNADKNAIA, ref PLBJLNMMDCI);
		DMKJIJPKKJL(dataById2.LBAMLKGMGGD, PLDNADKNAIA, ref PLBJLNMMDCI);
		return PLBJLNMMDCI;
	}

	public NGKADABBKCO KOIDHBJENPC(uint MECCPIKNOKP, uint MIGNINMBJFH)
	{
		foreach (NGKADABBKCO item in HJBGGOEBIAH(MECCPIKNOKP))
		{
			if (item.OCIDOHDCKOC == MIGNINMBJFH)
			{
				return item;
			}
		}
		return null;
	}

	public NNIMKCEIGBM EFAOMHAPEKM(IPJEBGDPLAL FHHHHHIMABG, uint PAPNJOHELJJ)
	{
		uint pLBJLNMMDCI = GNGLOGNENCG(FHHHHHIMABG, PAPNJOHELJJ);
		return EFAOMHAPEKM(pLBJLNMMDCI, PAPNJOHELJJ);
	}

	private void KAPKMHKPAOF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		StageBattle stageBattle = (StageBattle)DKMPBDOFJNA.PGLIFEADPLM;
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(stageBattle.StcStageId);
		IPJEBGDPLAL key = (IPJEBGDPLAL)dataById.PAPJDGEPNMB;
		if (CJLEBINEAKO.ContainsKey(key) && CJLEBINEAKO[key].GNFCOGGNDKE.ContainsKey(dataById.IHCHOJFOAAJ))
		{
			CJLEBINEAKO[key].GNFCOGGNDKE[dataById.IHCHOJFOAAJ] = ODBINLGPMJB[key].GNFCOGGNDKE[dataById.IHCHOJFOAAJ];
		}
	}

	public uint PCJHHKOCGDF(uint PAPNJOHELJJ)
	{
		return GNGLOGNENCG(IPJEBGDPLAL.CashStage, PAPNJOHELJJ);
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LOIEJCHPLEC>(AFKDMDMGOAJ.MsgScSimCombatResourceInfo, NFLMCBBOIFG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BKNLMMIKLJH>(AFKDMDMGOAJ.MsgScSimCombatResourceUpdate, PHKHPFHFKEO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(667u, KAPKMHKPAOF);
	}

	public NNIMKCEIGBM NMAJMNGGOBL(uint PAPNJOHELJJ)
	{
		return AKMCEHCCDNF(IPJEBGDPLAL.CashStage, PAPNJOHELJJ);
	}

	public void IHABBGFCMEM(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HOCFEJGAKBG dKMPBDOFJNA = new HOCFEJGAKBG();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public uint GNGLOGNENCG(IPJEBGDPLAL FHHHHHIMABG, uint PAPNJOHELJJ)
	{
		if (!ODBINLGPMJB.ContainsKey(FHHHHHIMABG))
		{
			return 0u;
		}
		ODBINLGPMJB[FHHHHHIMABG].GNFCOGGNDKE.TryGetValue(PAPNJOHELJJ, out var value);
		return value;
	}

	public NGKADABBKCO KOIDHBJENPC(uint MECCPIKNOKP, NNIMKCEIGBM JNIFDFEANCI)
	{
		return KOIDHBJENPC(MECCPIKNOKP, (uint)JNIFDFEANCI);
	}

	public long CBKDIOFPHAA(uint JFELMEJOBHJ)
	{
		KANPPIMFNGK dataById = LKPKEOCIFAI.KNKKICKJGDI.GetDataById(JFELMEJOBHJ);
		if (dataById == null)
		{
			return 0L;
		}
		long num = long.MaxValue;
		foreach (LMGGHNEBIOA item in LKPKEOCIFAI.CIMOCEBPKIC.GetList())
		{
			if (item.IJHFJNJANJL == dataById.NLDIEBOKMDP)
			{
				num = ((item.DNFOLBANAFI < num) ? item.DNFOLBANAFI : num);
			}
		}
		return num;
	}

	public void HIEEPMPIBJD()
	{
		ODBINLGPMJB.Clear();
		CJLEBINEAKO.Clear();
	}

	public uint IPDMCEJAPAH(uint PAPNJOHELJJ)
	{
		OBNDPEFMLBD dataById = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(PAPNJOHELJJ);
		if (dataById.JBHBOPPCCAK.Count != 2)
		{
			LoggerHelper.Error("simCombatResourceData.cash_group_id 解析错误!");
			return 0u;
		}
		uint mECCPIKNOKP = dataById.JBHBOPPCCAK[1];
		foreach (NGKADABBKCO item in HJBGGOEBIAH(mECCPIKNOKP, BOPNBMDPCFB: false))
		{
			if (item.GPFPHACMACH)
			{
				return item.OCIDOHDCKOC;
			}
		}
		return 0u;
	}

	private void DMKJIJPKKJL(string IADPPFAFLEM, List<AMPKFGEEPJM> PLDNADKNAIA, ref long PLBJLNMMDCI)
	{
		if (string.IsNullOrEmpty(IADPPFAFLEM))
		{
			return;
		}
		int num = int.Parse(IADPPFAFLEM.Split(FOLNGIKNDAM.DLOCGCPIOLD)[1]);
		string[] array = IADPPFAFLEM.Split(FOLNGIKNDAM.DLOCGCPIOLD)[0].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		foreach (string text in array)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			uint num2 = uint.Parse(text);
			foreach (AMPKFGEEPJM PLDNADKNAIum in PLDNADKNAIA)
			{
				if (PLDNADKNAIum != null && PLDNADKNAIum.MCGAGLHLLPG == num2)
				{
					PLBJLNMMDCI += num;
				}
			}
		}
	}
}
