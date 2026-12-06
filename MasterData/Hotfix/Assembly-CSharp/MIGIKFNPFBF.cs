using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MIGIKFNPFBF
{
	public int EOPPKHCIGKG;

	private Action<MIGIKFNPFBF> FGDDOKDCDFO;

	private bool CDDJKLOJGNF;

	private string NGANIDFPBBB = "";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform FOAMHCANCNA;

	private RectTransform HDNOCBKKKCH;

	private GFButton BHMBNPHKLKN;

	private Animator BDOHHLOOFPP;

	private RectTransform HOICHDLPCFL;

	private RectTransform KLICIKEAKDI;

	private Text PDBODOOLDOD;

	[CompilerGenerated]
	private void BHDBNGBKDLM(GameObject PJIBLJBPEAO)
	{
		if (CDDJKLOJGNF)
		{
			PDOCNHDPILG.DLPJCGHFIBL(NGANIDFPBBB);
		}
		else
		{
			FGDDOKDCDFO?.Invoke(this);
		}
	}

	public void OMNCNFGADNN(int JFDBEBMJNEE, Action<MIGIKFNPFBF> JJKNCOLEFOO)
	{
		EOPPKHCIGKG = JFDBEBMJNEE;
		FGDDOKDCDFO = JJKNCOLEFOO;
		HOICHDLPCFL.KJKHOEOBEPE(JFDBEBMJNEE == 0);
		KLICIKEAKDI.KJKHOEOBEPE(JFDBEBMJNEE == 1);
		PDBODOOLDOD.text = ((JFDBEBMJNEE == 0) ? HOMJKCMHFCE.OEFJKLGKDEC(802530) : HOMJKCMHFCE.OEFJKLGKDEC(802531));
		NKKEJDKGIKJ(GFDABLKFBKG: false);
		OOBMAFNFHCM();
	}

	public MIGIKFNPFBF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BHMBNPHKLKN.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (CDDJKLOJGNF)
			{
				PDOCNHDPILG.DLPJCGHFIBL(NGANIDFPBBB);
			}
			else
			{
				FGDDOKDCDFO?.Invoke(this);
			}
		});
	}

	public void GJAAJCJAKJJ(bool OLNJLCGMCGL)
	{
		BDOHHLOOFPP.SetBool("Bool", OLNJLCGMCGL);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FOAMHCANCNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLock");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		HOICHDLPCFL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpL");
		KLICIKEAKDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpR");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		BHMBNPHKLKN.interactable = !GFDABLKFBKG;
	}

	public void MKHOMKGKKHK(bool KNFEIEGADEF)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(KNFEIEGADEF);
	}

	public void OOBMAFNFHCM()
	{
		CDDJKLOJGNF = EOPPKHCIGKG == 1 && !Singleton<ELCLECKEIGP>.Instance.BMJKHBCLGMM(out NGANIDFPBBB);
		GJAAJCJAKJJ(CDDJKLOJGNF);
		bool kNFEIEGADEF = EOPPKHCIGKG == 1 && Singleton<ELCLECKEIGP>.Instance.BJIIDNFLEBL();
		MKHOMKGKKHK(kNFEIEGADEF);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}
}
