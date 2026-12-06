using CommonFrameWork;
using UnityEngine;

public class JPPMCIHBCJJ : DBNIBECPPNB
{
	public enum PFKPAAPDDOO
	{
		Gun,
		CardOp
	}

	private PFKPAAPDDOO DPHKIJKNJMH;

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "Chess/ChessStoreImproveItem.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.FLCJBCJLMNM.transform);
		HKHNLOMKDMN.transform.SetSiblingIndex(0);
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

	public JPPMCIHBCJJ(IMPPAIPJKPA DMLAAAJAFLL, PFKPAAPDDOO PAPJDGEPNMB = PFKPAAPDDOO.Gun)
		: base(DMLAAAJAFLL)
	{
		DPHKIJKNJMH = PAPJDGEPNMB;
	}

	protected override void IGMJLLLLIGG()
	{
		PDOCNHDPILG.PHCKMKODBHL(this);
	}

	public override void BCHALHMDDGC()
	{
		MAHDIEICLKL mAHDIEICLKL = new MAHDIEICLKL(HKHNLOMKDMN);
		if (DPHKIJKNJMH == PFKPAAPDDOO.Gun)
		{
			mAHDIEICLKL.BFGDLCJNHGK(JPCDKDEOKMG.CMIJCFHPPEM, JPCDKDEOKMG.DFAPJMAHEKF);
		}
		else
		{
			mAHDIEICLKL.ANGKMFFHOPH(JPCDKDEOKMG.CMIJCFHPPEM, JPCDKDEOKMG.DFAPJMAHEKF);
		}
		JHCEICKGPPH = mAHDIEICLKL;
	}
}
