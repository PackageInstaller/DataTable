using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LitJson;
using Lobby.World;
using LogEngine;

public class MNHIKANILBN : Singleton<MNHIKANILBN>
{
	[CompilerGenerated]
	private sealed class FEOFPPNEGBD
	{
		public MNHIKANILBN _003C_003E4__this;

		public FPMEMJGMAJF callback;

		public FEOFPPNEGBD()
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

		internal void OJCHHIKDMGL(JsonData json)
		{
			MKMFIENDKAH eDOGDJDGCDA = _003C_003E4__this.HDHGFEPPGBE(json);
			_003C_003E4__this.LDOMCKLKCME(eDOGDJDGCDA, callback);
		}
	}

	[CompilerGenerated]
	private sealed class HLHBJNCLGKK
	{
		public MNHIKANILBN _003C_003E4__this;

		public FPMEMJGMAJF callback;

		internal void JLICGFHMIDO(int errorCode)
		{
			_003C_003E4__this.LMMEHIFOAEH = false;
			callback?.Invoke(errorCode);
		}

		public HLHBJNCLGKK()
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

	private bool PKMOINEKCNC;

	private MKMFIENDKAH FPICGENNNIP;

	private PMMKIDDAADL KLPMBMPGMAN;

	private List<KJODNOPNGKC> CJHAKLBDIJD = new List<KJODNOPNGKC>();

	private List<PMMKIDDAADL> JAPLHOEHLAL = new List<PMMKIDDAADL>();

	private bool LMMEHIFOAEH;

	private unsafe bool FLKFODDFPPH
	{
		get
		{
			//IL_0002: Invalid comparison between Unknown and F8
			if ((double)/*Error near IL_0004: Stack underflow*/ < *(double*)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		}
	}

	private bool FLJNHIEDMMG
	{
		get
		{
			if (PKMOINEKCNC)
			{
				return FLKFODDFPPH;
			}
			return false;
		}
	}

	private void LGPENCEIOIL(HHKBPAPLLIM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, int> item in DKMPBDOFJNA.AJIKLMICEKD)
		{
			switch ((DKHJGFONDDN)item.Key)
			{
			case DKHJGFONDDN.LobbyMessageBoardWeather:
				FPICGENNNIP.APHNAKNEGED = (uint)item.Value;
				break;
			case DKHJGFONDDN.LobbyMessageBoardWindPower:
				FPICGENNNIP.PFMLHNGPBFO = item.Value;
				FPICGENNNIP.KDMJFJODMOF = true;
				break;
			case DKHJGFONDDN.LobbyMessageBoardWindSpeed:
				FPICGENNNIP.OMCOIIPHMKH = item.Value;
				FPICGENNNIP.KDMJFJODMOF = true;
				break;
			case DKHJGFONDDN.LobbyMessageBoardRainfall:
				FPICGENNNIP.AAPHHELHHDP = item.Value;
				FPICGENNNIP.KDMJFJODMOF = true;
				break;
			case DKHJGFONDDN.LobbyMessageBoardHighTemperature:
				FPICGENNNIP.NHELHKGMHMN = item.Value;
				FPICGENNNIP.KDMJFJODMOF = true;
				break;
			case DKHJGFONDDN.LobbyMessageBoardLowTemperature:
				FPICGENNNIP.NAKNMBJACNN = item.Value;
				FPICGENNNIP.KDMJFJODMOF = true;
				break;
			}
		}
		if (KLPMBMPGMAN.FLEIMLDEGPM != DKMPBDOFJNA.FDGEILFLDCM.PMBNHFBBLDJ)
		{
			KLPMBMPGMAN.KCLMEGHNBAH = DKMPBDOFJNA.FDGEILFLDCM.OHNMMOEDKCL;
			KLPMBMPGMAN.FLEIMLDEGPM = DKMPBDOFJNA.FDGEILFLDCM.PMBNHFBBLDJ;
		}
	}

	public int ADIDBADOAFG(uint GLMHFKJLMDP)
	{
		OFFBNCHFBGC dataById = LKPKEOCIFAI.DBLBJFHGOJB.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < dataById.OHNMMOEDKCL.Count; i++)
		{
			if (IDMGPNMGDKF(dataById.OHNMMOEDKCL[i]))
			{
				num++;
			}
		}
		return num;
	}

	private MKMFIENDKAH HDHGFEPPGBE(JsonData DMLAAAJAFLL)
	{
		MKMFIENDKAH result = default;
		if (DMLAAAJAFLL == null)
		{
			LoggerHelper.Info("[LobbyMessageBoard]访问获取天气网址失败");
			return result;
		}
		if (DMLAAAJAFLL.get_Item("code").Int == 0)
		{
			if (DMLAAAJAFLL.Contains("data"))
			{
				JsonData jsonData = DMLAAAJAFLL.get_Item("data");
				if (jsonData.Contains("daily"))
				{
					JsonData jsonData2 = jsonData.get_Item("daily");
					if (jsonData2.IsArray && jsonData2.Count > 0)
					{
						return OBMDAKPIMNA.APDOEEMPAMC(jsonData2.get_Item(0));
					}
				}
			}
		}
		else
		{
			LoggerHelper.Info(string.Format("[LobbyMessageBoard]天气信息获取失败，错误码为：{0}", DMLAAAJAFLL.get_Item("code").Int));
		}
		return result;
	}

	public bool OGMLNEGHJPP(long FJLPDJOIEAI)
	{
		for (int i = 0; i < CJHAKLBDIJD.Count; i++)
		{
			if (CJHAKLBDIJD.get_Item(i).FJLPDJOIEAI == FJLPDJOIEAI)
			{
				return CJHAKLBDIJD.get_Item(i).NDPHLPMEBDI;
			}
		}
		return false;
	}

	public bool MPHMJECBLCC()
	{
		return DOIAAKIFOEE.IMGCCKBNKIG(19u) > 0;
	}

	public void LLCGELLGEJB(uint KCLMEGHNBAH)
	{
		if (IBDOBGHKIPA(KCLMEGHNBAH))
		{
			PGCDLFJOLEL.JLMFMPLFJFL($"LobbyMessageBoard_MessageCollection_{KCLMEGHNBAH}", 0);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/LobbyMessageBoard/NewCollection");
		}
	}

	public bool KOJPJCKNLFC(uint KCLMEGHNBAH, out PMMKIDDAADL DMLAAAJAFLL)
	{
		DMLAAAJAFLL = default;
		for (int i = 0; i < JAPLHOEHLAL.Count; i++)
		{
			if (JAPLHOEHLAL.get_Item(i).KCLMEGHNBAH == KCLMEGHNBAH)
			{
				DMLAAAJAFLL = JAPLHOEHLAL.get_Item(i);
				return true;
			}
		}
		return false;
	}

	public int EBCEACNJGGL(MFIGHDBBMCJ MPGDFDBLKGO)
	{
		for (int i = 0; i < JAPLHOEHLAL.Count; i++)
		{
			if (IBDOBGHKIPA(JAPLHOEHLAL.get_Item(i).KCLMEGHNBAH))
			{
				return 1;
			}
		}
		return 0;
	}

	private void DEEPEFJCAGB(KFMPGEDIGLL FJIJPJEHALB)
	{
		LGPENCEIOIL(FJIJPJEHALB.IPPMDHLADAE);
		PGCDLFJOLEL.JLMFMPLFJFL("LobbyMessageBoard_NewMessage", 1);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/LobbyMessageBoard/NewTodayMessage");
		bool flag = true;
		for (int i = 0; i < JAPLHOEHLAL.Count; i++)
		{
			if (JAPLHOEHLAL.get_Item(i).KCLMEGHNBAH == FJIJPJEHALB.IPPMDHLADAE.FDGEILFLDCM.OHNMMOEDKCL)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			JAPLHOEHLAL.Add(KLPMBMPGMAN);
			OKJGGEPHHLA(KLPMBMPGMAN.KCLMEGHNBAH);
		}
	}

	public int PBGFGPFIMKN()
	{
		int num = 0;
		for (int i = 0; i < CJHAKLBDIJD.Count; i++)
		{
			if (CJHAKLBDIJD.get_Item(i).NDPHLPMEBDI)
			{
				num++;
			}
		}
		return num;
	}

	public bool IBDOBGHKIPA(uint KCLMEGHNBAH)
	{
		if (!IDMGPNMGDKF(KCLMEGHNBAH))
		{
			return false;
		}
		FJKIKMIMGEN dataById = LKPKEOCIFAI.GPGNAHINOGI.GetDataById(KCLMEGHNBAH);
		if (dataById == null)
		{
			return false;
		}
		if (!HOMJKCMHFCE.LCKCNCHCODK(dataById.KOPEKKOAHAD, HOMJKCMHFCE.AMIMOHLAOML.Gun))
		{
			return false;
		}
		return PGCDLFJOLEL.OOCOIBFDPPE($"LobbyMessageBoard_MessageCollection_{KCLMEGHNBAH}", 0) > 0;
	}

	public void CLBHJNGGAKC(long FJLPDJOIEAI, bool NDPHLPMEBDI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (NDPHLPMEBDI && PBGFGPFIMKN() >= LKPKEOCIFAI.IHMIGPPBMCB.JHGHNBCKMLK)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802111));
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		JPLPOJEKCBC jPLPOJEKCBC = new JPLPOJEKCBC();
		jPLPOJEKCBC.PMBNHFBBLDJ = FJLPDJOIEAI;
		jPLPOJEKCBC.OOEEBCOJHPF = NDPHLPMEBDI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jPLPOJEKCBC, JJKNCOLEFOO);
	}

	private void OKJGGEPHHLA(uint KCLMEGHNBAH)
	{
		if (!IBDOBGHKIPA(KCLMEGHNBAH))
		{
			PGCDLFJOLEL.JLMFMPLFJFL($"LobbyMessageBoard_MessageCollection_{KCLMEGHNBAH}", 1);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/LobbyMessageBoard/NewCollection");
		}
	}

	public bool FKDKOJIECEP()
	{
		return KLPMBMPGMAN.KCLMEGHNBAH != 0;
	}

	public bool FIEBFLFIFMH(uint GLMHFKJLMDP)
	{
		OFFBNCHFBGC dataById = LKPKEOCIFAI.DBLBJFHGOJB.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.OHNMMOEDKCL.Count; i++)
		{
			if (IBDOBGHKIPA(dataById.OHNMMOEDKCL[i]))
			{
				return true;
			}
		}
		return false;
	}

	private void OGPEAFKIJAB(LAPIJDDMLMH FJIJPJEHALB)
	{
		bool flag = false;
		for (int i = 0; i < CJHAKLBDIJD.Count; i++)
		{
			KJODNOPNGKC kJODNOPNGKC = CJHAKLBDIJD.get_Item(i);
			if (kJODNOPNGKC.FJLPDJOIEAI == FJIJPJEHALB.PMBNHFBBLDJ)
			{
				kJODNOPNGKC.NDPHLPMEBDI = FJIJPJEHALB.OOEEBCOJHPF;
				flag = true;
				break;
			}
		}
		if (!flag && KLPMBMPGMAN.FLEIMLDEGPM == FJIJPJEHALB.PMBNHFBBLDJ)
		{
			CJHAKLBDIJD.Add(new KJODNOPNGKC
			{
				DMLAAAJAFLL = KLPMBMPGMAN,
				NDPHLPMEBDI = FJIJPJEHALB.OOEEBCOJHPF
			});
			flag = true;
		}
		if (!flag && FJIJPJEHALB.OOEEBCOJHPF)
		{
			for (int j = 0; j < JAPLHOEHLAL.Count; j++)
			{
				if (JAPLHOEHLAL.get_Item(j).FLEIMLDEGPM == FJIJPJEHALB.PMBNHFBBLDJ)
				{
					CJHAKLBDIJD.Add(new KJODNOPNGKC
					{
						DMLAAAJAFLL = JAPLHOEHLAL.get_Item(j),
						NDPHLPMEBDI = true
					});
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(41800u, null);
		}
	}

	public bool IDMGPNMGDKF(uint KCLMEGHNBAH)
	{
		for (int i = 0; i < JAPLHOEHLAL.Count; i++)
		{
			if (JAPLHOEHLAL.get_Item(i).KCLMEGHNBAH == KCLMEGHNBAH)
			{
				return true;
			}
		}
		return false;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JGLNDNLHFNA>(AFKDMDMGOAJ.MsgScLobbyMessageBoardInfo, JGBECBGMEJD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KFMPGEDIGLL>(AFKDMDMGOAJ.MsgScLobbyMessageBoardCreate, DEEPEFJCAGB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NOMPEOEEPNA>(AFKDMDMGOAJ.MsgScLobbyMessageBoardReset, APGLLHIONEG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LAPIJDDMLMH>(AFKDMDMGOAJ.MsgScLobbyMessageBoardLike, OGPEAFKIJAB);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Lobby/LobbyMessageBoard/NewTodayMessage", PKBNICJGKDA);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Lobby/LobbyMessageBoard/NewCollection", EBCEACNJGGL);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLobbyPartUnlock, HJBKHKLJKKO);
	}

	public void GKMCEOFJHOC(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FEOFPPNEGBD CS_0024_003C_003E8__locals8 = new FEOFPPNEGBD();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
		if (!MKOBEEGNMIE())
		{
			CS_0024_003C_003E8__locals8.callback?.Invoke(-1000002);
		}
		else
		{
			if (!FLJNHIEDMMG)
			{
				return;
			}
			if (FKDKOJIECEP())
			{
				CS_0024_003C_003E8__locals8.callback?.Invoke(-1000001);
			}
			else if (MPHMJECBLCC())
			{
				OBMDAKPIMNA.DKJDGLJJEPK((JsonData json) =>
				{
					MKMFIENDKAH eDOGDJDGCDA = CS_0024_003C_003E8__locals8._003C_003E4__this.HDHGFEPPGBE(json);
					CS_0024_003C_003E8__locals8._003C_003E4__this.LDOMCKLKCME(eDOGDJDGCDA, CS_0024_003C_003E8__locals8.callback);
				});
			}
			else
			{
				CJGLCIPCDID(CS_0024_003C_003E8__locals8.callback);
			}
		}
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JGLNDNLHFNA>(AFKDMDMGOAJ.MsgScLobbyMessageBoardInfo, JGBECBGMEJD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KFMPGEDIGLL>(AFKDMDMGOAJ.MsgScLobbyMessageBoardCreate, DEEPEFJCAGB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NOMPEOEEPNA>(AFKDMDMGOAJ.MsgScLobbyMessageBoardReset, APGLLHIONEG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LAPIJDDMLMH>(AFKDMDMGOAJ.MsgScLobbyMessageBoardLike, OGPEAFKIJAB);
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Lobby/LobbyMessageBoard/NewTodayMessage");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Lobby/LobbyMessageBoard/NewCollection");
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLobbyPartUnlock, HJBKHKLJKKO);
	}

	private void HJBKHKLJKKO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (MKOBEEGNMIE())
		{
			HEHEPHNFKPG();
		}
	}

	public void HIEEPMPIBJD()
	{
		CJHAKLBDIJD.Clear();
		JAPLHOEHLAL.Clear();
		LMMEHIFOAEH = false;
		PKMOINEKCNC = false;
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/LobbyMessageBoard/NewTodayMessage");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/LobbyMessageBoard/NewCollection");
	}

	public void DLIPFCPBGHG(List<KJODNOPNGKC> EKHPKDCJEEC)
	{
		EKHPKDCJEEC.Clear();
		for (int i = 0; i < CJHAKLBDIJD.Count; i++)
		{
			if (CJHAKLBDIJD.get_Item(i).NDPHLPMEBDI)
			{
				EKHPKDCJEEC.Add(CJHAKLBDIJD.get_Item(i));
			}
		}
	}

	public PMMKIDDAADL MJNELLEDBFL()
	{
		return KLPMBMPGMAN;
	}

	public void HEHEPHNFKPG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!MKOBEEGNMIE())
		{
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		MIIEHMEHEGH dKMPBDOFJNA = new MIIEHMEHEGH();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void IDEKAHNMEDO()
	{
		long count = LKPKEOCIFAI.DBLBJFHGOJB.Count;
		for (int i = 0; i < count; i++)
		{
			OFFBNCHFBGC dataByIndex = LKPKEOCIFAI.DBLBJFHGOJB.GetDataByIndex(i);
			uint eKAICMDIJDF = dataByIndex.OMPKIALFHKL;
			if (!Singleton<DMDCDBLCFBL>.Instance.MPALJGCPIFK(eKAICMDIJDF))
			{
				for (int j = 0; j < dataByIndex.OHNMMOEDKCL.Count; j++)
				{
					LLCGELLGEJB(dataByIndex.OHNMMOEDKCL[j]);
				}
			}
		}
	}

	private void JGBECBGMEJD(JGLNDNLHFNA FJIJPJEHALB)
	{
		CJHAKLBDIJD.Clear();
		foreach (KeyValuePair<long, LOKDOPKGALF> item in FJIJPJEHALB.KAHHDJFEBMA)
		{
			CJHAKLBDIJD.Add(new KJODNOPNGKC
			{
				DMLAAAJAFLL = new PMMKIDDAADL
				{
					KCLMEGHNBAH = item.Value.OHNMMOEDKCL,
					FLEIMLDEGPM = item.Value.PMBNHFBBLDJ
				},
				NDPHLPMEBDI = true
			});
		}
		JAPLHOEHLAL.Clear();
		foreach (KeyValuePair<uint, LOKDOPKGALF> item2 in FJIJPJEHALB.AOGBJPDLBHK)
		{
			JAPLHOEHLAL.Add(new PMMKIDDAADL
			{
				KCLMEGHNBAH = item2.Value.OHNMMOEDKCL,
				FLEIMLDEGPM = item2.Value.PMBNHFBBLDJ
			});
		}
		PKMOINEKCNC = true;
		if (FJIJPJEHALB.IPPMDHLADAE != null)
		{
			LGPENCEIOIL(FJIJPJEHALB.IPPMDHLADAE);
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/LobbyMessageBoard/NewTodayMessage");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/LobbyMessageBoard/NewCollection");
		LMMEHIFOAEH = false;
		if (!FKDKOJIECEP())
		{
			GKMCEOFJHOC();
		}
	}

	public void CJGLCIPCDID(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!MKOBEEGNMIE())
		{
			LoggerHelper.Info($"[LobbyMessageBoard]玩家未解锁相关家具({FIKFBCINDPK.LobbyFurnitureMessageBoard})，无法获取天气信息");
			JJKNCOLEFOO?.Invoke(-1000002);
		}
		else if (FKDKOJIECEP())
		{
			JJKNCOLEFOO?.Invoke(-1000001);
		}
		else
		{
			LDOMCKLKCME(OBMDAKPIMNA.FNAPECHLEOE(), JJKNCOLEFOO);
		}
	}

	private void APGLLHIONEG(NOMPEOEEPNA FJIJPJEHALB)
	{
		KLPMBMPGMAN.KCLMEGHNBAH = 0u;
		KLPMBMPGMAN.FLEIMLDEGPM = 0L;
		LMMEHIFOAEH = false;
		if (LobbyHelper.PGNKHAHKBGE)
		{
			GKMCEOFJHOC();
		}
	}

	public void BDEAPJPNNEB()
	{
		if (PGCDLFJOLEL.OOCOIBFDPPE("LobbyMessageBoard_NewMessage", 0) > 0)
		{
			PGCDLFJOLEL.JLMFMPLFJFL("LobbyMessageBoard_NewMessage", 0);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/LobbyMessageBoard/NewTodayMessage");
		}
	}

	public int PKBNICJGKDA(MFIGHDBBMCJ MPGDFDBLKGO)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("LobbyMessageBoard_NewMessage", 0);
	}

	public bool MKOBEEGNMIE()
	{
		return Singleton<KCCEOAPFOEH>.Instance.ECPFGBMGDJA(10133u);
	}

	private void LDOMCKLKCME(MKMFIENDKAH EDOGDJDGCDA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HLHBJNCLGKK CS_0024_003C_003E8__locals5 = new HLHBJNCLGKK();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		if (LMMEHIFOAEH)
		{
			return;
		}
		if (!FLJNHIEDMMG)
		{
			CS_0024_003C_003E8__locals5.callback?.Invoke(-1000002);
			return;
		}
		LMMEHIFOAEH = true;
		MCLEBENDMIN mCLEBENDMIN = new MCLEBENDMIN();
		if (EDOGDJDGCDA.APHNAKNEGED == 0)
		{
			EDOGDJDGCDA = OBMDAKPIMNA.FNAPECHLEOE();
		}
		mCLEBENDMIN.AJIKLMICEKD.Add(1u, (int)EDOGDJDGCDA.APHNAKNEGED);
		if (EDOGDJDGCDA.KDMJFJODMOF)
		{
			mCLEBENDMIN.AJIKLMICEKD.Add(2u, EDOGDJDGCDA.PFMLHNGPBFO);
			mCLEBENDMIN.AJIKLMICEKD.Add(3u, EDOGDJDGCDA.OMCOIIPHMKH);
			mCLEBENDMIN.AJIKLMICEKD.Add(4u, EDOGDJDGCDA.AAPHHELHHDP);
			mCLEBENDMIN.AJIKLMICEKD.Add(5u, EDOGDJDGCDA.NHELHKGMHMN);
			mCLEBENDMIN.AJIKLMICEKD.Add(6u, EDOGDJDGCDA.NAKNMBJACNN);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mCLEBENDMIN, (int errorCode) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.LMMEHIFOAEH = false;
			CS_0024_003C_003E8__locals5.callback?.Invoke(errorCode);
		});
	}

	public MKMFIENDKAH GOHPPGIFHJE()
	{
		return FPICGENNNIP;
	}
}
