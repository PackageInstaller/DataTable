using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LHPGKJFHIMH
{
	private Action<int> NHDGCNLCHGJ;

	private int GBFDGLCHEBG;

	private HBALIMANELB OLHJFJOCPCB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton NILJJOGEGOD;

	private void JCAGNDEHCPD(GameObject PJIBLJBPEAO)
	{
		NILJJOGEGOD.interactable = false;
		NHDGCNLCHGJ?.Invoke(GBFDGLCHEBG);
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(uint NFINLJCLAAE, int JFDBEBMJNEE, Action<int> LNKHKJLLBAG)
	{
		NILJJOGEGOD.interactable = true;
		NHDGCNLCHGJ = LNKHKJLLBAG;
		GBFDGLCHEBG = JFDBEBMJNEE;
		OLHJFJOCPCB = LKPKEOCIFAI.CGGLJNDGCJE.GetDataById(NFINLJCLAAE);
		string text = "";
		switch (JFDBEBMJNEE)
		{
		case 0:
			text = JPKBLHJDOAI.MEKONCAOKFG(OLHJFJOCPCB.NCMKKDDCPKP);
			break;
		case 1:
			text = JPKBLHJDOAI.MEKONCAOKFG(OLHJFJOCPCB.HDLEJHKHIFO);
			break;
		case 2:
			text = JPKBLHJDOAI.MEKONCAOKFG(OLHJFJOCPCB.BCLNKCLAIHE);
			break;
		}
		DCLHIBHKHKB.text = text;
	}

	public LHPGKJFHIMH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NILJJOGEGOD).onClick = JCAGNDEHCPD;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		NILJJOGEGOD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
