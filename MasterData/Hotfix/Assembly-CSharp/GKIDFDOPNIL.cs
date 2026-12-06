using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GKIDFDOPNIL
{
	[CompilerGenerated]
	private ADFEIBNANCI LELKDKHLAIB__BackingField;

	[CompilerGenerated]
	private int KIDODLABFEO__BackingField;

	private Action<GKIDFDOPNIL> EDAGLHHLHEI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private RectTransform NDKDJMEBOGA;

	private RectTransform BIADDINIJDP;

	private Image JLAOPHIJGLJ;

	private Image GOOPBGDABOI;

	private Animator KNLOEPNJDIK;

	private RectTransform DDKJEHBNIIB;

	public ADFEIBNANCI HLBEMDFFEFE
	{
		[CompilerGenerated]
		get
		{
			return LELKDKHLAIB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LELKDKHLAIB__BackingField = value;
		}
	}

	public int JGHOMMNALCB
	{
		[CompilerGenerated]
		get
		{
			return KIDODLABFEO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KIDODLABFEO__BackingField = value;
		}
	}

	public GKIDFDOPNIL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = CJCNLDHHCFA;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void DGGCDGAMLGK(string FHDPDMJOAGI, int CCFNJIAIHMB)
	{
		switch (Singleton<ELCLECKEIGP>.Instance.PPDCAOMGABG(HLBEMDFFEFE.NFNNCOGKONI))
		{
		case 0:
			NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: false);
			HCCCMKBBEIF.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case 1:
			NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: true);
			HCCCMKBBEIF.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case 2:
			NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: false);
			HCCCMKBBEIF.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			break;
		}
	}

	public void PKBKGFGNFBL(ADFEIBNANCI DMLAAAJAFLL, int JFDBEBMJNEE, Action<GKIDFDOPNIL> JJKNCOLEFOO = null)
	{
		HLBEMDFFEFE = DMLAAAJAFLL;
		JGHOMMNALCB = JFDBEBMJNEE;
		EDAGLHHLHEI = JJKNCOLEFOO;
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(DMLAAAJAFLL.NFNNCOGKONI);
		PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById.AHIMLLJCLLP);
		DCLHIBHKHKB.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
		GOOPBGDABOI.sprite = APCFNMEIDEM.MGGJNHNKJGO(dataById.AHIMLLJCLLP, "Img_LobbySkinWeddingDress_Name");
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.MGGJNHNKJGO(dataById.AHIMLLJCLLP, "Img_LobbySkinWeddingDress_Avatar");
		bool flag = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(dataById.AHIMLLJCLLP) != null;
		bool flag2 = Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(DMLAAAJAFLL.NFNNCOGKONI);
		KNLOEPNJDIK.SetBool("Lock", !flag || !flag2);
		UIRedPointWatcher.FNHOIPPPNIL(DDKJEHBNIIB, Singleton<ELCLECKEIGP>.Instance.HNEEFCIPKKO(DMLAAAJAFLL.NFNNCOGKONI), DGGCDGAMLGK);
	}

	public void NKKEJDKGIKJ(bool BBIDFCCAKMM)
	{
		FFMKONOGMHJ.interactable = !BBIDFCCAKMM;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		GOOPBGDABOI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Name");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
	}

	private void CJCNLDHHCFA(GameObject PJIBLJBPEAO)
	{
		EDAGLHHLHEI?.Invoke(this);
	}
}
