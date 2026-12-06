using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ILFCPLGLLPO
{
	private int JFDBEBMJNEE;

	private uint JJDBINEHHEK;

	private bool INDEIBDCGHP;

	private static readonly int CHFMPOPDHCC = Animator.StringToHash("White");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text FNJLCPOMDEG;

	private Text DIIADCJLHJB;

	private Animator KNLOEPNJDIK;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FNJLCPOMDEG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Sel");
		DIIADCJLHJB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UnSel");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private void OOBMAFNFHCM()
	{
		FNJLCPOMDEG.text = JJDBINEHHEK.ToString("D2");
		DIIADCJLHJB.text = JJDBINEHHEK.ToString("D2");
		LayoutRebuilder.ForceRebuildLayoutImmediate(IIOABMACGMK.GetComponent<RectTransform>());
	}

	public bool JOCCKNHMDJA()
	{
		return INDEIBDCGHP;
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint JJDBINEHHEK)
	{
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		this.JJDBINEHHEK = JJDBINEHHEK;
		OOBMAFNFHCM();
	}

	public void DDAHMDJLEBF()
	{
		KNLOEPNJDIK.SetBool(CHFMPOPDHCC, value: false);
		INDEIBDCGHP = false;
	}

	public ILFCPLGLLPO(Transform NMMILDIJDLE, Transform BPNAMLNEDMJ)
	{
		CABFAEFNFJI((!(BPNAMLNEDMJ == null)) ? BPNAMLNEDMJ : Object.Instantiate(NMMILDIJDLE.gameObject.GetComponent<ScrollListChild>().childItem, NMMILDIJDLE, worldPositionStays: false));
	}

	public int CMHGEDJMCAC()
	{
		return JFDBEBMJNEE;
	}

	public void BHKOIFOOOLB()
	{
		KNLOEPNJDIK.SetBool(CHFMPOPDHCC, value: true);
		INDEIBDCGHP = true;
	}
}
