using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLaunchActivityWindowController : UIMonoBase
{
	public GameObject goMain;

	public GameObject goBg;

	public RawImage rawimgBg;

	public RawImage rawimgBg2;

	public RawImage rawimgBgR1;

	public RawImage rawimgBgR3;

	public RawImage rawimgBgR2;

	public RawImage rawimgBgL1;

	public RawImage rawimgBgL3;

	public RawImage rawimgBgL2;

	public UITextMeshPro txtLaunchActivityTitle;

	public UITextMeshPro txtLaunchActivityTime;

	public Transform LaunchActivityTabItem01;

	public Transform LaunchActivityTabItem02;

	public Transform LaunchActivityTabItem03;

	public Transform LaunchActivityTabItem04;

	public Transform LaunchActivityTabItem05;

	public ComTitleBar ComTitleBar;

	public GameObject goEntry;

	public GameObject goFxB;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goMain = GetUIObjectByIndex<Transform>(0).gameObject;
		goBg = GetUIObjectByIndex<Transform>(1).gameObject;
		rawimgBg = GetUIObjectByIndex<RawImage>(2);
		rawimgBg2 = GetUIObjectByIndex<RawImage>(3);
		rawimgBgR1 = GetUIObjectByIndex<RawImage>(4);
		rawimgBgR3 = GetUIObjectByIndex<RawImage>(5);
		rawimgBgR2 = GetUIObjectByIndex<RawImage>(6);
		rawimgBgL1 = GetUIObjectByIndex<RawImage>(7);
		rawimgBgL3 = GetUIObjectByIndex<RawImage>(8);
		rawimgBgL2 = GetUIObjectByIndex<RawImage>(9);
		txtLaunchActivityTitle = GetUIObjectByIndex<UITextMeshPro>(10);
		txtLaunchActivityTime = GetUIObjectByIndex<UITextMeshPro>(11);
		LaunchActivityTabItem01 = GetUIObjectByIndex<Transform>(12);
		LaunchActivityTabItem02 = GetUIObjectByIndex<Transform>(17);
		LaunchActivityTabItem03 = GetUIObjectByIndex<Transform>(18);
		LaunchActivityTabItem04 = GetUIObjectByIndex<Transform>(19);
		LaunchActivityTabItem05 = GetUIObjectByIndex<Transform>(20);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(21);
		goEntry = GetUIObjectByIndex<Transform>(32).gameObject;
		goFxB = GetUIObjectByIndex<Transform>(33).gameObject;
	}
}
