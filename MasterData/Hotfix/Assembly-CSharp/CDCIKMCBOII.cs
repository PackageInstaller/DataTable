using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CDCIKMCBOII
{
	private OLPOAGEFGMA ECBKMNGOOKA;

	private Action<int> MICFLECLMIN;

	private int GBFDGLCHEBG;

	private Animator IOLNINABNNA;

	private string DDNKGKCDDHG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private Image GCLAMIDCKEG;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public void FKJOMAEDDFN(Action<int> LMCKCJKIKMD)
	{
		MICFLECLMIN = LMCKCJKIKMD;
	}

	public CDCIKMCBOII(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IOLNINABNNA = FFMKONOGMHJ.GetComponent<Animator>();
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = HEIFJLBEKKH;
	}

	public void FEPPONBJNMB(bool AMPAPIMMJND)
	{
		FFMKONOGMHJ.interactable = !AMPAPIMMJND;
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, OLPOAGEFGMA EPCAPMFKLCA, string PNGCMDKCJHK)
	{
		ECBKMNGOOKA = EPCAPMFKLCA;
		GBFDGLCHEBG = JFDBEBMJNEE;
		GCLAMIDCKEG.sprite = Singleton<JIHMNDGPNMF>.Instance.NOOLGABMGDJ(PNGCMDKCJHK);
		MKHOMKGKKHK();
	}

	private void HEIFJLBEKKH(GameObject PJIBLJBPEAO)
	{
		MICFLECLMIN?.Invoke(GBFDGLCHEBG);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MKHOMKGKKHK()
	{
		HCCCMKBBEIF.gameObject.JMHGAPHAOEO(Singleton<EAEEOLAIHFF>.Instance.IKBDBMMDGGO(ECBKMNGOOKA));
	}
}
