using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EINOGKFBIFH
{
	private static int[] BMNDAIPEMIP = new int[2] { 320106, 320107 };

	private static string[] POCDOGDOJGI = new string[2] { "Icon_ShootRank_1", "Icon_ShootRank_2" };

	private int GBFDGLCHEBG;

	private Action<int> CLBLKEGJNCF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Animator OJKFPJOMLLA;

	private Text DCLHIBHKHKB;

	private Image GCLAMIDCKEG;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, Action<int> EKKHGACDHMG)
	{
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(BMNDAIPEMIP[JFDBEBMJNEE]);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.HAGGKOBKFEO(POCDOGDOJGI[JFDBEBMJNEE]);
		CLBLKEGJNCF = EKKHGACDHMG;
		GBFDGLCHEBG = JFDBEBMJNEE;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		OJKFPJOMLLA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnima_Root");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public void MHEEICBDOEE()
	{
	}

	public void GHFBIPNAGJM(bool JCPDNLEBFEI)
	{
		FFMKONOGMHJ.interactable = JCPDNLEBFEI;
	}

	public EINOGKFBIFH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = EMEDFKPNLHK;
	}

	private void EMEDFKPNLHK(GameObject PJIBLJBPEAO)
	{
		CLBLKEGJNCF?.Invoke(GBFDGLCHEBG);
	}
}
