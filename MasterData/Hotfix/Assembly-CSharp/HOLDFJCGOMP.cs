using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using Google.Protobuf.Collections;
using ProtoObject;
using UnityEngine;

public class HOLDFJCGOMP
{
	[CompilerGenerated]
	private sealed class FFKALACMDJP
	{
		public MJEFAGEGNDM leaderBoard;

		internal BDNAHCANFJC LCANLPGIMPI(FHEAFHAGOOG.JCMEKKKJKDB.EKAHGKINKEA e, int index)
		{
			return new BDNAHCANFJC(index + 1, leaderBoard.PFINJNBFBFG, e);
		}

		public FFKALACMDJP()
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

	public uint OAENJCJJELG;

	public MBPIAGIDPDK ONOJMFBFPFL;

	public GHKPLONLHHN IJDMPPPNHAP;

	public int ALHOEGLGBIO;

	private uint ICDOJPKBILC;

	public uint OCDCKONJGKO;

	public MKMCNLGKGJO KNPGPGKIGOM;

	public LLALGBNCNFD EAACOKFOONC;

	public bool BDDNOLDNHHB;

	private MapField<uint, JGDOJLGJDMC> OADPAGDBFFM = new MapField<uint, JGDOJLGJDMC>();

	public KIKCLDAPMJK AAGLDGKBNJA;

	public uint EHAHINJHIMH;

	public int JGLPEOBECOB;

	public bool NOEEGKIBMAO;

	public uint BCLNBFAHOIO;

	private static readonly long NOEJIHEPDDL = 604800L;

	private List<List<EOICOPLMKAL>> EGEDABKPNFI = new List<List<EOICOPLMKAL>>();

	private MapField<uint, InheritProperty> FDLOCJBCGIH;

	private GHLLFBAOMNH.OGKJDOJLCLG.HPEOFIGBNDL PKLHLHFFCLD;

	private List<List<EOICOPLMKAL>> NLGJHFOJHLD = new List<List<EOICOPLMKAL>>(3);

	[CompilerGenerated]
	private uint GIDIIOFGPEF__BackingField;

	[CompilerGenerated]
	private uint DJCENMOALAJ__BackingField;

	[CompilerGenerated]
	private uint LCJNCNBCLJA__BackingField;

	private Dictionary<uint, SortedDictionary<uint, List<BDNAHCANFJC>>> CONGAILIICD = new Dictionary<uint, SortedDictionary<uint, List<BDNAHCANFJC>>>();

	private Dictionary<uint, BDNAHCANFJC> KNEMLCCIFGE = new Dictionary<uint, BDNAHCANFJC>();

	private Dictionary<uint, int> LAMGNGJABDI = new Dictionary<uint, int>();

	[CompilerGenerated]
	private uint FGFPKGDLDJK__BackingField;

	[CompilerGenerated]
	private List<MKMCNLGKGJO> BFIKFFAKBHE__BackingField;

	[CompilerGenerated]
	private uint LPPKFLADAEK__BackingField;

	[CompilerGenerated]
	private long AOFLPCAANII__BackingField;

	public bool PDACHFLOANE => JGLPEOBECOB != 0;

	public uint DEMPAFMLJNN
	{
		[CompilerGenerated]
		get
		{
			return GIDIIOFGPEF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GIDIIOFGPEF__BackingField = value;
		}
	}

	public uint HNCIDHFOOEB
	{
		[CompilerGenerated]
		get
		{
			return DJCENMOALAJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DJCENMOALAJ__BackingField = value;
		}
	}

	public uint NABHLKCBAIB
	{
		[CompilerGenerated]
		get
		{
			return LCJNCNBCLJA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LCJNCNBCLJA__BackingField = value;
		}
	}

	public MapField<uint, InheritProperty> IPAJDBOJHAO => FDLOCJBCGIH;

	public uint JAOCCBIECPE
	{
		[CompilerGenerated]
		get
		{
			return FGFPKGDLDJK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FGFPKGDLDJK__BackingField = value;
		}
	}

	public List<MKMCNLGKGJO> AANNPDJKDCL
	{
		[CompilerGenerated]
		get
		{
			return BFIKFFAKBHE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BFIKFFAKBHE__BackingField = value;
		}
	}

	public uint CEBIILFIKEG
	{
		[CompilerGenerated]
		get
		{
			return LPPKFLADAEK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LPPKFLADAEK__BackingField = value;
		}
	}

	public long DJFPMKMBBCG
	{
		[CompilerGenerated]
		get
		{
			return AOFLPCAANII__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AOFLPCAANII__BackingField = value;
		}
	}

	public Dictionary<uint, int> ACKAIBHPNNM => LAMGNGJABDI;

	public List<List<EOICOPLMKAL>> APOJHKIAIAJ(KIKCLDAPMJK KAFAHOEACOA, uint MEPHPNNKMMM)
	{
		if (KAFAHOEACOA == KIKCLDAPMJK.Normal)
		{
			if (PDACHFLOANE)
			{
				return EGEDABKPNFI;
			}
			return ACEPNIKGHLC(MEPHPNNKMMM);
		}
		if (!IECFDFKKGKA(MEPHPNNKMMM))
		{
			return ACEPNIKGHLC(MEPHPNNKMMM);
		}
		if (!OADPAGDBFFM.TryGetValue(MEPHPNNKMMM, out var value))
		{
			return null;
		}
		GHKPLONLHHN dataById = LKPKEOCIFAI.LAANMFLCCME.GetDataById(MEPHPNNKMMM);
		NLGJHFOJHLD.Clear();
		for (int i = 0; i < dataById.PLDAKKNIMNB.Count; i++)
		{
			uint key = dataById.PLDAKKNIMNB[i];
			if (!value.EGHIPNALKMC.TryGetValue(key, out var value2))
			{
				continue;
			}
			List<EOICOPLMKAL> list = new List<EOICOPLMKAL>(4);
			for (int j = 0; j < value2.NNLNCDFHMCM.Count; j++)
			{
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(value2.NNLNCDFHMCM[j].BJHIGAPDGBP);
				if (eOICOPLMKAL != null)
				{
					list.Add(eOICOPLMKAL);
				}
			}
			NLGJHFOJHLD.Add(list);
		}
		return NLGJHFOJHLD;
	}

	public void MKPBOMBCLNH()
	{
		if (KNPGPGKIGOM != null)
		{
			PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_SimulateWeekly_{KNPGPGKIGOM.BJHIGAPDGBP}", 1);
		}
	}

	public bool MIELAHMJLHD()
	{
		if (KNPGPGKIGOM == null)
		{
			return false;
		}
		return PlayerPrefs.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_SimulateWeekly_{KNPGPGKIGOM.BJHIGAPDGBP}", 0) == 0;
	}

	public int KNEHOELGBIH(KIKCLDAPMJK KAFAHOEACOA, uint AKNBEFCHJDP)
	{
		uint num = 0u;
		if (KAFAHOEACOA == KIKCLDAPMJK.Normal)
		{
			num = IJDMPPPNHAP.PLDAKKNIMNB[JGLPEOBECOB];
		}
		else
		{
			GHKPLONLHHN gHKPLONLHHN = EDAPDGLIPPA(AKNBEFCHJDP);
			int index = DANKAOHLDIP(AKNBEFCHJDP);
			num = gHKPLONLHHN.PLDAKKNIMNB[index];
		}
		return (int)LKPKEOCIFAI.AMODLBEBBLO.GetDataById(num).AKLDKDNDKIP;
	}

	public void AANPPDNHKGJ()
	{
		if (ONOJMFBFPFL != null && IJDMPPPNHAP != null)
		{
			PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_SimulateWeekly_First", 1);
		}
	}

	public void HEHKMGPBCCC(MEMBBBEIBGM FJIJPJEHALB)
	{
		if (OADPAGDBFFM.TryGetValue(FJIJPJEHALB.EAGMCKIKIIG, out var value))
		{
			value.MDKKOGGBLHG = FJIJPJEHALB.MDKKOGGBLHG;
			value.LFMMHPPNMOA = 0u;
			value.OOPCDMFNNIE = 0u;
			value.NFDFIGIEGLN = 0u;
			value.CEBIILFIKEG = 0u;
		}
	}

	public bool PIPAKAOHMPP()
	{
		CAOMBOFJEJO cAOMBOFJEJO = null;
		JNEFJMNGPKP jNEFJMNGPKP = null;
		CEGMFEDDFFH cEGMFEDDFFH = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB as CEGMFEDDFFH;
		if (cEGMFEDDFFH.OFCHBADIANN == MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB)
		{
			cAOMBOFJEJO = IBIHLGEDMAN(OCDCKONJGKO);
			uint num = ONOJMFBFPFL.KJCIKGFCDEP[ALHOEGLGBIO - 1];
			jNEFJMNGPKP = LKPKEOCIFAI.FCCCAINBLMC.GetDataById(num);
		}
		else
		{
			JGDOJLGJDMC jGDOJLGJDMC = IOGHKANJHHC(cEGMFEDDFFH.AKNBEFCHJDP);
			cAOMBOFJEJO = JOJJDDCJOJD(cEGMFEDDFFH.AKNBEFCHJDP, jGDOJLGJDMC.OOPCDMFNNIE);
			GHKPLONLHHN dataById = LKPKEOCIFAI.LAANMFLCCME.GetDataById(jGDOJLGJDMC.MDKKOGGBLHG);
			jNEFJMNGPKP = LKPKEOCIFAI.FCCCAINBLMC.GetDataById(dataById.JJDBINEHHEK);
		}
		if (jNEFJMNGPKP == null || cAOMBOFJEJO == null)
		{
			return false;
		}
		if (jNEFJMNGPKP.BJHIGAPDGBP.Count == cAOMBOFJEJO.IILPPJKCLIO)
		{
			return true;
		}
		return false;
	}

	public void KKMFBAADPCJ(KIKCLDAPMJK KAFAHOEACOA, uint AKNBEFCHJDP, uint PBGEODHFMDG)
	{
		if (KAFAHOEACOA == KIKCLDAPMJK.Normal)
		{
			ICDOJPKBILC = PBGEODHFMDG;
		}
		else
		{
			IOGHKANJHHC(AKNBEFCHJDP).NFDFIGIEGLN = PBGEODHFMDG;
		}
	}

	public void AFAJKNONLJO(uint OMHGFOFJDEP)
	{
		ALHOEGLGBIO = ONOJMFBFPFL.CGBPBKEOHLI.IndexOf(OMHGFOFJDEP) + 1;
		IJDMPPPNHAP = LKPKEOCIFAI.LAANMFLCCME.GetDataById(OMHGFOFJDEP);
	}

	public bool IECFDFKKGKA(uint OMEGPEHFOKB)
	{
		return DANKAOHLDIP(OMEGPEHFOKB) > 0;
	}

	public uint ACOGPMNJCFA(uint OMEGPEHFOKB)
	{
		if (!OADPAGDBFFM.TryGetValue(OMEGPEHFOKB, out var value))
		{
			return 0u;
		}
		return value.CEBIILFIKEG;
	}

	public BDNAHCANFJC JJMAOMMMNHI(uint OAENJCJJELG = 0u)
	{
		if (OAENJCJJELG == 0)
		{
			if (!KNEMLCCIFGE.ContainsKey(KNPGPGKIGOM.BJHIGAPDGBP))
			{
				return null;
			}
			return KNEMLCCIFGE.get_Item(KNPGPGKIGOM.BJHIGAPDGBP);
		}
		if (!KNEMLCCIFGE.ContainsKey(OAENJCJJELG))
		{
			return null;
		}
		return KNEMLCCIFGE.get_Item(OAENJCJJELG);
	}

	public CAOMBOFJEJO JOJJDDCJOJD(uint OMEGPEHFOKB, uint CFPDINLKEEA)
	{
		if (!OADPAGDBFFM.TryGetValue(OMEGPEHFOKB, out var value))
		{
			return null;
		}
		GHKPLONLHHN dataById = LKPKEOCIFAI.LAANMFLCCME.GetDataById(value.MDKKOGGBLHG);
		if (dataById == null)
		{
			return null;
		}
		JNEFJMNGPKP dataById2 = LKPKEOCIFAI.FCCCAINBLMC.GetDataById(dataById.CBLHHMLLKCE);
		if (dataById2 == null)
		{
			return null;
		}
		CAOMBOFJEJO cAOMBOFJEJO = null;
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			CAOMBOFJEJO dataById3 = LKPKEOCIFAI.NOIHINLJBAF.GetDataById(dataById2.BJHIGAPDGBP[i]);
			if (dataById3.JEBCADDDAND != null && dataById3.JEBCADDDAND.Length >= 2)
			{
				if (cAOMBOFJEJO == null || dataById3.IILPPJKCLIO > cAOMBOFJEJO.IILPPJKCLIO)
				{
					cAOMBOFJEJO = dataById3;
				}
				uint num = dataById3.JEBCADDDAND[0];
				uint num2 = dataById3.JEBCADDDAND[1];
				if (CFPDINLKEEA >= num && CFPDINLKEEA <= num2)
				{
					return dataById3;
				}
			}
		}
		if (cAOMBOFJEJO != null && CFPDINLKEEA > cAOMBOFJEJO.JEBCADDDAND[1])
		{
			return cAOMBOFJEJO;
		}
		return null;
	}

	public bool NOFNBGLKNBF()
	{
		if (ONOJMFBFPFL == null || OADPAGDBFFM == null || OADPAGDBFFM.Count == 0)
		{
			return false;
		}
		if (!NFGGEHOEKBI())
		{
			return false;
		}
		foreach (uint item in ONOJMFBFPFL.IPJKIHJPPJM)
		{
			if (GIAGHFGFBIJ(item))
			{
				return true;
			}
		}
		return false;
	}

	public KIKCLDAPMJK CGPHDDHCGJL(out int HAJIMDBNFID)
	{
		string key = $"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_SimulateWeekly_LastOpenMode";
		HAJIMDBNFID = 0;
		string text = PlayerPrefs.GetString(key, string.Empty);
		if (text == string.Empty)
		{
			return KIKCLDAPMJK.Normal;
		}
		global::KJOPGEHAFOL<uint, uint> kJOPGEHAFOL = text.LJPJPKFIFMM('_');
		if (kJOPGEHAFOL.JJHIEGJDPCP == 0)
		{
			return KIKCLDAPMJK.Normal;
		}
		if (kJOPGEHAFOL.IMBDBDFDNLH < 0 || kJOPGEHAFOL.IMBDBDFDNLH >= ONOJMFBFPFL.EAGMCKIKIIG.Count)
		{
			return KIKCLDAPMJK.Normal;
		}
		HAJIMDBNFID = (int)kJOPGEHAFOL.IMBDBDFDNLH;
		return KIKCLDAPMJK.CustomBoss;
	}

	public CAOMBOFJEJO IBIHLGEDMAN(uint CFPDINLKEEA)
	{
		uint num = ONOJMFBFPFL.KJCIKGFCDEP[ALHOEGLGBIO - 1];
		JNEFJMNGPKP dataById = LKPKEOCIFAI.FCCCAINBLMC.GetDataById(num);
		if (dataById == null)
		{
			return null;
		}
		CAOMBOFJEJO cAOMBOFJEJO = null;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			CAOMBOFJEJO dataById2 = LKPKEOCIFAI.NOIHINLJBAF.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2.JEBCADDDAND != null && dataById2.JEBCADDDAND.Length >= 2)
			{
				if (cAOMBOFJEJO == null || dataById2.IILPPJKCLIO > cAOMBOFJEJO.IILPPJKCLIO)
				{
					cAOMBOFJEJO = dataById2;
				}
				uint num2 = dataById2.JEBCADDDAND[0];
				uint num3 = dataById2.JEBCADDDAND[1];
				if (CFPDINLKEEA >= num2 && CFPDINLKEEA <= num3)
				{
					return dataById2;
				}
			}
		}
		if (cAOMBOFJEJO != null && CFPDINLKEEA > cAOMBOFJEJO.JEBCADDDAND[1])
		{
			return cAOMBOFJEJO;
		}
		return null;
	}

	public uint JJIDAMGCEDH()
	{
		CEGMFEDDFFH cEGMFEDDFFH = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB as CEGMFEDDFFH;
		if (cEGMFEDDFFH.OFCHBADIANN == MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB)
		{
			return OCDCKONJGKO;
		}
		if (OADPAGDBFFM.TryGetValue(cEGMFEDDFFH.AKNBEFCHJDP, out var value))
		{
			return value.OOPCDMFNNIE;
		}
		return 0u;
	}

	public uint EHAOFAOLLKH()
	{
		return ICDOJPKBILC;
	}

	public void KEEFDKIAKGG(MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB PKLHLHFFCLD, uint AKNBEFCHJDP, uint APJEAGOCGHJ)
	{
		if (PKLHLHFFCLD == MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB)
		{
			CEBIILFIKEG = APJEAGOCGHJ;
			return;
		}
		JGDOJLGJDMC jGDOJLGJDMC = IOGHKANJHHC(AKNBEFCHJDP);
		if (jGDOJLGJDMC != null)
		{
			jGDOJLGJDMC.CEBIILFIKEG = APJEAGOCGHJ;
		}
	}

	public long DMOHGDOLALP()
	{
		return NJLJGIPKOMP.PHBHBGLDNPB(LKPKEOCIFAI.NMFNAFAPICH.GetDataById(24L, ignoreEmpty: true));
	}

	public bool CMBPCPIGDOH()
	{
		foreach (KeyValuePair<uint, JGDOJLGJDMC> item in OADPAGDBFFM)
		{
			if (IECFDFKKGKA(item.Key))
			{
				return true;
			}
		}
		return false;
	}

	public void JAFEFLKDDDK(MJEFAGEGNDM HLEAMBIIOOP)
	{
		FFKALACMDJP CS_0024_003C_003E8__locals14 = new FFKALACMDJP();
		CS_0024_003C_003E8__locals14.leaderBoard = HLEAMBIIOOP;
		if (!CONGAILIICD.ContainsKey(CS_0024_003C_003E8__locals14.leaderBoard.PFINJNBFBFG))
		{
			CONGAILIICD.set_Item(CS_0024_003C_003E8__locals14.leaderBoard.PFINJNBFBFG, new SortedDictionary<uint, List<BDNAHCANFJC>>());
		}
		CONGAILIICD.get_Item(CS_0024_003C_003E8__locals14.leaderBoard.PFINJNBFBFG).set_Item(CS_0024_003C_003E8__locals14.leaderBoard.DLEKOMJHMGP, CS_0024_003C_003E8__locals14.leaderBoard.GNDLPDGPEAF.Select((FHEAFHAGOOG.JCMEKKKJKDB.EKAHGKINKEA e, int index) => new BDNAHCANFJC(index + 1, CS_0024_003C_003E8__locals14.leaderBoard.PFINJNBFBFG, e)).ToList());
		for (int num = CONGAILIICD.get_Item(CS_0024_003C_003E8__locals14.leaderBoard.PFINJNBFBFG).get_Item(CS_0024_003C_003E8__locals14.leaderBoard.DLEKOMJHMGP).Count - 1; num >= 0; num--)
		{
			if (CONGAILIICD.get_Item(CS_0024_003C_003E8__locals14.leaderBoard.PFINJNBFBFG).get_Item(CS_0024_003C_003E8__locals14.leaderBoard.DLEKOMJHMGP).get_Item(num)
				.ELNACDAMPEL == null)
			{
				CONGAILIICD.get_Item(CS_0024_003C_003E8__locals14.leaderBoard.PFINJNBFBFG).get_Item(CS_0024_003C_003E8__locals14.leaderBoard.DLEKOMJHMGP).RemoveAt(num);
			}
		}
		DJFPMKMBBCG = CS_0024_003C_003E8__locals14.leaderBoard.PMBNHFBBLDJ;
	}

	public List<List<EOICOPLMKAL>> ACEPNIKGHLC(uint MEPHPNNKMMM)
	{
		NLGJHFOJHLD.Clear();
		string text = PlayerPrefs.GetString($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_SimulateWeeklyGameBTeamInfo_{KNPGPGKIGOM.BJHIGAPDGBP}_{MEPHPNNKMMM}", "");
		if (string.IsNullOrEmpty(text))
		{
			return NLGJHFOJHLD;
		}
		List<string> list = text.IOKOMNJMABB(';', GCKPICGHAPN: false);
		for (int i = 0; i < list.Count; i++)
		{
			string text2 = list.get_Item(i);
			List<EOICOPLMKAL> list2 = new List<EOICOPLMKAL>(4);
			NLGJHFOJHLD.Add(list2);
			if (string.IsNullOrEmpty(text2))
			{
				continue;
			}
			List<long> list3 = text2.ELGCIJDINDD(',');
			for (int j = 0; j < list3.Count; j++)
			{
				long iHCHOJFOAAJ = list3.get_Item(j);
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(iHCHOJFOAAJ);
				if (eOICOPLMKAL != null)
				{
					list2.Add(eOICOPLMKAL);
				}
			}
		}
		return NLGJHFOJHLD;
	}

	public bool GIAGHFGFBIJ(uint AKNBEFCHJDP)
	{
		if (!KOOHLCBAEPM(AKNBEFCHJDP))
		{
			return true;
		}
		int num = GLAEEABLNMC(AKNBEFCHJDP);
		int num2 = PCBFFIGPOPK(AKNBEFCHJDP);
		GHKPLONLHHN gHKPLONLHHN = EDAPDGLIPPA(AKNBEFCHJDP);
		Singleton<KILGDGPEMBF>.Instance.DCEIMEGLODA(gHKPLONLHHN.LNLDNKAOINN, out var AKDGLKNCPEE, out var CKOJMDAONBB);
		if (num < num2 && AKDGLKNCPEE >= CKOJMDAONBB)
		{
			return true;
		}
		if (num <= num2 && Singleton<KILGDGPEMBF>.Instance.GLHDCCACIMI(gHKPLONLHHN.KABBNFMANJB))
		{
			return true;
		}
		return false;
	}

	public long MGILIJKDDPP()
	{
		return NJLJGIPKOMP.PHBHBGLDNPB(LKPKEOCIFAI.NMFNAFAPICH.GetDataById(24L, ignoreEmpty: true)) - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
	}

	public void HMOJFJCLNFC(PEADBGDIANN APDBJJMICNP)
	{
		KNEMLCCIFGE.set_Item(APDBJJMICNP.PFINJNBFBFG, new BDNAHCANFJC(APDBJJMICNP.PFINJNBFBFG, APDBJJMICNP.BNPFPFMGHMC));
	}

	public bool MHEKPJHNAGO(MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB PKLHLHFFCLD, uint AKNBEFCHJDP)
	{
		if (PKLHLHFFCLD == MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB)
		{
			CAOMBOFJEJO cAOMBOFJEJO = IBIHLGEDMAN(OCDCKONJGKO);
			CAOMBOFJEJO cAOMBOFJEJO2 = NGLJEBCOOLF();
			if (cAOMBOFJEJO != null && cAOMBOFJEJO2 != null)
			{
				return cAOMBOFJEJO.LLHOLOLDGHL > cAOMBOFJEJO2.LLHOLOLDGHL;
			}
			return false;
		}
		JGDOJLGJDMC jGDOJLGJDMC = IOGHKANJHHC(AKNBEFCHJDP);
		CAOMBOFJEJO cAOMBOFJEJO3 = JOJJDDCJOJD(AKNBEFCHJDP, jGDOJLGJDMC.OOPCDMFNNIE);
		CAOMBOFJEJO cAOMBOFJEJO4 = JOJJDDCJOJD(AKNBEFCHJDP, jGDOJLGJDMC.NFDFIGIEGLN);
		if (cAOMBOFJEJO3 == null || cAOMBOFJEJO4 == null)
		{
			return false;
		}
		return cAOMBOFJEJO3.LLHOLOLDGHL > cAOMBOFJEJO4.LLHOLOLDGHL;
	}

	public uint DDCIOKLIIGC()
	{
		CEGMFEDDFFH cEGMFEDDFFH = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB as CEGMFEDDFFH;
		if (cEGMFEDDFFH.OFCHBADIANN == MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB)
		{
			return EHAOFAOLLKH();
		}
		if (OADPAGDBFFM.TryGetValue(cEGMFEDDFFH.AKNBEFCHJDP, out var value))
		{
			return value.NFDFIGIEGLN;
		}
		return 0u;
	}

	public uint OJDALAEPCAD(KIKCLDAPMJK KAFAHOEACOA, uint AKNBEFCHJDP)
	{
		if (KAFAHOEACOA == KIKCLDAPMJK.Normal)
		{
			return EHAOFAOLLKH();
		}
		return IOGHKANJHHC(AKNBEFCHJDP).NFDFIGIEGLN;
	}

	public GHKPLONLHHN EDAPDGLIPPA(uint OMEGPEHFOKB)
	{
		if (!OADPAGDBFFM.TryGetValue(OMEGPEHFOKB, out var value))
		{
			return null;
		}
		GHKPLONLHHN dataById = LKPKEOCIFAI.LAANMFLCCME.GetDataById(OMEGPEHFOKB);
		if (dataById.IHCHOJFOAAJ == value.MDKKOGGBLHG)
		{
			return dataById;
		}
		while (dataById != null && dataById.LOMCEFPKDGF != 0)
		{
			dataById = LKPKEOCIFAI.LAANMFLCCME.GetDataById(dataById.LOMCEFPKDGF);
			if (dataById == null)
			{
				break;
			}
			if (dataById.IHCHOJFOAAJ == value.MDKKOGGBLHG)
			{
				return dataById;
			}
		}
		return null;
	}

	public List<BDNAHCANFJC> HLLIIHAGAHP(uint OAENJCJJELG = 0u)
	{
		if (OAENJCJJELG == 0)
		{
			if (!CONGAILIICD.ContainsKey(KNPGPGKIGOM.BJHIGAPDGBP))
			{
				return null;
			}
			return CONGAILIICD.get_Item(KNPGPGKIGOM.BJHIGAPDGBP).Values.SelectMany((List<BDNAHCANFJC> v) => v).ToList();
		}
		if (!CONGAILIICD.ContainsKey(OAENJCJJELG))
		{
			return null;
		}
		return CONGAILIICD.get_Item(OAENJCJJELG).Values.SelectMany((List<BDNAHCANFJC> v) => v).ToList();
	}

	public void IOCPAPANDED(uint GKEMCLDFLAF)
	{
		JGLPEOBECOB = IJDMPPPNHAP.PLDAKKNIMNB.IndexOf(GKEMCLDFLAF) + 1;
	}

	public void CNCELHFLNDJ(KIKCLDAPMJK KAFAHOEACOA, uint AKNBEFCHJDP)
	{
		if (KAFAHOEACOA == KIKCLDAPMJK.Normal)
		{
			OCDCKONJGKO = 0u;
		}
		else
		{
			IOGHKANJHHC(AKNBEFCHJDP).OOPCDMFNNIE = 0u;
		}
	}

	public bool ICCMCFFILOD()
	{
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.BattleSimWeeklyFinal);
	}

	public bool IJOCGGBAGBA(MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB PKLHLHFFCLD, uint AKNBEFCHJDP, uint PAPNJOHELJJ)
	{
		return KNEHOELGBIH(PKLHLHFFCLD, AKNBEFCHJDP) == PAPNJOHELJJ;
	}

	public uint OLEGIFHNOCB(uint OMEGPEHFOKB)
	{
		if (!OADPAGDBFFM.TryGetValue(OMEGPEHFOKB, out var value))
		{
			return 0u;
		}
		return value.OOPCDMFNNIE;
	}

	public void DGHOOJPNBPD()
	{
		KNPGPGKIGOM = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionWeeklyCycle);
		AANNPDJKDCL = Singleton<KILGDGPEMBF>.Instance.JCBHONPEHGP(EAOCDGOHLLM.PlanFunctionWeeklyCycle);
	}

	public GHKPLONLHHN MHFMOCFNFJN()
	{
		CEGMFEDDFFH cEGMFEDDFFH = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB as CEGMFEDDFFH;
		if (cEGMFEDDFFH.OFCHBADIANN == MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB)
		{
			return IJDMPPPNHAP;
		}
		if (OADPAGDBFFM.TryGetValue(cEGMFEDDFFH.AKNBEFCHJDP, out var value))
		{
			return LKPKEOCIFAI.LAANMFLCCME.GetDataById(value.MDKKOGGBLHG);
		}
		return null;
	}

	public int PLIPDKCFPDD()
	{
		CEGMFEDDFFH cEGMFEDDFFH = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB as CEGMFEDDFFH;
		if (cEGMFEDDFFH.OFCHBADIANN == MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB)
		{
			return JGLPEOBECOB;
		}
		if (OADPAGDBFFM.TryGetValue(cEGMFEDDFFH.AKNBEFCHJDP, out var value))
		{
			return DANKAOHLDIP(value.EAGMCKIKIIG);
		}
		return 0;
	}

	public int GLAEEABLNMC(uint OMEGPEHFOKB)
	{
		if (!OADPAGDBFFM.TryGetValue(OMEGPEHFOKB, out var value))
		{
			return 1;
		}
		int num = 1;
		GHKPLONLHHN dataById = LKPKEOCIFAI.LAANMFLCCME.GetDataById(OMEGPEHFOKB);
		while (dataById != null && dataById.LOMCEFPKDGF != 0 && dataById.IHCHOJFOAAJ != value.MDKKOGGBLHG)
		{
			dataById = LKPKEOCIFAI.LAANMFLCCME.GetDataById(dataById.LOMCEFPKDGF);
			if (dataById == null)
			{
				break;
			}
			num++;
		}
		return num;
	}

	public long ENOCMJGKHGL()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		foreach (MKMCNLGKGJO item in AANNPDJKDCL)
		{
			if (num <= item.INGKKACELNO)
			{
				return item.INGKKACELNO - num;
			}
		}
		return -1L;
	}

	public void FNLAHKENGAM(JGDOJLGJDMC DPBNPDIPMKB)
	{
		OADPAGDBFFM[DPBNPDIPMKB.EAGMCKIKIIG] = DPBNPDIPMKB;
	}

	public CAOMBOFJEJO KLOJOMKGEFK(uint OMEGPEHFOKB)
	{
		return JOJJDDCJOJD(OMEGPEHFOKB, MKIFOFCNCPB(OMEGPEHFOKB));
	}

	public string BMHBOFGEMPL()
	{
		return NJLJGIPKOMP.LGCOGIPKKAF(LKPKEOCIFAI.NMFNAFAPICH.GetDataById(24L, ignoreEmpty: true));
	}

	public int DANKAOHLDIP(uint OMEGPEHFOKB)
	{
		if (!OADPAGDBFFM.TryGetValue(OMEGPEHFOKB, out var value))
		{
			return 0;
		}
		GHKPLONLHHN gHKPLONLHHN = EDAPDGLIPPA(OMEGPEHFOKB);
		if (gHKPLONLHHN == null)
		{
			return 0;
		}
		return gHKPLONLHHN.PLDAKKNIMNB.IndexOf(value.LFMMHPPNMOA) + 1;
	}

	public int KNEHOELGBIH(MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB PKLHLHFFCLD, uint AKNBEFCHJDP)
	{
		if (PKLHLHFFCLD == MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB)
		{
			return KNEHOELGBIH(KIKCLDAPMJK.Normal, AKNBEFCHJDP);
		}
		return KNEHOELGBIH(KIKCLDAPMJK.CustomBoss, AKNBEFCHJDP);
	}

	public void PHCFLBDKOMC()
	{
		OCDCKONJGKO = 0u;
		CEBIILFIKEG = 0u;
		ICDOJPKBILC = 0u;
		JGLPEOBECOB = 0;
		if (EGEDABKPNFI != null)
		{
			EGEDABKPNFI.Clear();
		}
	}

	public int PCBFFIGPOPK(uint OMEGPEHFOKB)
	{
		int num = 1;
		GHKPLONLHHN dataById = LKPKEOCIFAI.LAANMFLCCME.GetDataById(OMEGPEHFOKB);
		while (dataById != null && dataById.LOMCEFPKDGF != 0)
		{
			dataById = LKPKEOCIFAI.LAANMFLCCME.GetDataById(dataById.LOMCEFPKDGF);
			if (dataById == null)
			{
				break;
			}
			num++;
		}
		return num;
	}

	public bool MHEKPJHNAGO(KIKCLDAPMJK KAFAHOEACOA, uint AKNBEFCHJDP)
	{
		return MHEKPJHNAGO((KAFAHOEACOA == KIKCLDAPMJK.Normal) ? MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB : MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final, AKNBEFCHJDP);
	}

	public void HPIIIGCHOPH(uint BDFBEBAPLEC, MHEIKBCAMLJ DMLAAAJAFLL, bool BAPMBEOFPLN)
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		DGHOOJPNBPD();
		OAENJCJJELG = DMLAAAJAFLL.PFINJNBFBFG;
		ONOJMFBFPFL = LKPKEOCIFAI.NNCOENPPMDL.GetDataById(BDFBEBAPLEC, ignoreEmpty: true);
		if (ONOJMFBFPFL == null)
		{
			return;
		}
		NOEEGKIBMAO = DMLAAAJAFLL.NEPCGPHBDFO != 0;
		AFAJKNONLJO(DMLAAAJAFLL.MDKKOGGBLHG);
		EAACOKFOONC = LKPKEOCIFAI.CGNNHJCAJPE.GetDataById(1L);
		CEBIILFIKEG = DMLAAAJAFLL.DPEBJNOEHDP;
		BDDNOLDNHHB = DMLAAAJAFLL.CEHGPFNEJNJ;
		OADPAGDBFFM.Clear();
		if (DMLAAAJAFLL.EJCIGBMOKHF != null)
		{
			OADPAGDBFFM = DMLAAAJAFLL.EJCIGBMOKHF.Clone();
		}
		if (ONOJMFBFPFL.EAGMCKIKIIG != null)
		{
			foreach (uint item in ONOJMFBFPFL.EAGMCKIKIIG)
			{
				if (!OADPAGDBFFM.TryGetValue(item, out var value))
				{
					value = new JGDOJLGJDMC();
					value.MDKKOGGBLHG = item;
					value.EAGMCKIKIIG = item;
					OADPAGDBFFM[item] = value;
				}
			}
		}
		POGGNNDBNJO(DMLAAAJAFLL.ALGMICAGLAA);
		if (BAPMBEOFPLN)
		{
			MFKLNIMMCJO(KIKCLDAPMJK.Normal, 0u);
		}
	}

	public uint MKIFOFCNCPB(uint OMEGPEHFOKB)
	{
		if (!OADPAGDBFFM.TryGetValue(OMEGPEHFOKB, out var value))
		{
			return 0u;
		}
		return value.NFDFIGIEGLN;
	}

	public bool HOMAFKDAAOJ()
	{
		if (ONOJMFBFPFL == null || IJDMPPPNHAP == null)
		{
			return false;
		}
		if (!NFGGEHOEKBI())
		{
			return false;
		}
		Singleton<KILGDGPEMBF>.Instance.DCEIMEGLODA(IJDMPPPNHAP.LNLDNKAOINN, out var AKDGLKNCPEE, out var CKOJMDAONBB);
		if (ALHOEGLGBIO < ONOJMFBFPFL.BNMOFKOHMOO && AKDGLKNCPEE >= CKOJMDAONBB)
		{
			return true;
		}
		if (ALHOEGLGBIO <= ONOJMFBFPFL.BNMOFKOHMOO && Singleton<KILGDGPEMBF>.Instance.GLHDCCACIMI(IJDMPPPNHAP.KABBNFMANJB))
		{
			return true;
		}
		return false;
	}

	public void MFKLNIMMCJO(KIKCLDAPMJK KAFAHOEACOA, uint HAJIMDBNFID)
	{
		string key = $"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_SimulateWeekly_LastOpenMode";
		string value = $"{(int)KAFAHOEACOA}_{HAJIMDBNFID}";
		PlayerPrefs.SetString(key, value);
	}

	public GHKPLONLHHN PIJJPKEDJHG()
	{
		if (ONOJMFBFPFL.CGBPBKEOHLI == null || ONOJMFBFPFL.CGBPBKEOHLI.Count == 0)
		{
			return null;
		}
		return LKPKEOCIFAI.LAANMFLCCME.GetDataById(ONOJMFBFPFL.CGBPBKEOHLI.NLMIEIHDCEE(-1, 0u));
	}

	public CAOMBOFJEJO KDILKELFKNK(KIKCLDAPMJK KAFAHOEACOA, uint AKNBEFCHJDP)
	{
		if (KAFAHOEACOA == KIKCLDAPMJK.Normal)
		{
			return IBIHLGEDMAN(OCDCKONJGKO);
		}
		JGDOJLGJDMC jGDOJLGJDMC = IOGHKANJHHC(AKNBEFCHJDP);
		return JOJJDDCJOJD(jGDOJLGJDMC.EAGMCKIKIIG, jGDOJLGJDMC.OOPCDMFNNIE);
	}

	public GHKPLONLHHN MDMNALPGPPF(uint OMEGPEHFOKB)
	{
		if (!OADPAGDBFFM.TryGetValue(OMEGPEHFOKB, out var value))
		{
			return null;
		}
		List<GHKPLONLHHN> list = new List<GHKPLONLHHN>();
		GHKPLONLHHN dataById = LKPKEOCIFAI.LAANMFLCCME.GetDataById(OMEGPEHFOKB);
		list.Add(dataById);
		while (dataById != null && dataById.LOMCEFPKDGF != 0)
		{
			dataById = LKPKEOCIFAI.LAANMFLCCME.GetDataById(dataById.LOMCEFPKDGF);
			if (dataById == null)
			{
				break;
			}
			list.Add(dataById);
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (list.get_Item(num).IHCHOJFOAAJ == value.MDKKOGGBLHG)
			{
				if (num != 0)
				{
					return list.get_Item(num - 1);
				}
				return null;
			}
		}
		return null;
	}

	public void DDNJGLMIDJG(MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB PKLHLHFFCLD, uint ONBHGLECKBK)
	{
		if (PKLHLHFFCLD == MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB)
		{
			JGLPEOBECOB = 0;
			return;
		}
		JGDOJLGJDMC jGDOJLGJDMC = IOGHKANJHHC(ONBHGLECKBK);
		if (jGDOJLGJDMC != null)
		{
			jGDOJLGJDMC.LFMMHPPNMOA = 0u;
		}
	}

	public bool NFGGEHOEKBI()
	{
		if (KNPGPGKIGOM == null)
		{
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < KNPGPGKIGOM.INGKKACELNO)
		{
			return false;
		}
		if (num >= KNPGPGKIGOM.INGKKACELNO && num < KNPGPGKIGOM.ONICPOLHFEP)
		{
			return true;
		}
		return false;
	}

	public void LILMLPKAAAP(uint AKNBEFCHJDP)
	{
		PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_SimulateWeeklyGameWatchBoss_{AKNBEFCHJDP}", 1);
	}

	public void POGGNNDBNJO(MPGAGMAKMGJ DPBNPDIPMKB)
	{
		if (DPBNPDIPMKB == null)
		{
			return;
		}
		if (EGEDABKPNFI == null)
		{
			EGEDABKPNFI = new List<List<EOICOPLMKAL>>(20);
		}
		EGEDABKPNFI.Clear();
		if (DPBNPDIPMKB.EGHIPNALKMC != null)
		{
			for (int i = 0; i < IJDMPPPNHAP.PLDAKKNIMNB.Count; i++)
			{
				uint key = IJDMPPPNHAP.PLDAKKNIMNB[i];
				if (DPBNPDIPMKB.EGHIPNALKMC.TryGetValue(key, out var value))
				{
					List<EOICOPLMKAL> list = new List<EOICOPLMKAL>(4);
					for (int j = 0; j < value.NNLNCDFHMCM.Count; j++)
					{
						list.Add(Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(value.NNLNCDFHMCM[j].BJHIGAPDGBP));
					}
					EGEDABKPNFI.Add(list);
				}
			}
		}
		ICDOJPKBILC = DPBNPDIPMKB.NFDFIGIEGLN;
		OCDCKONJGKO = DPBNPDIPMKB.OOPCDMFNNIE;
		IOCPAPANDED(DPBNPDIPMKB.DOHHNOFLCOA);
	}

	public CAOMBOFJEJO NGLJEBCOOLF()
	{
		return IBIHLGEDMAN(ICDOJPKBILC);
	}

	public bool KOOHLCBAEPM(uint AKNBEFCHJDP)
	{
		return PlayerPrefs.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_SimulateWeeklyGameWatchBoss_{AKNBEFCHJDP}", 0) > 0;
	}

	public void ENPELCDFFDK(uint MEPHPNNKMMM, List<List<EOICOPLMKAL>> CEAMKIPMOHE)
	{
		string key = $"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_SimulateWeeklyGameBTeamInfo_{KNPGPGKIGOM.BJHIGAPDGBP}_{MEPHPNNKMMM}";
		if (CEAMKIPMOHE == null || CEAMKIPMOHE.Count == 0)
		{
			PlayerPrefs.SetString(key, string.Empty);
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < CEAMKIPMOHE.Count; i++)
		{
			List<EOICOPLMKAL> list = CEAMKIPMOHE.get_Item(i);
			if (list == null)
			{
				continue;
			}
			for (int j = 0; j < list.Count; j++)
			{
				EOICOPLMKAL eOICOPLMKAL = list.get_Item(j);
				stringBuilder.Append(eOICOPLMKAL.IHCHOJFOAAJ);
				if (j < list.Count - 1)
				{
					stringBuilder.Append(",");
				}
			}
			if (i < CEAMKIPMOHE.Count - 1)
			{
				stringBuilder.Append(";");
			}
		}
		PlayerPrefs.SetString(key, stringBuilder.ToString());
	}

	public bool HOMGLMGCJGP()
	{
		if (ONOJMFBFPFL == null || IJDMPPPNHAP == null)
		{
			return false;
		}
		return PlayerPrefs.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_SimulateWeekly_First", 0) == 0;
	}

	public JGDOJLGJDMC IOGHKANJHHC(uint AKNBEFCHJDP)
	{
		if (OADPAGDBFFM.TryGetValue(AKNBEFCHJDP, out var value))
		{
			return value;
		}
		return null;
	}

	public uint FBAHPFGMGJB(KIKCLDAPMJK KAFAHOEACOA, uint AKNBEFCHJDP)
	{
		if (KAFAHOEACOA == KIKCLDAPMJK.Normal)
		{
			return OCDCKONJGKO;
		}
		return IOGHKANJHHC(AKNBEFCHJDP).OOPCDMFNNIE;
	}
}
