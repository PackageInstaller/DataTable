using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSeasonRankShowPanelController : UIMonoBase
{
	public UIButton btnClose;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtDesc;

	public RawImage rawImgRankIcon;

	public Image imgRankNum;

	public UITextMeshPro txtRank;

	public UIList_New listSeasonTime;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClose = GetUIObjectByIndex<UIButton>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(2);
		rawImgRankIcon = GetUIObjectByIndex<RawImage>(3);
		imgRankNum = GetUIObjectByIndex<Image>(4);
		txtRank = GetUIObjectByIndex<UITextMeshPro>(5);
		listSeasonTime = GetUIObjectByIndex<UIList_New>(6);
	}
}
