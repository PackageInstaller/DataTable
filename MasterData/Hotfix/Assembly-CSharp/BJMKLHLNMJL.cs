using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class BJMKLHLNMJL : Singleton<BJMKLHLNMJL>
{
	private Dictionary<uint, EAIMDDBJIDF> IHDBJFHHCON = new Dictionary<uint, EAIMDDBJIDF>();

	private Dictionary<uint, DIFKADAFDDC> BBFGMHBPPAH = new Dictionary<uint, DIFKADAFDDC>();

	private List<uint> KEMLHIMLDLE = new List<uint>();

	private Dictionary<uint, EAIMDDBJIDF> EAMNIMHLGAF = new Dictionary<uint, EAIMDDBJIDF>();

	public const string EMLDGDEMDLC = "_ServiceCenterKey_";

	private Dictionary<uint, DPIFLCBMLJE> GIBCMONIKNB = new Dictionary<uint, DPIFLCBMLJE>();

	private DPIFLCBMLJE KHPGBCAFBKK;

	public DPIFLCBMLJE DPGJBMPAPLL => KHPGBCAFBKK;

	private int KNCJNOJLPII(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		return (int)(IANNGGPILMD() + PENLFIBNPCG());
	}

	public void KMNODLGBOFE(uint CDIPFANGEPI, uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CMAMAFJLCOL cMAMAFJLCOL = new CMAMAFJLCOL();
		cMAMAFJLCOL.NLCEOGLCJCH = CDIPFANGEPI;
		cMAMAFJLCOL.BJHIGAPDGBP = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cMAMAFJLCOL, JJKNCOLEFOO);
		if (IHDBJFHHCON.ContainsKey(CDIPFANGEPI) && IHDBJFHHCON.get_Item(CDIPFANGEPI).JPDMBBLKAOK.ContainsKey(IHCHOJFOAAJ))
		{
			IHDBJFHHCON.get_Item(CDIPFANGEPI).JPDMBBLKAOK[IHCHOJFOAAJ] = true;
		}
		if (CDIPFANGEPI == 40)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1610u, null);
		}
		LODOBBAAKEO(CDIPFANGEPI);
		if (CDIPFANGEPI == 336 || CDIPFANGEPI == 335)
		{
			MCJNBJDDAAA();
		}
	}

	public bool FLKLPEABHJM(uint PAPJDGEPNMB, uint JJHIEGJDPCP)
	{
		if (!IHDBJFHHCON.ContainsKey(PAPJDGEPNMB))
		{
			return false;
		}
		if (!IHDBJFHHCON.get_Item(PAPJDGEPNMB).JPDMBBLKAOK.ContainsKey(JJHIEGJDPCP))
		{
			return false;
		}
		return IHDBJFHHCON.get_Item(PAPJDGEPNMB).JPDMBBLKAOK[JJHIEGJDPCP];
	}

	public bool GHPEBCJGJOO(uint GILKJABBCCK)
	{
		EAIMDDBJIDF eAIMDDBJIDF = MFLEFIDAANF(4u);
		if (eAIMDDBJIDF == null)
		{
			return false;
		}
		if (eAIMDDBJIDF.JPDMBBLKAOK.ContainsKey(GILKJABBCCK))
		{
			return true;
		}
		return false;
	}

	public void LIBFMANILDJ(FMFINNOHMEA OKHOMCJPDIN, BEKOAPLJOFP POBDJENGCIB)
	{
		HBNAENDIDKG hBNAENDIDKG = HOMJKCMHFCE.NMLFEMACNPN(OKHOMCJPDIN.BAMMBAKKOPD);
		if (POBDJENGCIB != null)
		{
			Animator component = POBDJENGCIB.LLJMDMEOLKJ.GetComponent<Animator>();
			RuntimeAnimatorController runtimeAnimatorController = null;
			string cLPIBAHMDDP = hBNAENDIDKG.FPGEFLMBLHH + "/" + hBNAENDIDKG.FPGEFLMBLHH + "_Costume0" + OKHOMCJPDIN.CKGCAOMHEGM;
			runtimeAnimatorController = Singleton<JIHMNDGPNMF>.Instance.GIEPMGHIEPE(cLPIBAHMDDP, hBNAENDIDKG.FPGEFLMBLHH + "_Costume0" + OKHOMCJPDIN.CKGCAOMHEGM);
			if (component != null && runtimeAnimatorController != null)
			{
				component.runtimeAnimatorController = runtimeAnimatorController;
			}
			else
			{
				LoggerHelper.Error("载入动画资源 错误！");
			}
		}
		else
		{
			LoggerHelper.Error("载入模型为空");
		}
	}

	private void PDJOENGCGJE(HGPBOPPFOMJ DCAPJGFNDFA)
	{
		uint num = DCAPJGFNDFA.NLCEOGLCJCH;
		if (IHDBJFHHCON.ContainsKey(num))
		{
			IHDBJFHHCON.get_Item(num).JPDMBBLKAOK.Add(DCAPJGFNDFA.BJHIGAPDGBP, value: true);
			KEMLHIMLDLE.Add(DCAPJGFNDFA.BJHIGAPDGBP);
		}
		else
		{
			EAIMDDBJIDF eAIMDDBJIDF = new EAIMDDBJIDF();
			eAIMDDBJIDF.NLCEOGLCJCH = num;
			eAIMDDBJIDF.JPDMBBLKAOK.Add(DCAPJGFNDFA.BJHIGAPDGBP, value: true);
			IHDBJFHHCON.set_Item(num, eAIMDDBJIDF);
			KEMLHIMLDLE.Add(DCAPJGFNDFA.BJHIGAPDGBP);
		}
		if (BBFGMHBPPAH.ContainsKey(num))
		{
			BBFGMHBPPAH.get_Item(num).JPDMBBLKAOK.Add(DCAPJGFNDFA.BJHIGAPDGBP, DCAPJGFNDFA.LCBBKGPGDGG);
		}
		else
		{
			DIFKADAFDDC dIFKADAFDDC = new DIFKADAFDDC();
			dIFKADAFDDC.JPDMBBLKAOK.Add(DCAPJGFNDFA.BJHIGAPDGBP, DCAPJGFNDFA.LCBBKGPGDGG);
			BBFGMHBPPAH.set_Item(num, dIFKADAFDDC);
		}
		if (DCAPJGFNDFA.NLCEOGLCJCH == 36)
		{
			Singleton<AccountNetCmdHandler>.Instance.JIGNMOFDMGC(DCAPJGFNDFA.BJHIGAPDGBP);
		}
		JKDAAIGPPFO();
		EHGCBIIMPEH(DCAPJGFNDFA);
		if (DCAPJGFNDFA.NLCEOGLCJCH == 12 || DCAPJGFNDFA.NLCEOGLCJCH == 37 || DCAPJGFNDFA.NLCEOGLCJCH == 36 || DCAPJGFNDFA.NLCEOGLCJCH == 39 || DCAPJGFNDFA.NLCEOGLCJCH == 40 || DCAPJGFNDFA.NLCEOGLCJCH == 41)
		{
			if (IHDBJFHHCON.ContainsKey(num) && IHDBJFHHCON.get_Item(num).JPDMBBLKAOK.ContainsKey(DCAPJGFNDFA.BJHIGAPDGBP))
			{
				IHDBJFHHCON.get_Item(num).JPDMBBLKAOK[DCAPJGFNDFA.BJHIGAPDGBP] = false;
			}
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(DCAPJGFNDFA.BJHIGAPDGBP);
			PDOCNHDPILG.FAEMHBBAFIJ("图鉴", JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM), dataById.JNKJGPLPKNN);
		}
		if (DCAPJGFNDFA.NLCEOGLCJCH == 60 || DCAPJGFNDFA.NLCEOGLCJCH == 61)
		{
			uint num2 = 0u;
			if (DCAPJGFNDFA.NLCEOGLCJCH == 60)
			{
				num2 = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(DCAPJGFNDFA.BJHIGAPDGBP).PLHCMMLOBOE;
				Singleton<KOBBPNOHLFJ>.Instance.NFGONNDHODL(DCAPJGFNDFA.BJHIGAPDGBP);
			}
			if (DCAPJGFNDFA.NLCEOGLCJCH == 61)
			{
				num2 = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(DCAPJGFNDFA.BJHIGAPDGBP).PLHCMMLOBOE;
				Singleton<IDIKFEAIMIJ>.Instance.GHGICAOCJFH(DCAPJGFNDFA.BJHIGAPDGBP);
			}
			if (num2 == 3 && IHDBJFHHCON.ContainsKey(num) && IHDBJFHHCON.get_Item(num).JPDMBBLKAOK.ContainsKey(DCAPJGFNDFA.BJHIGAPDGBP))
			{
				IHDBJFHHCON.get_Item(num).JPDMBBLKAOK[DCAPJGFNDFA.BJHIGAPDGBP] = false;
			}
		}
		if (DCAPJGFNDFA.NLCEOGLCJCH == 336 || DCAPJGFNDFA.NLCEOGLCJCH == 335)
		{
			if (IHDBJFHHCON.ContainsKey(num) && IHDBJFHHCON.get_Item(num).JPDMBBLKAOK.ContainsKey(DCAPJGFNDFA.BJHIGAPDGBP))
			{
				IHDBJFHHCON.get_Item(num).JPDMBBLKAOK[DCAPJGFNDFA.BJHIGAPDGBP] = false;
			}
			MCJNBJDDAAA();
		}
		if (DCAPJGFNDFA.NLCEOGLCJCH == 133)
		{
			Singleton<OCOKBDONLOK>.Instance.LPBGBEDPBAI(DCAPJGFNDFA.BJHIGAPDGBP);
		}
		if (DCAPJGFNDFA.NLCEOGLCJCH == 162)
		{
			Singleton<ELCLECKEIGP>.Instance.FKHOOGPHOPF(DCAPJGFNDFA.BJHIGAPDGBP);
		}
		if (DCAPJGFNDFA.NLCEOGLCJCH == 13)
		{
			Singleton<ELCLECKEIGP>.Instance.PCMHCFFOPKB(DCAPJGFNDFA.BJHIGAPDGBP);
			Singleton<ELCLECKEIGP>.Instance.BFBCFDBBFPD(DCAPJGFNDFA.BJHIGAPDGBP);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(5014u, DCAPJGFNDFA.NLCEOGLCJCH, DCAPJGFNDFA.BJHIGAPDGBP);
		LODOBBAAKEO(DCAPJGFNDFA.NLCEOGLCJCH);
	}

	private int GBNPGMCBDEE(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		return FMEBAMIBCNF.MAIFJPCNBGP();
	}

	public void BCFPBHNMAOC()
	{
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Community");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/PlayerInfo");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Notice");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/NewCardBackground");
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DPGOMLAGEND>(AFKDMDMGOAJ.MsgScIndex, JHHIINFFCFD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HGPBOPPFOMJ>(AFKDMDMGOAJ.MsgScAddIndex, PDJOENGCGJE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FEHFPKKBFMP>(AFKDMDMGOAJ.MsgScAdjutantInfo, DCCDEKNNOIA);
	}

	public bool AILEGKEGMIP(uint CDIPFANGEPI, uint IHCHOJFOAAJ)
	{
		if (IHDBJFHHCON.ContainsKey(CDIPFANGEPI) && IHDBJFHHCON.get_Item(CDIPFANGEPI).JPDMBBLKAOK.ContainsKey(IHCHOJFOAAJ))
		{
			return !IHDBJFHHCON.get_Item(CDIPFANGEPI).JPDMBBLKAOK[IHCHOJFOAAJ];
		}
		return false;
	}

	public void KCGNKCJHGHJ(uint PAPJDGEPNMB, uint APJIJFJADCA)
	{
		if (IHDBJFHHCON.ContainsKey(PAPJDGEPNMB))
		{
			foreach (uint key in IHDBJFHHCON.get_Item(PAPJDGEPNMB).JPDMBBLKAOK.Keys)
			{
				if (key == APJIJFJADCA)
				{
					IHDBJFHHCON.get_Item(PAPJDGEPNMB).JPDMBBLKAOK[key] = true;
				}
			}
		}
		LODOBBAAKEO(PAPJDGEPNMB);
	}

	private int DDALCNHJJJN(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		if (!PlayerPrefs.HasKey($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_CommunityLogin_{DKPKAKAEJLO.IMEHFOJFKKB.NCLNHAFKGOG.KOEPFFMKOGI}_{DKPKAKAEJLO.IMEHFOJFKKB.NCLNHAFKGOG.DIABDOHFGNK}_{DKPKAKAEJLO.IMEHFOJFKKB.NCLNHAFKGOG.HKGOGPJKHJK}"))
		{
			return 1;
		}
		return 0;
	}

	public uint PENLFIBNPCG()
	{
		return (uint)(0 + PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_ServiceCenterKey_"));
	}

	public void KAOHNAJCMHC(uint CDIPFANGEPI)
	{
		if (!IHDBJFHHCON.ContainsKey(CDIPFANGEPI))
		{
			return;
		}
		foreach (KeyValuePair<uint, bool> item in IHDBJFHHCON.get_Item(CDIPFANGEPI).JPDMBBLKAOK)
		{
			if (!item.Value)
			{
				KMNODLGBOFE(CDIPFANGEPI, item.Key);
			}
		}
	}

	public string IIKNAJGBHKD(uint PAPJDGEPNMB)
	{
		uint num = 0u;
		uint num2 = 0u;
		DPIFLCBMLJE[] array = PMDGBMNIKMP();
		foreach (DPIFLCBMLJE dPIFLCBMLJE in array)
		{
			if (dPIFLCBMLJE.PAPJDGEPNMB == PAPJDGEPNMB)
			{
				num2++;
				if (dPIFLCBMLJE.ANIGFJEMAFD)
				{
					num++;
				}
			}
		}
		return $"{num}/{num2}";
	}

	private int GDCJBHCHGAN(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		return (int)OPBICAHNPGK(40u);
	}

	public bool IMIPOCNOJJJ(uint IACBOPKHPAB)
	{
		EAIMDDBJIDF eAIMDDBJIDF = MFLEFIDAANF(40u);
		if (eAIMDDBJIDF == null)
		{
			return false;
		}
		if (eAIMDDBJIDF.JPDMBBLKAOK.ContainsKey(IACBOPKHPAB))
		{
			return true;
		}
		return false;
	}

	public bool MPMOOGJADEO(uint LOFLACBIOLH)
	{
		EAIMDDBJIDF eAIMDDBJIDF = MFLEFIDAANF(12u);
		if (eAIMDDBJIDF == null)
		{
			return false;
		}
		if (eAIMDDBJIDF.JPDMBBLKAOK.ContainsKey(LOFLACBIOLH))
		{
			return true;
		}
		return false;
	}

	public bool PKDFMFKJBBC(uint PAPJDGEPNMB, uint JJHIEGJDPCP)
	{
		if (!IHDBJFHHCON.ContainsKey(PAPJDGEPNMB))
		{
			return false;
		}
		return IHDBJFHHCON.get_Item(PAPJDGEPNMB).JPDMBBLKAOK.ContainsKey(JJHIEGJDPCP);
	}

	public DPIFLCBMLJE[] PMDGBMNIKMP()
	{
		return GIBCMONIKNB.Values.ToArray();
	}

	public int FJMOFKDCHHI(uint CDIPFANGEPI, uint IHCHOJFOAAJ)
	{
		if (IHDBJFHHCON.ContainsKey(CDIPFANGEPI) && IHDBJFHHCON.get_Item(CDIPFANGEPI).JPDMBBLKAOK.ContainsKey(IHCHOJFOAAJ))
		{
			return 1;
		}
		return 0;
	}

	public void NGNMNNJEEIP()
	{
		KAOHNAJCMHC(12u);
		KAOHNAJCMHC(39u);
		KAOHNAJCMHC(36u);
		KAOHNAJCMHC(37u);
	}

	public bool JOHFAKLCDEM(uint CDIPFANGEPI, uint IHCHOJFOAAJ, bool LBPHALIGJNP = false)
	{
		if (EAMNIMHLGAF.ContainsKey(CDIPFANGEPI) && EAMNIMHLGAF.get_Item(CDIPFANGEPI).JPDMBBLKAOK.ContainsKey(IHCHOJFOAAJ) && EAMNIMHLGAF.get_Item(CDIPFANGEPI).JPDMBBLKAOK[IHCHOJFOAAJ])
		{
			if (LBPHALIGJNP)
			{
				EAMNIMHLGAF.get_Item(CDIPFANGEPI).JPDMBBLKAOK[IHCHOJFOAAJ] = false;
			}
			return true;
		}
		return false;
	}

	public void ODAOALENHBN(sbyte PAPJDGEPNMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BCGGAAAIJDD dKMPBDOFJNA = new BCGGAAAIJDD();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void PJNGLKNDBEJ(uint IMLGMMFFFFP, uint LOOJIMMPAKK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (KHPGBCAFBKK != null && KHPGBCAFBKK.IBOPHNHGFFB == IMLGMMFFFFP)
		{
			AEICHKFPMIO aEICHKFPMIO = new AEICHKFPMIO();
			aEICHKFPMIO.BICLOCIFADB = IMLGMMFFFFP;
			aEICHKFPMIO.OKKOOLHAJIJ = LOOJIMMPAKK;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aEICHKFPMIO);
		}
	}

	public DPIFLCBMLJE OIDOAOOLLEG(uint IHCHOJFOAAJ)
	{
		if (GIBCMONIKNB.ContainsKey(IHCHOJFOAAJ))
		{
			return GIBCMONIKNB.get_Item(IHCHOJFOAAJ);
		}
		return null;
	}

	private static void LODOBBAAKEO(uint CDIPFANGEPI)
	{
		switch ((LGKMAACCKOO)CDIPFANGEPI)
		{
		case LGKMAACCKOO.PlayerAvatar:
		case LGKMAACCKOO.PlayerFrame:
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/NameCardDetail/PlayerInfoTab/Avatar");
			break;
		case LGKMAACCKOO.Title:
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/NameCardDetail/PlayerInfoTab/Title");
			break;
		case LGKMAACCKOO.Medal:
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/NameCardDetail/PlayerRecordTab/Medal");
			break;
		case LGKMAACCKOO.PlayerCard:
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/NameCardDetail/CardSkin/Background");
			break;
		case LGKMAACCKOO.PlayerTheme:
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/NameCardDetail/CardSkin/Theme");
			break;
		}
	}

	private void DCCDEKNNOIA(FEHFPKKBFMP DCAPJGFNDFA)
	{
		if (DCAPJGFNDFA.NMBKJALOFNH.EAIDKDPDABO.Count > 0)
		{
			uint num = DCAPJGFNDFA.NMBKJALOFNH.EAIDKDPDABO[0];
			if (KHPGBCAFBKK == null)
			{
				KHPGBCAFBKK = new DPIFLCBMLJE(DCAPJGFNDFA.NMBKJALOFNH, num);
			}
			else
			{
				if (GIBCMONIKNB.ContainsKey(num))
				{
					KHPGBCAFBKK = GIBCMONIKNB.get_Item(num);
				}
				KHPGBCAFBKK.PKBKGFGNFBL(DCAPJGFNDFA.NMBKJALOFNH, num);
			}
			uint num2 = LKPKEOCIFAI.DLAABDDFDDB.GetDataById(num).GMEBEJJFBAI;
			KHPGBCAFBKK.IBOPHNHGFFB = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num2).LOOJIMMPAKK;
		}
		else if (KHPGBCAFBKK == null)
		{
			KHPGBCAFBKK = new DPIFLCBMLJE(DCAPJGFNDFA.NMBKJALOFNH, DCAPJGFNDFA.NMBKJALOFNH.CPBCCELOMJJ);
		}
		else
		{
			if (GIBCMONIKNB.ContainsKey(DCAPJGFNDFA.NMBKJALOFNH.CPBCCELOMJJ))
			{
				KHPGBCAFBKK = GIBCMONIKNB.get_Item(DCAPJGFNDFA.NMBKJALOFNH.CPBCCELOMJJ);
			}
			KHPGBCAFBKK.PKBKGFGNFBL(DCAPJGFNDFA.NMBKJALOFNH, DCAPJGFNDFA.NMBKJALOFNH.CPBCCELOMJJ);
			KHPGBCAFBKK.IBOPHNHGFFB = DCAPJGFNDFA.NMBKJALOFNH.LMDNLBCMGBO;
		}
		JKDAAIGPPFO();
	}

	private static void MCJNBJDDAAA()
	{
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("ESHandbookInternalRedRoot/ESHandbook_Skin_Root");
	}

	public bool BJFINKKKFNP(uint GJIOPIIDHJF)
	{
		EAIMDDBJIDF eAIMDDBJIDF = MFLEFIDAANF(39u);
		if (eAIMDDBJIDF == null)
		{
			return false;
		}
		if (eAIMDDBJIDF.JPDMBBLKAOK.ContainsKey(GJIOPIIDHJF))
		{
			return true;
		}
		return false;
	}

	private void JHHIINFFCFD(DPGOMLAGEND DCAPJGFNDFA)
	{
		IHDBJFHHCON.Clear();
		KEMLHIMLDLE.Clear();
		BBFGMHBPPAH.Clear();
		foreach (EAIMDDBJIDF value in DCAPJGFNDFA.HJGEGCDHKEF.Values)
		{
			IHDBJFHHCON.set_Item(value.NLCEOGLCJCH, value);
			KEMLHIMLDLE.AddRange(value.JPDMBBLKAOK.Keys.ToArray());
		}
		foreach (KeyValuePair<uint, DIFKADAFDDC> item in DCAPJGFNDFA.KHLGLKDPGFI)
		{
			BBFGMHBPPAH.set_Item(item.Key, item.Value);
		}
		JKDAAIGPPFO();
		Singleton<MessageSystemEx>.Instance.SendMessage(5008u, null);
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("Main/NameCardDetail");
	}

	public bool PPBIMILGHKG(uint ADOFHBABDHB)
	{
		EAIMDDBJIDF eAIMDDBJIDF = MFLEFIDAANF(37u);
		if (eAIMDDBJIDF == null)
		{
			return false;
		}
		if (eAIMDDBJIDF.JPDMBBLKAOK.ContainsKey(ADOFHBABDHB))
		{
			return true;
		}
		return false;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Community", DDALCNHJJJN);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/PlayerInfo", KNCJNOJLPII);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Notice", GBNPGMCBDEE);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/NewCardBackground", GDCJBHCHGAN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DPGOMLAGEND>(AFKDMDMGOAJ.MsgScIndex, JHHIINFFCFD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HGPBOPPFOMJ>(AFKDMDMGOAJ.MsgScAddIndex, PDJOENGCGJE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FEHFPKKBFMP>(AFKDMDMGOAJ.MsgScAdjutantInfo, DCCDEKNNOIA);
	}

	private void JKDAAIGPPFO()
	{
		GIBCMONIKNB.Clear();
		List<GKKGPDNIMGM> list = LKPKEOCIFAI.DLAABDDFDDB.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			GKKGPDNIMGM gKKGPDNIMGM = list.get_Item(i);
			if (gKKGPDNIMGM.IHCHOJFOAAJ != 0)
			{
				if (gKKGPDNIMGM.PAPJDGEPNMB == GLICENCLDEM.Gun)
				{
					DPIFLCBMLJE dPIFLCBMLJE = new DPIFLCBMLJE(new IDLMNLGOAJC(), gKKGPDNIMGM.IHCHOJFOAAJ);
					dPIFLCBMLJE.IBOPHNHGFFB = dPIFLCBMLJE.HPNJGFMPBCO;
					GIBCMONIKNB.Add(gKKGPDNIMGM.IHCHOJFOAAJ, dPIFLCBMLJE);
				}
				else
				{
					DPIFLCBMLJE dPIFLCBMLJE2 = new DPIFLCBMLJE(new IDLMNLGOAJC(), gKKGPDNIMGM.IHCHOJFOAAJ);
					dPIFLCBMLJE2.IBOPHNHGFFB = dPIFLCBMLJE2.HPNJGFMPBCO;
					GIBCMONIKNB.Add(gKKGPDNIMGM.IHCHOJFOAAJ, dPIFLCBMLJE2);
				}
			}
		}
		if (KHPGBCAFBKK != null)
		{
			if (GIBCMONIKNB.ContainsKey(KHPGBCAFBKK.PJGABPILFEB))
			{
				GIBCMONIKNB.set_Item(KHPGBCAFBKK.PJGABPILFEB, KHPGBCAFBKK);
			}
			else
			{
				GIBCMONIKNB.Add(KHPGBCAFBKK.PJGABPILFEB, KHPGBCAFBKK);
			}
		}
	}

	public void HIEEPMPIBJD()
	{
		IHDBJFHHCON.Clear();
		BBFGMHBPPAH.Clear();
		EAMNIMHLGAF.Clear();
	}

	public string OEMPMNICPDL(uint CDIPFANGEPI, uint IHCHOJFOAAJ)
	{
		byte key = (byte)CDIPFANGEPI;
		if (BBFGMHBPPAH.ContainsKey(key) && BBFGMHBPPAH.get_Item((uint)key).JPDMBBLKAOK.ContainsKey(IHCHOJFOAAJ))
		{
			return DKPKAKAEJLO.ODOGCFLNIEM(BBFGMHBPPAH.get_Item((uint)key).JPDMBBLKAOK[IHCHOJFOAAJ]).ToString("yyyy.MM.dd");
		}
		Debug.LogError("对应类型没有获得时间");
		return "";
	}

	public void PAGOFIPMOJC(uint IMLGMMFFFFP, uint BOHJCMEPBHO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AEICHKFPMIO aEICHKFPMIO = new AEICHKFPMIO();
		aEICHKFPMIO.BICLOCIFADB = IMLGMMFFFFP;
		aEICHKFPMIO.OKKOOLHAJIJ = BOHJCMEPBHO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aEICHKFPMIO, JJKNCOLEFOO);
	}

	private void EHGCBIIMPEH(HGPBOPPFOMJ DCAPJGFNDFA)
	{
		uint num = DCAPJGFNDFA.NLCEOGLCJCH;
		if (EAMNIMHLGAF.ContainsKey(num))
		{
			EAMNIMHLGAF.get_Item(num).JPDMBBLKAOK.Add(DCAPJGFNDFA.BJHIGAPDGBP, value: true);
			return;
		}
		EAIMDDBJIDF eAIMDDBJIDF = new EAIMDDBJIDF();
		eAIMDDBJIDF.NLCEOGLCJCH = num;
		eAIMDDBJIDF.JPDMBBLKAOK.Add(DCAPJGFNDFA.BJHIGAPDGBP, value: true);
		EAMNIMHLGAF.set_Item(num, eAIMDDBJIDF);
	}

	public bool ICJHPFLANPB(uint CCHKHABFNNM)
	{
		if (!KEMLHIMLDLE.Contains(CCHKHABFNNM))
		{
			return true;
		}
		return false;
	}

	public void ENIBPAEOIPK(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AEGALHIDFIL dKMPBDOFJNA = new AEGALHIDFIL();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public uint IANNGGPILMD()
	{
		uint num = 0u;
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.PlayerInfo))
		{
			return 0u;
		}
		num += OPBICAHNPGK(12u);
		num += OPBICAHNPGK(39u);
		num += OPBICAHNPGK(37u);
		num += OPBICAHNPGK(36u);
		num += OPBICAHNPGK(40u);
		return num + (uint)(Singleton<JGOFFJBHLNJ>.Instance.DCJCLCLFKEO() ? 1 : 0);
	}

	public bool BPFNCFLNLLC(uint OBILIFGDLMB)
	{
		EAIMDDBJIDF eAIMDDBJIDF = MFLEFIDAANF(36u);
		if (eAIMDDBJIDF == null)
		{
			return false;
		}
		if (eAIMDDBJIDF.JPDMBBLKAOK.ContainsKey(OBILIFGDLMB))
		{
			return true;
		}
		return false;
	}

	public List<MNGHKJIOBKK> PMJJFCALNCM()
	{
		return LKPKEOCIFAI.MJMKFBCKNEE.GetList();
	}

	public void MNONJEJCIGB(uint PAPJDGEPNMB, uint CMJCEJMNODO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CMAMAFJLCOL cMAMAFJLCOL = new CMAMAFJLCOL();
		cMAMAFJLCOL.NLCEOGLCJCH = PAPJDGEPNMB;
		cMAMAFJLCOL.BJHIGAPDGBP = CMJCEJMNODO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cMAMAFJLCOL, JJKNCOLEFOO);
	}

	public bool NNCJBMKNMNA(uint LOOJIMMPAKK)
	{
		EAIMDDBJIDF eAIMDDBJIDF = MFLEFIDAANF(9u);
		if (eAIMDDBJIDF == null)
		{
			return false;
		}
		if (eAIMDDBJIDF.JPDMBBLKAOK.ContainsKey(LOOJIMMPAKK))
		{
			return true;
		}
		return false;
	}

	public uint OPBICAHNPGK(uint CDIPFANGEPI)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.PlayerInfo))
		{
			return 0u;
		}
		uint num = 0u;
		if (IHDBJFHHCON.ContainsKey(CDIPFANGEPI))
		{
			foreach (KeyValuePair<uint, bool> item in IHDBJFHHCON.get_Item(CDIPFANGEPI).JPDMBBLKAOK)
			{
				if (item.Value)
				{
					continue;
				}
				if (39 == CDIPFANGEPI)
				{
					ILEOMOLBNLL dataById = LKPKEOCIFAI.IGOODPMMKDI.GetDataById(item.Key);
					if (item.Key != LKPKEOCIFAI.HJEOEEHIBHG.NLAOMNEIFFE && dataById != null && dataById.DJKLINDEHIN != 0 && HOMJKCMHFCE.LCKCNCHCODK(dataById.BJHIGAPDGBP, HOMJKCMHFCE.AMIMOHLAOML.PlayerAvatarHeadFrame))
					{
						num++;
					}
				}
				else if (37 == CDIPFANGEPI)
				{
					if (item.Key != LKPKEOCIFAI.HJEOEEHIBHG.KHOKEBELKDA && HOMJKCMHFCE.LCKCNCHCODK(item.Key, HOMJKCMHFCE.AMIMOHLAOML.IdcardTitle))
					{
						num++;
					}
				}
				else if (36 == CDIPFANGEPI)
				{
					if (item.Key != LKPKEOCIFAI.HJEOEEHIBHG.OOMHDIEOHEA && HOMJKCMHFCE.LCKCNCHCODK(item.Key, HOMJKCMHFCE.AMIMOHLAOML.IdcardMedal))
					{
						num++;
					}
				}
				else if (12 == CDIPFANGEPI)
				{
					IJPAGDNBOOA dataById2 = LKPKEOCIFAI.DEHLHNGNLDD.GetDataById(item.Key);
					if (dataById2 != null && dataById2.FEPGDNOECMM >= 1 && HOMJKCMHFCE.LCKCNCHCODK(dataById2.BJHIGAPDGBP, HOMJKCMHFCE.AMIMOHLAOML.PlayerAvatarHead))
					{
						num++;
					}
				}
				else
				{
					num++;
				}
			}
		}
		return num;
	}

	public EAIMDDBJIDF MFLEFIDAANF(uint PAPJDGEPNMB)
	{
		if (IHDBJFHHCON.ContainsKey(PAPJDGEPNMB))
		{
			return IHDBJFHHCON.get_Item(PAPJDGEPNMB);
		}
		return null;
	}
}
