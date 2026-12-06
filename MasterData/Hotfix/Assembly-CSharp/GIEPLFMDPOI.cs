using CommonFrameWork;
using UnityEngine;

public class GIEPLFMDPOI : DBNIBECPPNB
{
	private DNAHFFELAJO IIAFALNHEHI;

	public GIEPLFMDPOI(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "Guild/Main/GuildWarMainRoundBeginsTipsItem.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		HKHNLOMKDMN.transform.localPosition = Vector3.zero;
		IIAFALNHEHI = new DNAHFFELAJO(HKHNLOMKDMN.transform);
	}

	public override void BCHALHMDDGC()
	{
		if (JPCDKDEOKMG.HNPMAKOFEGO == 1)
		{
			IIAFALNHEHI.KEHJGJBOMNA();
		}
		else if (JPCDKDEOKMG.HNPMAKOFEGO == 2)
		{
			IIAFALNHEHI.BAPPNNGKENH();
		}
		IIAFALNHEHI.MEGBENKDIPG(JPCDKDEOKMG.ENMNKBIPHDM);
		IIAFALNHEHI.KDDFGHGBFJK(IGMJLLLLIGG);
	}
}
