using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KOOBNHKOJHI
{
	private int GBFDGLCHEBG;

	private IJIMICKLFLP DFFGLNJDONJ;

	private Action<int, IJIMICKLFLP> NDPNOAMFDOC;

	private string FLKGCPEBHJL = "Icon_LobbyPhotoPanel_TabCamera";

	private string HBKCMLMDPPC = "Icon_LobbyPhotoPanel_TabEmoji";

	private string PHHCGJHNAPL = "Icon_LobbyPhotoPanel_TabFilter";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton IGBMFEGABMM;

	private Image BKOIDJAIBMC;

	public void MHEEICBDOEE()
	{
	}

	public KOOBNHKOJHI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(IGBMFEGABMM).onClick = JCAGNDEHCPD;
	}

	private void JCAGNDEHCPD(GameObject PJIBLJBPEAO)
	{
		NDPNOAMFDOC?.Invoke(GBFDGLCHEBG, DFFGLNJDONJ);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, IJIMICKLFLP GGFKMNJJDLE, Action<int, IJIMICKLFLP> CBEEAHCABMP)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		DFFGLNJDONJ = GGFKMNJJDLE;
		NDPNOAMFDOC = CBEEAHCABMP;
		string cLPIBAHMDDP = GGFKMNJJDLE switch
		{
			IJIMICKLFLP.Camera => FLKGCPEBHJL, 
			IJIMICKLFLP.Animator => HBKCMLMDPPC, 
			_ => PHHCGJHNAPL, 
		};
		BKOIDJAIBMC.sprite = APCFNMEIDEM.JLLNAJGDEPO(cLPIBAHMDDP);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IGBMFEGABMM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtnItem");
		BKOIDJAIBMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImgIcon");
	}

	public void GHFBIPNAGJM(bool JFFBEPDOIGE)
	{
		IGBMFEGABMM.interactable = JFFBEPDOIGE;
	}
}
