using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattlePVELiteModePanelController : UIMonoBase
{
	public Transform BattlePvpTeamHeadItem;

	public Image imgProgressBgS;

	public UIList_New listProgressItem;

	public UITextMeshPro txtNum;

	public GameObject goAllTime;

	public UITextMeshPro txtTime;

	public UITextMeshPro txtAdd;

	public UITextMeshPro txtCountdown;

	public override void RegisterUI()
	{
		base.RegisterUI();
		BattlePvpTeamHeadItem = GetUIObjectByIndex<Transform>(0);
		imgProgressBgS = GetUIObjectByIndex<Image>(11);
		listProgressItem = GetUIObjectByIndex<UIList_New>(12);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(16);
		goAllTime = GetUIObjectByIndex<Transform>(17).gameObject;
		txtTime = GetUIObjectByIndex<UITextMeshPro>(18);
		txtAdd = GetUIObjectByIndex<UITextMeshPro>(19);
		txtCountdown = GetUIObjectByIndex<UITextMeshPro>(20);
	}
}
