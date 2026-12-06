using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KEHOBHMOAII
{
	private Action<KEHOBHMOAII> ACAFANAFPJM;

	public int LNPALEMIPEB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text AEAEMNGPIFA;

	private GFButton FFMKONOGMHJ;

	public void ABDJHMBFMBN(bool NGADOECMJMP)
	{
		FFMKONOGMHJ.interactable = NGADOECMJMP;
	}

	public void PKBKGFGNFBL(int KCNEMJOFANK, Action<KEHOBHMOAII> ACAFANAFPJM)
	{
		string text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800614), KCNEMJOFANK / 60);
		AEAEMNGPIFA.text = text;
		this.ACAFANAFPJM = ACAFANAFPJM;
		LNPALEMIPEB = KCNEMJOFANK;
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
	}

	private void MHACCJMAHDA(GameObject PJIBLJBPEAO)
	{
		ACAFANAFPJM(this);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public KEHOBHMOAII(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = MHACCJMAHDA;
	}
}
