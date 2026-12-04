using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSeasonTaskRewardWindowController : UIMonoBase
{
	public Image imgProgress;

	public Image imgProgressSel;

	public RawImage rawimgRankIcon;

	public UITextMeshPro txtCurPoints;

	public UITextMeshPro txtSplash;

	public UITextMeshPro txtRequirePoints;

	public UITextMeshPro txtRank;

	public GameObject goRankReward;

	public UISelectScrollView scrollRank;

	public GameObject goProgressSel;

	public Slider sliderRank;

	public ComTitleBar ComTitleBar;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgProgress = GetUIObjectByIndex<Image>(0);
		imgProgressSel = GetUIObjectByIndex<Image>(1);
		rawimgRankIcon = GetUIObjectByIndex<RawImage>(2);
		txtCurPoints = GetUIObjectByIndex<UITextMeshPro>(3);
		txtSplash = GetUIObjectByIndex<UITextMeshPro>(4);
		txtRequirePoints = GetUIObjectByIndex<UITextMeshPro>(5);
		txtRank = GetUIObjectByIndex<UITextMeshPro>(6);
		goRankReward = GetUIObjectByIndex<Transform>(7).gameObject;
		scrollRank = GetUIObjectByIndex<UISelectScrollView>(8);
		goProgressSel = GetUIObjectByIndex<Transform>(9).gameObject;
		sliderRank = GetUIObjectByIndex<Slider>(10);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(11);
	}
}
