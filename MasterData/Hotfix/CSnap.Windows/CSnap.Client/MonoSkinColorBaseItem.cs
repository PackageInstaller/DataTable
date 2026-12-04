using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSkinColorBaseItem : UIMonoBase
{
	public GameObject goTrialCard;

	public Transform transObtainTxt;

	public UITextMeshPro txtExpiredTime;

	public GameObject goObtainImg;

	public Image imgColor;

	public Image imgSkinOn;

	public Image imgNew;

	public Image imgDeadline;

	public Transform transLock;

	public Image imgSel;

	public Transform transReddot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goTrialCard = GetUIObjectByIndex<Transform>(0).gameObject;
		transObtainTxt = GetUIObjectByIndex<Transform>(1);
		txtExpiredTime = GetUIObjectByIndex<UITextMeshPro>(2);
		goObtainImg = GetUIObjectByIndex<Transform>(3).gameObject;
		imgColor = GetUIObjectByIndex<Image>(4);
		imgSkinOn = GetUIObjectByIndex<Image>(5);
		imgNew = GetUIObjectByIndex<Image>(6);
		imgDeadline = GetUIObjectByIndex<Image>(7);
		transLock = GetUIObjectByIndex<Transform>(8);
		imgSel = GetUIObjectByIndex<Image>(9);
		transReddot = GetUIObjectByIndex<Transform>(10);
	}
}
