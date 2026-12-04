using UnityEngine;

namespace CSnap.Client;

public class MonoLaunchActivityCardCollectCardItem : UIMonoBase
{
	public GameObject goSelect01;

	public Transform rawimageCard;

	public GameObject goSelect02;

	public GameObject goNum;

	public UITextMeshPro txtNum;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goSelect01 = GetUIObjectByIndex<Transform>(0).gameObject;
		rawimageCard = GetUIObjectByIndex<Transform>(1);
		goSelect02 = GetUIObjectByIndex<Transform>(2).gameObject;
		goNum = GetUIObjectByIndex<Transform>(3).gameObject;
		txtNum = GetUIObjectByIndex<UITextMeshPro>(4);
	}
}
