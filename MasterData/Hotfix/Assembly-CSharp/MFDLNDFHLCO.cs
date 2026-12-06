using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MFDLNDFHLCO
{
	private readonly int FNNAPAKPBMJ = Animator.StringToHash("Sel");

	private uint ACJCNAEDBAE;

	private Action LCFOKDFLPPJ;

	private Action DCOAMOPHAIN;

	private bool DOLLCPJIPHF;

	private bool OEDLBAHOGDB;

	private bool GPCALNCEBJE;

	private bool LCJPPEEHFKH;

	private bool AMJDHNICCAB;

	private bool HGFFCMGGLAL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text CCCKGMCOKIN;

	private GFButton IILIPJDEAKI;

	private RectTransform HCCCMKBBEIF;

	private RectTransform BPHOHGJFFDP;

	private RectTransform DLKGNKNFGEA;

	private RectTransform HDNOCBKKKCH;

	private Animator NAEJAFJBCOG;

	private Animator NJBMJKBGKMF;

	private RectTransform JLGDKALFCCE;

	private GFButton FCMNOBCFLKI;

	[CompilerGenerated]
	private void PNCLABFAKHA(GameObject BPHHALPPCME)
	{
		DCOAMOPHAIN?.Invoke();
	}

	public void NLDGPMDFCOF(bool NNJKAFHMILJ)
	{
		GPCALNCEBJE = NNJKAFHMILJ;
		NNHECKOKOOD();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		CCCKGMCOKIN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDeco");
		IILIPJDEAKI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LobbyProjectImportTabItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		BPHOHGJFFDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hint");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		NAEJAFJBCOG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Viewing");
		NJBMJKBGKMF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Selection");
		JLGDKALFCCE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Check");
		FCMNOBCFLKI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Check");
	}

	public void PBKIGMIJOPD(Action JJKNCOLEFOO)
	{
		DCOAMOPHAIN = JJKNCOLEFOO;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK?.KJKHOEOBEPE(IDJOLHPECMD);
		OCNBCIADBHH();
		EKHCHGMNPAJ();
	}

	public void DILHFGKLEHM(bool MDGMOALONOI)
	{
		DOLLCPJIPHF = MDGMOALONOI;
		DLKGNKNFGEA.KJKHOEOBEPE(DOLLCPJIPHF);
		GAHPEBEDKDK(!DOLLCPJIPHF);
		NNHECKOKOOD();
	}

	private void LOBMAFIIBKA()
	{
		JLGDKALFCCE.KJKHOEOBEPE(!AMJDHNICCAB && LCJPPEEHFKH);
		OCNBCIADBHH();
	}

	public void GAHPEBEDKDK(bool JMIBAFKJDJF)
	{
		LCJPPEEHFKH = JMIBAFKJDJF;
		LOBMAFIIBKA();
	}

	public void OGKACIPKJBP(bool NBOGKDGFKEC)
	{
		HGFFCMGGLAL = NBOGKDGFKEC;
		EKHCHGMNPAJ();
	}

	private void EKHCHGMNPAJ()
	{
		NAEJAFJBCOG.SetBool(FNNAPAKPBMJ, HGFFCMGGLAL);
	}

	[CompilerGenerated]
	private void CHEHOIPIOAB(GameObject BPHHALPPCME)
	{
		LCFOKDFLPPJ?.Invoke();
	}

	public void BIAOPJMJOEO(Action JJKNCOLEFOO)
	{
		LCFOKDFLPPJ = JJKNCOLEFOO;
	}

	public void NNHECKOKOOD()
	{
		BPHOHGJFFDP.KJKHOEOBEPE(!DOLLCPJIPHF && GPCALNCEBJE);
	}

	public void LNMCDCBPAPN(bool NAGDKBDNPBO)
	{
		AMJDHNICCAB = NAGDKBDNPBO;
		LOBMAFIIBKA();
	}

	public void KHNPOFOKBBF(bool LOILLEENKPO)
	{
		IILIPJDEAKI.interactable = LOILLEENKPO;
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PKBKGFGNFBL(uint FGGOFDJBDKM, string LOFOELMBDBM)
	{
		ACJCNAEDBAE = FGGOFDJBDKM;
		DCLHIBHKHKB.text = LOFOELMBDBM;
	}

	public uint GHNELLAAEHG()
	{
		return ACJCNAEDBAE;
	}

	private void OCNBCIADBHH()
	{
		NJBMJKBGKMF.SetBool(FNNAPAKPBMJ, OEDLBAHOGDB);
	}

	public void LIGEKHLIBHL(bool JGOFOKFGDKI)
	{
		OEDLBAHOGDB = JGOFOKFGDKI;
		OCNBCIADBHH();
	}

	public MFDLNDFHLCO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(IILIPJDEAKI).onClick = (GameObject BPHHALPPCME) =>
		{
			LCFOKDFLPPJ?.Invoke();
		};
		ButtonEventTriggerListener.GMBACJEEACH(FCMNOBCFLKI).onClick = (GameObject BPHHALPPCME) =>
		{
			DCOAMOPHAIN?.Invoke();
		};
		GAHPEBEDKDK(JMIBAFKJDJF: true);
		LIGEKHLIBHL(JGOFOKFGDKI: false);
		NLDGPMDFCOF(NNJKAFHMILJ: false);
		DILHFGKLEHM(MDGMOALONOI: false);
		KHNPOFOKBBF(LOILLEENKPO: true);
	}

	public bool LNHBGBEAHIP()
	{
		return OEDLBAHOGDB;
	}
}
