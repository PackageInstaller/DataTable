using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoMatchLoadingPanelController : UIMonoBase
{
	public RawImage rawimgLoading;

	public Transform transTeam;

	public RectTransform transSelfTeamBG;

	public UIList_New listSelfTeam;

	public RectTransform transHostileTeamBG;

	public UIList_New listHostTeam;

	public UITextMeshPro txtModelTitleTeam;

	public UITextMeshPro txtTips;

	public UITextMeshPro txtProcess;

	public UIButton btnBackGround;

	public UIButton btnClose;

	public Transform transMap;

	public UITextMeshPro txtModelTitle;

	public UITextMeshPro txtModelDescription;

	public Image imgMapImage;

	public UITextMeshPro txtMapName;

	public RawImage rawimgMap;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgLoading = GetUIObjectByIndex<RawImage>(0);
		transTeam = GetUIObjectByIndex<Transform>(1);
		transSelfTeamBG = GetUIObjectByIndex<RectTransform>(2);
		listSelfTeam = GetUIObjectByIndex<UIList_New>(3);
		transHostileTeamBG = GetUIObjectByIndex<RectTransform>(17);
		listHostTeam = GetUIObjectByIndex<UIList_New>(18);
		txtModelTitleTeam = GetUIObjectByIndex<UITextMeshPro>(19);
		txtTips = GetUIObjectByIndex<UITextMeshPro>(20);
		txtProcess = GetUIObjectByIndex<UITextMeshPro>(21);
		btnBackGround = GetUIObjectByIndex<UIButton>(22);
		btnClose = GetUIObjectByIndex<UIButton>(23);
		transMap = GetUIObjectByIndex<Transform>(24);
		txtModelTitle = GetUIObjectByIndex<UITextMeshPro>(25);
		txtModelDescription = GetUIObjectByIndex<UITextMeshPro>(26);
		imgMapImage = GetUIObjectByIndex<Image>(27);
		txtMapName = GetUIObjectByIndex<UITextMeshPro>(28);
		rawimgMap = GetUIObjectByIndex<RawImage>(29);
	}
}
