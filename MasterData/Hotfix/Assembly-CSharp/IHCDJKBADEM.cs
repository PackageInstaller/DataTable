using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IHCDJKBADEM
{
	[CompilerGenerated]
	private sealed class NCCOIFGDJIL
	{
		public SmoothMask hpBar;

		public SmoothMask resultBar;

		internal void NLNKFKJEFNE(float x)
		{
			hpBar.FillAmount = x;
		}

		public NCCOIFGDJIL()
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

		internal float BBOIJEOAAAC()
		{
			return hpBar.FillAmount;
		}

		internal float FIGMLLOMDEF()
		{
			return resultBar.FillAmount;
		}

		internal void CHIDJEIBJDF(float x)
		{
			resultBar.FillAmount = x;
		}
	}

	[CompilerGenerated]
	private sealed class CJCCEJDKPHF
	{
		public SmoothMask shieldSmooth;

		internal void LKBBADIEOLB(float x)
		{
			shieldSmooth.FillAmount = x;
		}

		internal float DCIJMOAFNHI()
		{
			return shieldSmooth.FillAmount;
		}

		public CJCCEJDKPHF()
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

	private bool OADAADIJONC;

	private bool DNLKOFGNNLA;

	private List<MKNLJLNEKIK> BMJPCOPBEBB = new List<MKNLJLNEKIK>();

	private List<DIDCBLPCPCB> EIKAKJADKDI = new List<DIDCBLPCPCB>();

	private List<int> BDNCHKPGIDH = new List<int>();

	private RectTransform AJCPPGBMDJO;

	private TweenerCore<float, float, FloatOptions> MGFCBMLMFJN;

	private TweenerCore<float, float, FloatOptions> FNOKOCPLPAG;

	private TweenerCore<float, float, FloatOptions> FFMGFDLNLAI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform OCJJGAOBAFC;

	private RectTransform LCMBJIKJEAJ;

	private SmoothMask ANIJFJNCMEH;

	private SmoothMask GCHFKEIIKBC;

	private SmoothMask LNDMFLMOAPG;

	private SmoothMask KCHIHCBJIEE;

	private RectTransform BOHIINAKMLN;

	private SmoothMask HOEGCNOADGG;

	private SmoothMask OHHEBFCKPJF;

	private SmoothMask EHHEAJEAEKA;

	private SmoothMask MOICLKBPDIM;

	private RectTransform PIFAPOLJOMB;

	private SmoothMask DFIOMCBNJOE;

	private SmoothMask PLALMNBFFIE;

	private RectTransform KOCFGCPEIAE;

	private RectTransform ELBONIMECPG;

	private ScrollListChild MCPJDHMDMGN;

	private ScrollListChild CKHEBLCLDPI;

	private RectTransform DCJEIJHOEAO;

	private SmoothMask GDKKIPHKHJI;

	private RectTransform MJNHLHOIFMD
	{
		get
		{
			if (AJCPPGBMDJO == null)
			{
				AJCPPGBMDJO = IIOABMACGMK.GetComponent<RectTransform>();
			}
			return AJCPPGBMDJO;
		}
	}

	private Vector3 CCAHMIICPIF
	{
		set
		{
			OCJJGAOBAFC.localScale = value;
		}
	}

	private SmoothMask DIINFFPNCMK()
	{
		if (OADAADIJONC)
		{
			return KCHIHCBJIEE;
		}
		return MOICLKBPDIM;
	}

	private (SmoothMask hpBar, SmoothMask hpLightBar, SmoothMask hpResultBar) AMEAFLNCGFB()
	{
		if (OADAADIJONC)
		{
			return (hpBar: ANIJFJNCMEH, hpLightBar: GCHFKEIIKBC, hpResultBar: LNDMFLMOAPG);
		}
		return (hpBar: HOEGCNOADGG, hpLightBar: EHHEAJEAEKA, hpResultBar: OHHEBFCKPJF);
	}

	public void MHEEICBDOEE()
	{
		BDNCHKPGIDH.Clear();
		BMJPCOPBEBB.Clear();
		EIKAKJADKDI.Clear();
		if (null != MCPJDHMDMGN)
		{
			MCPJDHMDMGN.GCOIBHGFMOC();
		}
		if (null != CKHEBLCLDPI)
		{
			CKHEBLCLDPI.GCOIBHGFMOC();
		}
	}

	public void LLKMDLBHLIO(int JDIOPLGDMBD)
	{
		for (int i = 0; i < BMJPCOPBEBB.Count; i++)
		{
			MKNLJLNEKIK mKNLJLNEKIK = BMJPCOPBEBB.get_Item(i);
			if (mKNLJLNEKIK.MCECGOJNAPA == JDIOPLGDMBD)
			{
				MCPJDHMDMGN.HPHCNHJIOMP(mKNLJLNEKIK.IIOABMACGMK);
				mKNLJLNEKIK.MHEEICBDOEE();
				BMJPCOPBEBB.RemoveAt(i);
				break;
			}
		}
	}

	public void MKFILCAHEFO(KOHBNEOHIPJ.APDDHANMPEF PAICNDDONKG)
	{
		CKHEBLCLDPI.KJKHOEOBEPE(PAICNDDONKG != null);
		if (PAICNDDONKG != null)
		{
			DIDCBLPCPCB dIDCBLPCPCB;
			if (EIKAKJADKDI.Count > 0)
			{
				dIDCBLPCPCB = EIKAKJADKDI.get_Item(0);
			}
			else
			{
				dIDCBLPCPCB = new DIDCBLPCPCB(CKHEBLCLDPI.GHHMGPGKEBD());
				EIKAKJADKDI.Add(dIDCBLPCPCB);
			}
			LJBNAAILHEL lJBNAAILHEL = PAICNDDONKG.CMFKNPKNIGO();
			if (lJBNAAILHEL != null && dIDCBLPCPCB.JNFHKNADJIA != lJBNAAILHEL)
			{
				dIDCBLPCPCB.PKBKGFGNFBL(lJBNAAILHEL);
				dIDCBLPCPCB.DODOFLPACEP(NMBFAHLNFFF: false);
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OCJJGAOBAFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mRoot");
		LCMBJIKJEAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mEnemyHPBarRoot");
		ANIJFJNCMEH = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mEnemyHPBar");
		GCHFKEIIKBC = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mEnemyHPLightBar");
		LNDMFLMOAPG = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mEnemyHpResult");
		KCHIHCBJIEE = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mEnemyShieldBar");
		BOHIINAKMLN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mOurHPBarRoot");
		HOEGCNOADGG = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mOurHPBar");
		OHHEBFCKPJF = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mOurHpResult");
		EHHEAJEAEKA = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mOurHPLightBar");
		MOICLKBPDIM = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mOurShieldBar");
		PIFAPOLJOMB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mCDBarRoot");
		DFIOMCBNJOE = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mCDLight");
		PLALMNBFFIE = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mCDRsult");
		KOCFGCPEIAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBuffListRoot");
		ELBONIMECPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mSkillNodeRoot");
		MCPJDHMDMGN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mBuffScrollList");
		CKHEBLCLDPI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSkillScrollList");
		DCJEIJHOEAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mInSceneNode");
		GDKKIPHKHJI = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mCDBar");
	}

	private void ECMFBAHKNGC()
	{
		LCMBJIKJEAJ.gameObject.SetActive(OADAADIJONC);
		BOHIINAKMLN.gameObject.SetActive(!OADAADIJONC);
		PIFAPOLJOMB.gameObject.SetActive(DNLKOFGNNLA);
		if (OADAADIJONC)
		{
			ANIJFJNCMEH.gameObject.SetActive(value: true);
			GCHFKEIIKBC.gameObject.SetActive(value: true);
			KCHIHCBJIEE.gameObject.SetActive(value: true);
			LNDMFLMOAPG.gameObject.SetActive(value: true);
			ANIJFJNCMEH.FillAmount = 1f;
			GCHFKEIIKBC.FillAmount = 1f;
			KCHIHCBJIEE.FillAmount = 0f;
			LNDMFLMOAPG.FillAmount = 1f;
		}
		else
		{
			HOEGCNOADGG.gameObject.SetActive(value: true);
			EHHEAJEAEKA.gameObject.SetActive(value: true);
			MOICLKBPDIM.gameObject.SetActive(value: true);
			OHHEBFCKPJF.gameObject.SetActive(value: true);
			HOEGCNOADGG.FillAmount = 1f;
			EHHEAJEAEKA.FillAmount = 1f;
			MOICLKBPDIM.FillAmount = 0f;
			OHHEBFCKPJF.FillAmount = 1f;
		}
	}

	private void PFBFBEHILFK(ref TweenerCore<float, float, FloatOptions> BKAAJALFCPE)
	{
		if (BKAAJALFCPE != null && BKAAJALFCPE.IsActive() && !BKAAJALFCPE.IsComplete())
		{
			BKAAJALFCPE.Kill();
			BKAAJALFCPE = null;
		}
	}

	public void PKBKGFGNFBL(bool MBMDDCBOGMA, bool EECIFCNACDP)
	{
		OADAADIJONC = MBMDDCBOGMA;
		DNLKOFGNNLA = EECIFCNACDP;
		ECMFBAHKNGC();
	}

	public void PKCIKMMAODB(Vector3 PPPDNEAJDAP, Camera NKAPEHMHMDB)
	{
		RectTransform component = MJNHLHOIFMD.parent.GetComponent<RectTransform>();
		HNPDKPBBNJF.IHNJBBGADJC(Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, PPPDNEAJDAP, component, MJNHLHOIFMD, NKAPEHMHMDB);
	}

	[CompilerGenerated]
	private float NLALDGNBKLH()
	{
		return GDKKIPHKHJI.FillAmount;
	}

	[CompilerGenerated]
	private void PFIPFJFMJEC(float MDLJCPCEJCM)
	{
		GDKKIPHKHJI.FillAmount = MDLJCPCEJCM;
	}

	public void IDIOKADDIDB(float DFEOLOMNKLF, float KOALGAPPHMK, float LNMBPJHDCHD, float LMPKNNDBFFF = 0.5f)
	{
		NCCOIFGDJIL CS_0024_003C_003E8__locals12 = new NCCOIFGDJIL();
		float num = AEKFKFAPIFL(DFEOLOMNKLF / KOALGAPPHMK);
		SmoothMask smoothMask;
		(CS_0024_003C_003E8__locals12.hpBar, smoothMask, CS_0024_003C_003E8__locals12.resultBar) = AMEAFLNCGFB();
		PFBFBEHILFK(ref MGFCBMLMFJN);
		if (LMPKNNDBFFF <= 0f)
		{
			CS_0024_003C_003E8__locals12.hpBar.FillAmount = num;
			smoothMask.FillAmount = num;
			CS_0024_003C_003E8__locals12.resultBar.FillAmount = num;
			return;
		}
		if (LNMBPJHDCHD > 0f)
		{
			smoothMask.FillAmount = num;
			CS_0024_003C_003E8__locals12.resultBar.FillAmount = 0f;
			MGFCBMLMFJN = DOTween.To(() => CS_0024_003C_003E8__locals12.hpBar.FillAmount, (float x) =>
			{
				CS_0024_003C_003E8__locals12.hpBar.FillAmount = x;
			}, num, LMPKNNDBFFF);
			return;
		}
		smoothMask.FillAmount = 0f;
		CS_0024_003C_003E8__locals12.resultBar.FillAmount = CS_0024_003C_003E8__locals12.hpBar.FillAmount;
		CS_0024_003C_003E8__locals12.hpBar.FillAmount = num;
		MGFCBMLMFJN = DOTween.To(() => CS_0024_003C_003E8__locals12.resultBar.FillAmount, (float x) =>
		{
			CS_0024_003C_003E8__locals12.resultBar.FillAmount = x;
		}, num, LMPKNNDBFFF);
	}

	public void MFAIJDPCECJ(bool ECACABAAFDJ)
	{
		PIFAPOLJOMB.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private float AEKFKFAPIFL(float PDHMIFOADMN)
	{
		if (PDHMIFOADMN < 0f)
		{
			PDHMIFOADMN = 0f;
		}
		if (PDHMIFOADMN > 1f)
		{
			PDHMIFOADMN = 1f;
		}
		if (float.IsNaN(PDHMIFOADMN))
		{
			PDHMIFOADMN = 1f;
		}
		return PDHMIFOADMN;
	}

	public void FANJFGBMDJN(Camera NKAPEHMHMDB, bool AMFOGCOALCN)
	{
		float num = ((!AMFOGCOALCN) ? 1f : Nameplate.KOBJHPCPKOI(NKAPEHMHMDB));
		CCAHMIICPIF = Vector3.one * num;
	}

	public void FAMLEJHFACP(List<NDFEELKFOCD> DNFCPLPJMAE)
	{
		BDNCHKPGIDH.Clear();
		foreach (MKNLJLNEKIK item in BMJPCOPBEBB)
		{
			bool flag = true;
			foreach (NDFEELKFOCD item2 in DNFCPLPJMAE)
			{
				if (item2.MCECGOJNAPA == item.MCECGOJNAPA)
				{
					flag = !item2.EPJLJEHHCFI;
					break;
				}
			}
			if (flag)
			{
				BDNCHKPGIDH.Add(item.MCECGOJNAPA);
			}
		}
		bool jLDANEKNAAH = false;
		foreach (NDFEELKFOCD item3 in DNFCPLPJMAE)
		{
			if (item3.EPJLJEHHCFI)
			{
				jLDANEKNAAH = true;
				break;
			}
		}
		MCPJDHMDMGN.KJKHOEOBEPE(jLDANEKNAAH);
		foreach (int item4 in BDNCHKPGIDH)
		{
			LLKMDLBHLIO(item4);
		}
		foreach (NDFEELKFOCD item5 in DNFCPLPJMAE)
		{
			if (item5.EPJLJEHHCFI)
			{
				MGENFCLAJHM(item5.MCECGOJNAPA, item5.MPGDGALNHOB);
			}
		}
	}

	public void MGENFCLAJHM(int JDIOPLGDMBD, int NHJNMGIPCDO)
	{
		IAECLCFMGFI dataById = LKPKEOCIFAI.GJNPILPNENE.GetDataById(JDIOPLGDMBD);
		if (dataById == null || !dataById.GJJNKLPFNPA)
		{
			return;
		}
		foreach (MKNLJLNEKIK item in BMJPCOPBEBB)
		{
			if (item.MCECGOJNAPA == JDIOPLGDMBD)
			{
				item.AGHMLDPNDDH(NHJNMGIPCDO);
				return;
			}
		}
		MKNLJLNEKIK mKNLJLNEKIK = new MKNLJLNEKIK(MCPJDHMDMGN.JBJILGPFMHJ());
		mKNLJLNEKIK.PKBKGFGNFBL(dataById, NHJNMGIPCDO);
		mKNLJLNEKIK.AGHHMENBCAK(IDJOLHPECMD: true);
		BMJPCOPBEBB.Add(mKNLJLNEKIK);
	}

	public void AGHMLDPNDDH(int JDIOPLGDMBD, int NHJNMGIPCDO)
	{
		foreach (MKNLJLNEKIK item in BMJPCOPBEBB)
		{
			if (item.MCECGOJNAPA == JDIOPLGDMBD)
			{
				item.AGHMLDPNDDH(NHJNMGIPCDO);
				break;
			}
		}
	}

	public IHCDJKBADEM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void DKCIKNADNGF(float DEFOAMHMDLH, float LMPKNNDBFFF)
	{
		PFBFBEHILFK(ref FFMGFDLNLAI);
		DEFOAMHMDLH = AEKFKFAPIFL(DEFOAMHMDLH);
		if (LMPKNNDBFFF > 0f)
		{
			FFMGFDLNLAI = DOTween.To(() => GDKKIPHKHJI.FillAmount, (float MDLJCPCEJCM) =>
			{
				GDKKIPHKHJI.FillAmount = MDLJCPCEJCM;
			}, DEFOAMHMDLH, LMPKNNDBFFF);
		}
		else
		{
			GDKKIPHKHJI.FillAmount = DEFOAMHMDLH;
		}
	}

	public void JCPLLAOCADI(float ODLGJBEFNKN, float HIDMHKCBMGC, bool EGJMJPGDGIL = false)
	{
		CJCCEJDKPHF CS_0024_003C_003E8__locals6 = new CJCCEJDKPHF();
		PFBFBEHILFK(ref FNOKOCPLPAG);
		float num = AEKFKFAPIFL(ODLGJBEFNKN / HIDMHKCBMGC);
		CS_0024_003C_003E8__locals6.shieldSmooth = DIINFFPNCMK();
		if (!CS_0024_003C_003E8__locals6.shieldSmooth.gameObject.activeSelf)
		{
			CS_0024_003C_003E8__locals6.shieldSmooth.gameObject.SetActive(value: true);
		}
		if (EGJMJPGDGIL)
		{
			CS_0024_003C_003E8__locals6.shieldSmooth.FillAmount = num;
			return;
		}
		FNOKOCPLPAG = DOTween.To(() => CS_0024_003C_003E8__locals6.shieldSmooth.FillAmount, (float x) =>
		{
			CS_0024_003C_003E8__locals6.shieldSmooth.FillAmount = x;
		}, num, 0.5f);
	}
}
