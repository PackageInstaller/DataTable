using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JBCKAEAGDLB
{
	private uint FGPLKPDODEB;

	private int GBFDGLCHEBG;

	private Action<int> MICFLECLMIN;

	private Animator IOLNINABNNA;

	private string DDNKGKCDDHG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private RectTransform HDNOCBKKKCH;

	public void MHEEICBDOEE()
	{
	}

	private void HEIFJLBEKKH(GameObject PJIBLJBPEAO)
	{
		MICFLECLMIN?.Invoke(GBFDGLCHEBG);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint DONIJOKCEHD)
	{
		FGPLKPDODEB = DONIJOKCEHD;
		GBFDGLCHEBG = JFDBEBMJNEE;
		DFIKKACHIPG dataById = LKPKEOCIFAI.PBOJFIFCADN.GetDataById(FGPLKPDODEB);
		DCLHIBHKHKB.text = dataById.MJCCJIAMGLI.EFBNCCHMFCE;
		MKHOMKGKKHK();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public void FKJOMAEDDFN(Action<int> LMCKCJKIKMD)
	{
		MICFLECLMIN = LMCKCJKIKMD;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MKHOMKGKKHK()
	{
		HDNOCBKKKCH.gameObject.JMHGAPHAOEO(Singleton<EAEEOLAIHFF>.Instance.LOJPELFAGPD(FGPLKPDODEB));
		HDNOCBKKKCH.GetChild(0).gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
	}

	public void FEPPONBJNMB(int JFDBEBMJNEE)
	{
		FFMKONOGMHJ.interactable = JFDBEBMJNEE != GBFDGLCHEBG;
	}

	public JBCKAEAGDLB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IOLNINABNNA = FFMKONOGMHJ.GetComponent<Animator>();
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = HEIFJLBEKKH;
	}
}
