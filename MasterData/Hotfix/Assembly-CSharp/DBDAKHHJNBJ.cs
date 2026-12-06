using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DBDAKHHJNBJ
{
	private int JFDBEBMJNEE;

	public uint JJDBINEHHEK;

	private bool INDEIBDCGHP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text FNJLCPOMDEG;

	private Text DIIADCJLHJB;

	private Animator KNLOEPNJDIK;

	private LayoutElement BMHOAILIDPK;

	private RectTransform BLDJJFDKDJN;

	public void DDAHMDJLEBF()
	{
		KNLOEPNJDIK.SetBool("White", value: false);
		INDEIBDCGHP = false;
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint JJDBINEHHEK)
	{
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		this.JJDBINEHHEK = JJDBINEHHEK;
		OOBMAFNFHCM();
	}

	public void NJLOGEEEHDF(bool NHGJFIGOIGG)
	{
	}

	public void OOBMAFNFHCM()
	{
		FNJLCPOMDEG.text = JJDBINEHHEK.ToString("D2");
		DIIADCJLHJB.text = JJDBINEHHEK.ToString("D2");
		LayoutRebuilder.ForceRebuildLayoutImmediate(IIOABMACGMK.GetComponent<RectTransform>());
	}

	public void BHKOIFOOOLB()
	{
		KNLOEPNJDIK.SetBool("White", value: true);
		INDEIBDCGHP = true;
	}

	public bool JOCCKNHMDJA()
	{
		return INDEIBDCGHP;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FNJLCPOMDEG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Sel");
		DIIADCJLHJB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UnSel");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		BMHOAILIDPK = EBPOFLJGDIC.GMBACJEEACH<LayoutElement>("mLayoutElement_ChrWeaponLevelUpAimLevelItem");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
	}

	public DBDAKHHJNBJ(Transform NMMILDIJDLE, Transform BPNAMLNEDMJ)
	{
		CABFAEFNFJI((!(BPNAMLNEDMJ == null)) ? BPNAMLNEDMJ : Object.Instantiate(NMMILDIJDLE.gameObject.GetComponent<ScrollListChild>().childItem, NMMILDIJDLE, worldPositionStays: false));
	}

	public int CMHGEDJMCAC()
	{
		return JFDBEBMJNEE;
	}
}
