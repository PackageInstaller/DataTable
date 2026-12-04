using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSeasonRankRewardItem : UIMonoBase
{
	public UITextMeshPro txtNum;

	public Image imgIcon;

	public UITextMeshPro txtName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtNum = GetUIObjectByIndex<UITextMeshPro>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		txtName = GetUIObjectByIndex<UITextMeshPro>(2);
	}
}
