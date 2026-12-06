using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;

public class CHBCOICEBKF : Singleton<CHBCOICEBKF>
{
	public const int LNNGKPDEGNH = 6;

	public const int FICNPLALMAI = 3;

	public RepeatedField<uint> HFADAPIOGHP = new RepeatedField<uint>();

	public uint HKCFDGJBEHK;

	public RepeatedField<ALFOOBAFOFO> GDGPGPFDLCE = new RepeatedField<ALFOOBAFOFO>();

	private RepeatedField<uint> MMNAKEJIHPL = new RepeatedField<uint>();

	public uint LKMOLMMJKFB;

	private string BNMEHMKOFCA = "Support_New_{0}";

	public void HIEEPMPIBJD()
	{
		HFADAPIOGHP.Clear();
		GDGPGPFDLCE.Clear();
		HKCFDGJBEHK = 0u;
	}

	private void BJPKFKCIMHI(PFPHHNJINIC BPNAMLNEDMJ)
	{
		LKMOLMMJKFB = BPNAMLNEDMJ.BJHIGAPDGBP;
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(820046));
		Singleton<MessageSystemEx>.Instance.SendMessage(29103u);
	}

	public ALFOOBAFOFO DMGLCPKIPOI(int IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ <= 0)
		{
			IHCHOJFOAAJ = 1;
		}
		if (GDGPGPFDLCE.Count < LKPKEOCIFAI.DCFFKEDABGN.HJEIEMAONMA)
		{
			for (int i = GDGPGPFDLCE.Count; i < LKPKEOCIFAI.DCFFKEDABGN.HJEIEMAONMA; i++)
			{
				ALFOOBAFOFO item = new ALFOOBAFOFO();
				GDGPGPFDLCE.Add(item);
				IHMCAOJECOH(i + 1);
			}
		}
		return GDGPGPFDLCE[IHCHOJFOAAJ - 1];
	}

	public bool PIAGEBICPJL(uint LIIAEDJDEMG)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.SupportNew))
		{
			return false;
		}
		foreach (uint item in HFADAPIOGHP)
		{
			JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(item);
			if (PGCDLFJOLEL.OOCOIBFDPPE(CKMOOLIJCEI(item)) == 1 && dataById.IKOCPECAIFO == LIIAEDJDEMG)
			{
				return true;
			}
		}
		return false;
	}

	public void EDJIKOADBEB(int JONOLPJOCKG, ALFOOBAFOFO DMLAAAJAFLL, List<uint> FFHDDHGGKAK, FPMEMJGMAJF PJOEPJLIBJB = null)
	{
		JBHDMDICEMJ jBHDMDICEMJ = new JBHDMDICEMJ();
		jBHDMDICEMJ.BJHIGAPDGBP = (uint)JONOLPJOCKG;
		foreach (uint item in FFHDDHGGKAK)
		{
			jBHDMDICEMJ.EOGCOOPNJFA.Add(item, DMLAAAJAFLL.EOGCOOPNJFA[item]);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jBHDMDICEMJ, PJOEPJLIBJB);
	}

	public static uint JBCNKNKJOKK(uint JJDBINEHHEK)
	{
		uint num = 0u;
		LKPKEOCIFAI.PNGAGLFCDNH.ForcePreLoadAll();
		foreach (IHLEIOAGHII item in LKPKEOCIFAI.PNGAGLFCDNH.GetList())
		{
			if (item.DOOMPPCCIDO <= JJDBINEHHEK)
			{
				num++;
			}
		}
		return num;
	}

	public static uint LLOINEDEIFM(uint JNBGDIEACLI, uint KKNJLNOCKJM)
	{
		uint num = 0u;
		uint num2;
		for (num2 = JNBGDIEACLI; num2 <= LKPKEOCIFAI.DCFFKEDABGN.HHLIIOFCJDL - 1; num2++)
		{
			CHFOGBEOHIK dataById = LKPKEOCIFAI.JDEKCBANFGA.GetDataById(num2);
			if (dataById != null)
			{
				if (num + dataById.LDGIGHCJCIM > KKNJLNOCKJM)
				{
					return num2;
				}
				num += dataById.LDGIGHCJCIM;
			}
		}
		return num2;
	}

	private void GHKNKHFPLDM(FHAPIMEDNLB BPNAMLNEDMJ)
	{
		EIMCGCHFEJM eIMCGCHFEJM = DMGLCPKIPOI((int)BPNAMLNEDMJ.BJHIGAPDGBP).GBAGPFHFPKB((int)BPNAMLNEDMJ.DMNFLGOJGPC);
		eIMCGCHFEJM.BBMCDCFNJII.Clear();
		foreach (uint item in BPNAMLNEDMJ.BBMCDCFNJII)
		{
			eIMCGCHFEJM.BBMCDCFNJII.Add(item);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(29103u);
	}

	public void DMICGAEJLJB(uint IHCHOJFOAAJ, bool LDANIOHHOLC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FNHKMCCLDCL dKMPBDOFJNA = new FNHKMCCLDCL
		{
			BJHIGAPDGBP = IHCHOJFOAAJ,
			KJIOCDDHIAP = LDANIOHHOLC
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void EBEJCIEPCJA(HHBANJMECIJ BPNAMLNEDMJ)
	{
		HFADAPIOGHP = BPNAMLNEDMJ.FLIHNEFIFAA;
		Singleton<MessageSystemEx>.Instance.SendMessage(29103u);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public bool LKJGOGNOCBB()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Supportteam))
		{
			return false;
		}
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100079) == 0)
		{
			return false;
		}
		if (!HOMJKCMHFCE.LCKCNCHCODK(0u, HOMJKCMHFCE.AMIMOHLAOML.SupportTeam))
		{
			return false;
		}
		if (Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.SupportNew))
		{
			foreach (uint item in HFADAPIOGHP)
			{
				if (PGCDLFJOLEL.OOCOIBFDPPE(CKMOOLIJCEI(item)) == 1)
				{
					return true;
				}
			}
		}
		if (Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI((int)Singleton<CHBCOICEBKF>.Instance.LKMOLMMJKFB).CGMDPKALIEO())
		{
			return true;
		}
		if (AIFENDEHCOM())
		{
			return true;
		}
		return false;
	}

	public void IHMCAOJECOH(ALFOOBAFOFO GBHGCBDFLID)
	{
		for (uint num = 1u; num <= 6; num++)
		{
			if (!GBHGCBDFLID.EOGCOOPNJFA.ContainsKey(num))
			{
				GBHGCBDFLID.EOGCOOPNJFA.Add(num, new BJKMPACKABD());
			}
			RepeatedField<uint> repeatedField = GBHGCBDFLID.EOGCOOPNJFA[num].MBGFAMDIEBJ;
			if (repeatedField.Count < 7)
			{
				for (int i = repeatedField.Count; i < 7; i++)
				{
					repeatedField.Add(0u);
				}
			}
		}
		if (GBHGCBDFLID.FIIBMIKDFLK.Count < 3)
		{
			for (int j = GBHGCBDFLID.FIIBMIKDFLK.Count; j < 3; j++)
			{
				GBHGCBDFLID.FIIBMIKDFLK.Add(0u);
			}
		}
		for (int k = 1; k <= 3; k++)
		{
			if (GBHGCBDFLID.FIIBMIKDFLK[k - 1] != 0 && Singleton<CDKEAIBCBLG>.Instance.HOELKAKAAKO(GBHGCBDFLID.FIIBMIKDFLK[k - 1]) == null)
			{
				LoggerHelper.Error("编队有不存在芯片" + GBHGCBDFLID.FIIBMIKDFLK[k - 1]);
				GBHGCBDFLID.FIIBMIKDFLK[k - 1] = 0u;
			}
		}
	}

	public void FCBGOGAEBGB()
	{
		if (HOMJKCMHFCE.LCKCNCHCODK(0u, HOMJKCMHFCE.AMIMOHLAOML.SupportTeam) && Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100079) != 0)
		{
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new KMIOKIOBALD());
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new EPFICCKLGFJ());
		}
	}

	private void KBHCEEMNHMO(FDPOAIOCEGB BPNAMLNEDMJ)
	{
		GDGPGPFDLCE[(int)(BPNAMLNEDMJ.BJHIGAPDGBP - 1)] = BPNAMLNEDMJ.JICKNHBFFIB;
		IHMCAOJECOH((int)BPNAMLNEDMJ.BJHIGAPDGBP);
		Singleton<MessageSystemEx>.Instance.SendMessage(29103u);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	private void NOJCFNMPDFG(FCAHPEGFNOM BPNAMLNEDMJ)
	{
		uint hKCFDGJBEHK = HKCFDGJBEHK;
		HKCFDGJBEHK = BPNAMLNEDMJ.FAPKFNKKECK;
		Singleton<MessageSystemEx>.Instance.SendMessage(29103u);
		Singleton<MessageSystemEx>.Instance.SendMessage(29105u, hKCFDGJBEHK);
	}

	public uint KLLHPLHJGPG()
	{
		return LFKFHLPDIHK(HKCFDGJBEHK);
	}

	private void GLOGCNNBKKK(ILOLOFOMLMK BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ.KJIOCDDHIAP)
		{
			if (!MMNAKEJIHPL.Contains(BPNAMLNEDMJ.BJHIGAPDGBP))
			{
				MMNAKEJIHPL.Add(BPNAMLNEDMJ.BJHIGAPDGBP);
			}
		}
		else
		{
			MMNAKEJIHPL.Remove(BPNAMLNEDMJ.BJHIGAPDGBP);
		}
	}

	public bool MBJLCCMOIJI(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ == 0)
		{
			return false;
		}
		return MMNAKEJIHPL.Contains(IHCHOJFOAAJ);
	}

	public void FNMJGFCLALK(uint IHCHOJFOAAJ, uint INBEPFFJIJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ODENCGMJJPH dKMPBDOFJNA = new ODENCGMJJPH
		{
			BJHIGAPDGBP = IHCHOJFOAAJ,
			JKENLDIFGDP = INBEPFFJIJG
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public static List<uint> JOHNBBIBBNC(uint JJDBINEHHEK)
	{
		List<uint> list = new List<uint>();
		MapField<uint, uint> mapField = LKPKEOCIFAI.DCFFKEDABGN.PMKEOLFIDEI;
		for (int i = 1; i <= 6; i++)
		{
			if (mapField.ContainsKey((uint)i))
			{
				list.Add(mapField[(uint)i]);
			}
			else
			{
				list.Add(0u);
			}
		}
		for (int j = 1; j <= JJDBINEHHEK; j++)
		{
			CHFOGBEOHIK dataById = LKPKEOCIFAI.JDEKCBANFGA.GetDataById(j);
			if (dataById != null && dataById.PLDNADKNAIA == 1 && dataById.EJKJLCMALOO.Count >= 2)
			{
				uint num = dataById.EJKJLCMALOO[0];
				uint num2 = dataById.EJKJLCMALOO[1];
				if (num != 0 && num <= 6)
				{
					list.get_Item((int)(num - 1)) += num2;
				}
			}
		}
		return list;
	}

	private void CGBGKFLJNLG(FKEBAJCHBML BPNAMLNEDMJ)
	{
		PDMPJIFHBEJ pDMPJIFHBEJ = BPNAMLNEDMJ.KKMEBCKILNE;
		GDGPGPFDLCE = pDMPJIFHBEJ.AEFJFPLMFGH;
		for (int i = 0; i < GDGPGPFDLCE.Count; i++)
		{
			IHMCAOJECOH(i + 1);
		}
		HKCFDGJBEHK = pDMPJIFHBEJ.GONIKGJDNIG;
		MMNAKEJIHPL = pDMPJIFHBEJ.NGLIEHDDKGI;
		LKMOLMMJKFB = pDMPJIFHBEJ.CHEGOANNDAA;
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		Singleton<MessageSystemEx>.Instance.SendMessage(29103u);
	}

	public static uint LMJAEIHNLPL(uint JJDBINEHHEK)
	{
		uint num = 0u;
		LKPKEOCIFAI.BBMLAIOMPGN.ForcePreLoadAll();
		foreach (PGGOGJLNCOD item in LKPKEOCIFAI.BBMLAIOMPGN.GetList())
		{
			if (item.DOOMPPCCIDO <= JJDBINEHHEK)
			{
				num++;
			}
		}
		return num;
	}

	public void EHLNHCEOLPH(uint LBNJMLEIKEO, uint BLGJDHINIAM, List<uint> ECBCNGFNLMP)
	{
		CHIEEPLBMKE cHIEEPLBMKE = new CHIEEPLBMKE();
		cHIEEPLBMKE.BJHIGAPDGBP = LBNJMLEIKEO;
		cHIEEPLBMKE.DMNFLGOJGPC = BLGJDHINIAM;
		for (int i = 0; i < ECBCNGFNLMP.Count; i++)
		{
			cHIEEPLBMKE.BBMCDCFNJII.Add(ECBCNGFNLMP.get_Item(i));
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cHIEEPLBMKE);
	}

	private void HFOOMPFDHLL(JEGCIEEIFPA BPNAMLNEDMJ)
	{
	}

	public void CJOBCCAOMJF(uint PHBNMLDOHAM)
	{
		if (HKCFDGJBEHK == 0)
		{
			LoggerHelper.Error("当前支援等级为0，无法升级");
			return;
		}
		NEHPMDKDJKM dKMPBDOFJNA = new NEHPMDKDJKM
		{
			FAPKFNKKECK = PHBNMLDOHAM
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
	}

	public void GCHAJHPCEHO(uint JONOLPJOCKG, uint GNJBJFIDANB, uint LIIAEDJDEMG)
	{
		ALFOOBAFOFO aLFOOBAFOFO = DMGLCPKIPOI((int)JONOLPJOCKG);
		aLFOOBAFOFO.FIIBMIKDFLK[(int)(LIIAEDJDEMG - 1)] = GNJBJFIDANB;
		GCHAJHPCEHO(JONOLPJOCKG, aLFOOBAFOFO.FIIBMIKDFLK);
	}

	public static uint LGLJJILJEDC(uint JNBGDIEACLI, uint BCKJAFJBHIA)
	{
		if (BCKJAFJBHIA <= JNBGDIEACLI)
		{
			return 0u;
		}
		uint num = 0u;
		for (uint num2 = JNBGDIEACLI; num2 < BCKJAFJBHIA && num2 < LKPKEOCIFAI.DCFFKEDABGN.HHLIIOFCJDL; num2++)
		{
			CHFOGBEOHIK dataById = LKPKEOCIFAI.JDEKCBANFGA.GetDataById(num2);
			if (dataById != null)
			{
				num += dataById.GOLBJICPKEE;
			}
		}
		return num;
	}

	public void NMNFGPPIJIH(uint LBNJMLEIKEO, uint BLGJDHINIAM, uint CABMHIFLLGP)
	{
		FINENCFLCAI fINENCFLCAI = new FINENCFLCAI();
		fINENCFLCAI.BJHIGAPDGBP = LBNJMLEIKEO;
		fINENCFLCAI.DMNFLGOJGPC = BLGJDHINIAM;
		fINENCFLCAI.HMLOCELPAKD = CABMHIFLLGP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fINENCFLCAI);
	}

	public bool AIFENDEHCOM()
	{
		if (LKPKEOCIFAI.DCFFKEDABGN.HHLIIOFCJDL <= HKCFDGJBEHK)
		{
			return false;
		}
		uint iHCHOJFOAAJ = LKPKEOCIFAI.DCFFKEDABGN.JEFMOHBLKHP;
		int num = (int)LGLJJILJEDC(HKCFDGJBEHK, HKCFDGJBEHK + 1);
		return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L) >= num;
	}

	public static uint CAOMDAFBEIF(uint BEOCHHNCGCI, uint NCPBCEHJJOA)
	{
		uint num = 0u;
		for (uint num2 = BEOCHHNCGCI; num2 <= NCPBCEHJJOA; num2++)
		{
			CHFOGBEOHIK dataById = LKPKEOCIFAI.JDEKCBANFGA.GetDataById(num2);
			if (dataById == null)
			{
				break;
			}
			if (dataById.PLDNADKNAIA == 3)
			{
				num++;
			}
		}
		return num;
	}

	private void CDLEFDOENGN(IEPCCEMJEHN BPNAMLNEDMJ)
	{
		ALFOOBAFOFO aLFOOBAFOFO = DMGLCPKIPOI((int)BPNAMLNEDMJ.BJHIGAPDGBP);
		aLFOOBAFOFO.FIIBMIKDFLK.Clear();
		for (int i = 1; i <= 3; i++)
		{
			if (BPNAMLNEDMJ.FIIBMIKDFLK.Count >= i)
			{
				aLFOOBAFOFO.FIIBMIKDFLK.Add(BPNAMLNEDMJ.FIIBMIKDFLK[i - 1]);
			}
			else
			{
				aLFOOBAFOFO.FIIBMIKDFLK.Add(0u);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(29103u);
		Singleton<JPNCPBHPNLA>.Instance.LCJFACMOJJA();
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	private void IHMCAOJECOH(int IHCHOJFOAAJ)
	{
		ALFOOBAFOFO gBHGCBDFLID = DMGLCPKIPOI(IHCHOJFOAAJ);
		IHMCAOJECOH(gBHGCBDFLID);
	}

	private void EMNJKOIPPEO(DOLLIFDOGCD BPNAMLNEDMJ)
	{
		DMGLCPKIPOI((int)BPNAMLNEDMJ.BJHIGAPDGBP).MOLMKCBPIAH = BPNAMLNEDMJ.MOLMKCBPIAH;
		Singleton<MessageSystemEx>.Instance.SendMessage(29103u);
	}

	public static uint IDKCKGPMFJI(uint JJDBINEHHEK, uint KFFADGEBFCD)
	{
		MapField<uint, uint> mapField = LKPKEOCIFAI.DCFFKEDABGN.PMKEOLFIDEI;
		uint num = 0u;
		if (mapField.ContainsKey(KFFADGEBFCD))
		{
			num = mapField[KFFADGEBFCD];
		}
		for (int i = 1; i <= JJDBINEHHEK; i++)
		{
			CHFOGBEOHIK dataById = LKPKEOCIFAI.JDEKCBANFGA.GetDataById(i);
			if (dataById == null)
			{
				break;
			}
			if (dataById.PLDNADKNAIA == 1 && dataById.EJKJLCMALOO.Count >= 2)
			{
				uint num2 = dataById.EJKJLCMALOO[0];
				uint num3 = dataById.EJKJLCMALOO[1];
				if (num2 == KFFADGEBFCD)
				{
					num += num3;
				}
			}
		}
		return num;
	}

	private void LAHHLLDPDLA(GFPEGPJBDKL BPNAMLNEDMJ)
	{
		HFADAPIOGHP.Add(BPNAMLNEDMJ.HMLOCELPAKD);
		PGCDLFJOLEL.JLMFMPLFJFL(CKMOOLIJCEI(BPNAMLNEDMJ.HMLOCELPAKD), 1);
		Singleton<MessageSystemEx>.Instance.SendMessage(29103u);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public void GCHAJHPCEHO(uint JONOLPJOCKG, RepeatedField<uint> CJNGNFKPNBF)
	{
		CADACIJLAON cADACIJLAON = new CADACIJLAON();
		cADACIJLAON.BJHIGAPDGBP = JONOLPJOCKG;
		cADACIJLAON.GLCJPOOMAGH.Clear();
		cADACIJLAON.GLCJPOOMAGH.AddRange(CJNGNFKPNBF);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cADACIJLAON);
	}

	private void MIIJHAFFLJL(OMKCLLCOMIL BPNAMLNEDMJ)
	{
		ALFOOBAFOFO aLFOOBAFOFO = DMGLCPKIPOI((int)BPNAMLNEDMJ.BJHIGAPDGBP);
		foreach (KeyValuePair<uint, BJKMPACKABD> item in BPNAMLNEDMJ.EOGCOOPNJFA)
		{
			uint key = item.Key;
			aLFOOBAFOFO.EOGCOOPNJFA[key] = item.Value;
		}
		IHMCAOJECOH((int)BPNAMLNEDMJ.BJHIGAPDGBP);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		Singleton<MessageSystemEx>.Instance.SendMessage(29103u);
	}

	public string CKMOOLIJCEI(uint IHCHOJFOAAJ)
	{
		return string.Format(BNMEHMKOFCA, IHCHOJFOAAJ);
	}

	public static List<string> JNOPEKBBKIG(uint BEOCHHNCGCI, uint NCPBCEHJJOA)
	{
		List<string> list = new List<string>();
		for (uint num = BEOCHHNCGCI; num <= NCPBCEHJJOA; num++)
		{
			CHFOGBEOHIK dataById = LKPKEOCIFAI.JDEKCBANFGA.GetDataById(num);
			if (dataById == null)
			{
				break;
			}
			if (dataById.PLDNADKNAIA == 3)
			{
				list.Add(JPKBLHJDOAI.MEKONCAOKFG(dataById.JNKJGPLPKNN));
			}
		}
		return list;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FKEBAJCHBML>(AFKDMDMGOAJ.MsgScSupportRoomInfo, CGBGKFLJNLG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HHBANJMECIJ>(AFKDMDMGOAJ.MsgScSupportTeams, EBEJCIEPCJA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GFPEGPJBDKL>(AFKDMDMGOAJ.MsgScNewSupportTeam, LAHHLLDPDLA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DOLLIFDOGCD>(AFKDMDMGOAJ.MsgScSupportFormationModifyName, EMNJKOIPPEO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FDPOAIOCEGB>(AFKDMDMGOAJ.MsgScSupportFormationModify, KBHCEEMNHMO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FHAPIMEDNLB>(AFKDMDMGOAJ.MsgScSupportFormationAmmunitionSequence, GHKNKHFPLDM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FCAHPEGFNOM>(AFKDMDMGOAJ.MsgScSupportRoomUpgrade, NOJCFNMPDFG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OMKCLLCOMIL>(AFKDMDMGOAJ.MsgScSupportFormationModifyBaseChip, MIIJHAFFLJL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IEPCCEMJEHN>(AFKDMDMGOAJ.MsgScSupportFormationModifyCoreChip, CDLEFDOENGN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PFPHHNJINIC>(AFKDMDMGOAJ.MsgScSupportFormationSetBattleFormationId, BJPKFKCIMHI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ILOLOFOMLMK>(AFKDMDMGOAJ.MsgScSupportAmmunitionAuto, GLOGCNNBKKK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JEGCIEEIFPA>(AFKDMDMGOAJ.MsgScSupportAmmunitionCompose, HFOOMPFDHLL);
		Singleton<MessageSystemEx>.Instance.AddListener(1045u, AHHLOJLFPGH);
	}

	public void EJNCHMMPFMB(uint JONOLPJOCKG)
	{
		BIMEAPNKAMI bIMEAPNKAMI = new BIMEAPNKAMI();
		bIMEAPNKAMI.BJHIGAPDGBP = JONOLPJOCKG;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bIMEAPNKAMI);
	}

	private void AHHLOJLFPGH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null && DKMPBDOFJNA.NGKDJOAJPGD != null && DKMPBDOFJNA.NGKDJOAJPGD is uint && (uint)DKMPBDOFJNA.NGKDJOAJPGD == 48001)
		{
			Singleton<CDKEAIBCBLG>.Instance.MDLDIHCANJM();
			FCBGOGAEBGB();
		}
	}

	public static uint LFKFHLPDIHK(uint JJDBINEHHEK)
	{
		uint num = LKPKEOCIFAI.DCFFKEDABGN.IEGAJMOONLF;
		for (int i = 1; i <= JJDBINEHHEK; i++)
		{
			CHFOGBEOHIK dataById = LKPKEOCIFAI.JDEKCBANFGA.GetDataById(i);
			if (dataById == null)
			{
				break;
			}
			if (dataById.PLDNADKNAIA == 2 && dataById.EJKJLCMALOO.Count >= 1)
			{
				num += dataById.EJKJLCMALOO[0];
			}
		}
		return num;
	}

	public void OPIGOJIPLLJ(uint JONOLPJOCKG, string LOFOELMBDBM)
	{
		DIBONHOMNAF dIBONHOMNAF = new DIBONHOMNAF();
		dIBONHOMNAF.BJHIGAPDGBP = JONOLPJOCKG;
		dIBONHOMNAF.MOLMKCBPIAH = LOFOELMBDBM;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dIBONHOMNAF);
	}
}
