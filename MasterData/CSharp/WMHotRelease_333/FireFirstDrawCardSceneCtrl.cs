using UnityEngine;

public class FireFirstDrawCardSceneCtrl : BaseDrawCardSceneCtrl
{
	public Transform[] TagGroup1;

	public Transform[] TagGroup2;

	private int[] _cardIdArr = new int[2] { 1059, 1087 };

	public override void Show(DrawCardScene drawCardScene, int poolId)
	{
		base.Show(drawCardScene, poolId);
		StartCoroutine(ShowCD());
		LoadCardTag(_cardIdArr[0], TagGroup1);
		LoadCardTag(_cardIdArr[1], TagGroup2);
	}

	public void OnClickGetCardDetailInfo()
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(_cardIdArr[0]);
	}

	public void OnClickGetCardDetailInfo2()
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(_cardIdArr[1]);
	}
}
