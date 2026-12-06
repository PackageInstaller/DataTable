using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class DKLFMKBIOFE : global::IDMLPJNFGGC<DKLFMKBIOFE>
{
	private enum PFGLGLNFLJG
	{
		BpAllReceivedClose = 1
	}

	public class GLIKMPJCPOJ
	{
		public CJFLKAICPHL IGNBJIHDCCJ;

		public List<uint> KAOCOPFIBPJ;

		public uint EAHDJECLKDK;

		public uint GMOGEMEMEIL;

		public GLIKMPJCPOJ()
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
	private sealed class KEEIBGAPFKO
	{
		public uint miniConfigId;

		public bool m_IsNeedEnterGame;

		public DKLFMKBIOFE _003C_003E4__this;

		internal void OKINAGIFHGO(int o)
		{
			if (o == -1000001)
			{
				_003C_003E4__this.IPIFAFDPDAN = miniConfigId;
				Singleton<DKLFMKBIOFE>.Instance.EIBLDGOLFLB();
				if (m_IsNeedEnterGame)
				{
					_003C_003E4__this.KMIPCCFIFPM(miniConfigId);
				}
			}
		}

		public KEEIBGAPFKO()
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

		internal void HFFMJJCBBPN(int o)
		{
			if (o == -1000001)
			{
				Singleton<DKLFMKBIOFE>.Instance.GDCICIPFPMJ = LKPKEOCIFAI.GAMIKCAPDJC.GetDataById(miniConfigId);
				if (m_IsNeedEnterGame)
				{
					_003C_003E4__this.KMIPCCFIFPM(miniConfigId);
				}
			}
		}

		internal void JLFDFIGPNJK(int o)
		{
			if (o == -1000001)
			{
				_003C_003E4__this.AJJPCFOBKJA = miniConfigId;
				_003C_003E4__this.JADGLMAPMFO();
				if (m_IsNeedEnterGame)
				{
					_003C_003E4__this.KMIPCCFIFPM(miniConfigId);
				}
			}
		}
	}

	private uint EGMMPPMFOHG;

	private uint DBJDFPLFDNM;

	private GLIKMPJCPOJ CKCACPOPMMM = new GLIKMPJCPOJ();

	private Dictionary<uint, GLIKMPJCPOJ> FBACACCCCNN = new Dictionary<uint, GLIKMPJCPOJ>();

	private ENAIMFJPCBI DOBPJKAEKBP;

	private MapField<uint, JGEGFEPOJHO> AJFIPIHCGBC;

	private OEBNOHPPILG GDCICIPFPMJ;

	private MapField<uint, OEBNOHPPILG> LKLBJHDAJOF;

	private bool EAINKKNMLJL;

	private uint MBFLGHMPMPO;

	private uint PHIHKJMFGOD;

	public uint IPIFAFDPDAN
	{
		get
		{
			return MBFLGHMPMPO;
		}
		set
		{
			MBFLGHMPMPO = value;
		}
	}

	public uint AJJPCFOBKJA
	{
		get
		{
			return PHIHKJMFGOD;
		}
		set
		{
			PHIHKJMFGOD = value;
		}
	}

	public bool GOEBPNGLAGC(uint BBADBPKMNDA, uint JNMGEKPDOCF)
	{
		if (!FBACACCCCNN.ContainsKey(BBADBPKMNDA))
		{
			return true;
		}
		GLIKMPJCPOJ gLIKMPJCPOJ = FBACACCCCNN.get_Item(BBADBPKMNDA);
		for (int i = 1; i <= gLIKMPJCPOJ.EAHDJECLKDK; i++)
		{
			uint jFDBEBMJNEE = CKECAGFGGIM((uint)i, JNMGEKPDOCF, gLIKMPJCPOJ.EAHDJECLKDK);
			if (KBAJPJKPKJA(BBADBPKMNDA, jFDBEBMJNEE) < 0)
			{
				return false;
			}
		}
		return true;
	}

	public uint FKAKMHDMMIE(uint BBADBPKMNDA)
	{
		uint num = 0u;
		if (GJAGHMAKLDN(BBADBPKMNDA))
		{
			num++;
		}
		return num;
	}

	public uint BCIPMLHIBKD(uint BBADBPKMNDA)
	{
		if (!FBACACCCCNN.ContainsKey(BBADBPKMNDA))
		{
			return 0u;
		}
		return (uint)(FBACACCCCNN.get_Item(BBADBPKMNDA).IGNBJIHDCCJ.HAMJLMIFEHJ?.PGKIEKHGOOM.Count ?? 0);
	}

	public uint KCALGMINMLD(uint BBADBPKMNDA)
	{
		uint num = 0u;
		if (CHHEAKIGKPM(BBADBPKMNDA))
		{
			num++;
		}
		return num;
	}

	public override void HIEEPMPIBJD()
	{
		CKCACPOPMMM = null;
		FBACACCCCNN.Clear();
	}

	public void NDHKKHHDCEF(OLOIBFHIIBB IHIJNGMLPPK)
	{
	}

	public void PPKHJLOOIBN(uint JFDBEBMJNEE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PDMONLBLAMN dKMPBDOFJNA = new PDMONLBLAMN
		{
			BJHIGAPDGBP = JFDBEBMJNEE,
			HADLJHNHFNC = EGMMPPMFOHG
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public uint CCLCGNAMMBL(uint EMOAEIIAJCD)
	{
		return Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Treasure, EMOAEIIAJCD);
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		if (!FBACACCCCNN.TryGetValue(BBADBPKMNDA, out var value))
		{
			return false;
		}
		NEKLCEJJFMD dataById = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(BBADBPKMNDA);
		if (dataById.FKIOEOAJBEB != 0 && dataById.EGJKNOGPIGC == 1)
		{
			FIEDDHHCKGO dataById2 = LKPKEOCIFAI.PPLCBEKFEFF.GetDataById(dataById.FKIOEOAJBEB);
			return LOIDPNKCLBH(dataById2, value);
		}
		return false;
	}

	public void DGBNEGIJAEJ(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MPMGCONGACO dKMPBDOFJNA = new MPMGCONGACO
		{
			HADLJHNHFNC = EGMMPPMFOHG
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public int FMEECEPEIEH(uint EMOAEIIAJCD)
	{
		return Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(23u, EMOAEIIAJCD);
	}

	public uint JAIJLELCBJJ(uint BBADBPKMNDA)
	{
		if (!FBACACCCCNN.ContainsKey(BBADBPKMNDA))
		{
			return 0u;
		}
		return FBACACCCCNN.get_Item(BBADBPKMNDA).IGNBJIHDCCJ.LDGIGHCJCIM;
	}

	public bool CEDMPEGLDOL()
	{
		return EAINKKNMLJL;
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		return NKBNNLJBDCN.Treasure;
	}

	public bool LCICAHPHHMB(uint BBADBPKMNDA)
	{
		if (!FBACACCCCNN.ContainsKey(BBADBPKMNDA))
		{
			return false;
		}
		return FBACACCCCNN.get_Item(BBADBPKMNDA).IGNBJIHDCCJ.OGHNIAEPJOB;
	}

	public void DHKHCFKOPEF()
	{
		AJFIPIHCGBC = new MapField<uint, JGEGFEPOJHO>();
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JBHENDKPLFF>(AFKDMDMGOAJ.MsgScGetMiniGameInfo, AJMIAKAGMPI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KBAPCOAGKOE>(AFKDMDMGOAJ.MsgScMiniGameFinish, MAGFHLBDHIP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ENFPODEFFJC>(AFKDMDMGOAJ.MsgScMiniGameStart, JLIMPLIDPIM);
	}

	private void AFOFHHEKIHM(OIFMJJAKGNJ BPNAMLNEDMJ)
	{
		if (CKCACPOPMMM != null)
		{
			CKCACPOPMMM.IGNBJIHDCCJ.OGHNIAEPJOB = true;
		}
	}

	public uint GMABCPGOLFL(uint EMOAEIIAJCD)
	{
		return Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityBingo, EMOAEIIAJCD);
	}

	public void KLENFFEPJOP(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FJDALCHHENF fJDALCHHENF = new FJDALCHHENF();
		fJDALCHHENF.BJHIGAPDGBP = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fJDALCHHENF, JJKNCOLEFOO);
	}

	public void HKKFAHKJEKJ(uint EMOAEIIAJCD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityBingo, EMOAEIIAJCD, JJKNCOLEFOO);
	}

	public void GPFFIKCDGJN(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		uint num = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(EGMMPPMFOHG).FKIOEOAJBEB;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PPLCBEKFEFF.GetDataById(num).NCJEBBJBGDG;
		List<uint> list = new List<uint>();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num2 = repeatedField[i];
			if (Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(23u, num2) == 1)
			{
				list.Add(num2);
			}
		}
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Treasure, list.ToArray(), JJKNCOLEFOO);
	}

	public int JPDNAKAHPNA(uint EMOAEIIAJCD)
	{
		return Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(26u, EMOAEIIAJCD);
	}

	public OEBNOHPPILG IKIHKKACMDA()
	{
		if (GDCICIPFPMJ == null)
		{
			GDCICIPFPMJ = LKPKEOCIFAI.GAMIKCAPDJC.GetDataById(1001L);
		}
		return GDCICIPFPMJ;
	}

	private void EBJKGEIHFNL(CMNEIEICIEJ BPNAMLNEDMJ)
	{
		if (CKCACPOPMMM != null)
		{
			CKCACPOPMMM.IGNBJIHDCCJ.CBLHHMLLKCE = BPNAMLNEDMJ.CBLHHMLLKCE;
			CKCACPOPMMM.IGNBJIHDCCJ.LDGIGHCJCIM = BPNAMLNEDMJ.LDGIGHCJCIM;
		}
	}

	public void CHPFDACCMLL(uint BBADBPKMNDA, uint ACCPPFCJFKG, uint JFDBEBMJNEE)
	{
		if (!FBACACCCCNN.ContainsKey(BBADBPKMNDA))
		{
			return;
		}
		PNDAJDEBJND pNDAJDEBJND = FBACACCCCNN.get_Item(BBADBPKMNDA).IGNBJIHDCCJ.HAMJLMIFEHJ;
		switch ((OCAEPKKAOLL.NPHBDJKAFJC.HAFADLNOEFD)ACCPPFCJFKG)
		{
		case OCAEPKKAOLL.NPHBDJKAFJC.HAFADLNOEFD.All:
			pNDAJDEBJND.LGPEAMJNJIC = true;
			break;
		case OCAEPKKAOLL.NPHBDJKAFJC.HAFADLNOEFD.Col:
			if (pNDAJDEBJND.NAOECOLAEKL.ContainsKey(JFDBEBMJNEE))
			{
				pNDAJDEBJND.NAOECOLAEKL[JFDBEBMJNEE] = true;
			}
			else
			{
				pNDAJDEBJND.NAOECOLAEKL.Add(JFDBEBMJNEE, value: true);
			}
			break;
		case OCAEPKKAOLL.NPHBDJKAFJC.HAFADLNOEFD.Row:
			if (pNDAJDEBJND.ODOKBPFAOLH.ContainsKey(JFDBEBMJNEE))
			{
				pNDAJDEBJND.ODOKBPFAOLH[JFDBEBMJNEE] = true;
			}
			else
			{
				pNDAJDEBJND.ODOKBPFAOLH.Add(JFDBEBMJNEE, value: true);
			}
			break;
		case (OCAEPKKAOLL.NPHBDJKAFJC.HAFADLNOEFD)2:
			break;
		}
	}

	public void DHCEAOOLEOC(OEBNOHPPILG DMLAAAJAFLL)
	{
		GDCICIPFPMJ = DMLAAAJAFLL;
	}

	public void AJMIAKAGMPI(JBHENDKPLFF IHIJNGMLPPK)
	{
		DOBPJKAEKBP = IHIJNGMLPPK.DOBPJKAEKBP;
		AJFIPIHCGBC = IHIJNGMLPPK.KEMHFDEBDOK;
	}

	public bool PPJDOAIJMCO(uint BBADBPKMNDA)
	{
		if (!FBACACCCCNN.ContainsKey(BBADBPKMNDA))
		{
			return false;
		}
		return FBACACCCCNN.get_Item(BBADBPKMNDA).IGNBJIHDCCJ.HAMJLMIFEHJ.LGPEAMJNJIC;
	}

	public string DBOHBLJILEI(uint IHCHOJFOAAJ)
	{
		return JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(IHCHOJFOAAJ).MOLMKCBPIAH);
	}

	public void KMIPCCFIFPM(uint IGLEJGHONMF)
	{
		switch (LKPKEOCIFAI.GAMIKCAPDJC.GetDataById(IGLEJGHONMF).BMLEAEAAOPK)
		{
		case 1u:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIShootChrEnterPanel);
			break;
		case 2u:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGravityJumpEnterPanel);
			break;
		case 3u:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDoodleJumpEnterPanel);
			break;
		}
	}

	public void FDLIEDODHAH(uint IGLEJGHONMF, bool EBNLBEPCOEP = false)
	{
		KEEIBGAPFKO CS_0024_003C_003E8__locals22 = new KEEIBGAPFKO();
		CS_0024_003C_003E8__locals22.miniConfigId = IGLEJGHONMF;
		CS_0024_003C_003E8__locals22.m_IsNeedEnterGame = EBNLBEPCOEP;
		CS_0024_003C_003E8__locals22._003C_003E4__this = this;
		switch (LKPKEOCIFAI.GAMIKCAPDJC.GetDataById(CS_0024_003C_003E8__locals22.miniConfigId).BMLEAEAAOPK)
		{
		case 1u:
			Singleton<DKLFMKBIOFE>.Instance.KLENFFEPJOP(CS_0024_003C_003E8__locals22.miniConfigId, (int o) =>
			{
				if (o == -1000001)
				{
					Singleton<DKLFMKBIOFE>.Instance.GDCICIPFPMJ = LKPKEOCIFAI.GAMIKCAPDJC.GetDataById(CS_0024_003C_003E8__locals22.miniConfigId);
					if (CS_0024_003C_003E8__locals22.m_IsNeedEnterGame)
					{
						CS_0024_003C_003E8__locals22._003C_003E4__this.KMIPCCFIFPM(CS_0024_003C_003E8__locals22.miniConfigId);
					}
				}
			});
			break;
		case 2u:
			Singleton<DKLFMKBIOFE>.Instance.KLENFFEPJOP(CS_0024_003C_003E8__locals22.miniConfigId, (int o) =>
			{
				if (o == -1000001)
				{
					CS_0024_003C_003E8__locals22._003C_003E4__this.IPIFAFDPDAN = CS_0024_003C_003E8__locals22.miniConfigId;
					Singleton<DKLFMKBIOFE>.Instance.EIBLDGOLFLB();
					if (CS_0024_003C_003E8__locals22.m_IsNeedEnterGame)
					{
						CS_0024_003C_003E8__locals22._003C_003E4__this.KMIPCCFIFPM(CS_0024_003C_003E8__locals22.miniConfigId);
					}
				}
			});
			break;
		case 3u:
			Singleton<DKLFMKBIOFE>.Instance.KLENFFEPJOP(CS_0024_003C_003E8__locals22.miniConfigId, (int o) =>
			{
				if (o == -1000001)
				{
					CS_0024_003C_003E8__locals22._003C_003E4__this.AJJPCFOBKJA = CS_0024_003C_003E8__locals22.miniConfigId;
					CS_0024_003C_003E8__locals22._003C_003E4__this.JADGLMAPMFO();
					if (CS_0024_003C_003E8__locals22.m_IsNeedEnterGame)
					{
						CS_0024_003C_003E8__locals22._003C_003E4__this.KMIPCCFIFPM(CS_0024_003C_003E8__locals22.miniConfigId);
					}
				}
			});
			break;
		}
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CLGINJLDFFL>(AFKDMDMGOAJ.MsgScTreasureData, NFNHIBJGAHI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FFPJKLHEHCH>(AFKDMDMGOAJ.MsgScUpdateTreasureReward, CHNPCPLDGJB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CMNEIEICIEJ>(AFKDMDMGOAJ.MsgScTreasureLvUp, EBJKGEIHFNL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NKFOGLFNPOO>(AFKDMDMGOAJ.MsgScOpenBingoCard, HAGKDLGONLF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OIFMJJAKGNJ>(AFKDMDMGOAJ.MsgScUnlockAdvancedReward, AFOFHHEKIHM);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, GPGPEGBEEJH);
		DHKHCFKOPEF();
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CLGINJLDFFL>(AFKDMDMGOAJ.MsgScTreasureData, NFNHIBJGAHI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FFPJKLHEHCH>(AFKDMDMGOAJ.MsgScTreasureInfo, CHNPCPLDGJB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CMNEIEICIEJ>(AFKDMDMGOAJ.MsgScTreasureLvUp, EBJKGEIHFNL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NKFOGLFNPOO>(AFKDMDMGOAJ.MsgScOpenBingoCard, HAGKDLGONLF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OIFMJJAKGNJ>(AFKDMDMGOAJ.MsgScUnlockAdvancedReward, AFOFHHEKIHM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, GPGPEGBEEJH);
	}

	public void JADGLMAPMFO()
	{
		Singleton<GOLDJKONGCB>.Instance.HIEEPMPIBJD();
		Singleton<GOLDJKONGCB>.Instance.MGOPBLGIHCE = DOBPJKAEKBP.JPHBINHCMEL;
	}

	public OEBNOHPPILG IGBHLKKABBM()
	{
		if (MBFLGHMPMPO == 0)
		{
			MBFLGHMPMPO = 2001u;
		}
		if (LKLBJHDAJOF == null)
		{
			LKLBJHDAJOF = new MapField<uint, OEBNOHPPILG>();
		}
		if (!LKLBJHDAJOF.ContainsKey(MBFLGHMPMPO))
		{
			LKLBJHDAJOF.Add(MBFLGHMPMPO, LKPKEOCIFAI.GAMIKCAPDJC.GetDataById(MBFLGHMPMPO));
		}
		return LKLBJHDAJOF[MBFLGHMPMPO];
	}

	private void HAGKDLGONLF(NKFOGLFNPOO BPNAMLNEDMJ)
	{
		if (CKCACPOPMMM == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in BPNAMLNEDMJ.NLDIEBOKMDP)
		{
			CKCACPOPMMM.IGNBJIHDCCJ.HAMJLMIFEHJ.PGKIEKHGOOM.Add(item.Key, item.Value);
		}
	}

	public void BGEOGPMEDBK(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LNACAJOBCHK dKMPBDOFJNA = new LNACAJOBCHK
		{
			HADLJHNHFNC = EGMMPPMFOHG
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private bool GJAGHMAKLDN(uint BBADBPKMNDA)
	{
		uint num = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(BBADBPKMNDA).LBCILEGCOFH;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.KFPMLHNNPML.GetDataById(num).NCJEBBJBGDG;
		if (!FBACACCCCNN.TryGetValue(BBADBPKMNDA, out var value))
		{
			return false;
		}
		int count = value.IGNBJIHDCCJ.HAMJLMIFEHJ.PGKIEKHGOOM.Count;
		uint num2 = value.EAHDJECLKDK * value.GMOGEMEMEIL;
		bool flag = count >= num2;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num3 = repeatedField[i];
			int num4 = Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(26u, num3);
			if (flag)
			{
				IJAEGDCMDGJ dataById = LKPKEOCIFAI.IGLBBPMDHKN.GetDataById(num3);
				if (num4 == 1 && dataById.PAPJDGEPNMB != 1)
				{
					return true;
				}
			}
			else if (num4 == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool GCJJEAIEKOM(uint BBADBPKMNDA)
	{
		uint num = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(BBADBPKMNDA).LBCILEGCOFH;
		uint iHCHOJFOAAJ = LKPKEOCIFAI.KFPMLHNNPML.GetDataById(num).DMOAFPMANHO;
		int num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L);
		uint num3 = PDCGADOMNFC(BBADBPKMNDA);
		return num2 >= num3;
	}

	public bool NOOIDGJFIPI(uint BBADBPKMNDA, uint MDLJCPCEJCM)
	{
		if (!FBACACCCCNN.ContainsKey(BBADBPKMNDA))
		{
			return true;
		}
		GLIKMPJCPOJ gLIKMPJCPOJ = FBACACCCCNN.get_Item(BBADBPKMNDA);
		for (int i = 1; i <= gLIKMPJCPOJ.GMOGEMEMEIL; i++)
		{
			uint jFDBEBMJNEE = CKECAGFGGIM(MDLJCPCEJCM, (uint)i, gLIKMPJCPOJ.EAHDJECLKDK);
			if (KBAJPJKPKJA(BBADBPKMNDA, jFDBEBMJNEE) < 0)
			{
				return false;
			}
		}
		return true;
	}

	public bool JFKNHONLKFH(uint BBADBPKMNDA, uint ACCPPFCJFKG, uint JFDBEBMJNEE)
	{
		if (!FBACACCCCNN.ContainsKey(BBADBPKMNDA))
		{
			return false;
		}
		PNDAJDEBJND pNDAJDEBJND = FBACACCCCNN.get_Item(BBADBPKMNDA).IGNBJIHDCCJ.HAMJLMIFEHJ;
		if (pNDAJDEBJND == null)
		{
			return false;
		}
		bool value2;
		if (ACCPPFCJFKG == 0)
		{
			if (pNDAJDEBJND.ODOKBPFAOLH.TryGetValue(JFDBEBMJNEE, out var value))
			{
				return value;
			}
		}
		else if (pNDAJDEBJND.NAOECOLAEKL.TryGetValue(JFDBEBMJNEE, out value2))
		{
			return value2;
		}
		return false;
	}

	public void ANIANHFJHMH(uint MAFGBGEHLBJ, uint JFDBEBMJNEE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KPJKPMPHGBD dKMPBDOFJNA = new KPJKPMPHGBD
		{
			HADLJHNHFNC = EGMMPPMFOHG,
			CKIPCENFILC = JFDBEBMJNEE,
			MJCJGJMKAGE = (OCAEPKKAOLL.NPHBDJKAFJC.HAFADLNOEFD)MAFGBGEHLBJ
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void HBABFDMAPMM(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (CKCACPOPMMM == null)
		{
			return;
		}
		AEAPOOJHPNI aEAPOOJHPNI = new AEAPOOJHPNI();
		aEAPOOJHPNI.HADLJHNHFNC = EGMMPPMFOHG;
		foreach (KeyValuePair<uint, KLHJMNCGBMI> item3 in CKCACPOPMMM.IGNBJIHDCCJ.CDLGLPAMBLK)
		{
			KLHJMNCGBMI value = item3.Value;
			if (value.KOIOODFPDLJ == KLHJMNCGBMI.ICAAEFENACL.BJGOHJAPDKG.Unlock)
			{
				MBBHFCONOOP item = new MBBHFCONOOP
				{
					EDNAOAFGODN = MBBHFCONOOP.AHBJOABGOKE.CNCFMAKMOGM.Base,
					BJHIGAPDGBP = item3.Key
				};
				aEAPOOJHPNI.MNPCIMILNFF.Add(item);
			}
			if (LCICAHPHHMB(EGMMPPMFOHG) && value.JMFCMOJBHEO == KLHJMNCGBMI.ICAAEFENACL.BJGOHJAPDKG.Unlock)
			{
				MBBHFCONOOP item2 = new MBBHFCONOOP
				{
					EDNAOAFGODN = MBBHFCONOOP.AHBJOABGOKE.CNCFMAKMOGM.Advanced,
					BJHIGAPDGBP = item3.Key
				};
				aEAPOOJHPNI.MNPCIMILNFF.Add(item2);
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aEAPOOJHPNI, JJKNCOLEFOO);
	}

	public void JLIMPLIDPIM(ENFPODEFFJC IHIJNGMLPPK)
	{
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		if (FBACACCCCNN.TryGetValue(BBADBPKMNDA, out var value))
		{
			if (value.IGNBJIHDCCJ == null)
			{
				return false;
			}
			NEKLCEJJFMD dataById = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(BBADBPKMNDA);
			if (dataById.LBCILEGCOFH != 0)
			{
				RepeatedField<uint> repeatedField = LKPKEOCIFAI.KFPMLHNNPML.GetDataById(dataById.LBCILEGCOFH).NCJEBBJBGDG;
				for (int i = 0; i < repeatedField.Count; i++)
				{
					uint num = repeatedField[i];
					IJAEGDCMDGJ dataById2 = LKPKEOCIFAI.IGLBBPMDHKN.GetDataById(num);
					if (JPDNAKAHPNA(num) != 2 && dataById2.NLCEOGLCJCH == 3)
					{
						return false;
					}
				}
				PNDAJDEBJND pNDAJDEBJND = value.IGNBJIHDCCJ.HAMJLMIFEHJ;
				if (!pNDAJDEBJND.LGPEAMJNJIC)
				{
					return false;
				}
				if (pNDAJDEBJND.NAOECOLAEKL.Count < value.EAHDJECLKDK)
				{
					return false;
				}
				if (pNDAJDEBJND.ODOKBPFAOLH.Count < value.GMOGEMEMEIL)
				{
					return false;
				}
				if (pNDAJDEBJND.PGKIEKHGOOM.Count < value.EAHDJECLKDK * value.GMOGEMEMEIL)
				{
					return false;
				}
			}
			if (dataById.FKIOEOAJBEB != 0)
			{
				FIEDDHHCKGO dataById3 = LKPKEOCIFAI.PPLCBEKFEFF.GetDataById(dataById.FKIOEOAJBEB);
				if (value.IGNBJIHDCCJ.OGHNIAEPJOB)
				{
					return false;
				}
				if (value.IGNBJIHDCCJ.CBLHHMLLKCE < dataById3.PCMMOEJPPCC)
				{
					return false;
				}
				for (int j = 1; j <= dataById3.PCMMOEJPPCC; j++)
				{
					if (value.IGNBJIHDCCJ.CDLGLPAMBLK == null)
					{
						return false;
					}
					if (value.IGNBJIHDCCJ.CDLGLPAMBLK.TryGetValue((uint)j, out var value2))
					{
						if (value2.JMFCMOJBHEO != KLHJMNCGBMI.ICAAEFENACL.BJGOHJAPDKG.Received || value2.KOIOODFPDLJ != KLHJMNCGBMI.ICAAEFENACL.BJGOHJAPDKG.Received)
						{
							return false;
						}
						continue;
					}
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public void EIBLDGOLFLB()
	{
		if (AJFIPIHCGBC == null || !AJFIPIHCGBC.ContainsKey(IGBHLKKABBM().IHCHOJFOAAJ))
		{
			return;
		}
		JGEGFEPOJHO jGEGFEPOJHO = AJFIPIHCGBC[IGBHLKKABBM().IHCHOJFOAAJ];
		Singleton<JIMGANIOJPP>.Instance.FHHFMHNMCJK.KDHIDLDLHCC = jGEGFEPOJHO.JFDEKLMNGEM;
		foreach (NJNAFEPJMCE item in jGEGFEPOJHO.LHDJKGFILEN)
		{
			Singleton<JIMGANIOJPP>.Instance.BLDDPMLABHH(item.GICFPAGICGE, item.FHGFCABIMMN, item.JCDENBABKEK);
		}
		Singleton<JIMGANIOJPP>.Instance.BJAKGHMHIKA(DHKNEDEJOOO: false);
	}

	public void JLMHCBNPNEL(uint EMOAEIIAJCD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Treasure, EMOAEIIAJCD, JJKNCOLEFOO);
	}

	public override void PDMONGPIPCG()
	{
		FCJANODCMOJ();
		Singleton<MessageSystemEx>.Instance.SendMessage(1510u, null);
	}

	public void EFGFADOIDAM(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (CKCACPOPMMM != null && CKCACPOPMMM.IGNBJIHDCCJ.CDLGLPAMBLK.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			AEAPOOJHPNI aEAPOOJHPNI = new AEAPOOJHPNI();
			aEAPOOJHPNI.HADLJHNHFNC = EGMMPPMFOHG;
			if (value.KOIOODFPDLJ == KLHJMNCGBMI.ICAAEFENACL.BJGOHJAPDKG.Unlock)
			{
				MBBHFCONOOP item = new MBBHFCONOOP
				{
					EDNAOAFGODN = MBBHFCONOOP.AHBJOABGOKE.CNCFMAKMOGM.Base,
					BJHIGAPDGBP = IHCHOJFOAAJ
				};
				aEAPOOJHPNI.MNPCIMILNFF.Add(item);
			}
			if (LCICAHPHHMB(EGMMPPMFOHG) && value.JMFCMOJBHEO == KLHJMNCGBMI.ICAAEFENACL.BJGOHJAPDKG.Unlock)
			{
				MBBHFCONOOP item2 = new MBBHFCONOOP
				{
					EDNAOAFGODN = MBBHFCONOOP.AHBJOABGOKE.CNCFMAKMOGM.Advanced,
					BJHIGAPDGBP = IHCHOJFOAAJ
				};
				aEAPOOJHPNI.MNPCIMILNFF.Add(item2);
			}
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aEAPOOJHPNI, JJKNCOLEFOO);
		}
	}

	public uint LGJOEOIMLGJ(uint BBADBPKMNDA)
	{
		uint num = 0u;
		if (!FBACACCCCNN.ContainsKey(BBADBPKMNDA))
		{
			return num;
		}
		uint num2 = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(BBADBPKMNDA).LBCILEGCOFH;
		DBHMABLLBBC dataById = LKPKEOCIFAI.KFPMLHNNPML.GetDataById(num2);
		int num3 = dataById.BLAFCPJENAE.Split(',').Length;
		int num4 = dataById.POHNJCDDOEN.Split(',').Length;
		if (BCIPMLHIBKD(BBADBPKMNDA) >= num3 * num4 && !FBACACCCCNN.get_Item(BBADBPKMNDA).IGNBJIHDCCJ.HAMJLMIFEHJ.LGPEAMJNJIC)
		{
			num++;
		}
		return num;
	}

	public uint OKIFAOFHIFC(uint BBADBPKMNDA, uint IHCHOJFOAAJ)
	{
		if (!FBACACCCCNN.ContainsKey(BBADBPKMNDA))
		{
			return 0u;
		}
		PNDAJDEBJND pNDAJDEBJND = FBACACCCCNN.get_Item(BBADBPKMNDA).IGNBJIHDCCJ.HAMJLMIFEHJ;
		if (pNDAJDEBJND == null)
		{
			return 0u;
		}
		uint num = 0u;
		foreach (KeyValuePair<uint, uint> item in pNDAJDEBJND.PGKIEKHGOOM)
		{
			if (item.Value == IHCHOJFOAAJ)
			{
				num++;
			}
		}
		return num;
	}

	private bool LOIDPNKCLBH(FIEDDHHCKGO PABFPMEAOMH, GLIKMPJCPOJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.IGNBJIHDCCJ.CBLHHMLLKCE < PABFPMEAOMH.PCMMOEJPPCC || !DMLAAAJAFLL.IGNBJIHDCCJ.OGHNIAEPJOB)
		{
			return false;
		}
		foreach (uint item in PABFPMEAOMH.PCILPNCKCPP)
		{
			if (DMLAAAJAFLL.IGNBJIHDCCJ.CDLGLPAMBLK.TryGetValue(item, out var value))
			{
				if (value.KOIOODFPDLJ != KLHJMNCGBMI.ICAAEFENACL.BJGOHJAPDKG.Received || value.JMFCMOJBHEO != KLHJMNCGBMI.ICAAEFENACL.BJGOHJAPDKG.Received)
				{
					return false;
				}
				continue;
			}
			return false;
		}
		return true;
	}

	public string JGCHPKDOECL(uint IHCHOJFOAAJ)
	{
		return JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(IHCHOJFOAAJ).BKAHAMONNIH);
	}

	public uint EOCBJNFMHCP(uint BBADBPKMNDA)
	{
		uint num = 0u;
		if (LKPKEOCIFAI.ILFCLAHACMP.GetDataById(BBADBPKMNDA).LBCILEGCOFH != 0)
		{
			num += FKAKMHDMMIE(BBADBPKMNDA);
			num += MKIAFCFCCIM(BBADBPKMNDA);
			num += LGJOEOIMLGJ(BBADBPKMNDA);
		}
		return num;
	}

	public uint MKIAFCFCCIM(uint BBADBPKMNDA)
	{
		uint num = 0u;
		if (!FBACACCCCNN.ContainsKey(BBADBPKMNDA))
		{
			return num;
		}
		GLIKMPJCPOJ gLIKMPJCPOJ = FBACACCCCNN.get_Item(BBADBPKMNDA);
		for (int i = 1; i <= gLIKMPJCPOJ.EAHDJECLKDK; i++)
		{
			if (!JFKNHONLKFH(BBADBPKMNDA, 1u, (uint)i) && NOOIDGJFIPI(BBADBPKMNDA, (uint)i))
			{
				return num + 1;
			}
		}
		for (int j = 1; j <= gLIKMPJCPOJ.GMOGEMEMEIL; j++)
		{
			if (!JFKNHONLKFH(BBADBPKMNDA, 0u, (uint)j) && GOEBPNGLAGC(BBADBPKMNDA, (uint)j))
			{
				return num + 1;
			}
		}
		return num;
	}

	private uint CKECAGFGGIM(uint MDLJCPCEJCM, uint JNMGEKPDOCF, uint EAHDJECLKDK)
	{
		//IL_0003: Invalid comparison between Unknown and I8
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= (long)(ulong)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ == /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0007: Stack underflow*/^ /*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private void NFNHIBJGAHI(CLGINJLDFFL BPNAMLNEDMJ)
	{
		FBACACCCCNN.Clear();
		foreach (KeyValuePair<uint, CJFLKAICPHL> item in BPNAMLNEDMJ.HIBJAEBKMLM)
		{
			uint key = item.Key;
			CJFLKAICPHL value = item.Value;
			uint num = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(key).LBCILEGCOFH;
			GLIKMPJCPOJ value2;
			if (num != 0)
			{
				DBHMABLLBBC dataById = LKPKEOCIFAI.KFPMLHNNPML.GetDataById(num);
				GLIKMPJCPOJ gLIKMPJCPOJ = new GLIKMPJCPOJ();
				gLIKMPJCPOJ.IGNBJIHDCCJ = value;
				gLIKMPJCPOJ.EAHDJECLKDK = (uint)(dataById?.BLAFCPJENAE.Split(',').Length ?? 0);
				gLIKMPJCPOJ.GMOGEMEMEIL = (uint)(dataById?.POHNJCDDOEN.Split(',').Length ?? 0);
				value2 = gLIKMPJCPOJ;
			}
			else
			{
				value2 = new GLIKMPJCPOJ
				{
					IGNBJIHDCCJ = value,
					EAHDJECLKDK = 0u,
					GMOGEMEMEIL = 0u
				};
			}
			FBACACCCCNN.Add(key, value2);
		}
	}

	public void DBDGJFMOLEF(bool COANFGPBGMC)
	{
		EAINKKNMLJL = COANFGPBGMC;
	}

	private uint PDCGADOMNFC(uint BBADBPKMNDA)
	{
		if (!FBACACCCCNN.ContainsKey(BBADBPKMNDA))
		{
			return 0u;
		}
		if (FBACACCCCNN.get_Item(BBADBPKMNDA).KAOCOPFIBPJ == null)
		{
			FBACACCCCNN.get_Item(BBADBPKMNDA).KAOCOPFIBPJ = new List<uint>();
			LPCMGFDPDOG(BBADBPKMNDA);
		}
		uint num = BCIPMLHIBKD(BBADBPKMNDA);
		if (num >= FBACACCCCNN.get_Item(BBADBPKMNDA).KAOCOPFIBPJ.Count)
		{
			return FBACACCCCNN.get_Item(BBADBPKMNDA).KAOCOPFIBPJ.get_Item(FBACACCCCNN.get_Item(BBADBPKMNDA).KAOCOPFIBPJ.Count - 1);
		}
		return FBACACCCCNN.get_Item(BBADBPKMNDA).KAOCOPFIBPJ.get_Item((int)num);
	}

	public void CNKFNIMNAGJ()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JBHENDKPLFF>(AFKDMDMGOAJ.MsgScGetMiniGameInfo, AJMIAKAGMPI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KBAPCOAGKOE>(AFKDMDMGOAJ.MsgScMiniGameFinish, MAGFHLBDHIP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ENFPODEFFJC>(AFKDMDMGOAJ.MsgScMiniGameStart, JLIMPLIDPIM);
	}

	public OEBNOHPPILG IHKDMJPMDDO()
	{
		if (PHIHKJMFGOD == 0)
		{
			PHIHKJMFGOD = 3001u;
		}
		if (LKLBJHDAJOF == null)
		{
			LKLBJHDAJOF = new MapField<uint, OEBNOHPPILG>();
		}
		if (!LKLBJHDAJOF.ContainsKey(PHIHKJMFGOD))
		{
			LKLBJHDAJOF.Add(PHIHKJMFGOD, LKPKEOCIFAI.GAMIKCAPDJC.GetDataById(PHIHKJMFGOD));
		}
		return LKLBJHDAJOF[PHIHKJMFGOD];
	}

	private void CHNPCPLDGJB(FFPJKLHEHCH BPNAMLNEDMJ)
	{
		if (CKCACPOPMMM == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, KLHJMNCGBMI> item in BPNAMLNEDMJ.CDLGLPAMBLK)
		{
			if (CKCACPOPMMM.IGNBJIHDCCJ.CDLGLPAMBLK.ContainsKey(item.Key))
			{
				if (item.Value.KOIOODFPDLJ != KLHJMNCGBMI.ICAAEFENACL.BJGOHJAPDKG.None)
				{
					CKCACPOPMMM.IGNBJIHDCCJ.CDLGLPAMBLK[item.Key].KOIOODFPDLJ = item.Value.KOIOODFPDLJ;
				}
				CKCACPOPMMM.IGNBJIHDCCJ.CDLGLPAMBLK[item.Key].JMFCMOJBHEO = item.Value.JMFCMOJBHEO;
			}
			else
			{
				CKCACPOPMMM.IGNBJIHDCCJ.CDLGLPAMBLK.Add(item.Key, item.Value);
			}
		}
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/Treasure";
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		return 0 + MCLDMFFMAJD(BBADBPKMNDA) + EOCBJNFMHCP(BBADBPKMNDA);
	}

	private void LPCMGFDPDOG(uint BBADBPKMNDA)
	{
		if (!FBACACCCCNN.ContainsKey(BBADBPKMNDA))
		{
			return;
		}
		uint num = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(BBADBPKMNDA).LBCILEGCOFH;
		string[] array = LKPKEOCIFAI.KFPMLHNNPML.GetDataById(num).FDPAFMFPAEM.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			int num2 = int.Parse(array2[0]);
			int item = int.Parse(array2[1]);
			for (int j = 0; j < num2; j++)
			{
				FBACACCCCNN.get_Item(BBADBPKMNDA).KAOCOPFIBPJ.Add((uint)item);
			}
			if (num2 == 0)
			{
				FBACACCCCNN.get_Item(BBADBPKMNDA).KAOCOPFIBPJ.Add((uint)item);
			}
		}
	}

	public int KBAJPJKPKJA(uint BBADBPKMNDA, uint JFDBEBMJNEE)
	{
		if (!FBACACCCCNN.ContainsKey(BBADBPKMNDA))
		{
			return -1;
		}
		PNDAJDEBJND pNDAJDEBJND = FBACACCCCNN.get_Item(BBADBPKMNDA).IGNBJIHDCCJ.HAMJLMIFEHJ;
		if (pNDAJDEBJND == null)
		{
			return -1;
		}
		if (pNDAJDEBJND.PGKIEKHGOOM.TryGetValue(JFDBEBMJNEE, out var value))
		{
			return (int)value;
		}
		return -1;
	}

	public uint PCMDHFCFMHC(uint BBADBPKMNDA)
	{
		if (!FBACACCCCNN.ContainsKey(BBADBPKMNDA))
		{
			return 0u;
		}
		return FBACACCCCNN.get_Item(BBADBPKMNDA).IGNBJIHDCCJ.CBLHHMLLKCE;
	}

	public bool HMCAMIAPLCE(uint BBADBPKMNDA)
	{
		return FBACACCCCNN.ContainsKey(BBADBPKMNDA);
	}

	public uint NCFECPAOMHA(uint BBADBPKMNDA)
	{
		uint result = 0u;
		if (!FBACACCCCNN.ContainsKey(BBADBPKMNDA))
		{
			return 0u;
		}
		foreach (KeyValuePair<uint, KLHJMNCGBMI> item in FBACACCCCNN.get_Item(BBADBPKMNDA).IGNBJIHDCCJ.CDLGLPAMBLK)
		{
			if (item.Value.KOIOODFPDLJ == KLHJMNCGBMI.ICAAEFENACL.BJGOHJAPDKG.Unlock || (LCICAHPHHMB(BBADBPKMNDA) && item.Value.JMFCMOJBHEO == KLHJMNCGBMI.ICAAEFENACL.BJGOHJAPDKG.Unlock))
			{
				result = 1u;
				break;
			}
		}
		return result;
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LPMJBJNIIGE();
	}

	public void OBCPAFEEJMH(uint BBADBPKMNDA)
	{
		if (FBACACCCCNN.TryGetValue(BBADBPKMNDA, out CKCACPOPMMM))
		{
			EGMMPPMFOHG = BBADBPKMNDA;
		}
	}

	public void ICGFLMPONGC(uint IHCHOJFOAAJ, uint CFPDINLKEEA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KEFDIGHBOBB kEFDIGHBOBB = new KEFDIGHBOBB();
		kEFDIGHBOBB.BJHIGAPDGBP = IHCHOJFOAAJ;
		kEFDIGHBOBB.OOPCDMFNNIE = CFPDINLKEEA;
		if (CFPDINLKEEA > NLGINKFOHMB().JPHBINHCMEL)
		{
			EAINKKNMLJL = true;
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kEFDIGHBOBB, JJKNCOLEFOO);
	}

	public string MEAGMEGFMFJ(uint IHCHOJFOAAJ)
	{
		return JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(IHCHOJFOAAJ).OMIBMHHMEMM);
	}

	public void MAGFHLBDHIP(KBAPCOAGKOE IHIJNGMLPPK)
	{
		DOBPJKAEKBP = IHIJNGMLPPK.DOBPJKAEKBP;
	}

	public void IFCMKDKDMIM(List<uint> EMOAEIIAJCD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (EMOAEIIAJCD != null && EMOAEIIAJCD.Count != 0)
		{
			Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityBingo, EMOAEIIAJCD.ToArray(), JJKNCOLEFOO);
		}
	}

	public uint ONBILKACIJN(uint BBADBPKMNDA, uint IHCHOJFOAAJ, uint AJNPHCGIAKE)
	{
		if (!FBACACCCCNN.ContainsKey(BBADBPKMNDA))
		{
			return 0u;
		}
		if (AJNPHCGIAKE == 1 && !LCICAHPHHMB(BBADBPKMNDA))
		{
			return 0u;
		}
		if (FBACACCCCNN.get_Item(BBADBPKMNDA).IGNBJIHDCCJ.CDLGLPAMBLK.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			switch ((AJNPHCGIAKE == 0) ? value.KOIOODFPDLJ : value.JMFCMOJBHEO)
			{
			case KLHJMNCGBMI.ICAAEFENACL.BJGOHJAPDKG.None:
				return 0u;
			case KLHJMNCGBMI.ICAAEFENACL.BJGOHJAPDKG.Unlock:
				return 1u;
			case KLHJMNCGBMI.ICAAEFENACL.BJGOHJAPDKG.Received:
				return 2u;
			}
		}
		return 0u;
	}

	public ENAIMFJPCBI NLGINKFOHMB()
	{
		if (DOBPJKAEKBP == null)
		{
			DOBPJKAEKBP = new ENAIMFJPCBI();
			DOBPJKAEKBP.DHJGDEJOFCP = 10u;
			DOBPJKAEKBP.JPHBINHCMEL = 200u;
			DOBPJKAEKBP.LPCLHAAFECG = 300u;
		}
		return DOBPJKAEKBP;
	}

	public void NMMFDNLAALK(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HPNHPMBPBIK hPNHPMBPBIK = new HPNHPMBPBIK();
		hPNHPMBPBIK.BJHIGAPDGBP = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hPNHPMBPBIK, JJKNCOLEFOO);
	}

	public override void FCJANODCMOJ()
	{
		MIMCMGNBLCI dKMPBDOFJNA = new MIMCMGNBLCI();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
	}

	public bool CHHEAKIGKPM(uint BBADBPKMNDA)
	{
		uint num = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(BBADBPKMNDA).FKIOEOAJBEB;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PPLCBEKFEFF.GetDataById(num).NCJEBBJBGDG;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint hDBFGMFFHOE = repeatedField[i];
			if (Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(23u, hDBFGMFFHOE) == 1)
			{
				return true;
			}
		}
		return false;
	}

	public uint MCLDMFFMAJD(uint BBADBPKMNDA)
	{
		uint num = 0u;
		if (LKPKEOCIFAI.ILFCLAHACMP.GetDataById(BBADBPKMNDA).FKIOEOAJBEB != 0)
		{
			num += NCFECPAOMHA(BBADBPKMNDA);
			num += KCALGMINMLD(BBADBPKMNDA);
		}
		return num;
	}
}
