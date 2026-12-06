using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using LogEngine;
using UnityEngine;

public class KCCEOAPFOEH : Singleton<KCCEOAPFOEH>
{
	public struct HADFEANAOLH
	{
		public uint CGHFLKCLPIG;

		public ulong HPCMNLKNIBB;

		public bool MKBACBHADCP;
	}

	public enum JAHPGAOJJPF
	{
		NotAchieved,
		CanClaimed,
		Received
	}

	private MHIONONMECD FEPBGAPLCGI;

	private uint CDFCGLBEGBE = 1u;

	private int NMCHBFNABMB = -1;

	private ulong NDAEPGIAPKC;

	public HADFEANAOLH MLKJCANDMGC = new HADFEANAOLH
	{
		MKBACBHADCP = false
	};

	private List<uint> KNLGANMAAPM = new List<uint>();

	private List<uint> ECMLKCKKPFL = new List<uint>();

	private List<uint> EMOKFDKEJMA = new List<uint>();

	private RepeatedField<uint> GLOJDJMMNJJ = new RepeatedField<uint>();

	[CompilerGenerated]
	private bool HGAEGNCHMLK__BackingField;

	private List<uint> LEEJIPBCADI = new List<uint>();

	public EKGHDILOPBO DMIKJCJPKGG = new EKGHDILOPBO();

	public Dictionary<uint, string> JPLOAIJCFLD = new Dictionary<uint, string>
	{
		{ 1003u, "Lobby_Bedromm_Task_A" },
		{ 1004u, "Lobby_Bedromm_Task_B" },
		{ 1005u, "Lobby_Bedromm_Task_C" }
	};

	private bool HEHPHDADFBP;

	private List<POAKFPDCHCF> GIGMEOELOLC = new List<POAKFPDCHCF>();

	public MHIONONMECD LNGOOLDOFDF => FEPBGAPLCGI;

	public uint CBPPKGOOKKL => CDFCGLBEGBE;

	public int MBMKNNBPBHF
	{
		get
		{
			if (NMCHBFNABMB == -1)
			{
				LKPKEOCIFAI.MPKPFICCHGL.ForcePreLoadAll();
				NMCHBFNABMB = (int)LKPKEOCIFAI.MPKPFICCHGL.Count;
			}
			return NMCHBFNABMB;
		}
	}

	public ulong GACFAGOIICM => NDAEPGIAPKC;

	public List<uint> EJOMOCFAJCC => KNLGANMAAPM;

	public List<uint> DNMNPDFLMBJ => ECMLKCKKPFL;

	public List<uint> GIMGFEPLAFP => EMOKFDKEJMA;

	public RepeatedField<uint> EKJCMIJMLDO => GLOJDJMMNJJ;

	public bool APCHLAOOHJO
	{
		[CompilerGenerated]
		get
		{
			return HGAEGNCHMLK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HGAEGNCHMLK__BackingField = value;
		}
	}

	public List<uint> OFLLADHAEKE => LEEJIPBCADI;

	public List<POAKFPDCHCF> ONEEDOEGEPP
	{
		get
		{
			if (GIGMEOELOLC.Count == 0)
			{
				DHPDMHBFCBC();
			}
			return GIGMEOELOLC;
		}
	}

	public int IFJNIDMHBKH()
	{
		LKPKEOCIFAI.CNKNPJCJGFH.ForcePreLoadAll();
		foreach (HDPEHEPCJPD item in LKPKEOCIFAI.CNKNPJCJGFH.GetList())
		{
			if (HOKFAFIOLLN(item))
			{
				return 1;
			}
		}
		return 0;
	}

	private void CCEAFMDGGGN(LPMLPBIHKEC AKJFLNJEBCF)
	{
		foreach (KeyValuePair<uint, uint> item in AKJFLNJEBCF.COAFCDIJBKA)
		{
			if (DMIKJCJPKGG.COAFCDIJBKA.ContainsKey(item.Key))
			{
				DMIKJCJPKGG.COAFCDIJBKA[item.Key] = item.Value;
			}
			else
			{
				DMIKJCJPKGG.COAFCDIJBKA.Add(item.Key, item.Value);
			}
		}
	}

	public bool HPCNFNHPKPL(uint KOKKEMABOMA)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (oIJFLKHENML.PAPJDGEPNMB == 164)
		{
			PDKJEBJKKFJ dataById = LKPKEOCIFAI.LEDIHLCHMHO.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0], ignoreEmpty: true);
			if (dataById != null)
			{
				return dataById.PDMKPKOJOFD.Count > 0;
			}
			return false;
		}
		if (oIJFLKHENML.PAPJDGEPNMB == 161)
		{
			EDFFAMOCNCM dataById2 = LKPKEOCIFAI.EPGDHCEDEEH.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0], ignoreEmpty: true);
			if (dataById2 != null)
			{
				return dataById2.CBNANIEIDMO.Count > 0;
			}
			return false;
		}
		return false;
	}

	public JAHPGAOJJPF MNFKPNIJELL(uint ADELGIFNHKO)
	{
		if (ADELGIFNHKO > CDFCGLBEGBE)
		{
			return JAHPGAOJJPF.NotAchieved;
		}
		if (GLOJDJMMNJJ.Contains(ADELGIFNHKO))
		{
			return JAHPGAOJJPF.Received;
		}
		return JAHPGAOJJPF.CanClaimed;
	}

	public void ODHACJOKFLL(bool GNPEIJIEMJM)
	{
		if (APCHLAOOHJO != GNPEIJIEMJM)
		{
			APCHLAOOHJO = GNPEIJIEMJM;
			LoggerHelper.Info($"[LobbyLevelUp] SetBlockLevelUp={GNPEIJIEMJM}");
		}
	}

	public bool FAKIDMEIPPK(uint FCPGFIFHLFO, bool FCDGHMGAKDL = false)
	{
		LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO);
		if (dataById != null && dataById.ICHENGEAMGJ != 0)
		{
			return Singleton<ELCLECKEIGP>.Instance.IHIFNHABBAL(FCPGFIFHLFO);
		}
		if (FCDGHMGAKDL)
		{
			BDFCAFEJNNF dataById2 = LKPKEOCIFAI.EIFIJOAHBNO.GetDataById(FCPGFIFHLFO);
			if (dataById2 == null)
			{
				return false;
			}
			foreach (uint item in dataById2.ONFNKGIOIAH)
			{
				if (!ILKCDDJHNFD(item))
				{
					return false;
				}
			}
			return true;
		}
		if (dataById == null)
		{
			return false;
		}
		if (dataById.PKIOIDKPECP == LKPKEOCIFAI.IHMIGPPBMCB.KDAHAMNMLNL)
		{
			return LDNBBPEJOKE(dataById.ONFNKGIOIAH);
		}
		if (dataById.HBAPDNOAEOI == 0)
		{
			return true;
		}
		if (dataById.HBAPDNOAEOI == 6)
		{
			return true;
		}
		return KNLGANMAAPM.Contains(FCPGFIFHLFO);
	}

	public void PLCPPGPAJOP(List<uint> GHOILEMOMNP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyBedRoom, GHOILEMOMNP.ToArray(), JJKNCOLEFOO);
	}

	public void LCJPOLKJFEO()
	{
		MLKJCANDMGC.HPCMNLKNIBB = 0uL;
		if (MLKJCANDMGC.CGHFLKCLPIG == 0)
		{
			MLKJCANDMGC.MKBACBHADCP = false;
		}
	}

	public bool KPNPBMFEDGA(uint FCPGFIFHLFO, bool FCDGHMGAKDL = false)
	{
		if ((Singleton<ELCLECKEIGP>.Instance.AHDPAHGJGJH || Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF || Singleton<BNCAOIBMLMO>.Instance.EHOAAJOFOMF != 0 || Singleton<BNCAOIBMLMO>.Instance.PNFGEJOBMDL != 0) && LobbyHelper.CPNLJKGNMAK())
		{
			List<KGMCKCGNLHH> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.BJEIKPKFIPD();
			POAKFPDCHCF pOAKFPDCHCF = BAFNCNKPPJJ(FCPGFIFHLFO);
			if (pOAKFPDCHCF != null && list != null && list.Count > 0)
			{
				KGMCKCGNLHH kGMCKCGNLHH = list.get_Item(list.Count - 1);
				if (kGMCKCGNLHH.CNLMPCFIHMD.MKEBHFAAGCK.Count > 0 && kGMCKCGNLHH.CNLMPCFIHMD.MKEBHFAAGCK.Contains(pOAKFPDCHCF.MCFFCOHPAJP))
				{
					return false;
				}
			}
		}
		return FAKIDMEIPPK(FCPGFIFHLFO, FCDGHMGAKDL);
	}

	public bool HOKFAFIOLLN(HDPEHEPCJPD IMANAFKHDDF)
	{
		bool result = false;
		if (PBFBBPMKLLI(IMANAFKHDDF.IHCHOJFOAAJ) == 1)
		{
			result = true;
			foreach (KeyValuePair<uint, uint> item in IMANAFKHDDF.FNCPCBDIIOM)
			{
				if (Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(item.Key, MDNIILLFDAD: false, 0L) < item.Value)
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	private void IBMAKPEEHIO(MHIONONMECD BPNAMLNEDMJ)
	{
		FEPBGAPLCGI = BPNAMLNEDMJ;
		CDFCGLBEGBE = BPNAMLNEDMJ.CBLHHMLLKCE;
		NDAEPGIAPKC = BPNAMLNEDMJ.LDGIGHCJCIM;
		foreach (KeyValuePair<uint, OJGCBKJPDDC> item in BPNAMLNEDMJ.PHHCLJKEBIO)
		{
			LHDKKAPAKEO(item.Key);
			foreach (uint item2 in item.Value.KFCICKNNKFC)
			{
				AEAGGIBELGL(item2);
				POAKFPDCHCF dataById = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(item2);
				if (dataById == null)
				{
					continue;
				}
				foreach (uint item3 in dataById.MCKPDPHDGPE)
				{
					ALPGHNCIODH(item3);
				}
			}
		}
		GLOJDJMMNJJ = BPNAMLNEDMJ.EKJCMIJMLDO;
		EOPMEKBHHCE();
		Singleton<IPBMGBAOIHH>.Instance.IIDDOGFODDB();
		JCGIDDACKOP();
		BNIJOLAKIEF(BPNAMLNEDMJ.FDGEFGMBABG);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyPartUnlock, null, null);
	}

	public void GJOFPCJDLCK()
	{
		MLKJCANDMGC.CGHFLKCLPIG = 0u;
		MLKJCANDMGC.HPCMNLKNIBB = 0uL;
		MLKJCANDMGC.MKBACBHADCP = false;
	}

	public bool LDNBBPEJOKE(uint FCPGFIFHLFO)
	{
		POAKFPDCHCF pOAKFPDCHCF = BAFNCNKPPJJ(FCPGFIFHLFO);
		if (pOAKFPDCHCF == null)
		{
			return true;
		}
		LKPKEOCIFAI.CNKNPJCJGFH.ForcePreLoadAll();
		foreach (HDPEHEPCJPD item in LKPKEOCIFAI.CNKNPJCJGFH.GetList())
		{
			if (item.EKPDJGAPIPA == pOAKFPDCHCF.MCFFCOHPAJP)
			{
				return PBFBBPMKLLI(item.IHCHOJFOAAJ) == 2;
			}
		}
		return true;
	}

	public bool ILKCDDJHNFD(uint FCPGFIFHLFO, bool FCDGHMGAKDL = false)
	{
		if ((Singleton<ELCLECKEIGP>.Instance.AHDPAHGJGJH || Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF || Singleton<BNCAOIBMLMO>.Instance.EHOAAJOFOMF != 0 || Singleton<BNCAOIBMLMO>.Instance.PNFGEJOBMDL != 0) && LobbyHelper.CPNLJKGNMAK())
		{
			List<KGMCKCGNLHH> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.BJEIKPKFIPD();
			POAKFPDCHCF pOAKFPDCHCF = BAFNCNKPPJJ(FCPGFIFHLFO);
			if (pOAKFPDCHCF != null && list != null && list.Count > 0)
			{
				KGMCKCGNLHH kGMCKCGNLHH = list.get_Item(list.Count - 1);
				if (kGMCKCGNLHH.CNLMPCFIHMD.MKEBHFAAGCK.Count > 0 && kGMCKCGNLHH.CNLMPCFIHMD.MKEBHFAAGCK.Contains(pOAKFPDCHCF.MCFFCOHPAJP))
				{
					return false;
				}
			}
			return true;
		}
		return FAKIDMEIPPK(FCPGFIFHLFO, FCDGHMGAKDL);
	}

	public (float curLvAddExp, float curLvNextExp) EBJJGKIFCPO()
	{
		if (CBPPKGOOKKL >= MBMKNNBPBHF)
		{
			OGLMIDJKPFM dataById = LKPKEOCIFAI.MPKPFICCHGL.GetDataById(CBPPKGOOKKL - 1);
			OGLMIDJKPFM dataById2 = LKPKEOCIFAI.MPKPFICCHGL.GetDataById(MBMKNNBPBHF);
			return (curLvAddExp: dataById2.LDGIGHCJCIM - dataById.LDGIGHCJCIM, curLvNextExp: dataById2.LDGIGHCJCIM - dataById.LDGIGHCJCIM);
		}
		OGLMIDJKPFM dataById3 = LKPKEOCIFAI.MPKPFICCHGL.GetDataById(CBPPKGOOKKL);
		uint num = 0u;
		if (dataById3 != null)
		{
			num = dataById3.LDGIGHCJCIM;
		}
		uint num2 = (uint)(int)GACFAGOIICM - num;
		OGLMIDJKPFM dataById4 = LKPKEOCIFAI.MPKPFICCHGL.GetDataById(CBPPKGOOKKL + 1);
		if (num2 > dataById4.LDGIGHCJCIM - num)
		{
			Debug.LogError("大休息室经验非法，可能是改表导致，请重置大休息室等级或更换新账号");
			num2 = 0u;
		}
		return (curLvAddExp: num2, curLvNextExp: dataById4.LDGIGHCJCIM - num);
	}

	private void EINEAMBNHAB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM != null && (uint)DKMPBDOFJNA.PGLIFEADPLM == 202)
		{
			JCGIDDACKOP();
		}
	}

	public bool KEKEBLKFNIA(uint FCPGFIFHLFO, bool FCDGHMGAKDL = false)
	{
		uint num = 0u;
		num = ((!FCDGHMGAKDL) ? FCPGFIFHLFO : LKPKEOCIFAI.EIFIJOAHBNO.GetDataById(FCPGFIFHLFO).ONFNKGIOIAH[0]);
		LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(num);
		if (dataById.HBAPDNOAEOI == 0)
		{
			return true;
		}
		if (dataById.HBAPDNOAEOI == 6)
		{
			return true;
		}
		POAKFPDCHCF pOAKFPDCHCF = BAFNCNKPPJJ(num);
		if (pOAKFPDCHCF == null)
		{
			return true;
		}
		return pOAKFPDCHCF.DOOMPPCCIDO <= CBPPKGOOKKL;
	}

	public void LGHGCLJBOGO(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			NMDFIDNMMPO(JJKNCOLEFOO);
		}
	}

	public void CPGAGFADBJA(List<uint> IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (IHCHOJFOAAJ != null && IHCHOJFOAAJ.Count > 0)
		{
			PHIFOCNCHKM pHIFOCNCHKM = new PHIFOCNCHKM();
			pHIFOCNCHKM.OHJINEPNLBK.AddRange(IHCHOJFOAAJ);
			DMIKJCJPKGG.MCFJMGMICFE.AddRange(IHCHOJFOAAJ);
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pHIFOCNCHKM, JJKNCOLEFOO);
		}
	}

	private int KKNECDJEGGA(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		uint num = CBJNHMPKKCN.IDCDGIOHPGO.KBPCOLMMOPB();
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(num);
		bool flag = LobbyHelper.AJNNEDLFFAO(num);
		if ((dataById != null && dataById.JINKPHMFNAN.Count > 0 && !AOEHMNIPLBF(num)) & flag)
		{
			int num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.HJIEKEMOAPE.First().Key, 0L);
			if (dataById.DOOMPPCCIDO <= CBPPKGOOKKL && num2 >= dataById.HJIEKEMOAPE.First().Value)
			{
				return 1;
			}
		}
		return 0;
	}

	public List<HDPEHEPCJPD> MFKAPPGOHIP()
	{
		List<HDPEHEPCJPD> list = new List<HDPEHEPCJPD>();
		LKPKEOCIFAI.CNKNPJCJGFH.ForcePreLoadAll();
		foreach (HDPEHEPCJPD item in LKPKEOCIFAI.CNKNPJCJGFH.GetList())
		{
			if (PBFBBPMKLLI(item.IHCHOJFOAAJ) != 2)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void NIFDIPMPEHD(ELJKFCPJICJ BPNAMLNEDMJ)
	{
		MLKJCANDMGC.CGHFLKCLPIG += BPNAMLNEDMJ.FAPKFNKKECK - CDFCGLBEGBE;
		MLKJCANDMGC.HPCMNLKNIBB += BPNAMLNEDMJ.MIJAPCNLCFN - NDAEPGIAPKC;
		MLKJCANDMGC.MKBACBHADCP = true;
		CDFCGLBEGBE = BPNAMLNEDMJ.FAPKFNKKECK;
		NDAEPGIAPKC = BPNAMLNEDMJ.MIJAPCNLCFN;
		Singleton<IPBMGBAOIHH>.Instance.IIDDOGFODDB();
	}

	public bool GMMMPCNBMAA()
	{
		LKPKEOCIFAI.CNKNPJCJGFH.ForcePreLoadAll();
		List<HDPEHEPCJPD> list = LKPKEOCIFAI.CNKNPJCJGFH.GetList();
		bool result = true;
		foreach (HDPEHEPCJPD item in list)
		{
			if (item.PAPJDGEPNMB == 1 && PBFBBPMKLLI(item.IHCHOJFOAAJ) != 2)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public uint GDDHBCKBBFJ(uint KBJNPLJFEIL)
	{
		uint result = KBJNPLJFEIL % 1000000;
		uint num = KBJNPLJFEIL / 1000000;
		if (LKPKEOCIFAI.CNKNPJCJGFH.GetDataById(num, ignoreEmpty: true) != null)
		{
			return result;
		}
		return 0u;
	}

	private void IOBFIEHDJFD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LGHGCLJBOGO();
	}

	public bool BPHCFOCPPAB()
	{
		return PBFBBPMKLLI(1001u) == 2;
	}

	public void LCAOKHPOHFH(uint CJJKMPMJOGB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HIJCENHOOAH dKMPBDOFJNA = new HIJCENHOOAH
		{
			EKOGLCCPAPK = CJJKMPMJOGB
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MHIONONMECD>(AFKDMDMGOAJ.MsgScLobbyGetBuildInfo, IBMAKPEEHIO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ELJKFCPJICJ>(AFKDMDMGOAJ.MsgScLobbyUpGrade, NIFDIPMPEHD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LJHNMDCJHMC>(AFKDMDMGOAJ.MsgScLobbyClaimLevelReward, GNMNBNKBCKG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AIMNFEDAFAL>(AFKDMDMGOAJ.MsgScLobbyUnlockRoom, NMFIMDGENJA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EMBFOGGEKAK>(AFKDMDMGOAJ.MsgScLobbyUnlockPart, MHHOCEKMOFG);
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, EINEAMBNHAB);
		Singleton<MessageSystemEx>.Instance.AddListener(1416u, IOBFIEHDJFD);
		DILJDCBGKCN();
	}

	public bool CPDADNGFIOM(uint KOKKEMABOMA)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (oIJFLKHENML.PAPJDGEPNMB == 164)
		{
			IHDMGCPOKLN dataById = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0], ignoreEmpty: true);
			if (dataById != null)
			{
				return dataById.EMLOALDLNFJ != 0;
			}
			return false;
		}
		if (oIJFLKHENML.PAPJDGEPNMB == 161)
		{
			CONDFODNIPL dataById2 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0], ignoreEmpty: true);
			if (dataById2 != null)
			{
				return dataById2.EDCONHJIDOF != 0;
			}
			return false;
		}
		return false;
	}

	public bool FAJHABCJMKC()
	{
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(44027u);
	}

	public uint LMJAAFOOIML(HDPEHEPCJPD DMLAAAJAFLL)
	{
		uint num = LKPKEOCIFAI.IHMIGPPBMCB.KDAHAMNMLNL;
		return DMLAAAJAFLL.IHCHOJFOAAJ * 1000000 + num;
	}

	public int CNECNINDOKE(uint FGGOFDJBDKM)
	{
		if (FGGOFDJBDKM == LKPKEOCIFAI.IHMIGPPBMCB.KDAHAMNMLNL)
		{
			return IFJNIDMHBKH() + JDJONHKPFIB();
		}
		string jOKMLKMJMFD = "Main/Lobby/Clean/Room/" + FGGOFDJBDKM;
		int num = Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM(jOKMLKMJMFD);
		PPIHHMDHECK dataById = LKPKEOCIFAI.KJDEDLLFFAM.GetDataById(FGGOFDJBDKM);
		if (dataById != null)
		{
			foreach (uint item in dataById.EKOGLCCPAPK)
			{
				if (LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(item).FEDNBMLDFPE == 1)
				{
					string jOKMLKMJMFD2 = "Main/Lobby/Clean/Part/" + item;
					num += Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM(jOKMLKMJMFD2);
				}
			}
		}
		return num;
	}

	private void MHHOCEKMOFG(EMBFOGGEKAK BPNAMLNEDMJ)
	{
		AEAGGIBELGL(BPNAMLNEDMJ.EKOGLCCPAPK);
		foreach (uint item in LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(BPNAMLNEDMJ.EKOGLCCPAPK).MCKPDPHDGPE)
		{
			ALPGHNCIODH(item);
		}
		JCGIDDACKOP();
		Singleton<ELCLECKEIGP>.Instance.FADEDDHIDIK();
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyPartUnlock, null, BPNAMLNEDMJ.EKOGLCCPAPK);
	}

	public void HIEEPMPIBJD()
	{
		FEPBGAPLCGI = null;
		CDFCGLBEGBE = 1u;
		NDAEPGIAPKC = 0uL;
		GJOFPCJDLCK();
		KNLGANMAAPM.Clear();
		EMOKFDKEJMA.Clear();
		ECMLKCKKPFL.Clear();
		EKJCMIJMLDO.Clear();
	}

	public void LKIDIAGOGBJ()
	{
		MFIGHDBBMCJ mFIGHDBBMCJ = Singleton<EDKIFPKEJCF>.Instance.OCBFCECEKHL("Main/Lobby/Clean/Part");
		if (mFIGHDBBMCJ == null)
		{
			return;
		}
		foreach (KeyValuePair<string, MFIGHDBBMCJ> item in mFIGHDBBMCJ.DPOGGFKLJLI)
		{
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(item.Value.LAIGGDHAOMK);
		}
	}

	private void GNMNBNKBCKG(LJHNMDCJHMC BPNAMLNEDMJ)
	{
		GLOJDJMMNJJ = BPNAMLNEDMJ.EKJCMIJMLDO;
	}

	public POAKFPDCHCF BAFNCNKPPJJ(uint IHCHOJFOAAJ)
	{
		uint num = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(IHCHOJFOAAJ).EIOGAFCGGAF;
		foreach (uint item in LKPKEOCIFAI.KJDEDLLFFAM.GetDataById(num).EKOGLCCPAPK)
		{
			POAKFPDCHCF dataById = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(item);
			if (dataById.MCKPDPHDGPE.Contains(IHCHOJFOAAJ))
			{
				return dataById;
			}
		}
		return null;
	}

	private void BNIJOLAKIEF(EKGHDILOPBO CBJNHMPKKCN)
	{
		LEEJIPBCADI.Clear();
		LKPKEOCIFAI.JIBMJKOPLEJ.ForcePreLoadAll();
		foreach (NGGBAOMODNK item in LKPKEOCIFAI.JIBMJKOPLEJ.GetList())
		{
			if (item.DJGPIFCAILJ == 3)
			{
				LEEJIPBCADI.Add(item.FDKMFJFIDEI);
			}
		}
		DMIKJCJPKGG = CBJNHMPKKCN;
		Singleton<EFGLCGLPMEC>.Instance.CMEPMCLNOIN();
	}

	public bool OOIACOFHJGD(uint CJJKMPMJOGB)
	{
		if (Singleton<ELCLECKEIGP>.Instance.AHDPAHGJGJH || Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF || Singleton<BNCAOIBMLMO>.Instance.EHOAAJOFOMF != 0 || Singleton<BNCAOIBMLMO>.Instance.PNFGEJOBMDL != 0)
		{
			if (LobbyHelper.CPNLJKGNMAK())
			{
				List<KGMCKCGNLHH> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.BJEIKPKFIPD();
				if (list != null && list.Count > 0)
				{
					KGMCKCGNLHH kGMCKCGNLHH = list.get_Item(list.Count - 1);
					if (kGMCKCGNLHH.CNLMPCFIHMD.MKEBHFAAGCK.Count > 0 && kGMCKCGNLHH.CNLMPCFIHMD.MKEBHFAAGCK.Contains(CJJKMPMJOGB))
					{
						return false;
					}
				}
			}
			return true;
		}
		return ECPFGBMGDJA(CJJKMPMJOGB);
	}

	public void KGEJCAEDAIK(uint AGKADOCAFLD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MPDCDPEKAGJ dKMPBDOFJNA = new MPDCDPEKAGJ
		{
			EJOEJOKBFHH = AGKADOCAFLD
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void AEAGGIBELGL(uint CJJKMPMJOGB)
	{
		if (!EMOKFDKEJMA.Contains(CJJKMPMJOGB))
		{
			EMOKFDKEJMA.Add(CJJKMPMJOGB);
		}
	}

	public void JCGIDDACKOP()
	{
		LKIDIAGOGBJ();
		NGCHEAFCAKF();
	}

	public bool JJANFCIGDID()
	{
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(44026u);
	}

	public float EEMIKCBIAPC()
	{
		uint num = CBPPKGOOKKL - MLKJCANDMGC.CGHFLKCLPIG;
		if (num >= MBMKNNBPBHF)
		{
			return 1f;
		}
		OGLMIDJKPFM dataById = LKPKEOCIFAI.MPKPFICCHGL.GetDataById(num);
		uint num2 = 0u;
		if (dataById != null)
		{
			num2 = dataById.LDGIGHCJCIM;
		}
		uint num3 = (uint)(int)(GACFAGOIICM - MLKJCANDMGC.HPCMNLKNIBB) - num2;
		OGLMIDJKPFM dataById2 = LKPKEOCIFAI.MPKPFICCHGL.GetDataById(num + 1);
		if (num3 > dataById2.LDGIGHCJCIM - num2)
		{
			Debug.LogError("大休息室经验非法，可能是改表导致，请重置大休息室等级或更换新账号");
			num3 = 0u;
		}
		return (float)num3 * 1f / (float)(dataById2.LDGIGHCJCIM - num2);
	}

	public int PBFBBPMKLLI(uint ACLCIKLAFPD)
	{
		if (DMIKJCJPKGG.OEJKHFDHNKK.Contains(ACLCIKLAFPD))
		{
			return 2;
		}
		foreach (uint item in LKPKEOCIFAI.CNKNPJCJGFH.GetDataById(ACLCIKLAFPD).ALIEKLKFKJL)
		{
			if (!DMIKJCJPKGG.OEJKHFDHNKK.Contains(item))
			{
				return 0;
			}
		}
		return 1;
	}

	public bool GDDMEKPCHFE(uint HNPMAKOFEGO)
	{
		if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyBedRoom, HNPMAKOFEGO) == PNJFNFMIEAA.Received)
		{
			return false;
		}
		return !DMIKJCJPKGG.MCFJMGMICFE.Contains(HNPMAKOFEGO);
	}

	public bool HONKDBOFJHA(uint HNPMAKOFEGO)
	{
		DIHEHJOJCCG dataById = LKPKEOCIFAI.LOPMMNFIFFG.GetDataById(HNPMAKOFEGO);
		return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.LMPKNNDBFFF;
	}

	private void ALPGHNCIODH(uint FCPGFIFHLFO)
	{
		if (!KNLGANMAAPM.Contains(FCPGFIFHLFO))
		{
			KNLGANMAAPM.Add(FCPGFIFHLFO);
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.UpdateFurniture, null, FCPGFIFHLFO);
		}
	}

	private int HGIFDEFNDIC(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		uint num = CBJNHMPKKCN.IDCDGIOHPGO.KBPCOLMMOPB();
		POAKFPDCHCF dataById = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(num);
		if (dataById != null && AOEHMNIPLBF(dataById.FDDMBOMMIPI) && !OOIACOFHJGD(num) && dataById.HJIEKEMOAPE.Count > 0)
		{
			int num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.HJIEKEMOAPE.First().Key, 0L);
			if (dataById.DOOMPPCCIDO <= CBPPKGOOKKL && num2 >= dataById.HJIEKEMOAPE.First().Value)
			{
				return 1;
			}
		}
		return 0;
	}

	public void NGCHEAFCAKF()
	{
		MFIGHDBBMCJ mFIGHDBBMCJ = Singleton<EDKIFPKEJCF>.Instance.OCBFCECEKHL("Main/Lobby/Clean/Room");
		if (mFIGHDBBMCJ == null)
		{
			return;
		}
		foreach (KeyValuePair<string, MFIGHDBBMCJ> item in mFIGHDBBMCJ.DPOGGFKLJLI)
		{
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(item.Value.LAIGGDHAOMK);
		}
	}

	public float FLFMMJELAOK()
	{
		if (CBPPKGOOKKL >= MBMKNNBPBHF)
		{
			return 1f;
		}
		OGLMIDJKPFM dataById = LKPKEOCIFAI.MPKPFICCHGL.GetDataById(CBPPKGOOKKL);
		uint num = 0u;
		if (dataById != null)
		{
			num = dataById.LDGIGHCJCIM;
		}
		uint num2 = (uint)(int)GACFAGOIICM - num;
		OGLMIDJKPFM dataById2 = LKPKEOCIFAI.MPKPFICCHGL.GetDataById(CBPPKGOOKKL + 1);
		if (num2 > dataById2.LDGIGHCJCIM - num)
		{
			Debug.LogError("大休息室经验非法，可能是改表导致，请重置大休息室等级或更换新账号");
			num2 = 0u;
		}
		return (float)num2 * 1f / (float)(dataById2.LDGIGHCJCIM - num);
	}

	public bool IMHNCFKCHPE(uint FGGOFDJBDKM)
	{
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById != null && dataById.DJGPIFCAILJ == 3)
		{
			return GMMMPCNBMAA();
		}
		return ECMLKCKKPFL.Contains(FGGOFDJBDKM);
	}

	private void DILJDCBGKCN()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KOKNACMEKIP>(AFKDMDMGOAJ.MsgScLobbyBedRoomRebuildUnlock, PINGEKKLNID);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LPMLPBIHKEC>(AFKDMDMGOAJ.MsgScLobbyBedroomTaskItemUpdate, CCEAFMDGGGN);
	}

	public void CLIEPLLNGEP(List<uint> JLMBMCAMINB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MHBAIOMIOOA mHBAIOMIOOA = new MHBAIOMIOOA();
		mHBAIOMIOOA.APCGEFHILLB.AddRange(JLMBMCAMINB);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mHBAIOMIOOA, JJKNCOLEFOO);
	}

	public GameObject CLDDHNFILFB(uint NPDMPEGALKI)
	{
		if (JPLOAIJCFLD.ContainsKey(NPDMPEGALKI))
		{
			string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_interaction/" + JPLOAIJCFLD.get_Item(NPDMPEGALKI) + ".prefab";
			if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(lJOKKHADJFE))
			{
				GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
				gameObject.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform, worldPositionStays: false);
				return gameObject;
			}
			return null;
		}
		return null;
	}

	private void DHPDMHBFCBC()
	{
		LKPKEOCIFAI.HBCIGLLEPJB.ForcePreLoadAll();
		List<POAKFPDCHCF> list = LKPKEOCIFAI.HBCIGLLEPJB.GetList();
		GIGMEOELOLC.Clear();
		foreach (POAKFPDCHCF item in list)
		{
			if (item.FEDNBMLDFPE == 1)
			{
				GIGMEOELOLC.Add(item);
			}
		}
		GIGMEOELOLC.Sort((POAKFPDCHCF x, POAKFPDCHCF y) => (x.DOOMPPCCIDO == y.DOOMPPCCIDO) ? x.MCFFCOHPAJP.CompareTo(y.MCFFCOHPAJP) : x.DOOMPPCCIDO.CompareTo(y.DOOMPPCCIDO));
		LKPKEOCIFAI.JIBMJKOPLEJ.ForcePreLoadAll();
		LKPKEOCIFAI.JIBMJKOPLEJ.GetList();
	}

	private void PINGEKKLNID(KOKNACMEKIP AKJFLNJEBCF)
	{
		bool flag = GMMMPCNBMAA();
		DMIKJCJPKGG.OEJKHFDHNKK.Add(AKJFLNJEBCF.FDFNFNJPGKO);
		if (!flag && GMMMPCNBMAA())
		{
			Singleton<EFGLCGLPMEC>.Instance.CMEPMCLNOIN();
		}
	}

	private void NMFIMDGENJA(AIMNFEDAFAL BPNAMLNEDMJ)
	{
		LHDKKAPAKEO(BPNAMLNEDMJ.EJOEJOKBFHH);
		foreach (uint item in BPNAMLNEDMJ.GNFCOGGNDKE.KFCICKNNKFC)
		{
			AEAGGIBELGL(item);
			foreach (uint item2 in LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(item).MCKPDPHDGPE)
			{
				ALPGHNCIODH(item2);
			}
		}
		JCGIDDACKOP();
		Singleton<MessageSystemEx>.Instance.SendMessage(41507u, null, BPNAMLNEDMJ.EJOEJOKBFHH);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyPartUnlock, null, null);
	}

	public POAKFPDCHCF HEPNOPMEBEB()
	{
		foreach (POAKFPDCHCF item in ONEEDOEGEPP)
		{
			if (!OOIACOFHJGD(item.MCFFCOHPAJP) && item.DOOMPPCCIDO <= CBPPKGOOKKL)
			{
				uint key = item.JINKPHMFNAN.First().Key;
				if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(key, 0L) >= item.JINKPHMFNAN.First().Value)
				{
					return item;
				}
			}
		}
		return null;
	}

	public bool AOEHMNIPLBF(uint FGGOFDJBDKM)
	{
		if (Singleton<ELCLECKEIGP>.Instance.AHDPAHGJGJH || Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF || Singleton<BNCAOIBMLMO>.Instance.EHOAAJOFOMF != 0 || Singleton<BNCAOIBMLMO>.Instance.PNFGEJOBMDL != 0)
		{
			return true;
		}
		return IMHNCFKCHPE(FGGOFDJBDKM);
	}

	public void PBCPADHEOKA(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GFEKOJFPMEB gFEKOJFPMEB = new GFEKOJFPMEB();
		gFEKOJFPMEB.FDFNFNJPGKO = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gFEKOJFPMEB, JJKNCOLEFOO);
	}

	public bool PHDALJGNFPE(uint FGGOFDJBDKM)
	{
		if (FGGOFDJBDKM == 109)
		{
			return JJANFCIGDID();
		}
		return AOEHMNIPLBF(FGGOFDJBDKM);
	}

	public int JDJONHKPFIB()
	{
		int num = 0;
		LKPKEOCIFAI.LOPMMNFIFFG.ForcePreLoadAll();
		foreach (DIHEHJOJCCG item in LKPKEOCIFAI.LOPMMNFIFFG.GetList())
		{
			PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyBedRoom, item.IHCHOJFOAAJ);
			if (HONKDBOFJHA(item.IHCHOJFOAAJ) && EDJFHKLACGO(item.IHCHOJFOAAJ) && pNJFNFMIEAA == PNJFNFMIEAA.CanReceive)
			{
				num++;
			}
		}
		return num;
	}

	public void EGEEKKGNHJB()
	{
		MLKJCANDMGC.CGHFLKCLPIG = 0u;
		if (MLKJCANDMGC.HPCMNLKNIBB == 0)
		{
			MLKJCANDMGC.MKBACBHADCP = false;
		}
	}

	public bool EDJFHKLACGO(uint IHCHOJFOAAJ)
	{
		uint key = LKPKEOCIFAI.LOPMMNFIFFG.GetDataById(IHCHOJFOAAJ).AGIAEBKPEIM.First().Key;
		if (!LKPKEOCIFAI.IHMIGPPBMCB.KFEGHBGMNBO.ContainsKey(key))
		{
			return true;
		}
		uint num = LKPKEOCIFAI.IHMIGPPBMCB.KFEGHBGMNBO[key];
		int num2 = 0;
		if (DMIKJCJPKGG.COAFCDIJBKA.ContainsKey(key))
		{
			num2 = (int)DMIKJCJPKGG.COAFCDIJBKA[key];
		}
		if (num2 >= num)
		{
			return false;
		}
		return true;
	}

	public void EOPMEKBHHCE()
	{
		if (HEHPHDADFBP)
		{
			return;
		}
		HEHPHDADFBP = true;
		LKPKEOCIFAI.HBCIGLLEPJB.ForcePreLoadAll();
		List<POAKFPDCHCF> list = LKPKEOCIFAI.HBCIGLLEPJB.GetList();
		LKPKEOCIFAI.JIBMJKOPLEJ.ForcePreLoadAll();
		List<NGGBAOMODNK> list2 = LKPKEOCIFAI.JIBMJKOPLEJ.GetList();
		foreach (POAKFPDCHCF item in list)
		{
			if (!item.KAMOOMIPGHD)
			{
				string jOKMLKMJMFD = "Main/Lobby/Clean/Part/" + item.MCFFCOHPAJP;
				Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD, HGIFDEFNDIC);
			}
		}
		foreach (NGGBAOMODNK item2 in list2)
		{
			if (!item2.KAMOOMIPGHD && item2.DJGPIFCAILJ == 1)
			{
				string jOKMLKMJMFD2 = "Main/Lobby/Clean/Room/" + item2.FDKMFJFIDEI;
				Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD2, KKNECDJEGGA);
			}
		}
	}

	public void HPGDDMBJJPD(HDPEHEPCJPD IMANAFKHDDF)
	{
		if (IMANAFKHDDF.EHMIMCKGNEO.Count <= 0)
		{
			return;
		}
		foreach (uint item in IMANAFKHDDF.EHMIMCKGNEO)
		{
			foreach (uint item2 in LKPKEOCIFAI.EIFIJOAHBNO.GetDataById(item).ONFNKGIOIAH)
			{
				Singleton<ELCLECKEIGP>.Instance.OFPNBJBKEOG.Remove(item2);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(item2)?.BNNFCDLNJCN();
			}
		}
	}

	public void NMDFIDNMMPO(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JEMLOKAHBPK dKMPBDOFJNA = new JEMLOKAHBPK();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void LHDKKAPAKEO(uint KIBFAJCGANA)
	{
		if (!ECMLKCKKPFL.Contains(KIBFAJCGANA))
		{
			ECMLKCKKPFL.Add(KIBFAJCGANA);
		}
	}

	public void HCGCKKDMLBG(uint FCPGFIFHLFO)
	{
		if (ILKCDDJHNFD(FCPGFIFHLFO))
		{
			return;
		}
		uint num = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO).EIOGAFCGGAF;
		foreach (uint item in LKPKEOCIFAI.KJDEDLLFFAM.GetDataById(num).EKOGLCCPAPK)
		{
			if (LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(item).MCKPDPHDGPE.Contains(FCPGFIFHLFO))
			{
				LCAOKHPOHFH(item);
				break;
			}
		}
	}

	public bool ECPFGBMGDJA(uint CJJKMPMJOGB)
	{
		return EMOKFDKEJMA.Contains(CJJKMPMJOGB);
	}
}
