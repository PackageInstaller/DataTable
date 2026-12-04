using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattlePvpbrawlScoreBoardPanelController : UIMonoBase
{
	public UIList_New listOneTower1;

	public Transform transFinalTowerItem1;

	public UITextMeshPro txtSkillNum;

	public UIList_New listTeamHead;

	public UIList_New listOneTower2;

	public Transform transFinalTowerItem2;

	public UITextMeshPro txtSkillNum2;

	public UIList_New listTeamHead2;

	public Transform transScoreItem;

	public Image imgNml;

	public Image imgSel;

	public UIButton btnPlayerInfo;

	public GameObject goBattleDragonLittleItem;

	public GameObject goBattleDragonBigItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listOneTower1 = GetUIObjectByIndex<UIList_New>(0);
		transFinalTowerItem1 = GetUIObjectByIndex<Transform>(1);
		txtSkillNum = GetUIObjectByIndex<UITextMeshPro>(3);
		listTeamHead = GetUIObjectByIndex<UIList_New>(4);
		listOneTower2 = GetUIObjectByIndex<UIList_New>(15);
		transFinalTowerItem2 = GetUIObjectByIndex<Transform>(16);
		txtSkillNum2 = GetUIObjectByIndex<UITextMeshPro>(17);
		listTeamHead2 = GetUIObjectByIndex<UIList_New>(18);
		transScoreItem = GetUIObjectByIndex<Transform>(19);
		imgNml = GetUIObjectByIndex<Image>(20);
		imgSel = GetUIObjectByIndex<Image>(21);
		btnPlayerInfo = GetUIObjectByIndex<UIButton>(22);
		goBattleDragonLittleItem = GetUIObjectByIndex<Transform>(23).gameObject;
		goBattleDragonBigItem = GetUIObjectByIndex<Transform>(25).gameObject;
	}
}
