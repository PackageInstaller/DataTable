using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BEHCODOMAJD
{
	private uint PAPNJOHELJJ;

	private Action<uint> GPIPHCCKPAL;

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private Animator IIELBLPBLKC;

	public void PKBKGFGNFBL(uint PAPNJOHELJJ)
	{
		this.PAPNJOHELJJ = PAPNJOHELJJ;
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(PAPNJOHELJJ);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		int value = ((Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PAPNJOHELJJ).IGAHIEELFOG <= 0) ? 1 : 2);
		IIELBLPBLKC.SetInteger(GGKJCGLJEKO, value);
	}

	public void MHEEICBDOEE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = null;
	}

	public void JHMPJCBCGLM(Action<uint> FAPMMFAGJFE)
	{
		GPIPHCCKPAL = FAPMMFAGJFE;
	}

	public void LIECKMJFODD(bool DIFCNHJMEPI)
	{
		HCCCMKBBEIF.KJKHOEOBEPE(DIFCNHJMEPI);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void OCJHPGDFPFE(bool JGOFOKFGDKI)
	{
		FFMKONOGMHJ.interactable = !JGOFOKFGDKI;
	}

	public void NEKENOLFAJM(bool OLNJLCGMCGL)
	{
		if (OLNJLCGMCGL)
		{
			IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 0);
		}
	}

	[CompilerGenerated]
	private void OGAPKIAGEHM(GameObject NAPOICNDPCB)
	{
		GPIPHCCKPAL?.Invoke(PAPNJOHELJJ);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	public BEHCODOMAJD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject NAPOICNDPCB) =>
		{
			GPIPHCCKPAL?.Invoke(PAPNJOHELJJ);
		};
	}
}
