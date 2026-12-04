using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSeasonBattleResultUpgradeWindowController : UIMonoBase
{
	public UIButton btnClose;

	public RawImage rawimgRankIconOrg;

	public RawImage rawimgRankIconOrg2;

	public RawImage rawimgRankIconCur;

	public RawImage rawimgRankIconCur2;

	public UITextMeshPro txtRankOrg;

	public UITextMeshPro txtRankCur;

	public GameObject goNormalUpgrade;

	public GameObject goExtraUpgrade;

	public Transform txtDeco2;

	public Transform grpShowArrowUp01;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClose = GetUIObjectByIndex<UIButton>(0);
		rawimgRankIconOrg = GetUIObjectByIndex<RawImage>(1);
		rawimgRankIconOrg2 = GetUIObjectByIndex<RawImage>(2);
		rawimgRankIconCur = GetUIObjectByIndex<RawImage>(3);
		rawimgRankIconCur2 = GetUIObjectByIndex<RawImage>(4);
		txtRankOrg = GetUIObjectByIndex<UITextMeshPro>(5);
		txtRankCur = GetUIObjectByIndex<UITextMeshPro>(6);
		goNormalUpgrade = GetUIObjectByIndex<Transform>(7).gameObject;
		goExtraUpgrade = GetUIObjectByIndex<Transform>(8).gameObject;
		txtDeco2 = GetUIObjectByIndex<Transform>(9);
		grpShowArrowUp01 = GetUIObjectByIndex<Transform>(10);
	}
}
