using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultRankWindowController : UIMonoBase
{
	public Transform Root;

	public GameObject goBgDowngrade;

	public GameObject goBgUpgrade;

	public UIButton btnSkip;

	public Transform grpCenter;

	public RawImage rawimgRankIconOrg;

	public RawImage rawimgRankIconOrg2;

	public RawImage rawimgRankIconCur;

	public RawImage rawimgRankIconCur2;

	public UITextMeshPro txtGradeOrg;

	public UITextMeshPro txtGradeCur;

	public GameObject goUpgradeTitle;

	public GameObject goDowngradeTitle;

	public GameObject goNormalTitle;

	public GameObject goDanProtect;

	public Image imgSafeIcon;

	public UITextMeshPro txtValue;

	public UITextMeshPro txtMax;

	public UIList_New listSlider;

	public UITextMeshPro txtRankScoreName;

	public UITextMeshPro txtRankScoreValue;

	public GameObject goIsMax;

	public UIScrollView scrollInfo;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		goBgDowngrade = GetUIObjectByIndex<Transform>(1).gameObject;
		goBgUpgrade = GetUIObjectByIndex<Transform>(2).gameObject;
		btnSkip = GetUIObjectByIndex<UIButton>(3);
		grpCenter = GetUIObjectByIndex<Transform>(4);
		rawimgRankIconOrg = GetUIObjectByIndex<RawImage>(5);
		rawimgRankIconOrg2 = GetUIObjectByIndex<RawImage>(6);
		rawimgRankIconCur = GetUIObjectByIndex<RawImage>(7);
		rawimgRankIconCur2 = GetUIObjectByIndex<RawImage>(8);
		txtGradeOrg = GetUIObjectByIndex<UITextMeshPro>(9);
		txtGradeCur = GetUIObjectByIndex<UITextMeshPro>(10);
		goUpgradeTitle = GetUIObjectByIndex<Transform>(11).gameObject;
		goDowngradeTitle = GetUIObjectByIndex<Transform>(12).gameObject;
		goNormalTitle = GetUIObjectByIndex<Transform>(13).gameObject;
		goDanProtect = GetUIObjectByIndex<Transform>(14).gameObject;
		imgSafeIcon = GetUIObjectByIndex<Image>(15);
		txtValue = GetUIObjectByIndex<UITextMeshPro>(16);
		txtMax = GetUIObjectByIndex<UITextMeshPro>(17);
		listSlider = GetUIObjectByIndex<UIList_New>(18);
		txtRankScoreName = GetUIObjectByIndex<UITextMeshPro>(21);
		txtRankScoreValue = GetUIObjectByIndex<UITextMeshPro>(22);
		goIsMax = GetUIObjectByIndex<Transform>(23).gameObject;
		scrollInfo = GetUIObjectByIndex<UIScrollView>(24);
	}
}
