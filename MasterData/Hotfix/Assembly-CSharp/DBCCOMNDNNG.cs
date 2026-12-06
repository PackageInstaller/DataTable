using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DBCCOMNDNNG
{
	private uint NGCBKMPJCKI;

	private int COACHGFPJNP;

	private Action<DBCCOMNDNNG> JJKNCOLEFOO;

	private List<AMMFHKCIDNM> FJCKKPPFOEF = new List<AMMFHKCIDNM>();

	private long NBCAAKMEGIL;

	private Action<DBCCOMNDNNG> FBAIECHHGGK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Image JLAOPHIJGLJ;

	private Text DCLHIBHKHKB;

	private RectTransform DLKGNKNFGEA;

	private Image OLIINOPBHFK;

	private Image CCFLOCCHEDG;

	private RectTransform DMIDJJKJPLJ;

	private Animator KNLOEPNJDIK;

	private RectTransform HDNOCBKKKCH;

	private Text PCDAIGGMDHP;

	public uint GICFPAGICGE => NGCBKMPJCKI;

	public void CLDHMDLKHHP(Action<DBCCOMNDNNG> PJOEPJLIBJB)
	{
		JJKNCOLEFOO = PJOEPJLIBJB;
	}

	public void NKKEJDKGIKJ(bool DPGOLINEFNJ)
	{
		KNLOEPNJDIK.SetBool("Sel", DPGOLINEFNJ);
	}

	private void LFOBCGNGCPB(GameObject BPHHALPPCME)
	{
		JJKNCOLEFOO?.Invoke(this);
	}

	public void FDLGFJAAKGO(uint GEJJGGEFOAP)
	{
		NKKEJDKGIKJ(GEJJGGEFOAP == GICFPAGICGE);
	}

	public void MHEEICBDOEE()
	{
	}

	public void APFFLDKNMOH(Action<DBCCOMNDNNG> PJOEPJLIBJB)
	{
		FBAIECHHGGK = PJOEPJLIBJB;
	}

	public DBCCOMNDNNG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = LFOBCGNGCPB;
		FJCKKPPFOEF.Add(new AMMFHKCIDNM(DMIDJJKJPLJ));
		for (int i = 1; i < 5; i++)
		{
			FJCKKPPFOEF.Add(new AMMFHKCIDNM(UnityEngine.Object.Instantiate(DMIDJJKJPLJ, DMIDJJKJPLJ.transform.parent)));
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		OLIINOPBHFK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NumTwo");
		CCFLOCCHEDG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NumOne");
		DMIDJJKJPLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Star");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		PCDAIGGMDHP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lock");
	}

	public void FJIKJLHJPHK()
	{
		if (!(PCDAIGGMDHP == null))
		{
			PCDAIGGMDHP.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390289), NJLJGIPKOMP.DPNHHMCGAOC(NBCAAKMEGIL));
			if (!OCPCPAPOHFG())
			{
				DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: false);
				FBAIECHHGGK?.Invoke(this);
				NFENBNCLNCP();
			}
		}
	}

	public void NFENBNCLNCP()
	{
		if (OCPCPAPOHFG())
		{
			HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			HDNOCBKKKCH.KJKHOEOBEPE(Singleton<OEFDBCLGLED>.Instance.LDCJGLCDCBL(NGCBKMPJCKI));
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public bool OCPCPAPOHFG()
	{
		return Singleton<OEFDBCLGLED>.Instance.MMEBNDACJAJ(NGCBKMPJCKI) == OEFDBCLGLED.IPEKGHGAOFF.TimeLocked;
	}

	public void PKBKGFGNFBL(uint PAPNJOHELJJ, int JFDBEBMJNEE)
	{
		NGCBKMPJCKI = PAPNJOHELJJ;
		COACHGFPJNP = JFDBEBMJNEE;
		GJEIOACLKKK dataById = LKPKEOCIFAI.IOGPEGCCEAF.GetDataById(PAPNJOHELJJ);
		uint num = Singleton<OEFDBCLGLED>.Instance.DKJFOEJEANH(PAPNJOHELJJ);
		for (int i = 0; i < 5; i++)
		{
			FJCKKPPFOEF.get_Item(i).AGHHMENBCAK(dataById.IMAICEODEPA > i);
			FJCKKPPFOEF.get_Item(i).HHJFKIFEALP(i < num);
		}
		if (PCDAIGGMDHP != null && Singleton<OEFDBCLGLED>.Instance.KNPGPGKIGOM != null)
		{
			long num2 = Singleton<OEFDBCLGLED>.Instance.KNPGPGKIGOM.PJGLDKEOBNI;
			NBCAAKMEGIL = num2 + (uint)dataById.AONOBFFFPFK;
			FJIKJLHJPHK();
		}
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		OLIINOPBHFK.sprite = APCFNMEIDEM.FMDKIMCMDMB(string.Format("{0}/UIRes/Atlas/ActivityMiniGame/Platform/Img_Platform_Num{1}.png", "Assets/_UI", (JFDBEBMJNEE + 1) / 10));
		CCFLOCCHEDG.sprite = APCFNMEIDEM.FMDKIMCMDMB(string.Format("{0}/UIRes/Atlas/ActivityMiniGame/Platform/Img_Platform_Num{1}.png", "Assets/_UI", (JFDBEBMJNEE + 1) % 10));
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.ICELCMNAENC(dataById.BKFDOAHJLAO);
		OKDGDDLGOAH();
	}

	private void OKDGDDLGOAH()
	{
		DLKGNKNFGEA.KJKHOEOBEPE(OCPCPAPOHFG());
	}
}
