using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CIIBKOIIONJ
{
	private uint NHKFHOHOFGF;

	private int COACHGFPJNP;

	private Action<int> NNCOKHGMMKC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HDNOCBKKKCH;

	private Text DCLHIBHKHKB;

	private GFButton BHMBNPHKLKN;

	private Text NGKBJFMIKIF;

	private RectTransform NGAHDLCHJLE;

	private RectTransform NLKNKCGKHNO;

	private GFButton GAMOAANHCFP;

	private Animator EOBHELMIIEL;

	public CIIBKOIIONJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void JOMABINPGBD(GameObject PJIBLJBPEAO)
	{
		NNCOKHGMMKC?.Invoke(COACHGFPJNP);
	}

	public void OJHGAFLCGFF()
	{
		bool active = Singleton<JEFAJDDPMFO>.Instance.OLIKIAHLAEB(NHKFHOHOFGF, out var _);
		HDNOCBKKKCH.gameObject.SetActive(active);
	}

	public uint CIILIDMFNII()
	{
		return NHKFHOHOFGF;
	}

	public void PKBKGFGNFBL(uint DONIJOKCEHD, string LOFOELMBDBM, int JFDBEBMJNEE, Action<int> IGPMOLLBNLE)
	{
		NHKFHOHOFGF = DONIJOKCEHD;
		COACHGFPJNP = JFDBEBMJNEE;
		DCLHIBHKHKB.text = LOFOELMBDBM;
		NNCOKHGMMKC = IGPMOLLBNLE;
		OJHGAFLCGFF();
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = JOMABINPGBD;
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void NKKEJDKGIKJ(bool BBIDFCCAKMM)
	{
		BHMBNPHKLKN.interactable = !BBIDFCCAKMM;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void IEBLDFNOPHO()
	{
		JOMABINPGBD(null);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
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
}
