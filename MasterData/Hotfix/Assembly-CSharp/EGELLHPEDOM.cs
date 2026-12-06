using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EGELLHPEDOM
{
	public GFButton LGIJLGKEHGO;

	public int DLLNHEHNJLO;

	public bool JJBLGHEKMCD;

	public Transform IIOABMACGMK;

	public LuaBindingNew EBPOFLJGDIC;

	public RectTransform HDNOCBKKKCH;

	public Text DCLHIBHKHKB;

	public GFButton BHMBNPHKLKN;

	public Text NGKBJFMIKIF;

	public RectTransform NGAHDLCHJLE;

	public RectTransform NLKNKCGKHNO;

	public GFButton GAMOAANHCFP;

	public Animator EOBHELMIIEL;

	public void APHONHMEMJG(bool JJBLGHEKMCD)
	{
		this.JJBLGHEKMCD = JJBLGHEKMCD;
		BHMBNPHKLKN.interactable = !JJBLGHEKMCD;
		EOBHELMIIEL.ResetTrigger("Highlighted");
		EOBHELMIIEL.ResetTrigger("Normal");
		if (!JJBLGHEKMCD)
		{
			EOBHELMIIEL.SetTrigger("Normal");
		}
	}

	public void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		NGKBJFMIKIF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RandomNum");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		NLKNKCGKHNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Parent");
		GAMOAANHCFP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Tab");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
	}

	public static string PFOFBMKEBHN()
	{
		int num = Random.Range(100, 999);
		int num2 = Random.Range(100, 999);
		int num3 = Random.Range(100, 999);
		return num + "-" + num2 + "-" + num3;
	}

	public EGELLHPEDOM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LGIJLGKEHGO = BHMBNPHKLKN;
	}

	public void LIECKMJFODD(bool NMBFAHLNFFF)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(NMBFAHLNFFF);
	}

	public static string IKGGLHFGFJJ()
	{
		int num = Random.Range(100, 999);
		int num2 = Random.Range(100, 999);
		return num + "-" + num2;
	}

	public void MHCBHMHCEJC(int IHCHOJFOAAJ, string LOFOELMBDBM)
	{
		if (LOFOELMBDBM == null)
		{
			IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		DLLNHEHNJLO = IHCHOJFOAAJ;
		DCLHIBHKHKB.text = LOFOELMBDBM;
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}
}
