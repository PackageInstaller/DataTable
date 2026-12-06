using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class JMFPODHBGBC : Singleton<JMFPODHBGBC>
{
	private bool DLBMCFGOBAB;

	private uint CILOLBFHGEB;

	private readonly Dictionary<uint, HPPHKKKPFKF> NMEACMMIADE = new Dictionary<uint, HPPHKKKPFKF>();

	private uint IOCPIIGAJFC;

	private readonly Dictionary<uint, Color> CBEBNKDFIHI = new Dictionary<uint, Color>();

	private uint PANNLOEHBHE;

	private uint OBIKNJDILEO;

	public Dictionary<uint, uint> JHPBAEMGMDL = new Dictionary<uint, uint>();

	public Dictionary<uint, uint> DOPPIAMEPKA = new Dictionary<uint, uint>();

	private bool CGBODMIEGPL;

	public MapField<ulong, uint> AJCPBFEKLOD = new MapField<ulong, uint>();

	public MapField<ulong, uint> IIFNLBEONFG = new MapField<ulong, uint>();

	public Dictionary<uint, MapField<ulong, uint>> IGFFJOFLBKP = new Dictionary<uint, MapField<ulong, uint>>();

	public Dictionary<uint, MapField<ulong, uint>> NGCDHCNEDAN = new Dictionary<uint, MapField<ulong, uint>>();

	public Dictionary<uint, MapField<uint, CIPEMAKOPIG>> JLJPADIMFKM = new Dictionary<uint, MapField<uint, CIPEMAKOPIG>>();

	public Dictionary<uint, MapField<uint, CIPEMAKOPIG>> KDGLAFBOEIK = new Dictionary<uint, MapField<uint, CIPEMAKOPIG>>();

	public bool AFHDNEHHEBE()
	{
		if (!CGJFNKAFNNL())
		{
			return false;
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ControlFight))
		{
			return false;
		}
		if (!KMOPGADBCHE())
		{
			return true;
		}
		uint num = CIILIDMFNII();
		foreach (uint item in LKPKEOCIFAI.ENOJLJJCLIK.GetDataById(num).FCCAHKPPJDL)
		{
			if (AFHDNEHHEBE(item))
			{
				return true;
			}
		}
		return false;
	}

	public bool KMOPGADBCHE()
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ControlFightUnlocked" + CIILIDMFNII(), 0) == 1;
	}

	private CIPEMAKOPIG OAHBNKHBEEL(uint GHAONLKPBGJ, int GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP <= 0)
		{
			return null;
		}
		if (KDGLAFBOEIK.TryGetValue(GHAONLKPBGJ, out var value))
		{
			foreach (KeyValuePair<uint, CIPEMAKOPIG> item in value)
			{
				if (item.Key == GLMHFKJLMDP)
				{
					return item.Value;
				}
			}
		}
		if (JLJPADIMFKM.TryGetValue(GHAONLKPBGJ, out var value2))
		{
			foreach (KeyValuePair<uint, CIPEMAKOPIG> item2 in value2)
			{
				if (item2.Key == GLMHFKJLMDP)
				{
					return item2.Value;
				}
			}
		}
		return null;
	}

	private void JELBJONPGEB()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AFECIHJGNDC>(AFKDMDMGOAJ.MsgScGetControlFightInfo, HOKKJFDCNOG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EKFNIIBMCKC>(AFKDMDMGOAJ.MsgScControlFightSettleStage, FJHBLMJBEOB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DFFOPCHHMHG>(AFKDMDMGOAJ.MsgScControlFightUnlockNewStage, POCKCOFHOIE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CDMHEBKNCIE>(AFKDMDMGOAJ.MsgScControlFightRaidIndex, JCNLOBDJMOK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BBLJCFKJKIG>(AFKDMDMGOAJ.MsgScControlFightPointChange, KBAJABLGELC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FIHLDDAEHHJ>(AFKDMDMGOAJ.MsgScControlFightTaskPoint, JKEDPNJGIPO);
		LPODCIIGHID.GGBAEPMBPOH<GFCIPKGKJGL>(AFKDMDMGOAJ.MsgCsStageInto, IAENLEAFKCD);
		LPODCIIGHID.GGBAEPMBPOH<AGPLBJLKDGL>(AFKDMDMGOAJ.MsgScControlFightReattack, IOFDMDHFLHB);
	}

	public void CFFOIAHKENB(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DLBMCFGOBAB = false;
		GOLNHJGLGHK dKMPBDOFJNA = new GOLNHJGLGHK();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private bool CGJFNKAFNNL()
	{
		if (CILOLBFHGEB == 0)
		{
			return false;
		}
		long num = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(CILOLBFHGEB).INGKKACELNO;
		long num2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(CILOLBFHGEB).ONICPOLHFEP;
		uint num3 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num3 < num)
		{
			return false;
		}
		if (num3 > num2)
		{
			return false;
		}
		return true;
	}

	private void IAENLEAFKCD(GFCIPKGKJGL CBJNHMPKKCN)
	{
	}

	public bool EFJGGLONHIE(uint HKNELNHFMEM)
	{
		MKKFBLBNOOI dataById = LKPKEOCIFAI.MGNLJAPJEDH.GetDataById(HKNELNHFMEM);
		if (dataById.ACHCCCDNPPM != 0)
		{
			LIGJMEELLJJ dataById2 = LKPKEOCIFAI.CAKJJCLJCAF.GetDataById(dataById.ACHCCCDNPPM);
			if (dataById2 != null)
			{
				foreach (uint item in dataById2.BJHIGAPDGBP)
				{
					if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, item) != PNJFNFMIEAA.Received)
					{
						return false;
					}
				}
			}
		}
		foreach (uint item2 in LKPKEOCIFAI.FKPJCFAOMEP.GetDataById(dataById.FEDLEJAAFMH).BJHIGAPDGBP)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.MEJECKHFAJK(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, item2) != DIOOFOPGADF.Received)
			{
				return false;
			}
		}
		return true;
	}

	public bool AFHDNEHHEBE(uint HKNELNHFMEM)
	{
		HPPHKKKPFKF hPPHKKKPFKF = AFEFBLCNOHI(HKNELNHFMEM);
		if (hPPHKKKPFKF == null)
		{
			return false;
		}
		uint num = hPPHKKKPFKF.JNMBCMFDCOD;
		MKKFBLBNOOI dataById = LKPKEOCIFAI.MGNLJAPJEDH.GetDataById(HKNELNHFMEM);
		if (dataById.ACHCCCDNPPM != 0)
		{
			LIGJMEELLJJ dataById2 = LKPKEOCIFAI.CAKJJCLJCAF.GetDataById(dataById.ACHCCCDNPPM);
			if (dataById2 != null)
			{
				foreach (uint item in dataById2.BJHIGAPDGBP)
				{
					if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, item) == PNJFNFMIEAA.CanReceive)
					{
						return true;
					}
				}
			}
		}
		foreach (uint item2 in LKPKEOCIFAI.FKPJCFAOMEP.GetDataById(dataById.FEDLEJAAFMH).BJHIGAPDGBP)
		{
			JBBELMPDNEK dataById3 = LKPKEOCIFAI.CENOKLMNMLA.GetDataById(item2);
			DIOOFOPGADF dIOOFOPGADF = Singleton<JIOGEJPBIEP>.Instance.MEJECKHFAJK(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, item2);
			if (num >= dataById3.FMGBEOFMIDM && dIOOFOPGADF != DIOOFOPGADF.Received)
			{
				return true;
			}
		}
		return false;
	}

	public LIKMMHPDKPJ FBPIOLDDNOK(uint PAPNJOHELJJ, uint GLMHFKJLMDP)
	{
		if (AFEFBLCNOHI(PAPNJOHELJJ) == null)
		{
			return null;
		}
		return OAHBNKHBEEL(PAPNJOHELJJ, (int)GLMHFKJLMDP)?.EEBDPKHMIID;
	}

	public void LPGHBBNLIFA()
	{
		DLBMCFGOBAB = false;
		PANNLOEHBHE = 0u;
		OBIKNJDILEO = 0u;
		CGBODMIEGPL = false;
		DNMBGNEOJPI();
	}

	public NNCBAFBAFMB FJCAOMIMENH(uint PAPNJOHELJJ, uint EIFGBEACIOA)
	{
		HPPHKKKPFKF hPPHKKKPFKF = AFEFBLCNOHI(PAPNJOHELJJ);
		if (hPPHKKKPFKF == null)
		{
			return null;
		}
		foreach (NNCBAFBAFMB item in hPPHKKKPFKF.NAFMLNDGLNP)
		{
			if (item.ODMAPFKNDAO == EIFGBEACIOA)
			{
				return item;
			}
		}
		return null;
	}

	public void GPAHFGCPCKK(uint HKNELNHFMEM, Color DEMILDDLMBN)
	{
		CBEBNKDFIHI.set_Item(HKNELNHFMEM, DEMILDDLMBN);
	}

	public void ABAAAFJALHL()
	{
		CGBODMIEGPL = true;
	}

	private void JKEDPNJGIPO(FIHLDDAEHHJ IDBKGEOPFFG)
	{
		HPPHKKKPFKF hPPHKKKPFKF = AFEFBLCNOHI(IDBKGEOPFFG.NIGNAOPNOIE);
		if (hPPHKKKPFKF != null)
		{
			hPPHKKKPFKF.JNMBCMFDCOD = IDBKGEOPFFG.FMGBEOFMIDM;
		}
	}

	private void JCNLOBDJMOK(CDMHEBKNCIE AEBMNHLJJFF)
	{
		HPPHKKKPFKF hPPHKKKPFKF = AFEFBLCNOHI(AEBMNHLJJFF.NIGNAOPNOIE);
		if (hPPHKKKPFKF != null)
		{
			hPPHKKKPFKF.LBPJKPPNHCF = AEBMNHLJJFF.LBPJKPPNHCF;
			hPPHKKKPFKF.HFIBKNHBNNB = AEBMNHLJJFF.HFIBKNHBNNB;
		}
	}

	public (uint, uint) LGFADDDPOPB()
	{
		return (PANNLOEHBHE, OBIKNJDILEO);
	}

	private void DNMBGNEOJPI()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AFECIHJGNDC>(AFKDMDMGOAJ.MsgScGetControlFightInfo, HOKKJFDCNOG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EKFNIIBMCKC>(AFKDMDMGOAJ.MsgScControlFightSettleStage, FJHBLMJBEOB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DFFOPCHHMHG>(AFKDMDMGOAJ.MsgScControlFightUnlockNewStage, POCKCOFHOIE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CDMHEBKNCIE>(AFKDMDMGOAJ.MsgScControlFightRaidIndex, JCNLOBDJMOK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BBLJCFKJKIG>(AFKDMDMGOAJ.MsgScControlFightPointChange, KBAJABLGELC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FIHLDDAEHHJ>(AFKDMDMGOAJ.MsgScControlFightTaskPoint, JKEDPNJGIPO);
		LPODCIIGHID.LAJFHCIHOJL<GFCIPKGKJGL>(AFKDMDMGOAJ.MsgCsStageInto, IAENLEAFKCD);
		LPODCIIGHID.LAJFHCIHOJL<AGPLBJLKDGL>(AFKDMDMGOAJ.MsgScControlFightReattack, IOFDMDHFLHB);
	}

	public void HACHKIGGMJN(uint DONIJOKCEHD, bool NHFFPEKEGLN = false, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NIHNBOAADIC nIHNBOAADIC = new NIHNBOAADIC();
		nIHNBOAADIC.NIGNAOPNOIE = DONIJOKCEHD;
		nIHNBOAADIC.OHENKKNONHP = NHFFPEKEGLN;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nIHNBOAADIC, JJKNCOLEFOO);
	}

	public void DFKLFIPJLPC(uint DONIJOKCEHD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KBKGIEKCOGK kBKGIEKCOGK = new KBKGIEKCOGK();
		kBKGIEKCOGK.NIGNAOPNOIE = DONIJOKCEHD;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kBKGIEKCOGK, JJKNCOLEFOO);
	}

	public Color PDFDAHJJABG(uint HKNELNHFMEM)
	{
		if (CBEBNKDFIHI.ContainsKey(HKNELNHFMEM))
		{
			return CBEBNKDFIHI.get_Item(HKNELNHFMEM);
		}
		Debug.LogError($"_colorDict does not contain subGroupId:{HKNELNHFMEM} in NetCmdControlFightData.GetColorById()");
		return Color.gray;
	}

	public uint CIILIDMFNII()
	{
		uint num = OPCKGEOCIDD();
		return LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(num)?.JJJJFNFNCAI.First() ?? 0;
	}

	public void FPJJAIBPNAD(uint HKNELNHFMEM, uint HHKGPIFHNFE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LPLDANELBIE lPLDANELBIE = new LPLDANELBIE();
		lPLDANELBIE.NIGNAOPNOIE = HKNELNHFMEM;
		lPLDANELBIE.DLNMMODBIIJ = HHKGPIFHNFE;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lPLDANELBIE, JJKNCOLEFOO);
	}

	private void FJHBLMJBEOB(EKFNIIBMCKC JCKPMPHOCMP)
	{
		NMEACMMIADE.set_Item(JCKPMPHOCMP.NIGNAOPNOIE, JCKPMPHOCMP.CHJJOPECNMG);
		JHPBAEMGMDL.set_Item(JCKPMPHOCMP.NIGNAOPNOIE, 0u);
		DOPPIAMEPKA.set_Item(JCKPMPHOCMP.NIGNAOPNOIE, 0u);
		if (NGCDHCNEDAN.ContainsKey(JCKPMPHOCMP.NIGNAOPNOIE))
		{
			NGCDHCNEDAN.Remove(JCKPMPHOCMP.NIGNAOPNOIE);
		}
		if (IGFFJOFLBKP.ContainsKey(JCKPMPHOCMP.NIGNAOPNOIE))
		{
			IGFFJOFLBKP.Remove(JCKPMPHOCMP.NIGNAOPNOIE);
		}
		if (JLJPADIMFKM.ContainsKey(JCKPMPHOCMP.NIGNAOPNOIE))
		{
			JLJPADIMFKM.Remove(JCKPMPHOCMP.NIGNAOPNOIE);
		}
		if (KDGLAFBOEIK.ContainsKey(JCKPMPHOCMP.NIGNAOPNOIE))
		{
			KDGLAFBOEIK.Remove(JCKPMPHOCMP.NIGNAOPNOIE);
		}
		IOCPIIGAJFC = JCKPMPHOCMP.DFLBLIPLFEA;
	}

	public int HONFMFCILMG(uint PAPNJOHELJJ, uint GLMHFKJLMDP, int EJAOMLMCKMM, bool CNGDKBAHIJF)
	{
		if (AFEFBLCNOHI(PAPNJOHELJJ) == null)
		{
			return 0;
		}
		CIPEMAKOPIG cIPEMAKOPIG = OAHBNKHBEEL(PAPNJOHELJJ, (int)GLMHFKJLMDP);
		if (cIPEMAKOPIG != null && cIPEMAKOPIG.EEBDPKHMIID != null)
		{
			return cIPEMAKOPIG.EEBDPKHMIID.FNLEFMLEHNK;
		}
		return EJAOMLMCKMM;
	}

	public void LLFHMCFICEA(bool AKJFLNJEBCF)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ControlFightUnlocked" + CIILIDMFNII(), 1);
	}

	private void KBAJABLGELC(BBLJCFKJKIG ANCOBCLOGHA)
	{
		AJCPBFEKLOD = ANCOBCLOGHA.DPFBMDAKDMG;
		IIFNLBEONFG = ANCOBCLOGHA.MDJAHAGBGPA;
		PANNLOEHBHE = ANCOBCLOGHA.FMGBEOFMIDM;
		OBIKNJDILEO = ANCOBCLOGHA.AFPGDODMNNO;
		HPPHKKKPFKF hPPHKKKPFKF = AFEFBLCNOHI(ANCOBCLOGHA.NIGNAOPNOIE);
		if (hPPHKKKPFKF != null)
		{
			hPPHKKKPFKF.KBOKOCEAPNN = ANCOBCLOGHA.KBOKOCEAPNN;
		}
		IGFFJOFLBKP.set_Item(ANCOBCLOGHA.NIGNAOPNOIE, ANCOBCLOGHA.DPFBMDAKDMG);
		NGCDHCNEDAN.set_Item(ANCOBCLOGHA.NIGNAOPNOIE, ANCOBCLOGHA.MDJAHAGBGPA);
		JHPBAEMGMDL.set_Item(ANCOBCLOGHA.NIGNAOPNOIE, ANCOBCLOGHA.FMGBEOFMIDM);
		DOPPIAMEPKA.set_Item(ANCOBCLOGHA.NIGNAOPNOIE, ANCOBCLOGHA.AFPGDODMNNO);
		KDGLAFBOEIK.set_Item(ANCOBCLOGHA.NIGNAOPNOIE, ANCOBCLOGHA.NNLNCDFHMCM);
	}

	public (MapField<ulong, uint>, MapField<ulong, uint>) DNFFKDKAJKB()
	{
		return (AJCPBFEKLOD, IIFNLBEONFG);
	}

	private void HOKKJFDCNOG(AFECIHJGNDC IFLIHPBGIMI)
	{
		CILOLBFHGEB = IFLIHPBGIMI.JJGHENLFGGN.LPMEMDJCHND;
		NMEACMMIADE.Clear();
		IGFFJOFLBKP.Clear();
		NGCDHCNEDAN.Clear();
		JHPBAEMGMDL.Clear();
		DOPPIAMEPKA.Clear();
		JLJPADIMFKM.Clear();
		KDGLAFBOEIK.Clear();
		foreach (KeyValuePair<uint, HPPHKKKPFKF> item in IFLIHPBGIMI.JJGHENLFGGN.AKJOHLIDILL)
		{
			JLJPADIMFKM.Add(item.Key, item.Value.CFCEIKDBGKL);
			NMEACMMIADE.Add(item.Key, item.Value);
			if (item.Value.HMCFPAEPMLD != null)
			{
				IGFFJOFLBKP.Add(item.Key, item.Value.HMCFPAEPMLD.DPFBMDAKDMG);
				NGCDHCNEDAN.Add(item.Key, item.Value.HMCFPAEPMLD.MOBOKNEKBCM);
				JHPBAEMGMDL.Add(item.Key, item.Value.HMCFPAEPMLD.FMGBEOFMIDM);
				DOPPIAMEPKA.Add(item.Key, item.Value.HMCFPAEPMLD.AFPGDODMNNO);
				KDGLAFBOEIK.Add(item.Key, item.Value.HMCFPAEPMLD.FCBELLCGDJA);
			}
		}
		IOCPIIGAJFC = IFLIHPBGIMI.JJGHENLFGGN.DFLBLIPLFEA;
		DLBMCFGOBAB = true;
	}

	public uint OPCKGEOCIDD()
	{
		return CILOLBFHGEB;
	}

	public uint HPHPBOJMOCG(uint HKNELNHFMEM)
	{
		return AFEFBLCNOHI(HKNELNHFMEM)?.JNMBCMFDCOD ?? 0;
	}

	public int IHMEHIKMOED(uint PAPNJOHELJJ, int GLMHFKJLMDP, bool CNGDKBAHIJF)
	{
		if (AFEFBLCNOHI(PAPNJOHELJJ) == null)
		{
			return 0;
		}
		return (int)(OAHBNKHBEEL(PAPNJOHELJJ, GLMHFKJLMDP)?.EIBILALLMAF ?? LKPKEOCIFAI.MGNLJAPJEDH.GetDataById(PAPNJOHELJJ)?.PPOGPHCGIHC ?? 0);
	}

	public uint CCINEKHPKMK()
	{
		return IOCPIIGAJFC;
	}

	private void IOFDMDHFLHB(AGPLBJLKDGL CBJNHMPKKCN)
	{
		HPPHKKKPFKF hPPHKKKPFKF = AFEFBLCNOHI(CBJNHMPKKCN.NIGNAOPNOIE);
		if (hPPHKKKPFKF.HMCFPAEPMLD != null && hPPHKKKPFKF.HMCFPAEPMLD.FCBELLCGDJA != null)
		{
			hPPHKKKPFKF.HMCFPAEPMLD.FCBELLCGDJA.Clear();
		}
		if (NGCDHCNEDAN.ContainsKey(CBJNHMPKKCN.NIGNAOPNOIE))
		{
			NGCDHCNEDAN.Remove(CBJNHMPKKCN.NIGNAOPNOIE);
		}
		DOPPIAMEPKA.set_Item(CBJNHMPKKCN.NIGNAOPNOIE, 0u);
		if (KDGLAFBOEIK.ContainsKey(CBJNHMPKKCN.NIGNAOPNOIE))
		{
			KDGLAFBOEIK.Remove(CBJNHMPKKCN.NIGNAOPNOIE);
		}
	}

	public bool LDNPNDMBFOO()
	{
		bool cGBODMIEGPL = CGBODMIEGPL;
		CGBODMIEGPL = false;
		return cGBODMIEGPL;
	}

	public HPPHKKKPFKF AFEFBLCNOHI(uint PAPNJOHELJJ)
	{
		if (!DLBMCFGOBAB)
		{
			return null;
		}
		if (NMEACMMIADE.ContainsKey(PAPNJOHELJJ))
		{
			return NMEACMMIADE.get_Item(PAPNJOHELJJ);
		}
		return null;
	}

	public void DACBMJGCAPK()
	{
		JELBJONPGEB();
	}

	private void POCKCOFHOIE(DFFOPCHHMHG MEKMPPDHEFM)
	{
		NMEACMMIADE.set_Item(MEKMPPDHEFM.GAOKALKJIPG, MEKMPPDHEFM.CHJJOPECNMG);
	}
}
