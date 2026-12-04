using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoAssetShow_PersonalCard : UIMonoBase
{
	public Transform transFriendPopCard;

	public Transform UserHeadItemView;

	public Transform ComUserNameItem;

	public GameObject goTitle;

	public Transform ComUserTitleItem;

	public Image imgNameTitle;

	public UITextMeshPro txtUserUid;

	public GameObject goRank;

	public Image imgRankIcon;

	public UITextMeshPro txtRankName;

	public GameObject goGrade;

	public UITextMeshPro txtGrade;

	public UITextMeshPro txtSignature;

	public GameObject goSignatureEmpty;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transFriendPopCard = GetUIObjectByIndex<Transform>(0);
		UserHeadItemView = GetUIObjectByIndex<Transform>(1);
		ComUserNameItem = GetUIObjectByIndex<Transform>(2);
		goTitle = GetUIObjectByIndex<Transform>(6).gameObject;
		ComUserTitleItem = GetUIObjectByIndex<Transform>(7);
		imgNameTitle = GetUIObjectByIndex<Image>(11);
		txtUserUid = GetUIObjectByIndex<UITextMeshPro>(12);
		goRank = GetUIObjectByIndex<Transform>(13).gameObject;
		imgRankIcon = GetUIObjectByIndex<Image>(14);
		txtRankName = GetUIObjectByIndex<UITextMeshPro>(15);
		goGrade = GetUIObjectByIndex<Transform>(16).gameObject;
		txtGrade = GetUIObjectByIndex<UITextMeshPro>(17);
		txtSignature = GetUIObjectByIndex<UITextMeshPro>(18);
		goSignatureEmpty = GetUIObjectByIndex<Transform>(19).gameObject;
	}
}
