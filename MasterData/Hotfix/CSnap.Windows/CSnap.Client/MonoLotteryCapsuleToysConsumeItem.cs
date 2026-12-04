using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLotteryCapsuleToysConsumeItem : UIMonoBase
{
	public UIButton btnConsume;

	public Image imgIcon;

	public GameObject goReceived;

	public UITextMeshPro txtConsumeNum;

	public GameObject goCanReceive;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnConsume = GetUIObjectByIndex<UIButton>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		goReceived = GetUIObjectByIndex<Transform>(2).gameObject;
		txtConsumeNum = GetUIObjectByIndex<UITextMeshPro>(3);
	}
}
