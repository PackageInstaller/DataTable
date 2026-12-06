using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CBAMJIFPJOK
{
	private uint IHCHOJFOAAJ;

	private Action<uint> GFGAOKPAAPK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HBIKALEDCHO;

	private RectTransform HCCCMKBBEIF;

	private Image BGGGAFKCENO;

	private Animator PJIGLJLDBIJ;

	public uint BJHIGAPDGBP => IHCHOJFOAAJ;

	private void NIKANBHBPND(GameObject ILBHDFODPJI)
	{
		GFGAOKPAAPK?.Invoke(IHCHOJFOAAJ);
	}

	public CBAMJIFPJOK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BAPLPIKFMKH();
	}

	public void FNHOIPPPNIL(string JOKMLKMJMFD)
	{
		UIRedPointWatcher.FNHOIPPPNIL(HCCCMKBBEIF, JOKMLKMJMFD);
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(HBIKALEDCHO).onClick = NIKANBHBPND;
	}

	public void OCJHPGDFPFE(bool GFDABLKFBKG)
	{
		HBIKALEDCHO.interactable = !GFDABLKFBKG;
	}

	public void KCIIJLMLLPI(Action<uint> JJKNCOLEFOO)
	{
		GFGAOKPAAPK = JJKNCOLEFOO;
	}

	public void HACMGHNIMIE(Sprite HJANMMINPGN)
	{
		BGGGAFKCENO.sprite = HJANMMINPGN;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HBIKALEDCHO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TabItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		BGGGAFKCENO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_icon");
		PJIGLJLDBIJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Item");
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(HBIKALEDCHO).onClick = null;
	}

	public void MHEEICBDOEE()
	{
		GIJKHKOKNJF();
	}

	public void FNOENKPNKHI(uint IHCHOJFOAAJ)
	{
		this.IHCHOJFOAAJ = IHCHOJFOAAJ;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
