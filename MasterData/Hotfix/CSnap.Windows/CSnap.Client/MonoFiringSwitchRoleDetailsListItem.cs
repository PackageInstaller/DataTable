using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoFiringSwitchRoleDetailsListItem : UIMonoBase
{
	public RawImage rawImgRole;

	public Transform transTag;

	public Image imgIcon;

	public Image imgLockTag;

	public GameObject goGrpBottom;

	public GameObject goLevelUp;

	public Transform transGrpExp;

	public Slider sliderExp;

	public Transform transImgFill;

	public UITextMeshPro txtExp;

	public Transform transArrow;

	public Transform transGrpMax;

	public GameObject goViewLevel;

	public UITextMeshPro txtExpView;

	public GameObject goTrialCard;

	public UITextMeshPro txtExpiredTime;

	public GameObject goLv;

	public UITextMeshPro txtLvShadow;

	public UITextMeshPro txtLv;

	public Transform transLock;

	public Transform transReddot;

	public GameObject goTagView;

	public Transform transTagNum;

	public Image imgTeamBg;

	public UITextMeshPro txtTeamNum;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawImgRole = GetUIObjectByIndex<RawImage>(0);
		transTag = GetUIObjectByIndex<Transform>(1);
		imgIcon = GetUIObjectByIndex<Image>(2);
		imgLockTag = GetUIObjectByIndex<Image>(3);
		goGrpBottom = GetUIObjectByIndex<Transform>(4).gameObject;
		goLevelUp = GetUIObjectByIndex<Transform>(5).gameObject;
		transGrpExp = GetUIObjectByIndex<Transform>(6);
		sliderExp = GetUIObjectByIndex<Slider>(7);
		transImgFill = GetUIObjectByIndex<Transform>(8);
		txtExp = GetUIObjectByIndex<UITextMeshPro>(9);
		transArrow = GetUIObjectByIndex<Transform>(10);
		transGrpMax = GetUIObjectByIndex<Transform>(11);
		goViewLevel = GetUIObjectByIndex<Transform>(12).gameObject;
		txtExpView = GetUIObjectByIndex<UITextMeshPro>(13);
		goTrialCard = GetUIObjectByIndex<Transform>(14).gameObject;
		txtExpiredTime = GetUIObjectByIndex<UITextMeshPro>(15);
		goLv = GetUIObjectByIndex<Transform>(16).gameObject;
		txtLvShadow = GetUIObjectByIndex<UITextMeshPro>(17);
		txtLv = GetUIObjectByIndex<UITextMeshPro>(18);
		transLock = GetUIObjectByIndex<Transform>(19);
		transReddot = GetUIObjectByIndex<Transform>(20);
		goTagView = GetUIObjectByIndex<Transform>(21).gameObject;
		transTagNum = GetUIObjectByIndex<Transform>(22);
		imgTeamBg = GetUIObjectByIndex<Image>(23);
		txtTeamNum = GetUIObjectByIndex<UITextMeshPro>(24);
	}
}
