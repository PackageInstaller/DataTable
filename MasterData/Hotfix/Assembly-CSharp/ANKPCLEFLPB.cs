using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ANKPCLEFLPB
{
	public int JFDBEBMJNEE;

	private Action<int> BPNKIHNBAED;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton AKIEJHMGMNG;

	private Text DCLHIBHKHKB;

	private RectTransform HCCCMKBBEIF;

	private Animator JLCHHEBJILJ;

	private RectTransform NDKDJMEBOGA;

	public GFButton LGIJLGKEHGO => AKIEJHMGMNG;

	public int JGHOMMNALCB => JFDBEBMJNEE;

	public void LDAEHIJLPDJ(bool JPCEOHBHHGJ)
	{
		HCCCMKBBEIF.gameObject.SetActive(JPCEOHBHHGJ);
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		AKIEJHMGMNG.interactable = !GFDABLKFBKG;
	}

	public void PKBKGFGNFBL(string LOFOELMBDBM, Action<int> LBMGENDDBAI, int JFDBEBMJNEE)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
		BPNKIHNBAED = LBMGENDDBAI;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		MHCKECCEIAH.DCCGIKDBLPO(AKIEJHMGMNG).onClick = LFOBCGNGCPB;
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public Transform GFAPEOHCLBI()
	{
		return HCCCMKBBEIF.parent;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AKIEJHMGMNG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DormArchivesCenterTabItem");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		JLCHHEBJILJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_DormArchivesCenterTabItem");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
	}

	public void ANBLLJCOING(bool NECKPKCEBJM)
	{
		NDKDJMEBOGA.KJKHOEOBEPE(NECKPKCEBJM);
	}

	public void ECNGOEBKHIL(bool JPCEOHBHHGJ)
	{
		HCCCMKBBEIF.parent.KJKHOEOBEPE(JPCEOHBHHGJ);
	}

	private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
	{
		BPNKIHNBAED(JGHOMMNALCB);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public Transform NEDAHPKNLFL()
	{
		return NDKDJMEBOGA;
	}

	public void PIFGMGFDHBM(bool FMDHHEJLPML)
	{
		JLCHHEBJILJ.SetBool("Lock", !FMDHHEJLPML);
	}

	public void PKBKGFGNFBL(string LOFOELMBDBM, int JFDBEBMJNEE)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
	}

	public ANKPCLEFLPB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public Transform IBJLGPDJCPN()
	{
		return HCCCMKBBEIF;
	}
}
