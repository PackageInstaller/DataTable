using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JHOOMEAACNC
{
	public LuaBindingNew CHGDHFKLIFB;

	public Text DCLHIBHKHKB;

	public Text ALECGJNLLNK;

	public Text GCLONJHBHCB;

	public Text GCOAFIOCDJL;

	public Image BKIONMAOIGH;

	public RectTransform NNLNKJELOHN;

	public RectTransform LBJAMBJGDIO;

	public Image IOOGPBENLHI;

	public RectTransform EJGGFKJKHPB;

	public Transform HOODHEPCCMM;

	public RectTransform AJDMOLIAKMJ;

	public Image PFLMIFILLCD;

	public Image JMIFMGJCBAB;

	public RectTransform CEJBDEADMKN;

	public RectTransform PBEGKGABFBE;

	public RectTransform MCCHMPDEIDB;

	private void KNMKIAHBLMC()
	{
		DCLHIBHKHKB = CHGDHFKLIFB.JOKJKBCBJAG("mText_Name") as Text;
		ALECGJNLLNK = CHGDHFKLIFB.JOKJKBCBJAG("mText_Num") as Text;
		GCLONJHBHCB = CHGDHFKLIFB.JOKJKBCBJAG("mText_NumBefore") as Text;
		GCOAFIOCDJL = CHGDHFKLIFB.JOKJKBCBJAG("mText_NumNow") as Text;
		NNLNKJELOHN = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_NumRight") as RectTransform;
		BKIONMAOIGH = CHGDHFKLIFB.JOKJKBCBJAG("mImg_Arrow") as Image;
		LBJAMBJGDIO = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_ImgLine") as RectTransform;
		IOOGPBENLHI = CHGDHFKLIFB.JOKJKBCBJAG("mImg_Icon1") as Image;
		EJGGFKJKHPB = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_Max") as RectTransform;
		MCCHMPDEIDB = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_Recommand") as RectTransform;
		AJDMOLIAKMJ = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_ProgressBar") as RectTransform;
		PFLMIFILLCD = CHGDHFKLIFB.JOKJKBCBJAG("mImg_ProgressBarAfter") as Image;
		JMIFMGJCBAB = CHGDHFKLIFB.JOKJKBCBJAG("mImg_ProgressBarBefore") as Image;
		CEJBDEADMKN = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_ImgArrow") as RectTransform;
		PBEGKGABFBE = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_ProgressBar1") as RectTransform;
	}

	public JHOOMEAACNC(Transform NMMILDIJDLE, GameObject BPNAMLNEDMJ)
	{
		CHGDHFKLIFB = (HOODHEPCCMM = BPNAMLNEDMJ.transform).GetComponent<LuaBindingNew>();
		KNMKIAHBLMC();
	}
}
