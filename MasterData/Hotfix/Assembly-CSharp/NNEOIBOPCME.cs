using CommonFrameWork;
using UnityEngine;

public class NNEOIBOPCME : DBNIBECPPNB
{
	private NFNBCMGJJPI IIAFALNHEHI;

	public override void BCHALHMDDGC()
	{
		IIAFALNHEHI.KDDFGHGBFJK(IGMJLLLLIGG);
	}

	public NNEOIBOPCME(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "Guild/Main/GuildWarMainOccupyTipsItem.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		HKHNLOMKDMN.transform.localPosition = Vector3.zero;
		IIAFALNHEHI = new NFNBCMGJJPI(HKHNLOMKDMN.transform);
	}
}
