using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ENPKDDDCOJI
{
	private Action HGPCEMIIBBI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private GFButton NILJJOGEGOD;

	private RectTransform HDNOCBKKKCH;

	private Animator PHLNMPFJHDJ;

	private Image DMNCJAGECHH;

	private RectTransform LBJAMBJGDIO;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		NILJJOGEGOD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		PHLNMPFJHDJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ArchivesCenterChrPlotItemV2");
		DMNCJAGECHH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Type");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
	}

	[CompilerGenerated]
	private void BDBJPOHAMNL(GameObject MDLJCPCEJCM)
	{
		HGPCEMIIBBI();
	}

	public void FPKLOCCELIG(bool MFAHPBNMDGG)
	{
		PHLNMPFJHDJ.SetBool("Bool", MFAHPBNMDGG);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void FAKAFFOENGB(string EFBNCCHMFCE)
	{
		LDIMAGLOLCN.text = EFBNCCHMFCE;
	}

	public void LIECKMJFODD(bool JMIBAFKJDJF)
	{
		HDNOCBKKKCH.gameObject.SetActive(JMIBAFKJDJF);
	}

	public void GEDICHJCIBN(bool JMIBAFKJDJF)
	{
		LBJAMBJGDIO.gameObject.SetActive(JMIBAFKJDJF);
	}

	public void HACMGHNIMIE(string LJOKKHADJFE)
	{
		DMNCJAGECHH.sprite = APCFNMEIDEM.AHPLGKIEBKA("Dorm", LJOKKHADJFE);
	}

	public void BAIMCHGAJMC(Action GLOMABFJPLO)
	{
		HGPCEMIIBBI = GLOMABFJPLO;
	}

	public ENPKDDDCOJI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NILJJOGEGOD.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			HGPCEMIIBBI();
		};
	}
}
