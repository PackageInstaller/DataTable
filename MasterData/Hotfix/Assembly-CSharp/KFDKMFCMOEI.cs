using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KFDKMFCMOEI
{
	private Action JJKNCOLEFOO;

	private uint HGICMPDBAPM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HBIKALEDCHO;

	private RectTransform HCCCMKBBEIF;

	private Animator PJIGLJLDBIJ;

	private Image GEJDEBKKECA;

	private Text DCLHIBHKHKB;

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(uint GFMNDBAJOLC, Action JJKNCOLEFOO)
	{
		HGICMPDBAPM = GFMNDBAJOLC;
		this.JJKNCOLEFOO = JJKNCOLEFOO;
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC((int)GFMNDBAJOLC);
	}

	public void NKKEJDKGIKJ(bool AEGBDPPNNHC)
	{
		HBIKALEDCHO.interactable = !AEGBDPPNNHC;
	}

	public void HIBKCJLJIOC(bool IDJOLHPECMD)
	{
		GEJDEBKKECA.KJKHOEOBEPE(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject PJIBLJBPEAO)
	{
		JJKNCOLEFOO?.Invoke();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HBIKALEDCHO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TabItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		PJIGLJLDBIJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Item");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}

	public KFDKMFCMOEI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(HBIKALEDCHO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JJKNCOLEFOO?.Invoke();
		};
	}

	public void CBHNBBGNINH(int ODLGJBEFNKN, int KJINGCOFNIN)
	{
		DCLHIBHKHKB.text = $"{HOMJKCMHFCE.OEFJKLGKDEC((int)HGICMPDBAPM)}({ODLGJBEFNKN}/{KJINGCOFNIN})";
	}
}
