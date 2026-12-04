using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultTipsPanelController : UIMonoBase
{
	public Transform Root;

	public Transform grpVictory;

	public Transform rawimageVictory;

	public Transform grpFail;

	public Transform rawimageDefeat;

	public Transform grpDraw;

	public Transform rawimageDraw;

	public RawImage rawImgScreen;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		grpVictory = GetUIObjectByIndex<Transform>(1);
		rawimageVictory = GetUIObjectByIndex<Transform>(2);
		grpFail = GetUIObjectByIndex<Transform>(3);
		rawimageDefeat = GetUIObjectByIndex<Transform>(4);
		grpDraw = GetUIObjectByIndex<Transform>(5);
		rawimageDraw = GetUIObjectByIndex<Transform>(6);
		rawImgScreen = GetUIObjectByIndex<RawImage>(7);
	}
}
