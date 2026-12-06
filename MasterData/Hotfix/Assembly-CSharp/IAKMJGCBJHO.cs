using CommonFrameWork;
using UnityEngine;

public class IAKMJGCBJHO : DBNIBECPPNB
{
	private MIFLFGHHHDA IIAFALNHEHI;

	public override void BCHALHMDDGC()
	{
		IIAFALNHEHI.NLIODEOLIOF(JPCDKDEOKMG.ENMNKBIPHDM);
		IIAFALNHEHI.KDDFGHGBFJK(IGMJLLLLIGG);
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "Guild/Main/GuildWarMainSettlementTipsItem.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		HKHNLOMKDMN.transform.localPosition = Vector3.zero;
		IIAFALNHEHI = new MIFLFGHHHDA(HKHNLOMKDMN.transform);
	}

	public IAKMJGCBJHO(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}
}
