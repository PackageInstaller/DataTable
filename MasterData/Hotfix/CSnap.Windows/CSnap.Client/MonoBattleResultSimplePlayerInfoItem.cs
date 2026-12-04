using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultSimplePlayerInfoItem : UIMonoBase
{
	public Image imgMvp;

	public UITextMeshPro txtMvp;

	public UIButton btnThumbsUp;

	public Image imgThumbsUp;

	public UITextMeshPro txtThumbsUp;

	public UITextMeshPro txtGrade;

	public UITextMeshPro txtName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgMvp = GetUIObjectByIndex<Image>(0);
		txtMvp = GetUIObjectByIndex<UITextMeshPro>(1);
		btnThumbsUp = GetUIObjectByIndex<UIButton>(2);
		imgThumbsUp = GetUIObjectByIndex<Image>(3);
		txtThumbsUp = GetUIObjectByIndex<UITextMeshPro>(4);
		txtGrade = GetUIObjectByIndex<UITextMeshPro>(5);
		txtName = GetUIObjectByIndex<UITextMeshPro>(6);
	}
}
