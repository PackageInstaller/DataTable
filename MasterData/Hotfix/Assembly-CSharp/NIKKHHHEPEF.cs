using CommonFrameWork;
using UnityEngine;

public class NIKKHHHEPEF : DBNIBECPPNB
{
	private CHOMAPABBJH IIAFALNHEHI;

	public NIKKHHHEPEF(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}

	public override void BCHALHMDDGC()
	{
		IIAFALNHEHI.IOPNCOGOOBK(JPCDKDEOKMG.ENMNKBIPHDM);
		IIAFALNHEHI.KDDFGHGBFJK(IGMJLLLLIGG);
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "Guild/Main/GuildWarMainStartTipsItem.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		HKHNLOMKDMN.transform.localPosition = Vector3.zero;
		IIAFALNHEHI = new CHOMAPABBJH(HKHNLOMKDMN.transform);
	}
}
