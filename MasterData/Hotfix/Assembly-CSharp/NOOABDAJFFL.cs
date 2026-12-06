using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class NOOABDAJFFL : NNMDFGDHBIO
{
	public readonly struct BMGNBCBJJJM(bool PAKDFHDECHM, string PBKALMJHNED, float HJMKCLFPFAO, uint JELIEKJHPHN, bool JFJHJIDCEJJ, float JNOOGINAJHM, float HGPPLGMOEPF) : IEquatable<BMGNBCBJJJM>
	{
		public readonly bool IHLCCMBBFPN = PAKDFHDECHM;

		public readonly string JMDOGCNAFMP = PBKALMJHNED ?? string.Empty;

		public readonly float KMHNBKJCNOP = Mathf.Max(0f, HJMKCLFPFAO);

		public readonly uint IFCICHLHMAA = JELIEKJHPHN;

		public readonly bool PPHBBFIHKGJ = JFJHJIDCEJJ;

		public readonly float CLBJHLMKCFK = (JFJHJIDCEJJ ? Mathf.Clamp01(JNOOGINAJHM) : 0f);

		public readonly float LGLPKNNEANO = (JFJHJIDCEJJ ? Mathf.Clamp01(HGPPLGMOEPF) : 0f);

		public bool Equals(BMGNBCBJJJM FAGMGGJEEDO)
		{
			if (IHLCCMBBFPN == FAGMGGJEEDO.IHLCCMBBFPN && string.Equals(JMDOGCNAFMP, FAGMGGJEEDO.JMDOGCNAFMP, StringComparison.Ordinal) && Mathf.Abs(KMHNBKJCNOP - FAGMGGJEEDO.KMHNBKJCNOP) <= 0.0001f && IFCICHLHMAA == FAGMGGJEEDO.IFCICHLHMAA && PPHBBFIHKGJ == FAGMGGJEEDO.PPHBBFIHKGJ && Mathf.Abs(CLBJHLMKCFK - FAGMGGJEEDO.CLBJHLMKCFK) <= 0.0001f)
			{
				return Mathf.Abs(LGLPKNNEANO - FAGMGGJEEDO.LGLPKNNEANO) <= 0.0001f;
			}
			return false;
		}

		public override bool Equals(object BPNAMLNEDMJ)
		{
			if (BPNAMLNEDMJ is BMGNBCBJJJM fAGMGGJEEDO)
			{
				return Equals(fAGMGGJEEDO);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (int)(((((((uint)((((((IHLCCMBBFPN ? 1 : 0) * 397) ^ ((JMDOGCNAFMP != null) ? JMDOGCNAFMP.GetHashCode() : 0)) * 397) ^ KMHNBKJCNOP.GetHashCode()) * 397) ^ IFCICHLHMAA) * 397) ^ (uint)(PPHBBFIHKGJ ? 1 : 0)) * 397) ^ (uint)CLBJHLMKCFK.GetHashCode()) * 397) ^ LGLPKNNEANO.GetHashCode();
		}
	}

	internal readonly struct HJGJBPGBEMN(bool LNDMBCAPCKC, Vector3 DOEMGFJPIAI, LAKLLKAEEEN.APJLMLDOBKA ALBKCGLCION, LAKLLKAEEEN.APJLMLDOBKA HDGODABGPJC, LAKLLKAEEEN.FIOEMDJBPPH FHPEIBHNCNJ, float LFGAIHBPHEB)
	{
		public readonly bool ACNMBCGFDHN = LNDMBCAPCKC;

		public readonly Vector3 JCPECDOIIMB = DOEMGFJPIAI;

		public readonly LAKLLKAEEEN.APJLMLDOBKA LKCJJDNADIO = ALBKCGLCION;

		public readonly LAKLLKAEEEN.APJLMLDOBKA ABINACAJJKD = HDGODABGPJC;

		public readonly LAKLLKAEEEN.FIOEMDJBPPH IGANCIMPHNK = FHPEIBHNCNJ;

		public readonly float KNIAEGJFBCD = LFGAIHBPHEB;
	}

	private LAKLLKAEEEN BKJAIANFFLB;

	private string MNKJEEJILJN = string.Empty;

	private HJGJBPGBEMN OANAEPMCEPO;

	private DDBHJDGHFGB GBPNLOMBPDF;

	private uint MPDKCFCBFEE;

	private string GLINHCKLGPH = string.Empty;

	private BMGNBCBJJJM BPGFNLKPCNL;

	[CompilerGenerated]
	private bool ADOADKJKBAF__BackingField;

	[CompilerGenerated]
	private string NKALFGNMDLO__BackingField = string.Empty;

	[CompilerGenerated]
	private string ABMFEHCEECG__BackingField = string.Empty;

	[CompilerGenerated]
	private string FAKAEHLABCB__BackingField = string.Empty;

	[CompilerGenerated]
	private float GOCMKOMEKLC__BackingField;

	[CompilerGenerated]
	private string DMNGNKLEFHJ__BackingField = string.Empty;

	public bool KGAHNAOHNAM
	{
		[CompilerGenerated]
		get
		{
			return ADOADKJKBAF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ADOADKJKBAF__BackingField = value;
		}
	}

	public string NKHIABBNHON
	{
		[CompilerGenerated]
		get
		{
			return NKALFGNMDLO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NKALFGNMDLO__BackingField = value;
		}
	}

	public string GBAHFINIFKF
	{
		[CompilerGenerated]
		get
		{
			return ABMFEHCEECG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ABMFEHCEECG__BackingField = value;
		}
	}

	public string FPPKHJEIHML
	{
		[CompilerGenerated]
		get
		{
			return FAKAEHLABCB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FAKAEHLABCB__BackingField = value;
		}
	}

	public float NBHBMMAOPDM
	{
		[CompilerGenerated]
		get
		{
			return GOCMKOMEKLC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GOCMKOMEKLC__BackingField = value;
		}
	}

	internal LAKLLKAEEEN CNLKFBPNHDP => BKJAIANFFLB;

	internal string LCIAAIMEJFD
	{
		[CompilerGenerated]
		get
		{
			return DMNGNKLEFHJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DMNGNKLEFHJ__BackingField = value;
		}
	}

	internal HJGJBPGBEMN KPLBHDKBGBK => OANAEPMCEPO;

	public BMGNBCBJJJM MOJLONEHDOB => BPGFNLKPCNL;

	public event Action<bool> JMLJKIIFJAJ;

	public event Action<BMGNBCBJJJM> BOMKOAJCDLG;

	private void KNBBPOEDDDC()
	{
		string OAMIGAHCEPF;
		string PGJKIKKCAPJ;
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is JDLIKLIDHNC { FCPKPJJDJLD: var bPEAMOHJAAJ })
		{
			OAMIGAHCEPF = bPEAMOHJAAJ?.DMMMCJNEBOB;
			if (!OLCGCEBEIBO.BBANAEOCGGG(OAMIGAHCEPF, out PGJKIKKCAPJ))
			{
				return;
			}
		}
		else if (!OLCGCEBEIBO.LENGCPCPBBI(SceneManager.GetActiveScene(), out OAMIGAHCEPF, out PGJKIKKCAPJ))
		{
			return;
		}
		LCIAAIMEJFD = OAMIGAHCEPF;
		if (!JHABCNAKKML.PLMECNDKEAI(OAMIGAHCEPF, out var OHOBGIGFMNL, out var PGJKIKKCAPJ2))
		{
			LoggerHelper.Error("[DarKovSceneEnvironment][Scene=" + OAMIGAHCEPF + "] " + PGJKIKKCAPJ2 + "; using empty audio spatial state.");
			return;
		}
		string text = FFHMEDHDOCG.DFMAJNGFHOI(OAMIGAHCEPF);
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Scene))
		{
			LoggerHelper.Info("[DarKovEnvironmentAudio][Scene=" + OAMIGAHCEPF + "] Configuration loaded: " + text + ", " + $"schemaVersion={OHOBGIGFMNL.schemaVersion}, sceneName={OHOBGIGFMNL.sceneName}");
		}
		if (!LAKLLKAEEEN.AOIDHLMJAPP(OHOBGIGFMNL, OAMIGAHCEPF, out BKJAIANFFLB, out var EKHPKDCJEEC))
		{
			LoggerHelper.Error("[DarKovSceneEnvironment][Scene=" + OAMIGAHCEPF + "] Invalid configuration root; using empty audio spatial state.");
			BKJAIANFFLB = null;
		}
		int num = 0;
		while (EKHPKDCJEEC != null && num < EKHPKDCJEEC.Count)
		{
			OHMJMDBOOPB oHMJMDBOOPB = EKHPKDCJEEC.get_Item(num);
			string message = $"[DarKovSceneEnvironment][Scene={OAMIGAHCEPF}][{oHMJMDBOOPB.LPKNPCOLKDJ}] Configuration validation {oHMJMDBOOPB.LJGBNPFFJDM}: {oHMJMDBOOPB.FDGEILFLDCM}";
			if (oHMJMDBOOPB.LJGBNPFFJDM == EKLDBCMGOCA.Error)
			{
				LoggerHelper.Error(message);
			}
			num++;
		}
	}

	private void ILNMFHPBMPC(DDBHJDGHFGB.HABMOKHGEMH OFFJPDGKNDL)
	{
		bool flag = GBPNLOMBPDF != null && GBPNLOMBPDF.PPHBBFIHKGJ;
		float jNOOGINAJHM = (flag ? GBPNLOMBPDF.CLBJHLMKCFK : 0f);
		float hGPPLGMOEPF = (flag ? GBPNLOMBPDF.LGLPKNNEANO : 0f);
		BMGNBCBJJJM bMGNBCBJJJM;
		if (OFFJPDGKNDL != null)
		{
			GLINHCKLGPH = OFFJPDGKNDL.BJHIGAPDGBP;
			bMGNBCBJJJM = new BMGNBCBJJJM(PAKDFHDECHM: true, OFFJPDGKNDL.BJHIGAPDGBP, OFFJPDGKNDL.KMHNBKJCNOP, MPDKCFCBFEE, flag, jNOOGINAJHM, hGPPLGMOEPF);
		}
		else
		{
			GLINHCKLGPH = string.Empty;
			bMGNBCBJJJM = new BMGNBCBJJJM(PAKDFHDECHM: false, string.Empty, BPGFNLKPCNL.KMHNBKJCNOP, MPDKCFCBFEE, flag, jNOOGINAJHM, hGPPLGMOEPF);
		}
		if (!BPGFNLKPCNL.Equals(bMGNBCBJJJM))
		{
			BPGFNLKPCNL = bMGNBCBJJJM;
			BOMKOAJCDLG?.Invoke(bMGNBCBJJJM);
		}
	}

	public override void DMACILDKJIL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	private void DPFEIGDGFFM()
	{
		JIEEAABEOKL();
		EHFKNGKMMAL();
	}

	public override void BIAFEHHDHEF()
	{
		DPFEIGDGFFM();
		KNBBPOEDDDC();
		PONCJECNOOG();
		CHOPMBEBBDF(NKMMCIIGGIA());
	}

	private void CHOPMBEBBDF(Transform NMILBJBNIMH)
	{
		if (NMILBJBNIMH == null || GBPNLOMBPDF == null)
		{
			ILNMFHPBMPC(null);
			return;
		}
		DDBHJDGHFGB.HABMOKHGEMH oFFJPDGKNDL = GBPNLOMBPDF.NFJGFMHPGCK(NMILBJBNIMH.position, GLINHCKLGPH);
		ILNMFHPBMPC(oFFJPDGKNDL);
	}

	private void EHLPJDPMDPP(Transform NMILBJBNIMH)
	{
		if (NMILBJBNIMH == null || BKJAIANFFLB == null)
		{
			HJOODHPGPND();
			return;
		}
		Vector3 position = NMILBJBNIMH.position;
		LAKLLKAEEEN.APJLMLDOBKA aPJLMLDOBKA = BKJAIANFFLB.OILABAJBINL(position, MNKJEEJILJN);
		LAKLLKAEEEN.FIOEMDJBPPH fIOEMDJBPPH = BKJAIANFFLB.JJKEICFHPFN(position, NKHIABBNHON);
		LAKLLKAEEEN.APJLMLDOBKA FDDMBOMMIPI = null;
		LAKLLKAEEEN.NHDFLCFNPKD EDONHPHBIHI = null;
		float HEHGOKEBIPF = 0f;
		if (aPJLMLDOBKA != null)
		{
			BKJAIANFFLB.BJBKEDCJOFA(aPJLMLDOBKA, position, out EDONHPHBIHI, out HEHGOKEBIPF);
		}
		else
		{
			BKJAIANFFLB.BJBKEDCJOFA(position, out FDDMBOMMIPI, out EDONHPHBIHI, out HEHGOKEBIPF);
		}
		LAKLLKAEEEN.APJLMLDOBKA aPJLMLDOBKA2 = aPJLMLDOBKA ?? FDDMBOMMIPI;
		MNKJEEJILJN = ((aPJLMLDOBKA != null) ? aPJLMLDOBKA.BJHIGAPDGBP : string.Empty);
		GBAHFINIFKF = ((aPJLMLDOBKA2 != null) ? aPJLMLDOBKA2.BJHIGAPDGBP : string.Empty);
		NKHIABBNHON = ((fIOEMDJBPPH != null) ? fIOEMDJBPPH.BJHIGAPDGBP : string.Empty);
		FPPKHJEIHML = ((EDONHPHBIHI != null) ? EDONHPHBIHI.BJHIGAPDGBP : string.Empty);
		NBHBMMAOPDM = ((EDONHPHBIHI != null) ? HEHGOKEBIPF : 0f);
		float lFGAIHBPHEB;
		if (EDONHPHBIHI != null)
		{
			lFGAIHBPHEB = HEHGOKEBIPF;
		}
		else
		{
			lFGAIHBPHEB = ((aPJLMLDOBKA != null) ? 1f : 0f);
		}
		OANAEPMCEPO = new HJGJBPGBEMN(LNDMBCAPCKC: true, position, aPJLMLDOBKA, aPJLMLDOBKA2, fIOEMDJBPPH, lFGAIHBPHEB);
		FLKMKCNIEKF(aPJLMLDOBKA != null);
	}

	private void JIEEAABEOKL()
	{
		LCIAAIMEJFD = string.Empty;
		HJOODHPGPND();
		BKJAIANFFLB = null;
	}

	private void HJOODHPGPND()
	{
		MNKJEEJILJN = string.Empty;
		NKHIABBNHON = string.Empty;
		GBAHFINIFKF = string.Empty;
		FPPKHJEIHML = string.Empty;
		NBHBMMAOPDM = 0f;
		OANAEPMCEPO = default;
		FLKMKCNIEKF(PAKDFHDECHM: false);
	}

	private void FLKMKCNIEKF(bool PAKDFHDECHM)
	{
		if (KGAHNAOHNAM != PAKDFHDECHM)
		{
			KGAHNAOHNAM = PAKDFHDECHM;
			JMLJKIIFJAJ?.Invoke(PAKDFHDECHM);
		}
	}

	public override void HFDIIEGCJFF()
	{
		DPFEIGDGFFM();
	}

	private void PONCJECNOOG()
	{
		MPDKCFCBFEE++;
		if (MPDKCFCBFEE == 0)
		{
			MPDKCFCBFEE = 1u;
		}
		string OAMIGAHCEPF;
		string PGJKIKKCAPJ;
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is JDLIKLIDHNC { FCPKPJJDJLD: var bPEAMOHJAAJ })
		{
			OAMIGAHCEPF = bPEAMOHJAAJ?.DMMMCJNEBOB;
			if (!IHICMKFGLID.BBANAEOCGGG(OAMIGAHCEPF, out PGJKIKKCAPJ))
			{
				return;
			}
		}
		else if (!IHICMKFGLID.LENGCPCPBBI(SceneManager.GetActiveScene(), out OAMIGAHCEPF, out PGJKIKKCAPJ))
		{
			return;
		}
		if (!BIHMANJMJBJ.PLMECNDKEAI(OAMIGAHCEPF, out var OHOBGIGFMNL, out var _))
		{
			return;
		}
		string text = FFHMEDHDOCG.MDODBGLCCBI(OAMIGAHCEPF);
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Scene))
		{
			LoggerHelper.Info("[DarKovPlayerLighting][Scene=" + OAMIGAHCEPF + "] Configuration loaded: " + text + ", " + $"schemaVersion={OHOBGIGFMNL.schemaVersion}, sceneName={OHOBGIGFMNL.sceneName}");
		}
		if (!DDBHJDGHFGB.AOIDHLMJAPP(OHOBGIGFMNL, OAMIGAHCEPF, out GBPNLOMBPDF, out var EKHPKDCJEEC))
		{
			LoggerHelper.Error("[DarKovPlayerLighting][Scene=" + OAMIGAHCEPF + "] Invalid configuration root; using outdoor lighting.");
			GBPNLOMBPDF = null;
		}
		int num = 0;
		while (EKHPKDCJEEC != null && num < EKHPKDCJEEC.Count)
		{
			KHPMDILLBII kHPMDILLBII = EKHPKDCJEEC.get_Item(num);
			string message = $"[DarKovPlayerLighting][Scene={OAMIGAHCEPF}][{kHPMDILLBII.LPKNPCOLKDJ}] Configuration validation {kHPMDILLBII.LJGBNPFFJDM}.";
			if (kHPMDILLBII.LJGBNPFFJDM == POEFEOBIPJB.Error)
			{
				LoggerHelper.Error(message);
			}
			num++;
		}
	}

	public void HPFHFAEAFFI()
	{
		EHFKNGKMMAL();
		PONCJECNOOG();
		CHOPMBEBBDF(NKMMCIIGGIA());
	}

	private static Transform NKMMCIIGGIA()
	{
		return DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL?.DIMLPEDMIBI?.FMFKPIGFEJD;
	}

	private void EHFKNGKMMAL()
	{
		GLINHCKLGPH = string.Empty;
		GBPNLOMBPDF = null;
		if (!BPGFNLKPCNL.Equals(default))
		{
			BPGFNLKPCNL = default;
			BOMKOAJCDLG?.Invoke(BPGFNLKPCNL);
		}
	}

	public void CHGDLJDLDPB()
	{
		JIEEAABEOKL();
		KNBBPOEDDDC();
		EHLPJDPMDPP(NKMMCIIGGIA());
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	private void OANALKLNGPG()
	{
		Transform nMILBJBNIMH = NKMMCIIGGIA();
		EHLPJDPMDPP(nMILBJBNIMH);
		CHOPMBEBBDF(nMILBJBNIMH);
	}
}
