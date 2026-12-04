using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoNewRoleGetShowWindowController : UIMonoBase
{
	public UITextMeshPro txtGetNewCharacter;

	public UITextMeshPro txtCharacterrName;

	public Image imgNewSkinNameDec01;

	public Image imgQuality;

	public GameObject goTrialInfo;

	public UITextMeshPro txtTrialTime;

	public UIList_New listRewardList;

	public UIButton btnShare;

	public Image imgIcon;

	public UIButton btnSure;

	public UITextMeshPro txtEnter;

	public UIButton btnSkipAll;

	public GameObject goFxG;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtGetNewCharacter = GetUIObjectByIndex<UITextMeshPro>(0);
		txtCharacterrName = GetUIObjectByIndex<UITextMeshPro>(1);
		imgNewSkinNameDec01 = GetUIObjectByIndex<Image>(2);
		imgQuality = GetUIObjectByIndex<Image>(3);
		goTrialInfo = GetUIObjectByIndex<Transform>(4).gameObject;
		txtTrialTime = GetUIObjectByIndex<UITextMeshPro>(5);
		listRewardList = GetUIObjectByIndex<UIList_New>(6);
		btnShare = GetUIObjectByIndex<UIButton>(26);
		imgIcon = GetUIObjectByIndex<Image>(27);
		btnSure = GetUIObjectByIndex<UIButton>(28);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(29);
		btnSkipAll = GetUIObjectByIndex<UIButton>(30);
		goFxG = GetUIObjectByIndex<Transform>(31).gameObject;
	}
}
