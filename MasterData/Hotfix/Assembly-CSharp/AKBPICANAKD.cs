using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AKBPICANAKD
{
	private Action<AKBPICANAKD> CNBAENCBNII;

	private OJOMBBPEAGF MAENPDHKJKM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private RectTransform NABPEJGNHFA;

	private RectTransform NDKDJMEBOGA;

	private RectTransform HDNOCBKKKCH;

	private Image KEMHPEKKPOF;

	public uint EJOEJOKBFHH
	{
		get
		{
			if (MAENPDHKJKM != null)
			{
				return MAENPDHKJKM.FDKMFJFIDEI;
			}
			Debug.LogError("UIBtn_LobbyASMRSceneItemV2 SceneData is null!");
			return 0u;
		}
	}

	public void MHEEICBDOEE()
	{
		MAENPDHKJKM = null;
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void ABDJHMBFMBN(bool NGADOECMJMP)
	{
		FFMKONOGMHJ.interactable = NGADOECMJMP;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public AKBPICANAKD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = FILPLEFGBCM;
	}

	public void PKBKGFGNFBL(OJOMBBPEAGF IAFDJEGAPCB, Action<AKBPICANAKD> CNBAENCBNII)
	{
		MAENPDHKJKM = IAFDJEGAPCB;
		DCLHIBHKHKB.text = MAENPDHKJKM.IIJBODGJBOG.EFBNCCHMFCE;
		KEMHPEKKPOF.sprite = APCFNMEIDEM.HFBKNACNAAJ(MAENPDHKJKM.PHEBPOJAIEO);
		CIDLCCCDLBH();
		this.CNBAENCBNII = CNBAENCBNII;
	}

	public void CIDLCCCDLBH()
	{
		switch (Singleton<COGHNFFEMCF>.Instance.MGCGKAOKEEI(MAENPDHKJKM.FDKMFJFIDEI))
		{
		case 0:
			NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: false);
			HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case 1:
			NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: false);
			HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: true);
			break;
		case 2:
			NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: true);
			HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		}
	}

	private void FILPLEFGBCM(GameObject PJIBLJBPEAO)
	{
		CNBAENCBNII(this);
	}

	public RectTransform IIJHHHOBLFM()
	{
		return NDKDJMEBOGA;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		NABPEJGNHFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unlock");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		KEMHPEKKPOF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Scene");
	}
}
