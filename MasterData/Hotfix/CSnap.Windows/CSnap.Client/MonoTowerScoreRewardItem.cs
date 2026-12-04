using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoTowerScoreRewardItem : UIMonoBase
{
	public Image imgCurScore;

	public Image imgTitleimgMidDecL;

	public UITextMeshPro txtScoreRange;

	public Image imgTitleimgMidDecR;

	public Transform ImgNone;

	public UIList_New listReward;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgCurScore = GetUIObjectByIndex<Image>(0);
		imgTitleimgMidDecL = GetUIObjectByIndex<Image>(1);
		txtScoreRange = GetUIObjectByIndex<UITextMeshPro>(2);
		imgTitleimgMidDecR = GetUIObjectByIndex<Image>(3);
		ImgNone = GetUIObjectByIndex<Transform>(4);
		listReward = GetUIObjectByIndex<UIList_New>(5);
	}
}
