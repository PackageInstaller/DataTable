using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OBNEHOLLCCC
{
	public uint DILCKKBCIOP;

	public int COACHGFPJNP;

	private EGAEFMHBKFJ EAHFNHBLFMB;

	private Action<OBNEHOLLCCC> FAPMMFAGJFE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Image OLLHFPJANGP;

	private GFButton FFMKONOGMHJ;

	private RectTransform JPHAJKMDFAJ;

	private Text JDHONFBEKIM;

	private SmoothMask MJPLGOEPBPC;

	private SmoothMask ONFONKNFIMI;

	private SmoothMask DIFHBFBKIGH;

	private SmoothMask KODCJAPIKPL;

	private RectTransform PMDODLIHCME;

	private RectTransform OMCDJIODJFH;

	private RectTransform FHPEOJADOGE;

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void BHDBNGBKDLM(GameObject PJIBLJBPEAO)
	{
		FAPMMFAGJFE?.Invoke(this);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		OLLHFPJANGP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Head");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		JPHAJKMDFAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRedPoint");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		MJPLGOEPBPC = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_ImgHPLight");
		ONFONKNFIMI = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_ImgHPResult");
		DIFHBFBKIGH = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_ImgHP");
		KODCJAPIKPL = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_ImgShield");
		PMDODLIHCME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTag");
		OMCDJIODJFH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTagIce");
		FHPEOJADOGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTagFire");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void JBADGNAFCGH()
	{
		FHPEOJADOGE.KJKHOEOBEPE(JLDANEKNAAH: false);
		OMCDJIODJFH.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (EAHFNHBLFMB != null)
		{
			bool jLDANEKNAAH = Singleton<IKLGPGLPCHM>.Instance.NDHKIHFJDAJ(EAHFNHBLFMB.IMMJDDPMPDO, CNCMMPAFKON.Fire);
			FHPEOJADOGE.KJKHOEOBEPE(jLDANEKNAAH);
			bool jLDANEKNAAH2 = Singleton<IKLGPGLPCHM>.Instance.NDHKIHFJDAJ(EAHFNHBLFMB.IMMJDDPMPDO, CNCMMPAFKON.Ice);
			OMCDJIODJFH.KJKHOEOBEPE(jLDANEKNAAH2);
		}
	}

	public void PKBKGFGNFBL(uint IKINDMLGBGA, int JFDBEBMJNEE, Action<OBNEHOLLCCC> JJKNCOLEFOO = null)
	{
		DILCKKBCIOP = IKINDMLGBGA;
		COACHGFPJNP = JFDBEBMJNEE;
		FAPMMFAGJFE = JJKNCOLEFOO;
		OLLHFPJANGP.sprite = DLPLGNHPJKE.EKNGEJOEJBB(IKINDMLGBGA);
		EAHFNHBLFMB = Singleton<CCIBFPNNJGO>.Instance.PKBHFINDGGO(IKINDMLGBGA);
		KNLOEPNJDIK.SetBool("Died", value: false);
		JDHONFBEKIM.KJKHOEOBEPE(JLDANEKNAAH: false);
		EOOPGPMHCMD();
		KHIFFNKKGFN();
		JBADGNAFCGH();
	}

	public void KHIFFNKKGFN()
	{
		float num = 1f;
		float num2 = 0f;
		if (EAHFNHBLFMB != null)
		{
			num = EAHFNHBLFMB.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Shield_Max);
			num2 = EAHFNHBLFMB.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Shield);
		}
		num = ((num > 0f) ? num : 1f);
		KODCJAPIKPL.FillAmount = num2 / num;
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	public void EOOPGPMHCMD()
	{
		float num = 1f;
		float num2 = 0f;
		if (EAHFNHBLFMB != null)
		{
			num = EAHFNHBLFMB.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Hpmax);
			num2 = EAHFNHBLFMB.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Hp);
		}
		DIFHBFBKIGH.FillAmount = num2 / num;
		if (num2 == 0f)
		{
			KNLOEPNJDIK.SetBool("Died", value: true);
			EAHFNHBLFMB = null;
		}
	}

	public OBNEHOLLCCC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			FAPMMFAGJFE?.Invoke(this);
		});
	}
}
