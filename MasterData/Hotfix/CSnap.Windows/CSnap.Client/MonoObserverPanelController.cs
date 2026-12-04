using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoObserverPanelController : UIMonoBase
{
	public UIButton btnExitObserver;

	public Image imgBg;

	public UITextMeshPro txtExit;

	public Transform transObserverGroup;

	public UITextMeshPro txtCurrentObservedPlayerName;

	public UIButton btnChangeL;

	public Transform Root;

	public UIButton btnChangeR;

	public Transform transBattleResurrectedTimeLeftItemView;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnExitObserver = GetUIObjectByIndex<UIButton>(0);
		imgBg = GetUIObjectByIndex<Image>(1);
		txtExit = GetUIObjectByIndex<UITextMeshPro>(2);
		transObserverGroup = GetUIObjectByIndex<Transform>(3);
		txtCurrentObservedPlayerName = GetUIObjectByIndex<UITextMeshPro>(4);
		btnChangeL = GetUIObjectByIndex<UIButton>(5);
		Root = GetUIObjectByIndex<Transform>(6);
		btnChangeR = GetUIObjectByIndex<UIButton>(7);
		transBattleResurrectedTimeLeftItemView = GetUIObjectByIndex<Transform>(8);
	}
}
