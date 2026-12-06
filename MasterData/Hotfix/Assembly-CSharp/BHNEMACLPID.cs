using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BHNEMACLPID
{
	public uint PFPGHFGGDHO;

	public uint PJIGMEHMGFO;

	private Action<BHNEMACLPID> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Animator BDOHHLOOFPP;

	private Image GCLAMIDCKEG;

	private RectTransform ABDALNLHEPI;

	private RectTransform ODDAPEMABAE;

	private Text ALECGJNLLNK;

	[CompilerGenerated]
	private void OGAPKIAGEHM(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(this);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		ODDAPEMABAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public void PKBKGFGNFBL(uint BFINOCJCHDM, uint KAFMBDPDGOC, Action<BHNEMACLPID> JJKNCOLEFOO)
	{
		PFPGHFGGDHO = BFINOCJCHDM;
		PJIGMEHMGFO = KAFMBDPDGOC;
		BBOLIGLOAOC = JJKNCOLEFOO;
		NPJFJLILBKG dataById = LKPKEOCIFAI.NJPEBEKAJMJ.GetDataById(BFINOCJCHDM);
		if (dataById != null)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.LJLKKMFHMAO(dataById.IDCPLKBJNPM);
			ALECGJNLLNK.text = PJIGMEHMGFO.ToString();
			NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		BHMBNPHKLKN.interactable = !GFDABLKFBKG;
	}

	public BHNEMACLPID(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BHMBNPHKLKN.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke(this);
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}
}
