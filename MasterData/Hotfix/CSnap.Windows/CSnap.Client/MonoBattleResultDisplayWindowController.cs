using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultDisplayWindowController : UIMonoBase
{
	public Transform contentMvp;

	public UIButton btnSkip;

	public Transform contentName;

	public RawImage rawimgDec;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtName;

	public UITextMeshPro txtRoleSkin;

	public Transform decoration1;

	public Transform decoration2;

	public UITextMeshPro txtSmallTitle;

	public Transform contentOwner;

	public UISelectScrollView scrollMenuTab;

	public Transform contentProgress;

	public UIScrollView scrollPlayerInfo;

	public Transform contentData;

	public UITextMeshPro txtGrade;

	public UITextMeshPro txtScore;

	public UIList_New listDetail;

	public Transform contentRight;

	public UITextMeshPro txtOwnerName;

	public UIButton btnShare;

	public UIButton btnNext;

	public UITextMeshPro txtNext;

	public Transform BlackFx;

	public override void RegisterUI()
	{
		base.RegisterUI();
		contentMvp = GetUIObjectByIndex<Transform>(0);
		btnSkip = GetUIObjectByIndex<UIButton>(1);
		contentName = GetUIObjectByIndex<Transform>(2);
		rawimgDec = GetUIObjectByIndex<RawImage>(3);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(4);
		txtName = GetUIObjectByIndex<UITextMeshPro>(5);
		txtRoleSkin = GetUIObjectByIndex<UITextMeshPro>(6);
		decoration1 = GetUIObjectByIndex<Transform>(7);
		decoration2 = GetUIObjectByIndex<Transform>(8);
		txtSmallTitle = GetUIObjectByIndex<UITextMeshPro>(9);
		contentOwner = GetUIObjectByIndex<Transform>(10);
		scrollMenuTab = GetUIObjectByIndex<UISelectScrollView>(11);
		contentProgress = GetUIObjectByIndex<Transform>(12);
		scrollPlayerInfo = GetUIObjectByIndex<UIScrollView>(13);
		contentData = GetUIObjectByIndex<Transform>(14);
		txtGrade = GetUIObjectByIndex<UITextMeshPro>(15);
		txtScore = GetUIObjectByIndex<UITextMeshPro>(16);
		listDetail = GetUIObjectByIndex<UIList_New>(17);
		contentRight = GetUIObjectByIndex<Transform>(19);
		txtOwnerName = GetUIObjectByIndex<UITextMeshPro>(20);
		btnShare = GetUIObjectByIndex<UIButton>(21);
		btnNext = GetUIObjectByIndex<UIButton>(22);
		txtNext = GetUIObjectByIndex<UITextMeshPro>(23);
		BlackFx = GetUIObjectByIndex<Transform>(24);
	}
}
