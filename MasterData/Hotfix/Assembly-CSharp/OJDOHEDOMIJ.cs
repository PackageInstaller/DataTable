using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OJDOHEDOMIJ
{
	public PICCAADLCED FOBCKJFECND;

	private Action<OJDOHEDOMIJ> BBOLIGLOAOC;

	public int JFDBEBMJNEE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Image OLLHFPJANGP;

	private GFButton FFMKONOGMHJ;

	private RectTransform JPHAJKMDFAJ;

	public void PKBKGFGNFBL(int JFDBEBMJNEE, Action<OJDOHEDOMIJ> JJKNCOLEFOO)
	{
		List<uint> list = Singleton<IKLGPGLPCHM>.Instance.ABEHPMLHEGP(LBOHAHPMCJI: false);
		if (JFDBEBMJNEE < list.Count)
		{
			PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(list.get_Item(JFDBEBMJNEE));
			PKBKGFGNFBL(dataById, JJKNCOLEFOO);
		}
		else
		{
			PKBKGFGNFBL(null, null);
		}
		MKHOMKGKKHK(KNFEIEGADEF: false);
	}

	public void MKHOMKGKKHK(bool KNFEIEGADEF)
	{
		JPHAJKMDFAJ.KJKHOEOBEPE(KNFEIEGADEF);
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, PICCAADLCED DMLAAAJAFLL, Action<OJDOHEDOMIJ> JJKNCOLEFOO)
	{
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		PKBKGFGNFBL(DMLAAAJAFLL, JJKNCOLEFOO);
	}

	public void ODFPNIBMLGC(bool JCKLKPMBLED)
	{
		KNLOEPNJDIK.SetBool("Empty", JCKLKPMBLED);
	}

	[CompilerGenerated]
	private void OGAPKIAGEHM(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(this);
	}

	public OJDOHEDOMIJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke(this);
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		OLLHFPJANGP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Head");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		JPHAJKMDFAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRedPoint");
	}

	public void PKBKGFGNFBL(PICCAADLCED DMLAAAJAFLL, Action<OJDOHEDOMIJ> JJKNCOLEFOO)
	{
		FOBCKJFECND = DMLAAAJAFLL;
		BBOLIGLOAOC = JJKNCOLEFOO;
		FFMKONOGMHJ.enabled = JJKNCOLEFOO != null;
		if (FOBCKJFECND != null)
		{
			OLLHFPJANGP.sprite = DLPLGNHPJKE.EKNGEJOEJBB(FOBCKJFECND.IHCHOJFOAAJ);
			bool kNFEIEGADEF = Singleton<IKLGPGLPCHM>.Instance.KIPMKILPKIB(FOBCKJFECND.IHCHOJFOAAJ);
			MKHOMKGKKHK(kNFEIEGADEF);
			ODFPNIBMLGC(JCKLKPMBLED: false);
		}
		else
		{
			ODFPNIBMLGC(JCKLKPMBLED: true);
		}
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MLHFPCCOMFM(bool OLNJLCGMCGL)
	{
		KNLOEPNJDIK.SetBool("Lock", OLNJLCGMCGL);
	}
}
