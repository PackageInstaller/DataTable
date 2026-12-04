using UnityEngine;

namespace CSnap.Client;

public class MonoBattlePvpbrawlPlayerInfoPanelController : UIMonoBase
{
	public UIButton btnClose;

	public UITextMeshPro txtLeftNum;

	public GameObject goAramLayoutL;

	public GameObject goTurretL;

	public UITextMeshPro txtTurretL;

	public UITextMeshPro txtDragonBigL;

	public UITextMeshPro txtDragonLittleL;

	public StaticLayoutGroup layoutTotalL;

	public GameObject goLeftMove;

	public UITextMeshPro txtLeftDisTail;

	public UITextMeshPro txtLeftDisHead;

	public GameObject goScore1;

	public UITextMeshPro txtScore1;

	public UITextMeshPro txtRightNum;

	public GameObject goAramLayoutR;

	public GameObject goTurretR;

	public UITextMeshPro txtTurretR;

	public UITextMeshPro txtDragonBigR;

	public UITextMeshPro txtDragonLittleR;

	public StaticLayoutGroup layoutTotalR;

	public GameObject goRightMove;

	public UITextMeshPro txtRightDisHead;

	public UITextMeshPro txtRightDisTail;

	public GameObject goScore2;

	public UITextMeshPro txtScore2;

	public UIList_New listPlayerLeft;

	public UIList_New listPlayerRight;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClose = GetUIObjectByIndex<UIButton>(0);
		txtLeftNum = GetUIObjectByIndex<UITextMeshPro>(2);
		goAramLayoutL = GetUIObjectByIndex<Transform>(3).gameObject;
		goTurretL = GetUIObjectByIndex<Transform>(4).gameObject;
		txtTurretL = GetUIObjectByIndex<UITextMeshPro>(5);
		txtDragonBigL = GetUIObjectByIndex<UITextMeshPro>(6);
		txtDragonLittleL = GetUIObjectByIndex<UITextMeshPro>(7);
		layoutTotalL = GetUIObjectByIndex<StaticLayoutGroup>(8);
		goLeftMove = GetUIObjectByIndex<Transform>(9).gameObject;
		txtLeftDisTail = GetUIObjectByIndex<UITextMeshPro>(10);
		txtLeftDisHead = GetUIObjectByIndex<UITextMeshPro>(11);
		goScore1 = GetUIObjectByIndex<Transform>(12).gameObject;
		txtScore1 = GetUIObjectByIndex<UITextMeshPro>(13);
		txtRightNum = GetUIObjectByIndex<UITextMeshPro>(14);
		goAramLayoutR = GetUIObjectByIndex<Transform>(15).gameObject;
		goTurretR = GetUIObjectByIndex<Transform>(16).gameObject;
		txtTurretR = GetUIObjectByIndex<UITextMeshPro>(17);
		txtDragonBigR = GetUIObjectByIndex<UITextMeshPro>(18);
		txtDragonLittleR = GetUIObjectByIndex<UITextMeshPro>(19);
		layoutTotalR = GetUIObjectByIndex<StaticLayoutGroup>(20);
		goRightMove = GetUIObjectByIndex<Transform>(21).gameObject;
		txtRightDisHead = GetUIObjectByIndex<UITextMeshPro>(22);
		txtRightDisTail = GetUIObjectByIndex<UITextMeshPro>(23);
		goScore2 = GetUIObjectByIndex<Transform>(24).gameObject;
		txtScore2 = GetUIObjectByIndex<UITextMeshPro>(25);
		listPlayerLeft = GetUIObjectByIndex<UIList_New>(26);
		listPlayerRight = GetUIObjectByIndex<UIList_New>(58);
	}
}
