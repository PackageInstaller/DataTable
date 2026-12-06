using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BCIJOHPEONF
{
	private CAHNNGEOBAG GNFCOGGNDKE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JDHONFBEKIM;

	private GFButton IGBDLFFGPNI;

	private Animator HPKBHDMHIOH;

	private RectTransform NGGNHKNAJKH;

	private RectTransform EDKBGHAIHEI;

	private Image AOHFKJDKDJE;

	private Image AGEOELNGDJD;

	private Image DCJBBABPKAH;

	private Image BEGBDIMIIJN;

	private Image GCLAMIDCKEG;

	public Vector3 PCFOHMAPJFP => AGEOELNGDJD.transform.position;

	public Vector3 DFHOECNOAHP => BEGBDIMIIJN.transform.localPosition;

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void GIEBBADCDLF()
	{
		DCJBBABPKAH.KJKHOEOBEPE(JLDANEKNAAH: false);
		BEGBDIMIIJN.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void AGBIEHDPONB(CAHNNGEOBAG DOIHOGIHGIF)
	{
		GNFCOGGNDKE = DOIHOGIHGIF;
		DCJBBABPKAH.KJKHOEOBEPE(JLDANEKNAAH: true);
		BEGBDIMIIJN.KJKHOEOBEPE(JLDANEKNAAH: true);
		CMLHOIOJBHA dataById = LKPKEOCIFAI.FMIHJIFBKFO.GetDataById(GNFCOGGNDKE.FGFDEEDIBAO);
		BLNPHPCMAHO dataById2 = LKPKEOCIFAI.AKLGEGAPJDA.GetDataById(dataById.BHOIKAIOJIH);
		JDHONFBEKIM.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
		PICOKICCCCL pICOKICCCCL = Singleton<IKLGPGLPCHM>.Instance.AJBJCJKOPFE(GNFCOGGNDKE);
		if (pICOKICCCCL == PICOKICCCCL.Completed)
		{
			HPKBHDMHIOH.SetInteger("Color", 4);
		}
		else if (dataById.BHOIKAIOJIH == 1)
		{
			HPKBHDMHIOH.SetInteger("Color", 0);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.HKAOKHNKAIE("Icon_ChessPreWar_Normal");
		}
		else if (dataById.BHOIKAIOJIH == 2)
		{
			HPKBHDMHIOH.SetInteger("Color", 2);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.HKAOKHNKAIE("Icon_ChessPreWar_Elite");
		}
		else if (dataById.BHOIKAIOJIH == 3)
		{
			HPKBHDMHIOH.SetInteger("Color", 1);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.HKAOKHNKAIE("Icon_ChessPreWar_Hard");
		}
		else if (dataById.BHOIKAIOJIH == 4 || dataById.BHOIKAIOJIH == 5)
		{
			HPKBHDMHIOH.SetInteger("Color", 3);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.HKAOKHNKAIE("Icon_ChessPreWar_Special");
		}
		IGBDLFFGPNI.interactable = pICOKICCCCL != PICOKICCCCL.Doing;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		IGBDLFFGPNI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChessPreWarListItem");
		HPKBHDMHIOH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ChessPreWarListItem");
		NGGNHKNAJKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpComplete");
		EDKBGHAIHEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDeco");
		AOHFKJDKDJE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgDecoL1");
		AGEOELNGDJD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgDecoL2");
		DCJBBABPKAH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgDecoR1");
		BEGBDIMIIJN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgDecoR2");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public BCIJOHPEONF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
