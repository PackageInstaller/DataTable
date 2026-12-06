using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MMMPMLFEJHD
{
	public int COACHGFPJNP;

	private Action<int> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton IBLKJPFNKJE;

	private RectTransform KCLJHJBGHGG;

	private Text DCLHIBHKHKB;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public MMMPMLFEJHD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IBLKJPFNKJE.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke(COACHGFPJNP);
		});
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, int PLNDEKDFFBJ, Action<int> JJKNCOLEFOO)
	{
		COACHGFPJNP = JFDBEBMJNEE;
		BBOLIGLOAOC = JJKNCOLEFOO;
		NKKEJDKGIKJ(PLNDEKDFFBJ == JFDBEBMJNEE);
		DCLHIBHKHKB.text = Singleton<ELCLECKEIGP>.Instance.DLGGKDPMJHB(JFDBEBMJNEE + 1);
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		IBLKJPFNKJE.interactable = !GFDABLKFBKG;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IBLKJPFNKJE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Select");
		KCLJHJBGHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSel");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(COACHGFPJNP);
	}

	public void DKDGOPKOOGE()
	{
		DCLHIBHKHKB.text = Singleton<ELCLECKEIGP>.Instance.DLGGKDPMJHB(COACHGFPJNP + 1);
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}
}
