using CommonFrameWork;
using UnityEngine;

public class MNGJAOMBNBK : DBNIBECPPNB
{
	public MNGJAOMBNBK(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}

	public override void BCHALHMDDGC()
	{
		MOFDLEEOOPJ mOFDLEEOOPJ = new MOFDLEEOOPJ(HKHNLOMKDMN);
		mOFDLEEOOPJ.BFGDLCJNHGK(JPCDKDEOKMG.CMIJCFHPPEM, JPCDKDEOKMG.DFAPJMAHEKF);
		JHCEICKGPPH = mOFDLEEOOPJ;
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "Chess/ChessSkillTipsItem.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.BBPFJAGPNJM.transform);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		component.localScale = Vector3.one;
		component.localPosition = Vector3.zero;
		component.sizeDelta = Vector2.zero;
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
	}
}
