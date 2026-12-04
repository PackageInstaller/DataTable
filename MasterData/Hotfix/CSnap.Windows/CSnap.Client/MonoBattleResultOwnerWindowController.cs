using UnityEngine;

namespace CSnap.Client;

public class MonoBattleResultOwnerWindowController : UIMonoBase
{
	public Transform contentRight;

	public UITextMeshPro txtName;

	public UIButton btnShare;

	public UIButton btnNext;

	public UITextMeshPro txtNext;

	public UISelectScrollView scrollMenuTab;

	public Transform contentProgress;

	public UIScrollView scrollPlayerInfo;

	public Transform contentData;

	public UITextMeshPro txtGrade;

	public UITextMeshPro txtScore;

	public UIList_New listDetail;

	public override void RegisterUI()
	{
		base.RegisterUI();
		contentRight = GetUIObjectByIndex<Transform>(0);
		txtName = GetUIObjectByIndex<UITextMeshPro>(1);
		btnShare = GetUIObjectByIndex<UIButton>(2);
		btnNext = GetUIObjectByIndex<UIButton>(3);
		txtNext = GetUIObjectByIndex<UITextMeshPro>(4);
		scrollMenuTab = GetUIObjectByIndex<UISelectScrollView>(5);
		contentProgress = GetUIObjectByIndex<Transform>(6);
		scrollPlayerInfo = GetUIObjectByIndex<UIScrollView>(7);
		contentData = GetUIObjectByIndex<Transform>(8);
		txtGrade = GetUIObjectByIndex<UITextMeshPro>(9);
		txtScore = GetUIObjectByIndex<UITextMeshPro>(10);
		listDetail = GetUIObjectByIndex<UIList_New>(11);
	}
}
