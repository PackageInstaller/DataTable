using CommonFrameWork;
using UnityEngine;

public class BKNIJGIIJFM : MMHKKFIMPOO
{
	public BKNIJGIIJFM(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "ES/Outside/ESOutsideTutorialStateChangeTipsItem.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		HKHNLOMKDMN.transform.localPosition = Vector3.zero;
	}
}
