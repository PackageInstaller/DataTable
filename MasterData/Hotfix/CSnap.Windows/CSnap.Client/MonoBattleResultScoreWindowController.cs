using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultScoreWindowController : UIMonoBase
{
	public UIButton btnContinue;

	public UITextMeshPro txtContinue;

	public Transform contentRight;

	public Transform contentScoreInformation;

	public UITextMeshPro txtGrade;

	public UITextMeshPro txtScore;

	public Transform contentStatisInformation;

	public UIScrollView scrollScore;

	public Transform contentSlidingArea1;

	public Transform contentMaterialInformation;

	public Transform downGroup;

	public UIButton btnInfoShow;

	public UIButton btnConfirm;

	public Transform contentRoleInformation;

	public UITextMeshPro txtRoleLevel;

	public Image imgPromote;

	public UITextMeshPro txtExp;

	public Slider sliderExp;

	public Image imgAdd;

	public Transform contentRewardBox;

	public Transform UpGroup;

	public Transform contentGrpBox;

	public Transform BoxItem;

	public Transform TransTips;

	public GameObject goUpEmpty;

	public Transform DownGroup;

	public UIScrollView scrollOtherReward;

	public GameObject goDownEmpty;

	public Transform EmptyGroup;

	public UITextMeshPro txtMaplevelName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnContinue = GetUIObjectByIndex<UIButton>(0);
		txtContinue = GetUIObjectByIndex<UITextMeshPro>(1);
		contentRight = GetUIObjectByIndex<Transform>(2);
		contentScoreInformation = GetUIObjectByIndex<Transform>(3);
		txtGrade = GetUIObjectByIndex<UITextMeshPro>(4);
		txtScore = GetUIObjectByIndex<UITextMeshPro>(5);
		contentStatisInformation = GetUIObjectByIndex<Transform>(6);
		scrollScore = GetUIObjectByIndex<UIScrollView>(7);
		contentSlidingArea1 = GetUIObjectByIndex<Transform>(8);
		contentMaterialInformation = GetUIObjectByIndex<Transform>(9);
		downGroup = GetUIObjectByIndex<Transform>(10);
		btnInfoShow = GetUIObjectByIndex<UIButton>(11);
		btnConfirm = GetUIObjectByIndex<UIButton>(12);
		contentRoleInformation = GetUIObjectByIndex<Transform>(13);
		txtRoleLevel = GetUIObjectByIndex<UITextMeshPro>(14);
		imgPromote = GetUIObjectByIndex<Image>(15);
		txtExp = GetUIObjectByIndex<UITextMeshPro>(16);
		sliderExp = GetUIObjectByIndex<Slider>(17);
		imgAdd = GetUIObjectByIndex<Image>(18);
		contentRewardBox = GetUIObjectByIndex<Transform>(19);
		UpGroup = GetUIObjectByIndex<Transform>(20);
		contentGrpBox = GetUIObjectByIndex<Transform>(21);
		BoxItem = GetUIObjectByIndex<Transform>(22);
		TransTips = GetUIObjectByIndex<Transform>(27);
		goUpEmpty = GetUIObjectByIndex<Transform>(28).gameObject;
		DownGroup = GetUIObjectByIndex<Transform>(29);
		scrollOtherReward = GetUIObjectByIndex<UIScrollView>(30);
		goDownEmpty = GetUIObjectByIndex<Transform>(31).gameObject;
		EmptyGroup = GetUIObjectByIndex<Transform>(32);
		txtMaplevelName = GetUIObjectByIndex<UITextMeshPro>(33);
	}
}
