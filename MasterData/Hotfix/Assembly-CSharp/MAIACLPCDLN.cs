using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class MAIACLPCDLN : Singleton<MAIACLPCDLN>
{
	[CompilerGenerated]
	private sealed class MHCKEBAOIBB
	{
		public Action<int> fullCallback;

		public Action callback;

		public KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF basePanelUI;

		public Action _003C_003E9__1;

		internal void MJMFGBBPIAK(int no)
		{
			fullCallback?.Invoke(no);
			if (no == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
				{
					callback?.Invoke();
					if (basePanelUI != null)
					{
						basePanelUI.DLODMMBEMDK(NGADOECMJMP: true);
					}
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
			else if (basePanelUI != null)
			{
				basePanelUI.DLODMMBEMDK(NGADOECMJMP: true);
			}
		}

		public MHCKEBAOIBB()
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

		internal void DGFGNNEHDIM()
		{
			callback?.Invoke();
			if (basePanelUI != null)
			{
				basePanelUI.DLODMMBEMDK(NGADOECMJMP: true);
			}
		}
	}

	[CompilerGenerated]
	private sealed class HCNOEDNJNDN
	{
		public Action<int> callback;

		public RepeatedField<uint> dispatchIds;

		public MAIACLPCDLN _003C_003E4__this;

		public Dictionary<uint, bool> activeExtraDic;

		internal void CJNMBBNCKOJ(int no)
		{
			DIFCEJBIKGH CS_0024_003C_003E8__locals6 = new DIFCEJBIKGH();
			CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals6.no = no;
			if (CS_0024_003C_003E8__locals6.no == -1000001)
			{
				GPOLDDKBCKE gPOLDDKBCKE = default;
				gPOLDDKBCKE.param = new PBAGCMJFFDJ(() =>
				{
					CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1.callback?.Invoke(CS_0024_003C_003E8__locals6.no);
				});
				gPOLDDKBCKE.param.NBGJBKAKGMN = new List<CPCHHGOFGPK.DFADGOHHMJC>();
				gPOLDDKBCKE.baseRewardDic = new Dictionary<uint, uint>();
				gPOLDDKBCKE.extraRewardDic = new Dictionary<uint, uint>();
				foreach (uint item in dispatchIds)
				{
					if (_003C_003E4__this.NPNGCECFLAG.TryGetValue(item, out var value))
					{
						JHCFGJPMEPJ jLLCLAIJBLO = new JHCFGJPMEPJ(value.ODOGJLIGNNF);
						MapField<uint, uint> nFHLFNJAIIO = Singleton<MAIACLPCDLN>.Instance.AEEJHNPJICI.BPGLKMJMMJL;
						CLKDIGIGHJD(JECAOIAKGOH.FDPCJHBIHGL(jLLCLAIJBLO, nFHLFNJAIIO), false, ref gPOLDDKBCKE);
						if (activeExtraDic.ContainsKey(item) && activeExtraDic.get_Item(item))
						{
							JHCFGJPMEPJ jLLCLAIJBLO2 = new JHCFGJPMEPJ(value.GICJJDPCHNE);
							MapField<uint, uint> nFHLFNJAIIO2 = Singleton<MAIACLPCDLN>.Instance.AEEJHNPJICI.KOGMLIGIJCJ;
							CLKDIGIGHJD(JECAOIAKGOH.FDPCJHBIHGL(jLLCLAIJBLO2, nFHLFNJAIIO2), true, ref gPOLDDKBCKE);
						}
					}
				}
				OPFGJADEEBC(gPOLDDKBCKE.baseRewardDic, false, ref gPOLDDKBCKE);
				OPFGJADEEBC(gPOLDDKBCKE.extraRewardDic, true, ref gPOLDDKBCKE);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(gPOLDDKBCKE.param);
			}
			else
			{
				callback?.Invoke(CS_0024_003C_003E8__locals6.no);
			}
		}

		public HCNOEDNJNDN()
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
	private sealed class DIFCEJBIKGH
	{
		public int no;

		public HCNOEDNJNDN CS_0024_003C_003E8__locals1;

		public DIFCEJBIKGH()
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

		internal void BLPAIGJEPBE()
		{
			CS_0024_003C_003E8__locals1.callback?.Invoke(no);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct GPOLDDKBCKE
	{
		public Dictionary<uint, uint> extraRewardDic;

		public Dictionary<uint, uint> baseRewardDic;

		public PBAGCMJFFDJ param;
	}

	private DGILLMKHKMP PPCHKIGFJPH;

	private int JAHCGBACFMN;

	private RepeatedField<uint> IEILBNJHDDF;

	private List<GJGNLALBAMG> IDGNKEFBHIK;

	private Dictionary<uint, GJGNLALBAMG> NPNGCECFLAG;

	[CompilerGenerated]
	private bool DGBKBGDCDFF__BackingField = true;

	private long BPGHLHCCBHK;

	private string AGHDFCONKPN;

	private float LJJBDCDELFK;

	private KIFDANJGOBA KLPNMAGKDKL;

	private KIFDANJGOBA BJKDFHGDEMO;

	private KIFDANJGOBA LHNCFPNAPBK;

	private int CJPLLJJJKKK;

	private KeyValuePair<uint, EPOHKGEKGON> BNIECJHLHGI = new KeyValuePair<uint, EPOHKGEKGON>(0u, null);

	private int JIJDLBMEELI;

	public DGILLMKHKMP JFGFLKDIIEG => PPCHKIGFJPH;

	public uint ICIEBHFAEHN => PPCHKIGFJPH?.CBLHHMLLKCE ?? 0;

	public int ANAJPKPGNII => JAHCGBACFMN;

	public RepeatedField<uint> PANCNLGENJB => IEILBNJHDDF;

	public List<GJGNLALBAMG> IMFAPABLKJA
	{
		get
		{
			if (IDGNKEFBHIK == null)
			{
				IDGNKEFBHIK = new List<GJGNLALBAMG>();
				NPNGCECFLAG = new Dictionary<uint, GJGNLALBAMG>();
				for (int i = 0; i < 10; i++)
				{
					int num = 1000 + i + 1;
					GJGNLALBAMG gJGNLALBAMG = new GJGNLALBAMG((uint)num, i);
					IDGNKEFBHIK.Add(gJGNLALBAMG);
					NPNGCECFLAG.Add((uint)num, gJGNLALBAMG);
				}
			}
			return IDGNKEFBHIK;
		}
	}

	public bool JIAIGKNMLJO
	{
		[CompilerGenerated]
		get
		{
			return DGBKBGDCDFF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DGBKBGDCDFF__BackingField = value;
		}
	}

	public long EMPJOMGHPDH
	{
		get
		{
			if (JIAIGKNMLJO)
			{
				BPGHLHCCBHK = 0L;
				List<EOICOPLMKAL> list = Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK();
				for (int i = 0; i < list.Count; i++)
				{
					long num = list.get_Item(i).PIGLACPFJPI;
					BPGHLHCCBHK += num;
				}
				JIAIGKNMLJO = false;
			}
			return BPGHLHCCBHK;
		}
	}

	public string CIIELBKFMHE => AGHDFCONKPN;

	public float NLHNOMGDCDH => LJJBDCDELFK;

	public KIFDANJGOBA OAJIPHMHFKA
	{
		get
		{
			if (KLPNMAGKDKL == null)
			{
				long count = LKPKEOCIFAI.MLHEFHLGCJD.Count;
				KLPNMAGKDKL = LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(count);
			}
			return KLPNMAGKDKL;
		}
	}

	public bool IDGJGFOCDPD
	{
		get
		{
			if (JFGFLKDIIEG != null)
			{
				return JFGFLKDIIEG.CBLHHMLLKCE == OAJIPHMHFKA.JJDBINEHHEK;
			}
			return false;
		}
	}

	public KIFDANJGOBA AEEJHNPJICI => BJKDFHGDEMO;

	public KIFDANJGOBA JGIEOIGBKGA => LHNCFPNAPBK;

	public bool AIFENDEHCOM
	{
		get
		{
			if (LHNCFPNAPBK != null && !IDGJGFOCDPD)
			{
				return EMPJOMGHPDH >= LHNCFPNAPBK.GOLBJICPKEE;
			}
			return false;
		}
	}

	public int EAJLPFPLAOP => CJPLLJJJKKK;

	public KeyValuePair<uint, EPOHKGEKGON> MMMLBKGCNDO
	{
		get
		{
			if (BNIECJHLHGI.Key != 0)
			{
				return BNIECJHLHGI;
			}
			LPLLCBCGLLB();
			return BNIECJHLHGI;
		}
	}

	public float JEBBAEPALAM
	{
		get
		{
			int a = (int)Singleton<MAIACLPCDLN>.Instance.INEHBDGDOEG();
			int num = (int)Singleton<MAIACLPCDLN>.Instance.AFPKAGHEDDP();
			a = Mathf.Min(a, num);
			float result = -1f;
			if (a > 0)
			{
				result = 1f * (float)a / (float)num;
			}
			return result;
		}
	}

	public float ICOPOABFOBM
	{
		get
		{
			float result = -1f;
			long num = Singleton<MAIACLPCDLN>.Instance.MMMLBKGCNDO.Key;
			if (num != 0L)
			{
				JJMJDLIJMJC dataById = LKPKEOCIFAI.MIAEMMHHKIA.GetDataById(num, ignoreEmpty: true);
				if (dataById != null)
				{
					uint num2 = Singleton<MAIACLPCDLN>.Instance.HNFCGNMKFNL(dataById, Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE);
					long num3 = Singleton<MAIACLPCDLN>.Instance.CBOIJKANBII();
					num3 = (long)Mathf.Min(num3, num2);
					result = 1f * (float)num3 / (float)num2;
				}
			}
			return result;
		}
	}

	public uint EDNKFJONEOC(JJMJDLIJMJC DMLAAAJAFLL, uint JJDBINEHHEK)
	{
		if (DMLAAAJAFLL.GFAMPENMKMP.ContainsKey(JJDBINEHHEK))
		{
			return DMLAAAJAFLL.GFAMPENMKMP[JJDBINEHHEK];
		}
		return 0u;
	}

	private void JMBPNJKICPO(NJJABOCNMEC BPNAMLNEDMJ)
	{
		if (PPCHKIGFJPH != null)
		{
			if ((ulong)BPNAMLNEDMJ.HFECNFHCGGM == 101)
			{
				PPCHKIGFJPH.MNLPMGLNLEE = BPNAMLNEDMJ.BBIPLPPPFFN;
			}
			else
			{
				PPCHKIGFJPH.PEFGJMCKAIL.Clear();
				PPCHKIGFJPH.PEFGJMCKAIL[BPNAMLNEDMJ.HFECNFHCGGM] = BPNAMLNEDMJ.BBIPLPPPFFN;
			}
			LPLLCBCGLLB();
			Singleton<MessageSystemEx>.Instance.SendMessage(HNINAMFNFNN.ItemProductUpdate, BPNAMLNEDMJ.HFECNFHCGGM, null);
		}
	}

	public void INMLGGINBJJ(uint KOKKEMABOMA, uint ODCLEJNOGJF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AKGECCFPOAP aKGECCFPOAP = new AKGECCFPOAP();
		aKGECCFPOAP.HFECNFHCGGM = KOKKEMABOMA;
		aKGECCFPOAP.LOIEMIPEFPI = ODCLEJNOGJF;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aKGECCFPOAP, JJKNCOLEFOO);
	}

	public void HIEEPMPIBJD()
	{
		IEILBNJHDDF = null;
		JAHCGBACFMN = 0;
		JIJDLBMEELI = 0;
		PPCHKIGFJPH = null;
		JIAIGKNMLJO = true;
		KLPNMAGKDKL = null;
		BNIECJHLHGI = default;
		IDGNKEFBHIK = null;
		NPNGCECFLAG = null;
	}

	private void PELCEHFENFO(HFINNJMFDEO BPNAMLNEDMJ)
	{
		LPLLCBCGLLB();
	}

	public long INEHBDGDOEG()
	{
		if (JFGFLKDIIEG == null || JFGFLKDIIEG.MNLPMGLNLEE == null)
		{
			return 0L;
		}
		if (JFGFLKDIIEG.MNLPMGLNLEE.DCFDAJIJFHB == 0L && JFGFLKDIIEG.MNLPMGLNLEE.IAOOMKHPKAL == 0L)
		{
			return 0L;
		}
		long num = JFGFLKDIIEG.MNLPMGLNLEE.IAOOMKHPKAL;
		if (JFGFLKDIIEG.MNLPMGLNLEE.IAOOMKHPKAL == 0L)
		{
			num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		}
		long num2 = JFGFLKDIIEG.MNLPMGLNLEE.DCFDAJIJFHB + (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - num);
		int num3 = HOMJKCMHFCE.OMFPOKKFHHO(101L).FJOHFBDLKDH[0];
		KIFDANJGOBA dataById = LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(JFGFLKDIIEG.CBLHHMLLKCE);
		long num4 = (long)((double)num3 / dataById.MCPDEKIHDHG);
		return (long)((double)num2 / (double)num4);
	}

	private void GBHLOBGMBGE(MCADICBPENP BPNAMLNEDMJ)
	{
		PPCHKIGFJPH.CBLHHMLLKCE = BPNAMLNEDMJ.FAPKFNKKECK;
		BFGDLCJNHGK();
		Singleton<JPNCPBHPNLA>.Instance.LCJFACMOJJA();
	}

	public void AMLIBJBLKPP(uint KOKKEMABOMA, uint INBEPFFJIJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IBMMHLNHBOD iBMMHLNHBOD = new IBMMHLNHBOD();
		iBMMHLNHBOD.HFECNFHCGGM = KOKKEMABOMA;
		iBMMHLNHBOD.DLNMMODBIIJ = INBEPFFJIJG;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iBMMHLNHBOD, JJKNCOLEFOO);
	}

	private bool PKPCFPLEHMB()
	{
		if (JGIEOIGBKGA == null)
		{
			return false;
		}
		bool flag = IDGJGFOCDPD;
		bool flag2 = AIFENDEHCOM;
		KIFDANJGOBA kIFDANJGOBA = JGIEOIGBKGA;
		uint iHCHOJFOAAJ = kIFDANJGOBA.OPALIHJECHF.OMLJOLDNBOE[0];
		int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L);
		uint num2 = kIFDANJGOBA.OPALIHJECHF.DNKINNAGKKE[0];
		bool flag3 = num >= num2;
		return !flag & flag2 & flag3;
	}

	private void CAHGEILOBPP(DEABIALMCGK BPNAMLNEDMJ)
	{
		IEILBNJHDDF?.Clear();
		JAHCGBACFMN = 0;
		Singleton<MessageSystemEx>.Instance.SendMessage(HNINAMFNFNN.ControlRoomWeekRefresh, null, null);
	}

	private void FPOGOHPHNOL(LFLIALAJGGA BPNAMLNEDMJ)
	{
		foreach (uint item in PPCHKIGFJPH.FOKGIECGNFO[BPNAMLNEDMJ.DEBEPIIDFEC].MBKDIPHKEFF)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item);
			if (eOICOPLMKAL != null)
			{
				eOICOPLMKAL.LCDIABMMHJG = false;
			}
		}
		if (PPCHKIGFJPH.FOKGIECGNFO.ContainsKey(BPNAMLNEDMJ.DEBEPIIDFEC))
		{
			PPCHKIGFJPH.FOKGIECGNFO.Remove(BPNAMLNEDMJ.DEBEPIIDFEC);
		}
		if (NPNGCECFLAG.TryGetValue(BPNAMLNEDMJ.DEBEPIIDFEC, out var value))
		{
			value.PEFPIKNIMCM();
		}
	}

	public bool CIKHDIJDHHD()
	{
		bool flag = Math.Abs(JEBBAEPALAM - 1f) < 1E-07f;
		bool flag2 = Math.Abs(ICOPOABFOBM - 1f) < 1E-07f;
		return flag | flag2;
	}

	private void DDNNPMKHECB(PIGDPDGLCDK BPNAMLNEDMJ)
	{
		PPCHKIGFJPH = BPNAMLNEDMJ.JFGFLKDIIEG;
		IEILBNJHDDF = PPCHKIGFJPH.PANCNLGENJB;
		JAHCGBACFMN = (int)PPCHKIGFJPH.ANAJPKPGNII;
		JIJDLBMEELI = Singleton<EEDEOLNDCFF>.Instance.HGFLMPLBCBD(101u);
		BFGDLCJNHGK();
		Singleton<JPNCPBHPNLA>.Instance.LCJFACMOJJA();
	}

	public void FGIKFLLDIAI(RepeatedField<uint> JMPAMAHIFAE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MILICCGABFH mILICCGABFH = new MILICCGABFH();
		mILICCGABFH.FNBBNBMIJLN.AddRange(JMPAMAHIFAE);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mILICCGABFH, JJKNCOLEFOO);
	}

	public void NICGFJOOBCL(uint EHGAKOMPMMI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CCMKEKFKBMN cCMKEKFKBMN = new CCMKEKFKBMN();
		cCMKEKFKBMN.DEBEPIIDFEC = EHGAKOMPMMI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cCMKEKFKBMN, JJKNCOLEFOO);
	}

	private void KBAIIDDNDCN(HILHGBCHMKI BPNAMLNEDMJ)
	{
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PIGDPDGLCDK>(AFKDMDMGOAJ.MsgScControlRoomInfo, DDNNPMKHECB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MCADICBPENP>(AFKDMDMGOAJ.MsgScControlRoomUpgrade, GBHLOBGMBGE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HILHGBCHMKI>(AFKDMDMGOAJ.MsgScControlRoomWithdrawStamina, KBAIIDDNDCN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BAFHMAOCNHI>(AFKDMDMGOAJ.MsgScControlRoomSetGainItem, LJKJMCBMIMB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HFINNJMFDEO>(AFKDMDMGOAJ.MsgScControlRoomWithdrawGainItem, PELCEHFENFO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PPIHOEIHMNB>(AFKDMDMGOAJ.MsgScControlRoomRecycle, MCHFICNGKGC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JHAAFFGABLL>(AFKDMDMGOAJ.MsgScControlRoomDispatch, CNGDBOBHLGO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LFLIALAJGGA>(AFKDMDMGOAJ.MsgScControlRoomAbortDispatch, FPOGOHPHNOL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OFEHPCLIOJD>(AFKDMDMGOAJ.MsgScControlRoomDispatchReward, LKIEFHNFIDM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FHBEIGOBLOF>(AFKDMDMGOAJ.MsgScControlRoomDispatchSettle, HMIMAGPFFBN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NJJABOCNMEC>(AFKDMDMGOAJ.MsgScControlRoomItemProductUpdate, JMBPNJKICPO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DEABIALMCGK>(AFKDMDMGOAJ.MsgScControlRoomWeekRefresh, CAHGEILOBPP);
		MODICEEOPPK();
	}

	private bool KHHOIPLCDNG()
	{
		foreach (GJGNLALBAMG item in IMFAPABLKJA)
		{
			if (item.ANCLLGMIGPE)
			{
				return true;
			}
		}
		return false;
	}

	public void EGGHFCGLLBO(uint INBEPFFJIJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ECPLDOOFBMI eCPLDOOFBMI = new ECPLDOOFBMI();
		eCPLDOOFBMI.DLNMMODBIIJ = INBEPFFJIJG;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eCPLDOOFBMI, JJKNCOLEFOO);
	}

	private void LJKJMCBMIMB(BAFHMAOCNHI BPNAMLNEDMJ)
	{
		PPCHKIGFJPH.PEFGJMCKAIL.Clear();
		PPCHKIGFJPH.PEFGJMCKAIL.Add(BPNAMLNEDMJ.PEFGJMCKAIL);
		LPLLCBCGLLB();
	}

	private void MCHFICNGKGC(PPIHOEIHMNB BPNAMLNEDMJ)
	{
	}

	private void HMIMAGPFFBN(FHBEIGOBLOF BPNAMLNEDMJ)
	{
		foreach (uint item in BPNAMLNEDMJ.PHBEBDAEMBC)
		{
			foreach (uint item2 in PPCHKIGFJPH.FOKGIECGNFO[item].MBKDIPHKEFF)
			{
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item2);
				if (eOICOPLMKAL != null)
				{
					eOICOPLMKAL.LCDIABMMHJG = false;
				}
			}
			PPCHKIGFJPH.FOKGIECGNFO.Remove(item);
			if (NPNGCECFLAG.TryGetValue(item, out var value))
			{
				value.PEFPIKNIMCM();
			}
			JAHCGBACFMN++;
		}
	}

	public void JHFGPIKHCJD(uint EHGAKOMPMMI, List<uint> EGEPAPIPAOE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OBOLCGAAOOE oBOLCGAAOOE = new OBOLCGAAOOE();
		oBOLCGAAOOE.DEBEPIIDFEC = EHGAKOMPMMI;
		oBOLCGAAOOE.MBKDIPHKEFF.AddRange(EGEPAPIPAOE);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oBOLCGAAOOE, JJKNCOLEFOO);
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(9007u, PKEOFDKMMBD);
		Singleton<MessageSystemEx>.Instance.AddListener(9009u, PKEOFDKMMBD);
	}

	public void NPCNLJLACPI(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(40000) == 1)
		{
			NGINDAHHBDP dKMPBDOFJNA = new NGINDAHHBDP();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
	}

	public GJGNLALBAMG CGMAHPNAMGK(GJGNLALBAMG DMFFGKIPBGF, bool GNNMPHMIFFF)
	{
		int num = IDGNKEFBHIK.IndexOf(DMFFGKIPBGF);
		if (num == -1)
		{
			return null;
		}
		if (GNNMPHMIFFF)
		{
			if (num + 1 < CJPLLJJJKKK)
			{
				return IDGNKEFBHIK.get_Item(num + 1);
			}
			return IDGNKEFBHIK.get_Item(0);
		}
		if (num - 1 >= 0)
		{
			return IDGNKEFBHIK.get_Item(num - 1);
		}
		return IDGNKEFBHIK.get_Item(CJPLLJJJKKK - 1);
	}

	public uint AFPKAGHEDDP()
	{
		if (JFGFLKDIIEG == null)
		{
			return 0u;
		}
		return LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(JFGFLKDIIEG.CBLHHMLLKCE).BJBKKCKJEGE;
	}

	public void NPBBFPNOBBO(uint CCFNJIAIHMB)
	{
		JFGFLKDIIEG.JHGDFCHIEFM += CCFNJIAIHMB;
	}

	public uint HNFCGNMKFNL(JJMJDLIJMJC DMLAAAJAFLL, uint JJDBINEHHEK)
	{
		if (DMLAAAJAFLL.KFEMBPGMFIB.ContainsKey(JJDBINEHHEK))
		{
			return DMLAAAJAFLL.KFEMBPGMFIB[JJDBINEHHEK];
		}
		return 0u;
	}

	public void LCICALMBHPA(RepeatedField<uint> DDFOPMKJEHG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CNDGKFLEIGA cNDGKFLEIGA = new CNDGKFLEIGA();
		cNDGKFLEIGA.PHBEBDAEMBC.AddRange(DDFOPMKJEHG);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cNDGKFLEIGA, JJKNCOLEFOO);
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(9007u, PKEOFDKMMBD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(9009u, PKEOFDKMMBD);
	}

	[CompilerGenerated]
	internal static void CLKDIGIGHJD(JHCFGJPMEPJ PCEPLLLAMKD, bool IBKGIMEHCIL, ref GPOLDDKBCKE P_2)
	{
		if (PCEPLLLAMKD == null || PCEPLLLAMKD.OMLJOLDNBOE.Count == 0)
		{
			return;
		}
		for (int i = 0; i < PCEPLLLAMKD.OMLJOLDNBOE.Count; i++)
		{
			uint key = PCEPLLLAMKD.OMLJOLDNBOE[i];
			uint num = PCEPLLLAMKD.DNKINNAGKKE[i];
			Dictionary<uint, uint> dictionary = ((!IBKGIMEHCIL) ? P_2.baseRewardDic : P_2.extraRewardDic);
			if (dictionary.ContainsKey(key))
			{
				dictionary.get_Item(key) += num;
			}
			else
			{
				dictionary.Add(key, num);
			}
		}
	}

	public void EBADHDAPONG(uint KOKKEMABOMA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OPDJEKDHGMN oPDJEKDHGMN = new OPDJEKDHGMN();
		oPDJEKDHGMN.HFECNFHCGGM = KOKKEMABOMA;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oPDJEKDHGMN, JJKNCOLEFOO);
	}

	private bool DGPMDHIGNPK()
	{
		foreach (EOICOPLMKAL item in Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK())
		{
			foreach (KeyValuePair<uint, EOICOPLMKAL.KEMLMCIDHHN.BNFBENOEGHM> item2 in item.ELDEJPJCNJA.PBIIDPDPKDC)
			{
				if (item2.Value.BMPNJPBGDOI == EOICOPLMKAL.KEMLMCIDHHN.KCBJJCNFAHO.Completed)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void LPLLCBCGLLB()
	{
		BNIECJHLHGI = new KeyValuePair<uint, EPOHKGEKGON>(0u, null);
		if (JFGFLKDIIEG == null)
		{
			return;
		}
		LKPKEOCIFAI.MIAEMMHHKIA.ForcePreLoadAll();
		MapField<uint, EPOHKGEKGON> mapField = JFGFLKDIIEG.PEFGJMCKAIL;
		if (mapField == null || mapField.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, EPOHKGEKGON> item in mapField)
		{
			if (item.Value.IAOOMKHPKAL > 0)
			{
				BNIECJHLHGI = item;
				break;
			}
		}
	}

	public void BFGDLCJNHGK()
	{
		BJKDFHGDEMO = LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(JFGFLKDIIEG.CBLHHMLLKCE);
		if (BJKDFHGDEMO != null)
		{
			Singleton<JPNCPBHPNLA>.Instance.AFGIKBJPKNF(JFGFLKDIIEG.CBLHHMLLKCE);
		}
		if (IDGJGFOCDPD)
		{
			LHNCFPNAPBK = BJKDFHGDEMO;
		}
		else
		{
			LHNCFPNAPBK = LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(JFGFLKDIIEG.CBLHHMLLKCE + 1);
		}
		AGHDFCONKPN = HOMJKCMHFCE.OEFJKLGKDEC(400005, EMPJOMGHPDH, LHNCFPNAPBK.GOLBJICPKEE);
		LJJBDCDELFK = 1f * (float)EMPJOMGHPDH / (float)LHNCFPNAPBK.GOLBJICPKEE;
		foreach (KeyValuePair<uint, JPMPMFICJBO> item in PPCHKIGFJPH.FOKGIECGNFO)
		{
			foreach (uint item2 in item.Value.MBKDIPHKEFF)
			{
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item2);
				if (eOICOPLMKAL != null)
				{
					eOICOPLMKAL.LCDIABMMHJG = true;
				}
			}
		}
		CJPLLJJJKKK = 0;
		using List<GJGNLALBAMG>.Enumerator enumerator3 = IMFAPABLKJA.GetEnumerator();
		while (enumerator3.MoveNext() && enumerator3.Current.CHMEIGMIDOF.DOOMPPCCIDO <= JFGFLKDIIEG.CBLHHMLLKCE)
		{
			CJPLLJJJKKK++;
		}
	}

	public long CBOIJKANBII()
	{
		if (JFGFLKDIIEG == null || JFGFLKDIIEG.PEFGJMCKAIL == null || JFGFLKDIIEG.PEFGJMCKAIL.Count == 0)
		{
			return 0L;
		}
		EPOHKGEKGON value = MMMLBKGCNDO.Value;
		uint key = MMMLBKGCNDO.Key;
		if (key == 0)
		{
			return 0L;
		}
		long num = value.DCFDAJIJFHB + (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - value.IAOOMKHPKAL);
		JJMJDLIJMJC dataById = LKPKEOCIFAI.MIAEMMHHKIA.GetDataById(key);
		double num2 = (float)Singleton<MAIACLPCDLN>.Instance.EDNKFJONEOC(dataById, JFGFLKDIIEG.CBLHHMLLKCE) / 86400f;
		long num3 = (long)((double)num * num2);
		return (long)Mathf.Max(0f, num3);
	}

	private bool ENCLGPCIHCE()
	{
		long count = LKPKEOCIFAI.OFJCGHAMNCD.Count;
		for (int i = 0; i < count; i++)
		{
			MEGDEMDPCHF dataByIndex = LKPKEOCIFAI.OFJCGHAMNCD.GetDataByIndex(i);
			if (PANCNLGENJB != null && !PANCNLGENJB.Contains(dataByIndex.IHCHOJFOAAJ) && ANAJPKPGNII >= dataByIndex.KHBEHFPCPBH)
			{
				return true;
			}
		}
		return false;
	}

	public void HOEPCLKPICE(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(40000) == 1 && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ControlRoom))
		{
			MPMLMLBEHJJ dKMPBDOFJNA = new MPMLMLBEHJJ();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
	}

	public bool GGLIODGANBO()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ControlRoom))
		{
			return false;
		}
		bool flag = KHHOIPLCDNG();
		bool flag2 = ENCLGPCIHCE();
		bool flag3 = DGPMDHIGNPK();
		bool flag4 = CIKHDIJDHHD();
		bool flag5 = PKPCFPLEHMB();
		return flag | flag2 | flag3 | flag4 | flag5;
	}

	private void PKEOFDKMMBD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ControlRoom))
		{
			return;
		}
		int num = BNGMAKOMKFF.NJCMLCPDGMK(101u);
		int num2 = Singleton<EEDEOLNDCFF>.Instance.HGFLMPLBCBD(101u);
		if (JIJDLBMEELI == 0 && num2 != 0)
		{
			JIJDLBMEELI = num2;
		}
		else
		{
			if (JIJDLBMEELI == num2)
			{
				return;
			}
			bool num3 = JIJDLBMEELI < num && num2 >= num;
			bool flag = JIJDLBMEELI > num2 && JIJDLBMEELI >= num && num2 < num;
			if (num3 | flag)
			{
				Singleton<MAIACLPCDLN>.Instance.HOEPCLKPICE((int no) =>
				{
					if (no == -1000001)
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(HNINAMFNFNN.ItemProductUpdate, null, null);
					}
				});
			}
			JIJDLBMEELI = num2;
		}
	}

	[CompilerGenerated]
	internal static void OPFGJADEEBC(Dictionary<uint, uint> PEOMNEAKOMJ, bool IBKGIMEHCIL, ref GPOLDDKBCKE P_2)
	{
		foreach (KeyValuePair<uint, uint> item in PEOMNEAKOMJ)
		{
			CPCHHGOFGPK.DFADGOHHMJC dFADGOHHMJC = new CPCHHGOFGPK.DFADGOHHMJC();
			dFADGOHHMJC.FFHELMIJJNE = new PGCEMCDNEJI();
			dFADGOHHMJC.FFHELMIJJNE.HFECNFHCGGM = item.Key;
			dFADGOHHMJC.FFHELMIJJNE.MBDABOECGJH = item.Value;
			dFADGOHHMJC.CLKKKGMFCLD = IBKGIMEHCIL;
			dFADGOHHMJC.FFHELMIJJNE.LIEJIFELFGJ = IBKGIMEHCIL;
			P_2.param.NBGJBKAKGMN.Add(dFADGOHHMJC);
		}
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PIGDPDGLCDK>(AFKDMDMGOAJ.MsgScControlRoomInfo, DDNNPMKHECB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MCADICBPENP>(AFKDMDMGOAJ.MsgScControlRoomUpgrade, GBHLOBGMBGE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HILHGBCHMKI>(AFKDMDMGOAJ.MsgScControlRoomWithdrawStamina, KBAIIDDNDCN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BAFHMAOCNHI>(AFKDMDMGOAJ.MsgScControlRoomSetGainItem, LJKJMCBMIMB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HFINNJMFDEO>(AFKDMDMGOAJ.MsgScControlRoomWithdrawGainItem, PELCEHFENFO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PPIHOEIHMNB>(AFKDMDMGOAJ.MsgScControlRoomRecycle, MCHFICNGKGC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JHAAFFGABLL>(AFKDMDMGOAJ.MsgScControlRoomDispatch, CNGDBOBHLGO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LFLIALAJGGA>(AFKDMDMGOAJ.MsgScControlRoomAbortDispatch, FPOGOHPHNOL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OFEHPCLIOJD>(AFKDMDMGOAJ.MsgScControlRoomDispatchReward, LKIEFHNFIDM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FHBEIGOBLOF>(AFKDMDMGOAJ.MsgScControlRoomDispatchSettle, HMIMAGPFFBN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NJJABOCNMEC>(AFKDMDMGOAJ.MsgScControlRoomItemProductUpdate, JMBPNJKICPO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DEABIALMCGK>(AFKDMDMGOAJ.MsgScControlRoomWeekRefresh, CAHGEILOBPP);
		BKLNOBHICGJ();
	}

	private void LKIEFHNFIDM(OFEHPCLIOJD BPNAMLNEDMJ)
	{
		IEILBNJHDDF.AddRange(BPNAMLNEDMJ.FNBBNBMIJLN);
	}

	public void GEDGNAKLDOL(RepeatedField<uint> LEICHLAOFJN, Action<int> JJKNCOLEFOO)
	{
		HCNOEDNJNDN CS_0024_003C_003E8__locals17 = new HCNOEDNJNDN();
		CS_0024_003C_003E8__locals17.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals17.dispatchIds = LEICHLAOFJN;
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.activeExtraDic = new Dictionary<uint, bool>();
		foreach (uint item in CS_0024_003C_003E8__locals17.dispatchIds)
		{
			if (NPNGCECFLAG.TryGetValue(item, out var value))
			{
				CS_0024_003C_003E8__locals17.activeExtraDic.Add(item, value.EPBBPHEJEBL);
			}
		}
		LCICALMBHPA(CS_0024_003C_003E8__locals17.dispatchIds, (int no) =>
		{
			DIFCEJBIKGH CS_0024_003C_003E8__locals20 = new DIFCEJBIKGH();
			CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals17;
			CS_0024_003C_003E8__locals20.no = no;
			if (CS_0024_003C_003E8__locals20.no == -1000001)
			{
				GPOLDDKBCKE gPOLDDKBCKE = default;
				gPOLDDKBCKE.param = new PBAGCMJFFDJ(() =>
				{
					CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.callback?.Invoke(CS_0024_003C_003E8__locals20.no);
				});
				gPOLDDKBCKE.param.NBGJBKAKGMN = new List<CPCHHGOFGPK.DFADGOHHMJC>();
				gPOLDDKBCKE.baseRewardDic = new Dictionary<uint, uint>();
				gPOLDDKBCKE.extraRewardDic = new Dictionary<uint, uint>();
				foreach (uint item2 in CS_0024_003C_003E8__locals17.dispatchIds)
				{
					if (CS_0024_003C_003E8__locals17._003C_003E4__this.NPNGCECFLAG.TryGetValue(item2, out var value2))
					{
						JHCFGJPMEPJ jLLCLAIJBLO = new JHCFGJPMEPJ(value2.ODOGJLIGNNF);
						MapField<uint, uint> nFHLFNJAIIO = Singleton<MAIACLPCDLN>.Instance.AEEJHNPJICI.BPGLKMJMMJL;
						CLKDIGIGHJD(JECAOIAKGOH.FDPCJHBIHGL(jLLCLAIJBLO, nFHLFNJAIIO), false, ref gPOLDDKBCKE);
						if (CS_0024_003C_003E8__locals17.activeExtraDic.ContainsKey(item2) && CS_0024_003C_003E8__locals17.activeExtraDic.get_Item(item2))
						{
							JHCFGJPMEPJ jLLCLAIJBLO2 = new JHCFGJPMEPJ(value2.GICJJDPCHNE);
							MapField<uint, uint> nFHLFNJAIIO2 = Singleton<MAIACLPCDLN>.Instance.AEEJHNPJICI.KOGMLIGIJCJ;
							CLKDIGIGHJD(JECAOIAKGOH.FDPCJHBIHGL(jLLCLAIJBLO2, nFHLFNJAIIO2), true, ref gPOLDDKBCKE);
						}
					}
				}
				OPFGJADEEBC(gPOLDDKBCKE.baseRewardDic, false, ref gPOLDDKBCKE);
				OPFGJADEEBC(gPOLDDKBCKE.extraRewardDic, true, ref gPOLDDKBCKE);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(gPOLDDKBCKE.param);
			}
			else
			{
				CS_0024_003C_003E8__locals17.callback?.Invoke(CS_0024_003C_003E8__locals20.no);
			}
		});
	}

	public void GFIEPNANIBC(Action JJKNCOLEFOO, Action<int> CDCOIOEAAAI = null)
	{
		MHCKEBAOIBB CS_0024_003C_003E8__locals11 = new MHCKEBAOIBB();
		CS_0024_003C_003E8__locals11.fullCallback = CDCOIOEAAAI;
		CS_0024_003C_003E8__locals11.callback = JJKNCOLEFOO;
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		long count = LKPKEOCIFAI.OFJCGHAMNCD.Count;
		for (int i = 0; i < count; i++)
		{
			MEGDEMDPCHF dataByIndex = LKPKEOCIFAI.OFJCGHAMNCD.GetDataByIndex(i);
			if (!PANCNLGENJB.Contains(dataByIndex.IHCHOJFOAAJ) && ANAJPKPGNII >= dataByIndex.KHBEHFPCPBH)
			{
				repeatedField.Add(dataByIndex.IHCHOJFOAAJ);
			}
		}
		CS_0024_003C_003E8__locals11.basePanelUI = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
		if (CS_0024_003C_003E8__locals11.basePanelUI != null)
		{
			CS_0024_003C_003E8__locals11.basePanelUI.DLODMMBEMDK(NGADOECMJMP: false);
		}
		FGIKFLLDIAI(repeatedField, (int no) =>
		{
			CS_0024_003C_003E8__locals11.fullCallback?.Invoke(no);
			if (no == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
				{
					CS_0024_003C_003E8__locals11.callback?.Invoke();
					if (CS_0024_003C_003E8__locals11.basePanelUI != null)
					{
						CS_0024_003C_003E8__locals11.basePanelUI.DLODMMBEMDK(NGADOECMJMP: true);
					}
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
			else if (CS_0024_003C_003E8__locals11.basePanelUI != null)
			{
				CS_0024_003C_003E8__locals11.basePanelUI.DLODMMBEMDK(NGADOECMJMP: true);
			}
		});
	}

	private void CNGDBOBHLGO(JHAAFFGABLL BPNAMLNEDMJ)
	{
		foreach (uint item in BPNAMLNEDMJ.KPOBJBNKLJP.MBKDIPHKEFF)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item);
			if (eOICOPLMKAL != null)
			{
				eOICOPLMKAL.LCDIABMMHJG = true;
			}
		}
		if (PPCHKIGFJPH.FOKGIECGNFO.ContainsKey(BPNAMLNEDMJ.BOKMJLBFECG))
		{
			LoggerHelper.Error($"mylog:已经派遣{BPNAMLNEDMJ.BOKMJLBFECG}");
			return;
		}
		PPCHKIGFJPH.FOKGIECGNFO.Add(BPNAMLNEDMJ.BOKMJLBFECG, BPNAMLNEDMJ.KPOBJBNKLJP);
		if (NPNGCECFLAG.TryGetValue(BPNAMLNEDMJ.BOKMJLBFECG, out var value))
		{
			value.PEFPIKNIMCM();
		}
	}
}
