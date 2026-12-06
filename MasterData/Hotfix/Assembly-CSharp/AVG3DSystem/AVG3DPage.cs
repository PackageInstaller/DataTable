using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DPage : MonoBehaviour
{
	public enum LMCAAGHBGLK
	{
		None,
		SendChar,
		WaitInputBrPage
	}

	[SerializeField]
	private Avg3DPageEvent onEndText = new Avg3DPageEvent();

	[SerializeField]
	private float startDelayTime = 0.3f;

	[SerializeField]
	private float firstStepCharCount;

	[SerializeField]
	private float firstStepFixedTime = 1.5f;

	[SerializeField]
	private float firstStepSecond = 1f;

	[SerializeField]
	private float charCount = 40f;

	[SerializeField]
	private float everyCharFadeTime = 0.1f;

	[SerializeField]
	private float stepSecond = 0.1f;

	[SerializeField]
	private float lastStepCharCount;

	private IPPODPOOONN GCOFEFCLCMM = new IPPODPOOONN();

	private AVG3DEngine KABEFJGNOMD;

	[CompilerGenerated]
	private DCHOHJHIGOA HMEDIOENFJG__BackingField;

	[CompilerGenerated]
	private KCJHFLNNKKN CCFKPKBOCIM__BackingField;

	[CompilerGenerated]
	private EANCBNDDOBC KOJGEJFCKPK__BackingField;

	private List<EANCBNDDOBC> GGEDHOGCGMB = new List<EANCBNDDOBC>();

	[CompilerGenerated]
	private int BGIEHMHGBPJ__BackingField;

	[CompilerGenerated]
	private int KKIMMMCMAFE__BackingField;

	private LMCAAGHBGLK PKLHLHFFCLD;

	[CompilerGenerated]
	private bool IPILJOFMPEE__BackingField;

	private bool HJNBAMGELOE;

	[CompilerGenerated]
	private bool BELBFBPHFEP__BackingField;

	[CompilerGenerated]
	private bool IJAOHKHCDNF__BackingField;

	private float BINLJPMGKHN;

	private float ILBCKAJEKPK;

	private float KIJPOLKLPKH;

	public AVG3DUguiManager.LAKABAJICPP PageShowType;

	public Avg3DPageEvent BFDAJLJGNHP => onEndText;

	public IPPODPOOONN EGJEKBGMBHA => GCOFEFCLCMM;

	public AVG3DEngine AFCNKFAELJK => JGEJNDODHIP.MCJFCCOOKJM(this, ref KABEFJGNOMD);

	public DCHOHJHIGOA EAOMKDJPILG
	{
		[CompilerGenerated]
		get
		{
			return HMEDIOENFJG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HMEDIOENFJG__BackingField = value;
		}
	}

	public bool MHBBGOKNFCH
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool EJGMOKEEEKB => EAOMKDJPILG.EGKCDLJAIAA.Count == 0;

	public KCJHFLNNKKN KPIBLGOPPKL
	{
		[CompilerGenerated]
		get
		{
			return CCFKPKBOCIM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CCFKPKBOCIM__BackingField = value;
		}
	}

	public EANCBNDDOBC GJEBPMGCOCC
	{
		[CompilerGenerated]
		get
		{
			return KOJGEJFCKPK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KOJGEJFCKPK__BackingField = value;
		}
	}

	private List<EANCBNDDOBC> AHIAHKDMJLF => GGEDHOGCGMB;

	public string IDBHMFEEAAF
	{
		get
		{
			if (GJEBPMGCOCC != null)
			{
				return GJEBPMGCOCC.KGFLFNHIFGJ;
			}
			return "error NameText CurrentTextDataInPage == null";
		}
	}

	public string PPBCIDEJFFH
	{
		get
		{
			if (GJEBPMGCOCC != null && GJEBPMGCOCC.FODBJDFHHJC)
			{
				if (GJEBPMGCOCC != null)
				{
					return GJEBPMGCOCC.CBNIIGINBJG;
				}
				return "";
			}
			return "";
		}
	}

	public int PPLJDNPKFEA
	{
		[CompilerGenerated]
		get
		{
			return BGIEHMHGBPJ__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			BGIEHMHGBPJ__BackingField = value;
		}
	}

	public int CGCGNAAIPCI
	{
		[CompilerGenerated]
		get
		{
			return KKIMMMCMAFE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KKIMMMCMAFE__BackingField = value;
		}
	}

	public JEKGHNMCPCC BPAKOGOPOJN
	{
		get
		{
			int num = Mathf.Clamp(PPLJDNPKFEA, 0, KPIBLGOPPKL.LFBGOBBCKDE - 1);
			if (num < 0 || num >= KPIBLGOPPKL.KJDCCJNMJML.Count)
			{
				return null;
			}
			return KPIBLGOPPKL.KJDCCJNMJML.get_Item(num);
		}
	}

	public LMCAAGHBGLK OFCHBADIANN
	{
		get
		{
			return PKLHLHFFCLD;
		}
		set
		{
			if (PKLHLHFFCLD != value)
			{
				PKLHLHFFCLD = value;
				LMCAAGHBGLK lMCAAGHBGLK = OFCHBADIANN;
				_ = 2;
			}
		}
	}

	public bool CLHDGOPDAPO => OFCHBADIANN == LMCAAGHBGLK.SendChar;

	public bool LMKFINDJGCA
	{
		get
		{
			if (AFCNKFAELJK.DKNAPGFFHBI.LKICGFNEPOE)
			{
				return true;
			}
			LMCAAGHBGLK lMCAAGHBGLK = OFCHBADIANN;
			if ((uint)(lMCAAGHBGLK - 1) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	public bool CPMMJCJMIBP => CINELMGCPBI;

	public bool CINELMGCPBI
	{
		[CompilerGenerated]
		get
		{
			return IPILJOFMPEE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IPILJOFMPEE__BackingField = value;
		}
	}

	public bool EOALPAMDOED => OFCHBADIANN == LMCAAGHBGLK.WaitInputBrPage;

	public bool ILEMEAMLAIK => HJNBAMGELOE;

	private bool HBMFJILPPHN
	{
		[CompilerGenerated]
		get
		{
			return BELBFBPHFEP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BELBFBPHFEP__BackingField = value;
		}
	}

	public bool ALGEJFPMONE
	{
		[CompilerGenerated]
		get
		{
			return IJAOHKHCDNF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IJAOHKHCDNF__BackingField = value;
		}
	}

	private bool FHKBPMEBHPB => true;

	public void LHBFPKGGNHA(EANCBNDDOBC EFAOABPGIJN)
	{
		GJEBPMGCOCC = EFAOABPGIJN;
		AHIAHKDMJLF.Add(EFAOABPGIJN);
		EGJEKBGMBHA.Update(GJEBPMGCOCC.POLHFIHFEGP);
		PageShowType = EFAOABPGIJN.NHBGBMMLOGE;
		EPHNCGCIANK(EFAOABPGIJN.OLNEDDOIPIF);
		AFCNKFAELJK.CAEHMHJDEHC.PHKNECEDHDE();
		if (!JGEJNDODHIP.FNGCCMMKDEK(EFAOABPGIJN.ODABMLGKIBL) && EFAOABPGIJN.ODABMLGKIBL != " ")
		{
			AFCNKFAELJK.JNPKJNOJHMP.PLNOCFLKOKC(GJEBPMGCOCC);
		}
	}

	public void IMDDCDJCNMI()
	{
		HJNBAMGELOE = true;
	}

	private bool IOOIPEPCGPI()
	{
		if (BPAKOGOPOJN == null || BPAKOGOPOJN.CJLJCNEAJNB == null)
		{
			return false;
		}
		if (!ILEMEAMLAIK)
		{
			return false;
		}
		return !BPAKOGOPOJN.CJLJCNEAJNB.MOCCNNDHOCA;
	}

	private bool CGNEFGBKCPP()
	{
		bool flag = false;
		firstStepCharCount = 0f;
		lastStepCharCount = 0f;
		stepSecond = 0.1f;
		everyCharFadeTime = AFCNKFAELJK.AKFBPHIKGDJ.FGFJPNIGAIG();
		if ((float)CGCGNAAIPCI >= firstStepCharCount)
		{
			if ((float)CGCGNAAIPCI > lastStepCharCount)
			{
				return ILBCKAJEKPK >= startDelayTime + everyCharFadeTime * (float)CGCGNAAIPCI / 2f + everyCharFadeTime / 2f + (Mathf.Floor(lastStepCharCount / charCount) + 1f) * stepSecond;
			}
			return ILBCKAJEKPK >= startDelayTime + everyCharFadeTime * (float)CGCGNAAIPCI / 2f + everyCharFadeTime / 2f + Mathf.Ceil((float)CGCGNAAIPCI / charCount) * stepSecond;
		}
		return ILBCKAJEKPK >= startDelayTime + firstStepFixedTime + firstStepSecond;
	}

	public void NIJCKENBIHJ()
	{
		OFCHBADIANN = LMCAAGHBGLK.None;
		EAOMKDJPILG = null;
		PPLJDNPKFEA = 0;
		CGCGNAAIPCI = 0;
		BINLJPMGKHN = 0f;
		ILBCKAJEKPK = 0f;
		EGJEKBGMBHA.NIJCKENBIHJ();
	}

	private void NKAFLOIOKFP(float LDFDKFBCNIF = 0f)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (GJEBPMGCOCC != null)
		{
			stringBuilder.Append(GJEBPMGCOCC.ODABMLGKIBL);
		}
		else
		{
			stringBuilder.Append("error RemakeTextData CurrentTextDataInPage == null");
		}
		KPIBLGOPPKL = new KCJHFLNNKKN(stringBuilder.ToString());
		CGCGNAAIPCI = KPIBLGOPPKL.LFBGOBBCKDE;
	}

	private void MACKLIHMEHN()
	{
		if (AFCNKFAELJK.AKFBPHIKGDJ.LOBBBCCNBKF && (KABEFJGNOMD.IBLHFEPPAHI.OJHAKNGPOEN || !AFCNKFAELJK.EEIOAOJHJIA.AKNCNKBEOHM()))
		{
			KIJPOLKLPKH += AFCNKFAELJK.FJGEBJEBPJG.NOINMHMPKMJ;
		}
		if ((AFCNKFAELJK.AKFBPHIKGDJ.LOBBBCCNBKF || AFCNKFAELJK.HFHHKHIGFJG.MHBBGOKNFCH) && (KABEFJGNOMD.IBLHFEPPAHI.OJHAKNGPOEN || !AFCNKFAELJK.EEIOAOJHJIA.AKNCNKBEOHM()))
		{
			if (KIJPOLKLPKH > 0f)
			{
				if (KIJPOLKLPKH >= AFCNKFAELJK.AKFBPHIKGDJ.DMKDOEPOGCM)
				{
					IFCPADLDJBH();
					return;
				}
			}
			else if (CGNEFGBKCPP())
			{
				IFCPADLDJBH();
				return;
			}
		}
		if (ILEMEAMLAIK)
		{
			IFCPADLDJBH();
		}
	}

	public void AJDOBNKHDIJ()
	{
		OFCHBADIANN = LMCAAGHBGLK.None;
		AFCNKFAELJK.IEMJPCPOJKP.EFHBIAMHLOO();
		AFCNKFAELJK.BAECKMHJHKB.AHOLKABINKB.LPEGGCCNIFM();
		AFCNKFAELJK.CAEHMHJDEHC.LPEGGCCNIFM();
		AFCNKFAELJK.JNPKJNOJHMP.AJDOBNKHDIJ();
		if (!MHBBGOKNFCH)
		{
			PPLJDNPKFEA = 0;
			CGCGNAAIPCI = 0;
			BINLJPMGKHN = 0f;
			ILBCKAJEKPK = 0f;
		}
		EAOMKDJPILG = null;
		EGJEKBGMBHA.NIJCKENBIHJ();
	}

	private void AJGGFIOLHJG(float NFBMPIGGDEK)
	{
		if (NFBMPIGGDEK <= 0f)
		{
			if (FHKBPMEBHPB)
			{
				PPLJDNPKFEA = CGCGNAAIPCI;
				return;
			}
			NFBMPIGGDEK = 0f;
		}
		BINLJPMGKHN += AFCNKFAELJK.FJGEBJEBPJG.NOINMHMPKMJ;
		ILBCKAJEKPK += AFCNKFAELJK.FJGEBJEBPJG.NOINMHMPKMJ;
		while (BINLJPMGKHN >= 0f)
		{
			int iMBDBDFDNLH = PPLJDNPKFEA + 1;
			PPLJDNPKFEA = iMBDBDFDNLH;
			BINLJPMGKHN -= NFBMPIGGDEK;
			if (PPLJDNPKFEA > CGCGNAAIPCI)
			{
				PPLJDNPKFEA = CGCGNAAIPCI;
				break;
			}
			if (BPAKOGOPOJN != null && !BPAKOGOPOJN.CJLJCNEAJNB.AANJEIIKHFI)
			{
				NFBMPIGGDEK = AFCNKFAELJK.AKFBPHIKGDJ.FGFJPNIGAIG();
				if (BPAKOGOPOJN.CJLJCNEAJNB.MOCCNNDHOCA && BPAKOGOPOJN.CJLJCNEAJNB.GMLNMKJCLGK >= 0f)
				{
					NFBMPIGGDEK = BPAKOGOPOJN.CJLJCNEAJNB.GMLNMKJCLGK;
				}
				continue;
			}
			break;
		}
	}

	public bool LHEMLGHEDHP()
	{
		return true;
	}

	private void MAMHBHLEKOB()
	{
		if (IOOIPEPCGPI())
		{
			DAKFBFNIEFP();
			return;
		}
		if (BPAKOGOPOJN == null)
		{
			DAKFBFNIEFP();
			return;
		}
		float nFBMPIGGDEK = AFCNKFAELJK.AKFBPHIKGDJ.FGFJPNIGAIG();
		if (BPAKOGOPOJN.CJLJCNEAJNB.MOCCNNDHOCA && BPAKOGOPOJN.CJLJCNEAJNB.GMLNMKJCLGK >= 0f)
		{
			nFBMPIGGDEK = BPAKOGOPOJN.CJLJCNEAJNB.GMLNMKJCLGK;
		}
		if (BPAKOGOPOJN.CJLJCNEAJNB.AANJEIIKHFI)
		{
			nFBMPIGGDEK = BPAKOGOPOJN.CJLJCNEAJNB.BBEMADFJCNO;
		}
		AJGGFIOLHJG(nFBMPIGGDEK);
		if (PPLJDNPKFEA >= CGCGNAAIPCI && CGNEFGBKCPP())
		{
			DAKFBFNIEFP();
		}
	}

	private void DAKFBFNIEFP()
	{
		BFDAJLJGNHP.Invoke(this);
		PPLJDNPKFEA = CGCGNAAIPCI;
		if (AFCNKFAELJK.DKNAPGFFHBI.OADHMKJJIFN())
		{
			IFCPADLDJBH();
		}
		else if (EGJEKBGMBHA.LKICGFNEPOE)
		{
			OFCHBADIANN = LMCAAGHBGLK.WaitInputBrPage;
			KIJPOLKLPKH = 0f;
		}
		else
		{
			IFCPADLDJBH();
		}
	}

	public void LHBFPKGGNHA(JDLDAFBAMGN PGGFCCCIOKL)
	{
		EGJEKBGMBHA.Update(PGGFCCCIOKL);
		if (!AFCNKFAELJK.DKNAPGFFHBI.OADHMKJJIFN())
		{
			AFCNKFAELJK.CAEHMHJDEHC.PHKNECEDHDE();
			AFCNKFAELJK.JNPKJNOJHMP.PLNOCFLKOKC(GJEBPMGCOCC);
		}
	}

	private void LateUpdate()
	{
		ALGEJFPMONE = false;
	}

	private void IFCPADLDJBH()
	{
		PPLJDNPKFEA = CGCGNAAIPCI;
		OFCHBADIANN = LMCAAGHBGLK.None;
	}

	public void ILLEHGEPANM()
	{
		ALGEJFPMONE = true;
		HBMFJILPPHN = false;
		switch (OFCHBADIANN)
		{
		case LMCAAGHBGLK.SendChar:
			MAMHBHLEKOB();
			HBMFJILPPHN = HJNBAMGELOE;
			break;
		case LMCAAGHBGLK.WaitInputBrPage:
			MACKLIHMEHN();
			break;
		}
		HJNBAMGELOE = false;
	}

	public void OLLCIOFNGHK(DCHOHJHIGOA COFPLPEDNFG)
	{
		HBMFJILPPHN = false;
		EAOMKDJPILG = COFPLPEDNFG;
		PPLJDNPKFEA = 0;
		CGCGNAAIPCI = 0;
		BINLJPMGKHN = 0f;
		ILBCKAJEKPK = 0f;
		EGJEKBGMBHA.NIJCKENBIHJ();
		KPIBLGOPPKL = new KCJHFLNNKKN("");
		AHIAHKDMJLF.Clear();
		AFCNKFAELJK.JNPKJNOJHMP.BBODBGHAFBE();
		ILLEHGEPANM();
		NKAFLOIOKFP();
		AFCNKFAELJK.CAEHMHJDEHC.IOKLMPJNDNL();
	}

	public void FGJHIAONHGO()
	{
		IFCPADLDJBH();
	}

	private void EPHNCGCIANK(float LDFDKFBCNIF = 0f)
	{
		if (EAOMKDJPILG != null)
		{
			if (LDFDKFBCNIF > 0f)
			{
				startDelayTime = LDFDKFBCNIF;
			}
			NKAFLOIOKFP();
			OFCHBADIANN = LMCAAGHBGLK.SendChar;
			AFCNKFAELJK.MGBOHCMHCOJ.GLOCFAOFDDN(this, LDFDKFBCNIF);
		}
	}
}
