using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MEBJMLLKEPI
{
	private Action<MEBJMLLKEPI> CNBAENCBNII;

	public OJOMBBPEAGF MAENPDHKJKM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private GFButton FFMKONOGMHJ;

	private Image FDDLDACIDGD;

	private Image JJEBPNGHHIG;

	private RectTransform NGAHDLCHJLE;

	private RectTransform NABPEJGNHFA;

	private RectTransform NDKDJMEBOGA;

	public uint EJOEJOKBFHH => MAENPDHKJKM.FDKMFJFIDEI;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(OJOMBBPEAGF IAFDJEGAPCB, Action<MEBJMLLKEPI> CNBAENCBNII)
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		JJEBPNGHHIG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_bg");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		NABPEJGNHFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unlock");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
	}

	public void CIDLCCCDLBH()
	{
	}

	private void FILPLEFGBCM(GameObject PJIBLJBPEAO)
	{
		CNBAENCBNII(this);
	}

	public void MHEEICBDOEE()
	{
		MAENPDHKJKM = null;
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public MEBJMLLKEPI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = FILPLEFGBCM;
	}

	public void ABDJHMBFMBN(bool NGADOECMJMP)
	{
		FFMKONOGMHJ.interactable = NGADOECMJMP;
	}
}
