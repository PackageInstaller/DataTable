using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class IJNGNNBCAON : NNOCOMOKKFG
{
	[CompilerGenerated]
	private EKLJLHLAIFM EDJKKECFFFI__BackingField;

	private const string HMJIKMLGAEI = "UsePreparationRoom";

	public EKLJLHLAIFM PJEMOHLCDFJ
	{
		[CompilerGenerated]
		get
		{
			return EDJKKECFFFI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EDJKKECFFFI__BackingField = value;
		}
	}

	public static uint CJIPPFFLPJI(uint GLMHFKJLMDP)
	{
		return LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(GLMHFKJLMDP, ignoreEmpty: true)?.NDIEBIFMBNP ?? 0;
	}

	public static void BAMGBKFMCDE(string JJHIEGJDPCP, string FCMKJABEDAA, Action EKKHGACDHMG)
	{
		string fEKDBLLCBHK = LIAPBCFDLCM();
		string dAGKDNMBOKK = PIJJJKMCLNF(JJHIEGJDPCP);
		if (CGAOHGHPLPG(dAGKDNMBOKK))
		{
			EKKHGACDHMG?.Invoke();
			return;
		}
		JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(FCMKJABEDAA, dAGKDNMBOKK, EKKHGACDHMG, null, EIEFPGOLEPL: true, fEKDBLLCBHK, 64);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB);
	}

	public static bool CGAOHGHPLPG(string DAGKDNMBOKK)
	{
		return GDEKMDCEAML(DAGKDNMBOKK, LIAPBCFDLCM());
	}

	public bool PDIDMNFOMFG()
	{
		return PJEMOHLCDFJ != null;
	}

	public override void FAGHHFMMNLH()
	{
	}

	public ushort JGDNGPLKHJC(uint FEKOLJBKAAN, IEnumerable<uint> NFLEBOCOMKE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DCICMMAPOFL dCICMMAPOFL = new DCICMMAPOFL();
		dCICMMAPOFL.BPJCOJKLLMD = FEKOLJBKAAN;
		dCICMMAPOFL.MJGPKJOKKMB.AddRange(NFLEBOCOMKE);
		return Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dCICMMAPOFL, JJKNCOLEFOO);
	}

	public bool IPPDHFNJJHL(int JFDBEBMJNEE, out NDHMMAOAIGH GBBGJIHLGHK)
	{
		if (PJEMOHLCDFJ == null)
		{
			GBBGJIHLGHK = null;
			return false;
		}
		GBBGJIHLGHK = PJEMOHLCDFJ.DOGGHHLEOJJ(JFDBEBMJNEE);
		return GBBGJIHLGHK != null;
	}

	protected override void OONPKLNIDAK()
	{
	}

	public bool CJBIHMHCBMB(ulong FFPHCFFGMIL)
	{
		if (PJEMOHLCDFJ == null || FFPHCFFGMIL == 0L)
		{
			return false;
		}
		int num = PJEMOHLCDFJ.LNCEEEKAGBJ();
		uint GLMHFKJLMDP = 0u;
		for (int i = 0; i < num; i++)
		{
			if (PJEMOHLCDFJ.BFDCKDFPLCC(i).PMMEIIOEJNC(FFPHCFFGMIL, out GLMHFKJLMDP))
			{
				return true;
			}
		}
		return false;
	}

	public void OHAOEDBOOPM(IOHHEIGOPMJ FJIJPJEHALB)
	{
		foreach (KeyValuePair<uint, CIDGKELKDDP> item in FJIJPJEHALB.JICKNHBFFIB)
		{
			uint key = item.Key;
			CIDGKELKDDP value = item.Value;
			PJEMOHLCDFJ.FOCBKFMICPA(key, value);
		}
	}

	public void DADHMPAHBFL(uint GLMHFKJLMDP, FFEFCPKIPME PMGFDNOICDB)
	{
		if (PJEMOHLCDFJ == null)
		{
			int fIABOKFOKKA = LKPKEOCIFAI.NFHGNKKDPII.GGEGLAAEPID;
			int fMHGHGODAHL = LKPKEOCIFAI.NFHGNKKDPII.JLEALHBJHHM;
			PJEMOHLCDFJ = new EKLJLHLAIFM(fIABOKFOKKA, fMHGHGODAHL);
		}
		PJEMOHLCDFJ.IGAJNBIAJIL(GLMHFKJLMDP, PMGFDNOICDB);
	}

	public void OADIIBEAHME(uint PHDHGCEBHCI, uint GLMHFKJLMDP, IList<uint> CDPBPDHCNGH, IList<uint> BHOPKDLGAGF, IICHMKNFKGC PCPAPAOAAMH, FPMEMJGMAJF JJKNCOLEFOO)
	{
		if (PJEMOHLCDFJ == null)
		{
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		int hGBKGKIJFCN = NDHMMAOAIGH.GLELHBBIKMD(PHDHGCEBHCI);
		NDHMMAOAIGH nDHMMAOAIGH = PJEMOHLCDFJ.DOGGHHLEOJJ(hGBKGKIJFCN);
		if (nDHMMAOAIGH == null)
		{
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		JABKANNGELA jABKANNGELA = nDHMMAOAIGH.DEHPDKDDMCN(GLMHFKJLMDP);
		if (jABKANNGELA == null)
		{
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		jABKANNGELA.HAJGKHAEIEF(CDPBPDHCNGH, BHOPKDLGAGF);
		if (PCPAPAOAAMH != null)
		{
			jABKANNGELA.NCCLKIHCLEC(PCPAPAOAAMH);
		}
		ILNFMPMFFIK(nDHMMAOAIGH, JJKNCOLEFOO);
	}

	public ushort NECDKDOLJPP(uint GNICMPBBMDI, string LHGCONJMGBB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OEKNDEBADND oEKNDEBADND = new OEKNDEBADND();
		oEKNDEBADND.BJHIGAPDGBP = GNICMPBBMDI;
		oEKNDEBADND.MOLMKCBPIAH = LHGCONJMGBB;
		return Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oEKNDEBADND, JJKNCOLEFOO);
	}

	public void DIGFNBCNIMJ(uint GLMHFKJLMDP, IList<uint> GDGPGPFDLCE)
	{
		if (GDGPGPFDLCE == null)
		{
			return;
		}
		foreach (uint item in GDGPGPFDLCE)
		{
			if (item != 0)
			{
				int jFDBEBMJNEE = (int)(item - 1);
				if (BAOHNOOFGJG(jFDBEBMJNEE, out var GBBGJIHLGHK))
				{
					GBBGJIHLGHK.HLOPPEKPAEO(GLMHFKJLMDP);
				}
			}
		}
	}

	public static Sprite LLGGJJFMGMO(uint IHCHOJFOAAJ)
	{
		string empty = string.Empty;
		empty = ((IHCHOJFOAAJ >= 10) ? $"Img_FormationNum_{IHCHOJFOAAJ}" : $"Img_FormationNum_0{IHCHOJFOAAJ}");
		return APCFNMEIDEM.AHPLGKIEBKA("Formation", empty);
	}

	public static uint DBNMCIINBBO(uint GLMHFKJLMDP)
	{
		return LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(GLMHFKJLMDP, ignoreEmpty: true)?.OBHCFPFHJMD ?? 0;
	}

	public void DAKGBBBAFLB(OGEBCKPPDCJ FJIJPJEHALB)
	{
		uint gNICMPBBMDI = FJIJPJEHALB.BJHIGAPDGBP;
		string mCCEHDCKAIO = FJIJPJEHALB.MOLMKCBPIAH;
		PJEMOHLCDFJ.DAKGBBBAFLB(gNICMPBBMDI, mCCEHDCKAIO);
	}

	public bool BAOHNOOFGJG(int JFDBEBMJNEE, out NDHMMAOAIGH GBBGJIHLGHK)
	{
		if (PJEMOHLCDFJ == null)
		{
			GBBGJIHLGHK = null;
			return false;
		}
		GBBGJIHLGHK = PJEMOHLCDFJ.BFDCKDFPLCC(JFDBEBMJNEE);
		return GBBGJIHLGHK != null;
	}

	public void OIPAHPBKGKA(bool GDOMFAOOJPD)
	{
		string key = PIJJJKMCLNF("UsePreparationRoom");
		int value = (GDOMFAOOJPD ? 1 : 2);
		PlayerPrefs.SetInt(key, value);
	}

	public static uint FHLGKOHFGIG(uint GLMHFKJLMDP)
	{
		return LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(GLMHFKJLMDP, ignoreEmpty: true)?.GMEPNCFOAKD ?? 0;
	}

	public void BBACOANEPIL(RepeatedField<DLPPKGMLIID> KCPAKKCAGGE)
	{
		if (PJEMOHLCDFJ == null)
		{
			int fIABOKFOKKA = LKPKEOCIFAI.NFHGNKKDPII.GGEGLAAEPID;
			int fMHGHGODAHL = LKPKEOCIFAI.NFHGNKKDPII.JLEALHBJHHM;
			PJEMOHLCDFJ = new EKLJLHLAIFM(fIABOKFOKKA, fMHGHGODAHL);
		}
		PJEMOHLCDFJ.FFOHFEOBDNL(KCPAKKCAGGE);
	}

	public ushort ILNFMPMFFIK(NDHMMAOAIGH MCMOABFFIMA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PGLOEMACIOP dKMPBDOFJNA = MCMOABFFIMA.LHBNJFDAGAL();
		return Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public static void DEGDNCHBDAA(string DAGKDNMBOKK)
	{
		string key = PIJJJKMCLNF(DAGKDNMBOKK);
		string value = LIAPBCFDLCM();
		PlayerPrefs.SetString(key, value);
	}

	public void BIENDHNMOJP(OCNOMOMHIJC IHIJNGMLPPK)
	{
		if (PJEMOHLCDFJ == null)
		{
			int fIABOKFOKKA = LKPKEOCIFAI.NFHGNKKDPII.GGEGLAAEPID;
			int fMHGHGODAHL = LKPKEOCIFAI.NFHGNKKDPII.JLEALHBJHHM;
			PJEMOHLCDFJ = new EKLJLHLAIFM(fIABOKFOKKA, fMHGHGODAHL);
		}
		PJEMOHLCDFJ.IMEBBMDGFAK(IHIJNGMLPPK);
	}

	public bool BOIPGBIMLCD()
	{
		return PlayerPrefs.GetInt(PIJJJKMCLNF("UsePreparationRoom"), 1) == 1;
	}

	public static string PIJJJKMCLNF(string JJHIEGJDPCP)
	{
		//IL_0007: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ < 86)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000e: Stack underflow*/ == /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error near IL_0011: Unknown opcode: 0xF3*/;
	}

	public ushort HMLIBPJIFDN(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IEMGOINKDKN dKMPBDOFJNA = new IEMGOINKDKN();
		return Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public override void HALGMFLBNEP()
	{
		base.HALGMFLBNEP();
		PJEMOHLCDFJ = null;
	}

	public static uint DNALLICIIMN(uint GLMHFKJLMDP)
	{
		return LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(GLMHFKJLMDP, ignoreEmpty: true)?.AFAHJOMKMIK ?? 0;
	}

	public static string LIAPBCFDLCM()
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		return $"{dateTime.Year}_{dateTime.Month}_{dateTime.Day}";
	}

	public void JBAIIODNMBL(EDFGJMGKDOL IHIJNGMLPPK)
	{
		if (PJEMOHLCDFJ == null)
		{
			int fIABOKFOKKA = LKPKEOCIFAI.NFHGNKKDPII.GGEGLAAEPID;
			int fMHGHGODAHL = LKPKEOCIFAI.NFHGNKKDPII.JLEALHBJHHM;
			PJEMOHLCDFJ = new EKLJLHLAIFM(fIABOKFOKKA, fMHGHGODAHL);
		}
		PJEMOHLCDFJ.GHAKOOGJLIC(IHIJNGMLPPK);
	}

	public static PNFKKDCFCEH LJJBJFDBMFG(uint GLMHFKJLMDP)
	{
		return LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(GLMHFKJLMDP);
	}

	public void FOCBKFMICPA(EHDAPHIHACC FJIJPJEHALB)
	{
		uint gNICMPBBMDI = FJIJPJEHALB.BJHIGAPDGBP;
		CIDGKELKDDP gNJGHNDIPMJ = FJIJPJEHALB.JICKNHBFFIB;
		PJEMOHLCDFJ.FOCBKFMICPA(gNICMPBBMDI, gNJGHNDIPMJ);
	}

	public bool IKFONLHODML(out EKLJLHLAIFM NLNIODAMACF)
	{
		NLNIODAMACF = PJEMOHLCDFJ;
		return NLNIODAMACF != null;
	}

	public bool DNBGFMOFDLF(ulong FFPHCFFGMIL)
	{
		if (PJEMOHLCDFJ == null || FFPHCFFGMIL == 0L)
		{
			return false;
		}
		int num = PJEMOHLCDFJ.LNCEEEKAGBJ();
		uint GLMHFKJLMDP = 0u;
		for (int i = 0; i < num; i++)
		{
			if (PJEMOHLCDFJ.BFDCKDFPLCC(i).NALLPABDDOL(FFPHCFFGMIL, out GLMHFKJLMDP))
			{
				return true;
			}
		}
		return false;
	}

	private static bool GDEKMDCEAML(string DAGKDNMBOKK, string FEKDBLLCBHK)
	{
		//IL_0003: Invalid comparison between Unknown and I
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0008: Stack underflow*// /*Error near IL_0008: Stack underflow*/;
		_ = 1;
		/*Error near IL_0009: Invalid branch target*/;
	}

	public void HDNDJOLFMJB(DPOMKHOFIBN KGNPAFKGPFA)
	{
		if (PJEMOHLCDFJ == null)
		{
			int fIABOKFOKKA = LKPKEOCIFAI.NFHGNKKDPII.GGEGLAAEPID;
			int fMHGHGODAHL = LKPKEOCIFAI.NFHGNKKDPII.JLEALHBJHHM;
			PJEMOHLCDFJ = new EKLJLHLAIFM(fIABOKFOKKA, fMHGHGODAHL);
		}
		PJEMOHLCDFJ.KNGJGKOHOAJ(KGNPAFKGPFA.AEFJFPLMFGH);
	}
}
