using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HPPAMIHLNBH
{
	private Action<int> DALNIJFAHFB;

	public EOICOPLMKAL HFFBNOLPGEK;

	public OOEDOMCFFAM OKOHJMONMDH;

	public uint JACONMNICNN;

	public int JFDBEBMJNEE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BFHCDDBABKH;

	private GFButton EKPPDHJPPMA;

	private Image OOPODPOGHOC;

	private Image GAMHADPCEPN;

	private RectTransform NGAHDLCHJLE;

	private RectTransform IIOJHCBMEDD;

	private Animator EOBHELMIIEL;

	private RectTransform HCCCMKBBEIF;

	private RectTransform GDBADMBODGN;

	private RectTransform AMHIJDNANLG;

	private Button OEEINHEOHNM;

	private RectTransform EFBGLJOAAEH;

	private RectTransform MIKLBKKBLML;

	public void GHFBIPNAGJM(bool NGADOECMJMP)
	{
		EKPPDHJPPMA.interactable = NGADOECMJMP;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BFHCDDBABKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkinName");
		EKPPDHJPPMA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrSkinChangeItem");
		OOPODPOGHOC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_QualityLine");
		GAMHADPCEPN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Skin");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		IIOJHCBMEDD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Equipped");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		GDBADMBODGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_All");
		AMHIJDNANLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Several");
		OEEINHEOHNM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RedPoint");
		EFBGLJOAAEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Part");
		MIKLBKKBLML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Owned");
	}

	public void JPPFKIJODAG(Action<int> JJKNCOLEFOO)
	{
		DALNIJFAHFB = JJKNCOLEFOO;
	}

	public void MOBDANGHGDO(bool APPLHOJANFH)
	{
		MIKLBKKBLML.KJKHOEOBEPE(APPLHOJANFH);
	}

	private void PHKMMPGAKNC(GameObject PJIBLJBPEAO)
	{
		DALNIJFAHFB?.Invoke(JFDBEBMJNEE);
	}

	public void JFMPBAPKJHD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(EKPPDHJPPMA).onClick = PHKMMPGAKNC;
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		EOBHELMIIEL.SetBool("Selected", GFDABLKFBKG);
	}

	public HPPAMIHLNBH()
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

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public HPPAMIHLNBH(Transform IIHMKDNGOAA)
	{
		JFMPBAPKJHD(IIHMKDNGOAA);
	}

	public void PHLDJPJEFPJ()
	{
		BFHCDDBABKH.text = OKOHJMONMDH.LOFOELMBDBM.EFBNCCHMFCE;
		OOPODPOGHOC.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)OKOHJMONMDH.KKGGKKJLEFG);
		GAMHADPCEPN.sprite = APCFNMEIDEM.NHJEDHPGNFD("Img_ChrSkinPic_" + OKOHJMONMDH.CLPIBAHMDDP);
		EOBHELMIIEL.SetInteger("Lock", 2);
		AMHIJDNANLG.KJKHOEOBEPE(OKOHJMONMDH.FLDHOOJKOOH == 1);
		GDBADMBODGN.KJKHOEOBEPE(OKOHJMONMDH.FLDHOOJKOOH == 2);
		EFBGLJOAAEH.KJKHOEOBEPE(Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(OKOHJMONMDH));
	}

	public void PKBKGFGNFBL(EOICOPLMKAL HFFBNOLPGEK, OOEDOMCFFAM OKOHJMONMDH, int JFDBEBMJNEE)
	{
		this.HFFBNOLPGEK = HFFBNOLPGEK;
		JACONMNICNN = OKOHJMONMDH.IHCHOJFOAAJ;
		this.OKOHJMONMDH = OKOHJMONMDH;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
	}

	public void OOPCFGMDKDF(uint OENIOBPPKEC)
	{
		PHLDJPJEFPJ();
		if (IGEOKNILOCF())
		{
			Singleton<CPEBOKAGMIK>.Instance.ILHGFCJCBCP(OKOHJMONMDH.IHCHOJFOAAJ);
			EOBHELMIIEL.SetInteger("Lock", 2);
		}
		else
		{
			EOBHELMIIEL.SetInteger("Lock", 0);
		}
		bool jLDANEKNAAH = JACONMNICNN == OENIOBPPKEC;
		IIOJHCBMEDD.KJKHOEOBEPE(jLDANEKNAAH);
		HCCCMKBBEIF.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void FICGINDDOIO()
	{
		EOBHELMIIEL.SetInteger("Lock", 1);
	}

	public void OOBMAFNFHCM()
	{
		PHLDJPJEFPJ();
		if (IGEOKNILOCF())
		{
			Singleton<CPEBOKAGMIK>.Instance.ILHGFCJCBCP(OKOHJMONMDH.IHCHOJFOAAJ);
			EOBHELMIIEL.SetInteger("Lock", 2);
		}
		else
		{
			EOBHELMIIEL.SetInteger("Lock", 0);
		}
		bool jLDANEKNAAH = JACONMNICNN == HFFBNOLPGEK.GFMMNANMONN;
		IIOJHCBMEDD.KJKHOEOBEPE(jLDANEKNAAH);
		bool flag = Singleton<CPEBOKAGMIK>.Instance.PDOLFJDIJLL((uint)HFFBNOLPGEK.IHCHOJFOAAJ, OKOHJMONMDH.IHCHOJFOAAJ);
		flag = (PJOKPBJCEIJ.KHILNDFEODD == PJOKPBJCEIJ.IBHEFAGGOHF.UIChrOverview) & flag;
		HCCCMKBBEIF.KJKHOEOBEPE(flag);
	}

	public void MHEEICBDOEE()
	{
	}

	public bool IGEOKNILOCF()
	{
		return Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(JACONMNICNN);
	}
}
