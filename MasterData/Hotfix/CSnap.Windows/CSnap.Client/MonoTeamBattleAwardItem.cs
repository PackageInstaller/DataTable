using UnityEngine;

namespace CSnap.Client;

public class MonoTeamBattleAwardItem : UIMonoBase
{
	public Transform ComItem;

	public GameObject goReceive;

	public Transform transRedDot;

	public GameObject goIncomplete;

	public UITextMeshPro txtValueUnReach;

	public GameObject goCompleted;

	public UITextMeshPro txtValueReach;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ComItem = GetUIObjectByIndex<Transform>(0);
		goReceive = GetUIObjectByIndex<Transform>(18).gameObject;
		transRedDot = GetUIObjectByIndex<Transform>(19);
		goIncomplete = GetUIObjectByIndex<Transform>(20).gameObject;
		txtValueUnReach = GetUIObjectByIndex<UITextMeshPro>(21);
		goCompleted = GetUIObjectByIndex<Transform>(22).gameObject;
		txtValueReach = GetUIObjectByIndex<UITextMeshPro>(23);
	}
}
