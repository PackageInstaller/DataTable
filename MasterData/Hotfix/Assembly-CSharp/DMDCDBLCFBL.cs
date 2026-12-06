using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Sirenix.Utilities;
using UnityEngine;

public class DMDCDBLCFBL : Singleton<DMDCDBLCFBL>
{
	public MapField<uint, JICEMPFMNHH> GNKPJIPFPOD = new MapField<uint, JICEMPFMNHH>();

	public MapField<uint, bool> FAAHLJNGAJL = new MapField<uint, bool>();

	public MapField<uint, AHMLCADFPMC> ENABDLOMEFE = new MapField<uint, AHMLCADFPMC>();

	private uint OIGMBHEMFCO;

	private uint CHPOLEBEHKD;

	private int ADNALCFMLDO = 1;

	private bool HKGLCDLOLCF;

	public List<FIIHKPPPKLA> KAOFMMJGGJN(bool PPGCBGFJAGC = false)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		List<FIIHKPPPKLA> list = new List<FIIHKPPPKLA>();
		foreach (uint item in LKPKEOCIFAI.HABNFKLGNIG.GetDataById(4L).BJHIGAPDGBP)
		{
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(item);
			if (num < dataById.DPNEGCDHJHI)
			{
				continue;
			}
			if (PPGCBGFJAGC)
			{
				if (ENABDLOMEFE.ContainsKey(item))
				{
					list.Add(dataById);
				}
			}
			else
			{
				list.Add(dataById);
			}
		}
		return list;
	}

	private void GBOKMOHHJOF(LFBJGEKNGJH FJIJPJEHALB)
	{
		FAAHLJNGAJL[FJIJPJEHALB.DMHCKOJOPNN] = true;
	}

	public uint JHKMJDGEAII(uint HNPMAKOFEGO)
	{
		return LKPKEOCIFAI.BEBIJNEIDEM.GetDataById(HNPMAKOFEGO)?.CFPDINLKEEA ?? 0;
	}

	public List<uint> EFNPPCMKKNK(uint JBNLGMDCFFI)
	{
		List<uint> list = new List<uint>();
		CDENMALGDOE dataById = LKPKEOCIFAI.LIMCFIAAIPH.GetDataById(JBNLGMDCFFI);
		if (dataById != null)
		{
			list.AddRange(dataById.BJHIGAPDGBP);
		}
		list.Sort((uint a, uint b) =>
		{
			JAFFCABNAIL dataById2 = LKPKEOCIFAI.OBNIFJJNHBG.GetDataById(a);
			JAFFCABNAIL dataById3 = LKPKEOCIFAI.OBNIFJJNHBG.GetDataById(b);
			return dataById2.HDLBLNMJEIF.CompareTo(dataById3.HDLBLNMJEIF);
		});
		return list;
	}

	private void EENLCHPFLAP(KLNHEHICCHK FJIJPJEHALB)
	{
	}

	public bool GFIMCMLKFMG(uint HCKHPLLMMEA)
	{
		return ENABDLOMEFE.ContainsKey(HCKHPLLMMEA);
	}

	public void JLMFMPLFJFL(string EFBNCCHMFCE, int IMBDBDFDNLH)
	{
		PlayerPrefs.SetInt(EFBNCCHMFCE, IMBDBDFDNLH);
	}

	public uint NJHBDOOBKEF(uint DONIJOKCEHD)
	{
		LJJFLDCEHKI dataById = LKPKEOCIFAI.MFIKFGPFJCI.GetDataById(DONIJOKCEHD);
		uint num = 0u;
		if (dataById != null && dataById.NLCEOGLCJCH == 2)
		{
			EEIOCCIIHDD dataById2 = LKPKEOCIFAI.AENIFGJKNCM.GetDataById(DONIJOKCEHD);
			for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
			{
				GIMEHLNLOIK dataById3 = LKPKEOCIFAI.AMNBKLEBACB.GetDataById(dataById2.BJHIGAPDGBP[i]);
				if (dataById3 != null && Singleton<KILGDGPEMBF>.Instance.EOFBELJJFLN(dataById3.AKLDKDNDKIP))
				{
					num++;
				}
			}
		}
		else if (GNKPJIPFPOD.ContainsKey(DONIJOKCEHD))
		{
			num = GNKPJIPFPOD[DONIJOKCEHD].NALILJIIMGF;
		}
		return num;
	}

	public int OGINNACONFG(uint DONIJOKCEHD)
	{
		return LKPKEOCIFAI.AENIFGJKNCM.GetDataById(DONIJOKCEHD)?.BJHIGAPDGBP.Count ?? 0;
	}

	public void HEMKFAFMACI(uint IPOPMAMCKGL, int IMBDBDFDNLH)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_ArchivesDiffcultStory_" + IPOPMAMCKGL, IMBDBDFDNLH);
	}

	public bool DKHCKIGJIFC(uint PAPNJOHELJJ)
	{
		uint iPOPMAMCKGL = PAPNJOHELJJ;
		if (PAPNJOHELJJ < 30000)
		{
			iPOPMAMCKGL = PAPNJOHELJJ % 1000;
		}
		return Singleton<MGAKAMGODCN>.Instance.NHMNDCHHJOE(iPOPMAMCKGL);
	}

	public uint IJBELKEMMDM(uint DONIJOKCEHD)
	{
		return LKPKEOCIFAI.JHMLEFFNOHI.GetDataById(DONIJOKCEHD)?.BJHIGAPDGBP.First() ?? 1;
	}

	public int HCLMKGHBEHC(uint ACOMAGONNML)
	{
		int num = 0;
		PBOLNLKCCLD dataById = LKPKEOCIFAI.OOIIHBEBEED.GetDataById(ACOMAGONNML);
		if (dataById == null)
		{
			return num;
		}
		for (int i = 0; i < dataById.LHMCDMCMIAC.Count; i++)
		{
			HKKPHCPLLJM dataById2 = LKPKEOCIFAI.DCBMECMIJED.GetDataById(dataById.LHMCDMCMIAC[i]);
			if (dataById2 == null)
			{
				continue;
			}
			for (int j = 0; j < dataById2.GIMNIJDMLAA.Count; j++)
			{
				GHNJMHJJFPA dataById3 = LKPKEOCIFAI.DICCIMEAJGF.GetDataById(dataById2.GIMNIJDMLAA[j]);
				if (dataById3 != null)
				{
					num += dataById3.LGCEFMNGCIL.Count;
				}
			}
		}
		return num;
	}

	private EOICOPLMKAL JCJLGIDCOMG(RepeatedField<uint> MHJMPPNDHIB)
	{
		for (int i = 0; i < MHJMPPNDHIB.Count; i++)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(MHJMPPNDHIB[i]);
			if (eOICOPLMKAL != null)
			{
				return eOICOPLMKAL;
			}
		}
		return null;
	}

	private bool GHPHNOHEPOB(uint EKAICMDIJDF)
	{
		if (EKAICMDIJDF == 0)
		{
			return false;
		}
		CLHFHGJABNF dataById = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(EKAICMDIJDF);
		if (dataById == null)
		{
			return false;
		}
		return HOMJKCMHFCE.LCKCNCHCODK(EKAICMDIJDF, HOMJKCMHFCE.AMIMOHLAOML.Character);
	}

	public int GJDKEOPACFF()
	{
		return ADNALCFMLDO;
	}

	public List<uint> OOPCPFOMIAK()
	{
		List<uint> list = new List<uint>();
		JJGBOHEKEML dataById = LKPKEOCIFAI.AEMPKJNCCHK.GetDataById(2L);
		if (dataById != null)
		{
			list.AddRange(dataById.BJHIGAPDGBP);
		}
		return list;
	}

	public bool KEKPKLHBHID(uint JBNLGMDCFFI)
	{
		List<uint> list = EFNPPCMKKNK(JBNLGMDCFFI);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			JAFFCABNAIL dataById = LKPKEOCIFAI.OBNIFJJNHBG.GetDataById(list.get_Item(i));
			if (dataById != null)
			{
				if (dataById.FJPEDDJOIPP == 0)
				{
					return true;
				}
				if (DKHCKIGJIFC(dataById.FJPEDDJOIPP))
				{
					return true;
				}
			}
		}
		return false;
	}

	public List<KOMLADGNAHH> LKEOANGBEKL()
	{
		List<KOMLADGNAHH> list = new List<KOMLADGNAHH>();
		HHAPOIFGEMN.NCICHELCNFC();
		for (int i = 0; i < LKPKEOCIFAI.PLGBMKOACOP.Count; i++)
		{
			KOMLADGNAHH item = LKPKEOCIFAI.PLGBMKOACOP[i];
			list.Add(item);
		}
		list.Sort((KOMLADGNAHH x, KOMLADGNAHH y) => x.HDLBLNMJEIF.CompareTo(y.HDLBLNMJEIF));
		return list;
	}

	public bool BPEKICOACCM()
	{
		BKNHJKOJOOK dataById = LKPKEOCIFAI.DFLGILEBBML.GetDataById(0L);
		if (dataById == null)
		{
			return false;
		}
		int count = dataById.BJHIGAPDGBP.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(8u, dataById.BJHIGAPDGBP[i]))
			{
				num++;
			}
		}
		return num >= count;
	}

	public bool DDCPEOFJNBI(uint EKAICMDIJDF, GLICENCLDEM PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB == GLICENCLDEM.Gun && MPALJGCPIFK(EKAICMDIJDF))
		{
			return false;
		}
		OCCANFOMCPH dataById = LKPKEOCIFAI.JHMLEFFNOHI.GetDataById(EKAICMDIJDF);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			if (FNOFCEDDPOC(item) == 2)
			{
				return true;
			}
		}
		return false;
	}

	public int OOCOIBFDPPE(string EFBNCCHMFCE)
	{
		if (!PlayerPrefs.HasKey(EFBNCCHMFCE))
		{
			return 0;
		}
		return PlayerPrefs.GetInt(EFBNCCHMFCE);
	}

	public List<OKFPIILDHKJ> JHKMOFHBHDO()
	{
		return LKPKEOCIFAI.JLDJKGKJKMC.GetList();
	}

	public void LPGHBBNLIFA()
	{
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Archives", MIDOAJNHGCC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NJKHENPIBDG>(AFKDMDMGOAJ.MsgScRecordRoom, PAFGNFPAPJA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EKNGBBGGCOG>(AFKDMDMGOAJ.MsgScRecordRoomUnLockDetail, AHKCDBLEKDK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GKGJKAAEFGC>(AFKDMDMGOAJ.MsgScRecordRoomGetDetailReward, PNHONLOMJCC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DLDJEGPGIOI>(AFKDMDMGOAJ.MsgScGetAvgInfo, KEHCEKBKLBO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LFBJGEKNGJH>(AFKDMDMGOAJ.MsgScGetAvgRewards, GBOKMOHHJOF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KDMPFOBNGNB>(AFKDMDMGOAJ.MsgScDarkZoneMonthly, BPNAOJBPKOD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KLNHEHICCHK>(AFKDMDMGOAJ.MsgCsClientReachCount, EENLCHPFLAP);
	}

	public void MJGFGIMNBEI(uint BLBAOLKJKLI, BMOEECKFJAJ PAPJDGEPNMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CBPOJPOKDIO cBPOJPOKDIO = new CBPOJPOKDIO();
		cBPOJPOKDIO.DDFILLABJKL = BLBAOLKJKLI;
		cBPOJPOKDIO.HKLPGGLPNJM = PAPJDGEPNMB;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cBPOJPOKDIO, JJKNCOLEFOO);
	}

	public List<uint> BMPDHNJBMDA(uint OPOPAOCPOBN)
	{
		List<uint> list = LKPKEOCIFAI.JHMLEFFNOHI.GetDataById(OPOPAOCPOBN)?.BJHIGAPDGBP.ToList();
		if (list == null)
		{
			return new List<uint>();
		}
		list.Sort((uint x, uint y) => x.CompareTo(y));
		return list;
	}

	public List<CLHFHGJABNF> BLFNAHEDFHP(GLICENCLDEM EIGDNKPHKAF)
	{
		List<CLHFHGJABNF> list = new List<CLHFHGJABNF>();
		foreach (CLHFHGJABNF item in LKPKEOCIFAI.DBHBPOIKAPB.GetList())
		{
			if (item.NLCEOGLCJCH == EIGDNKPHKAF && !item.NBFLLOOIEMA && GHPHNOHEPOB(item.IHCHOJFOAAJ) && !Singleton<JPNCPBHPNLA>.Instance.LDMMHBGKLHF(item.NMELFILMEOH[0]))
			{
				list.Add(item);
			}
		}
		list.Sort((CLHFHGJABNF a, CLHFHGJABNF b) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xBF*/;
		});
		return list;
	}

	public bool GJHOCDLJJFB(uint ACOMAGONNML, uint PAPJDGEPNMB)
	{
		if (!ENABDLOMEFE.ContainsKey(ACOMAGONNML))
		{
			return false;
		}
		AHMLCADFPMC aHMLCADFPMC = ENABDLOMEFE[ACOMAGONNML];
		for (int i = 0; i < LKPKEOCIFAI.GPKCBDEAIGN.Count; i++)
		{
			if (LKPKEOCIFAI.GPKCBDEAIGN[i].PAPJDGEPNMB == PAPJDGEPNMB && aHMLCADFPMC.JPDMBBLKAOK.ContainsKey(LKPKEOCIFAI.GPKCBDEAIGN[i].IHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	public void NOAFLEPBBPL(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EAOAJJMJGAH dKMPBDOFJNA = new EAOAJJMJGAH();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void MJGFGIMNBEI(uint BLBAOLKJKLI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CBPOJPOKDIO cBPOJPOKDIO = new CBPOJPOKDIO();
		cBPOJPOKDIO.DDFILLABJKL = BLBAOLKJKLI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cBPOJPOKDIO, JJKNCOLEFOO);
	}

	public bool HHGOBCPMACN()
	{
		return HKGLCDLOLCF;
	}

	public List<LEDCKKAJJIN> PMAOPADPPOJ(uint PAPJDGEPNMB)
	{
		List<LEDCKKAJJIN> list = new List<LEDCKKAJJIN>();
		NLNJCCLBEMC dataById = LKPKEOCIFAI.HPLFJBDNKFO.GetDataById(PAPJDGEPNMB);
		if (dataById == null)
		{
			return list;
		}
		for (int i = 0; i < dataById.OMPKIALFHKL.Count; i++)
		{
			list.Add(LKPKEOCIFAI.IMBHICEIBDE.GetDataById(dataById.OMPKIALFHKL[i]));
		}
		list.Sort((LEDCKKAJJIN x, LEDCKKAJJIN y) => x.OMPKIALFHKL.CompareTo(y.OMPKIALFHKL));
		return list;
	}

	public bool PPHKFFEDLOE(uint JBNLGMDCFFI)
	{
		bool result = true;
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI);
		if (dataById != null)
		{
			foreach (uint item in dataById.AKJFLNJEBCF)
			{
				if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(item))
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	public List<uint> LCLJHFAPKAE(uint NLNIODAMACF)
	{
		return LKPKEOCIFAI.AENIFGJKNCM.GetDataById(NLNIODAMACF).BJHIGAPDGBP.ToList();
	}

	public void MELOMFOFOEF(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DCABBLKHJKO dKMPBDOFJNA = new DCABBLKHJKO();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool GNHFNJPIMIH()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ArchivesCharlsit))
		{
			return false;
		}
		if (Singleton<BJMKLHLNMJL>.Instance.MFLEFIDAANF(10u) == null)
		{
			return false;
		}
		List<CLHFHGJABNF>.Enumerator enumerator = BNPHKMLAKOL().GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.FKEBJNKGGAG && DDCPEOFJNBI(enumerator.Current.JBLBFFFHNML[0], enumerator.Current.PAPJDGEPNMB))
			{
				return true;
			}
		}
		return false;
	}

	public uint PNODHKOJGIE(uint DONIJOKCEHD)
	{
		OCCANFOMCPH dataById = LKPKEOCIFAI.JHMLEFFNOHI.GetDataById(DONIJOKCEHD, ignoreEmpty: true);
		if (dataById == null)
		{
			return 1u;
		}
		RepeatedField<uint> repeatedField = dataById.BJHIGAPDGBP;
		repeatedField.Sort((uint x, uint y) => y.CompareTo(x));
		uint num = 0u;
		for (int num2 = 0; num2 < repeatedField.Count; num2++)
		{
			if (FNOFCEDDPOC(repeatedField[num2]) == 2)
			{
				num = repeatedField[num2];
				break;
			}
		}
		if (num == 0)
		{
			num = repeatedField.First();
		}
		return num;
	}

	public void POMCGIMDENO(uint ALBHOBDFKNO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EOMPKNCEJDL eOMPKNCEJDL = new EOMPKNCEJDL();
		eOMPKNCEJDL.GMEBEJJFBAI = ALBHOBDFKNO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eOMPKNCEJDL, JJKNCOLEFOO);
	}

	public bool EDHFGBHLNFO(uint DONIJOKCEHD)
	{
		EEIOCCIIHDD dataById = LKPKEOCIFAI.AENIFGJKNCM.GetDataById(DONIJOKCEHD);
		if (dataById == null)
		{
			return false;
		}
		if (GNKPJIPFPOD.ContainsKey(DONIJOKCEHD))
		{
			if (GNKPJIPFPOD[DONIJOKCEHD].NALILJIIMGF >= dataById.BJHIGAPDGBP.Count)
			{
				return false;
			}
			uint num = GNKPJIPFPOD[DONIJOKCEHD].NALILJIIMGF + 1;
			GIMEHLNLOIK dataById2 = LKPKEOCIFAI.AMNBKLEBACB.GetDataById(DONIJOKCEHD * 100 + num);
			if (JPBLLJBJIAI(dataById2.GOHLAPNFOGC))
			{
				return true;
			}
		}
		else
		{
			GIMEHLNLOIK dataById3 = LKPKEOCIFAI.AMNBKLEBACB.GetDataById(DONIJOKCEHD * 100 + 1);
			if (JPBLLJBJIAI(dataById3.GOHLAPNFOGC))
			{
				return true;
			}
		}
		return false;
	}

	public List<BGHLHDGGANB> AEPEPHDEEJC(uint GLMHFKJLMDP)
	{
		List<BGHLHDGGANB> list = new List<BGHLHDGGANB>();
		FKOHNAKDHDH dataById = LKPKEOCIFAI.LLCNHDNADNK.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return list;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			list.Add(LKPKEOCIFAI.EBEMCMFFEDP.GetDataById(dataById.BJHIGAPDGBP[i]));
		}
		return list;
	}

	public void EMLCKELMCLC(uint IPOPMAMCKGL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DOOCJFDGGHN dOOCJFDGGHN = new DOOCJFDGGHN();
		dOOCJFDGGHN.LIIDPALFCAF = IPOPMAMCKGL;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dOOCJFDGGHN, JJKNCOLEFOO);
	}

	public int CPLLONDJNOI(uint DONIJOKCEHD, uint NNPBFIDCMPO)
	{
		OCCANFOMCPH dataById = LKPKEOCIFAI.JHMLEFFNOHI.GetDataById(DONIJOKCEHD);
		if (dataById == null)
		{
			return 1;
		}
		int num = 0;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			if (FNOFCEDDPOC(dataById.BJHIGAPDGBP[i]) > 0)
			{
				num++;
			}
			if (NNPBFIDCMPO + 100 == dataById.BJHIGAPDGBP[i])
			{
				break;
			}
		}
		return num;
	}

	public void MMOGHNEJENN(int GBFDGLCHEBG)
	{
		ADNALCFMLDO = GBFDGLCHEBG;
	}

	public string EKPHHPBOCCM(uint ACOMAGONNML)
	{
		string result = "";
		uint num = 0u;
		if (!ENABDLOMEFE.ContainsKey(ACOMAGONNML))
		{
			return result;
		}
		foreach (KeyValuePair<uint, uint> item in ENABDLOMEFE[ACOMAGONNML].JPDMBBLKAOK)
		{
			if (item.Key.Equals(10010206u))
			{
				IEKEBFOGBFE dataById = LKPKEOCIFAI.OKIDADBFNCH.GetDataById(item.Value);
				if (dataById != null)
				{
					uint num2 = dataById.NLNIODAMACF % 10;
					num += JHKMJDGEAII(item.Key) * num2;
				}
			}
			else
			{
				num += JHKMJDGEAII(item.Key) * item.Value;
			}
		}
		for (int i = 0; i < LKPKEOCIFAI.AFJJLBBBBMA.Count; i++)
		{
			NHFNGHNLPHJ nHFNGHNLPHJ = LKPKEOCIFAI.AFJJLBBBBMA[i];
			if (nHFNGHNLPHJ.AHODKMPDNEP > nHFNGHNLPHJ.HIDMHKCBMGC)
			{
				if (num >= nHFNGHNLPHJ.AHODKMPDNEP)
				{
					result = JPKBLHJDOAI.MEKONCAOKFG(nHFNGHNLPHJ.EFAOABPGIJN);
					break;
				}
			}
			else if (num >= nHFNGHNLPHJ.AHODKMPDNEP && num < nHFNGHNLPHJ.HIDMHKCBMGC)
			{
				result = JPKBLHJDOAI.MEKONCAOKFG(nHFNGHNLPHJ.EFAOABPGIJN);
				break;
			}
		}
		return result;
	}

	public List<LJJFLDCEHKI> ONKCOPAGLNG(uint PAPJDGEPNMB)
	{
		List<LJJFLDCEHKI> list = new List<LJJFLDCEHKI>();
		LKPKEOCIFAI.MFIKFGPFJCI.ForcePreLoadAll();
		foreach (LJJFLDCEHKI item in LKPKEOCIFAI.MFIKFGPFJCI.GetList())
		{
			if (PAPJDGEPNMB == 1)
			{
				if (item.PAPJDGEPNMB.Equals(PAPJDGEPNMB) && (Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(item.CICBJAGANKJ, MDNIILLFDAD: false, 0L) > 0 || NJHBDOOBKEF(item.IHCHOJFOAAJ) != 0))
				{
					list.Add(item);
				}
			}
			else
			{
				if (!item.PAPJDGEPNMB.Equals(PAPJDGEPNMB))
				{
					continue;
				}
				AMHABFANAKA dataById = LKPKEOCIFAI.OLDIKGIMAAI.GetDataById(item.IHCHOJFOAAJ);
				if (dataById == null)
				{
					continue;
				}
				bool flag = true;
				for (int i = 0; i < dataById.AKJFLNJEBCF.Count; i++)
				{
					if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById.AKJFLNJEBCF[i]))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					list.Add(item);
				}
			}
		}
		list.Sort((LJJFLDCEHKI a, LJJFLDCEHKI b) => a.HDLBLNMJEIF.CompareTo(b.HDLBLNMJEIF));
		return list;
	}

	public byte FNOFCEDDPOC(uint ALBHOBDFKNO)
	{
		byte result = 0;
		if (FAAHLJNGAJL.ContainsKey(ALBHOBDFKNO))
		{
			result = 1;
		}
		else
		{
			FKDNMALGPJJ dataById = LKPKEOCIFAI.LJHBBHBCDBE.GetDataById(ALBHOBDFKNO);
			if (dataById == null)
			{
				return result;
			}
			if (dataById.FJPEDDJOIPP == 0 || Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById.FJPEDDJOIPP))
			{
				result = 2;
			}
		}
		return result;
	}

	public bool MPALJGCPIFK(uint EKAICMDIJDF)
	{
		EAIMDDBJIDF eAIMDDBJIDF = Singleton<BJMKLHLNMJL>.Instance.MFLEFIDAANF(10u);
		if (eAIMDDBJIDF == null)
		{
			return false;
		}
		return !eAIMDDBJIDF.JPDMBBLKAOK.ContainsKey(EKAICMDIJDF);
	}

	public int HMGEPFLPODK()
	{
		int num = 0;
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ArchivesInfo))
		{
			return num;
		}
		List<LJJFLDCEHKI> list = ONKCOPAGLNG(1u);
		for (int i = 0; i < list.Count; i++)
		{
			EEIOCCIIHDD dataById = LKPKEOCIFAI.AENIFGJKNCM.GetDataById(list.get_Item(i).IHCHOJFOAAJ);
			if (EDHFGBHLNFO(dataById.NIGNAOPNOIE))
			{
				num++;
			}
		}
		return num;
	}

	public void LEJDBEKIIEJ(uint KANBFHACCCK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FMMEIEPDCCD fMMEIEPDCCD = new FMMEIEPDCCD();
		fMMEIEPDCCD.DMHCKOJOPNN = KANBFHACCCK;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fMMEIEPDCCD, JJKNCOLEFOO);
	}

	public void HDPNBBAJCMG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MDOLNFJEHJE dKMPBDOFJNA = new MDOLNFJEHJE();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public int OOPFNNPFHKJ(uint IPOPMAMCKGL)
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_ArchivesDiffcultStory_" + IPOPMAMCKGL, -1);
	}

	private void KEHCEKBKLBO(DLDJEGPGIOI FJIJPJEHALB)
	{
		FAAHLJNGAJL = FJIJPJEHALB.DAOGMJOEPGH;
	}

	public List<GHFEFGAOKDF> MPPDADILHJD()
	{
		List<GHFEFGAOKDF> list = new List<GHFEFGAOKDF>();
		LKPKEOCIFAI.ANKPKFIGANJ.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.ANKPKFIGANJ.Count; i++)
		{
			list.Add(LKPKEOCIFAI.ANKPKFIGANJ[i]);
		}
		list.Sort((GHFEFGAOKDF x, GHFEFGAOKDF y) => x.IHCHOJFOAAJ.CompareTo(y.IHCHOJFOAAJ));
		return list;
	}

	public List<LEDCKKAJJIN> HNKNCAIDGEA()
	{
		LKPKEOCIFAI.IMBHICEIBDE.ForcePreLoadAll();
		return LKPKEOCIFAI.IMBHICEIBDE.GetList();
	}

	private void BPNAOJBPKOD(KDMPFOBNGNB FJIJPJEHALB)
	{
		ENABDLOMEFE = FJIJPJEHALB.BFFDDBIAKOO;
	}

	public List<ENDAKMHFOPD> GLCMOLAGNHF()
	{
		List<ENDAKMHFOPD> list = LKPKEOCIFAI.LBBOLGLDACP.GetList();
		list.Sort((ENDAKMHFOPD x, ENDAKMHFOPD y) => x.HDLBLNMJEIF.CompareTo(y.HDLBLNMJEIF));
		return list;
	}

	public bool LEFFGHBDIIE()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ArchivesInfo))
		{
			return false;
		}
		List<LJJFLDCEHKI> list = ONKCOPAGLNG(1u);
		for (int i = 0; i < list.Count; i++)
		{
			EEIOCCIIHDD dataById = LKPKEOCIFAI.AENIFGJKNCM.GetDataById(list.get_Item(i).IHCHOJFOAAJ);
			if (EDHFGBHLNFO(dataById.NIGNAOPNOIE))
			{
				return true;
			}
		}
		return false;
	}

	public int CIDNDEBBJJJ(GLICENCLDEM PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			GLICENCLDEM.Gun => 1, 
			GLICENCLDEM.Npc => 2, 
			_ => 0, 
		};
	}

	private void AHKCDBLEKDK(EKNGBBGGCOG FJIJPJEHALB)
	{
		OIGMBHEMFCO = FJIJPJEHALB.GMEBEJJFBAI / 100;
		CHPOLEBEHKD = FJIJPJEHALB.GMEBEJJFBAI;
		GIMEHLNLOIK dataById = LKPKEOCIFAI.AMNBKLEBACB.GetDataById(CHPOLEBEHKD);
		if (!GNKPJIPFPOD.TryGetValue(OIGMBHEMFCO, out var value))
		{
			value = new JICEMPFMNHH();
			GNKPJIPFPOD.Add(OIGMBHEMFCO, value);
		}
		value.NALILJIIMGF = dataById.HDLBLNMJEIF;
		value.BFNMHCFDELN = false;
		Singleton<MessageSystemEx>.Instance.SendMessage(1351u, null);
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NJKHENPIBDG>(AFKDMDMGOAJ.MsgScRecordRoom, PAFGNFPAPJA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EKNGBBGGCOG>(AFKDMDMGOAJ.MsgScRecordRoomUnLockDetail, AHKCDBLEKDK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GKGJKAAEFGC>(AFKDMDMGOAJ.MsgScRecordRoomGetDetailReward, PNHONLOMJCC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DLDJEGPGIOI>(AFKDMDMGOAJ.MsgScGetAvgInfo, KEHCEKBKLBO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LFBJGEKNGJH>(AFKDMDMGOAJ.MsgScGetAvgRewards, GBOKMOHHJOF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KDMPFOBNGNB>(AFKDMDMGOAJ.MsgScDarkZoneMonthly, BPNAOJBPKOD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KLNHEHICCHK>(AFKDMDMGOAJ.MsgCsClientReachCount, EENLCHPFLAP);
	}

	public void ELAJCEMPLHE(bool IDJOLHPECMD)
	{
		HKGLCDLOLCF = IDJOLHPECMD;
	}

	public List<uint> MGEJMDFMEHM()
	{
		List<uint> list = new List<uint>();
		JJGBOHEKEML dataById = LKPKEOCIFAI.AEMPKJNCCHK.GetDataById(1L);
		if (dataById != null)
		{
			list.AddRange(dataById.BJHIGAPDGBP);
		}
		return list;
	}

	public uint ODACIKAMFEM(uint ACOMAGONNML, uint HCKHPLLMMEA)
	{
		if (!ENABDLOMEFE.ContainsKey(ACOMAGONNML))
		{
			return 0u;
		}
		AHMLCADFPMC aHMLCADFPMC = ENABDLOMEFE[ACOMAGONNML];
		if (aHMLCADFPMC.JPDMBBLKAOK.ContainsKey(HCKHPLLMMEA))
		{
			return aHMLCADFPMC.JPDMBBLKAOK[HCKHPLLMMEA];
		}
		return 0u;
	}

	public bool JPBLLJBJIAI(MapField<uint, uint> LFDMOFIHHII)
	{
		int count = LFDMOFIHHII.Count;
		int num = 0;
		foreach (KeyValuePair<uint, uint> item in LFDMOFIHHII)
		{
			BBIPLPPPFFN bBIPLPPPFFN = Singleton<EEDEOLNDCFF>.Instance.HDOACDLEGAK(item.Key);
			if (bBIPLPPPFFN != null && bBIPLPPPFFN.KPLBBCMGMKJ >= item.Value)
			{
				num++;
			}
		}
		return num >= count;
	}

	public void GDBKAKAPEGP()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void PAFGNFPAPJA(NJKHENPIBDG FJIJPJEHALB)
	{
		GNKPJIPFPOD = FJIJPJEHALB.EEOJALBPEBP;
	}

	public bool CBFFGJBCBBD(uint IPOPMAMCKGL)
	{
		GIMEHLNLOIK dataById = LKPKEOCIFAI.AMNBKLEBACB.GetDataById(IPOPMAMCKGL);
		if (dataById == null)
		{
			return false;
		}
		LJJFLDCEHKI dataById2 = LKPKEOCIFAI.MFIKFGPFJCI.GetDataById(dataById.KCIPJFKDOHH);
		if (dataById2 == null)
		{
			return false;
		}
		bool result = false;
		if (dataById2.PAPJDGEPNMB == 1)
		{
			EEIOCCIIHDD dataById3 = LKPKEOCIFAI.AENIFGJKNCM.GetDataById(dataById2.IHCHOJFOAAJ);
			if (GNKPJIPFPOD.ContainsKey(dataById2.IHCHOJFOAAJ))
			{
				if (GNKPJIPFPOD[dataById2.IHCHOJFOAAJ].NALILJIIMGF >= dataById3.BJHIGAPDGBP.Count)
				{
					result = true;
				}
				else
				{
					for (int i = 0; i < dataById3.BJHIGAPDGBP.Count; i++)
					{
						if (IPOPMAMCKGL == dataById3.BJHIGAPDGBP[i])
						{
							result = GNKPJIPFPOD[dataById2.IHCHOJFOAAJ].NALILJIIMGF > i;
							break;
						}
					}
				}
			}
		}
		else if (Singleton<KILGDGPEMBF>.Instance.EOFBELJJFLN(dataById.AKLDKDNDKIP))
		{
			result = OOPFNNPFHKJ(IPOPMAMCKGL) > 0;
		}
		return result;
	}

	public List<CLHFHGJABNF> BNPHKMLAKOL()
	{
		LKPKEOCIFAI.DBHBPOIKAPB.ForcePreLoadAll();
		List<CLHFHGJABNF> list = new List<CLHFHGJABNF>();
		foreach (CLHFHGJABNF item in LKPKEOCIFAI.DBHBPOIKAPB.GetList())
		{
			if (!item.NBFLLOOIEMA && GHPHNOHEPOB(item.IHCHOJFOAAJ) && !Singleton<JPNCPBHPNLA>.Instance.LDMMHBGKLHF(item.NMELFILMEOH[0]))
			{
				list.Add(item);
			}
		}
		list.Sort((CLHFHGJABNF a, CLHFHGJABNF b) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xBF*/;
		});
		return list;
	}

	public int MIDOAJNHGCC(MFIGHDBBMCJ CHLOOJCBMLD = null)
	{
		int num = 0;
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Archives))
		{
			return num;
		}
		num += MJLGOJHMLGM();
		if (num > 0)
		{
			return num;
		}
		num += HMGEPFLPODK();
		num += (Singleton<AccountNetCmdHandler>.Instance.BBMIIFMIFIC() ? 1 : 0);
		num += (Singleton<EDKIFPKEJCF>.Instance.HIIEBPJCGFN("Main/Archives/ArchivesCenterAtlas/Archives_FestivalCare") ? 1 : 0);
		_ = 0;
		return num;
	}

	public int MJLGOJHMLGM()
	{
		int num = 0;
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ArchivesCharlsit))
		{
			return num;
		}
		if (Singleton<BJMKLHLNMJL>.Instance.MFLEFIDAANF(10u) == null)
		{
			return num;
		}
		List<CLHFHGJABNF>.Enumerator enumerator = BNPHKMLAKOL().GetEnumerator();
		while (enumerator.MoveNext())
		{
			CLHFHGJABNF current = enumerator.Current;
			uint gLMHFKJLMDP = current.NMELFILMEOH[0];
			if (current.FKEBJNKGGAG && Singleton<CBKFICBBIIB>.Instance.OLJJFBLKAHE(gLMHFKJLMDP) != 0 && Singleton<CBKFICBBIIB>.Instance.PKOKPPMGBAH(gLMHFKJLMDP) != 0)
			{
				num++;
				break;
			}
		}
		return num;
	}

	private void PNHONLOMJCC(GKGJKAAEFGC FJIJPJEHALB)
	{
		OIGMBHEMFCO = FJIJPJEHALB.LIIDPALFCAF;
		GNKPJIPFPOD[FJIJPJEHALB.LIIDPALFCAF].BFNMHCFDELN = true;
		Singleton<MessageSystemEx>.Instance.SendMessage(1351u, null);
	}
}
