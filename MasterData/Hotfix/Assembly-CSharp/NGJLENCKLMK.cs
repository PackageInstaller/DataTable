using CommonFrameWork;
using UnityEngine;

public class NGJLENCKLMK : DBNIBECPPNB
{
	private OANANLOPNAE IIAFALNHEHI;

	public NGJLENCKLMK(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}

	public override void BCHALHMDDGC()
	{
		IIAFALNHEHI.MEGBENKDIPG(JPCDKDEOKMG.ENMNKBIPHDM);
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "WorldBoss/WorldBossAutomaticVotingTipsDialog.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		IIAFALNHEHI = new OANANLOPNAE(NBDCJEFOPML);
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		HKHNLOMKDMN.transform.localPosition = Vector3.zero;
	}
}
