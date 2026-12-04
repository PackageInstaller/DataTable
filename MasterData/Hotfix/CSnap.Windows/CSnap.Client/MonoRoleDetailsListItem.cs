using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsListItem : UIMonoBase
{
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

	public RawImage rawImgRole;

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
		transTag = GetUIObjectByIndex<Transform>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		imgLockTag = GetUIObjectByIndex<Image>(2);
		goGrpBottom = GetUIObjectByIndex<Transform>(3).gameObject;
		goLevelUp = GetUIObjectByIndex<Transform>(4).gameObject;
		transGrpExp = GetUIObjectByIndex<Transform>(5);
		sliderExp = GetUIObjectByIndex<Slider>(6);
		transImgFill = GetUIObjectByIndex<Transform>(7);
		txtExp = GetUIObjectByIndex<UITextMeshPro>(8);
		transArrow = GetUIObjectByIndex<Transform>(9);
		transGrpMax = GetUIObjectByIndex<Transform>(10);
		goViewLevel = GetUIObjectByIndex<Transform>(11).gameObject;
		txtExpView = GetUIObjectByIndex<UITextMeshPro>(12);
		goTrialCard = GetUIObjectByIndex<Transform>(13).gameObject;
		txtExpiredTime = GetUIObjectByIndex<UITextMeshPro>(14);
		rawImgRole = GetUIObjectByIndex<RawImage>(15);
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
