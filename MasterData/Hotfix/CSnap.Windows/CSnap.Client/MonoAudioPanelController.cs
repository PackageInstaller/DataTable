using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoAudioPanelController : UIMonoBase
{
	public UIButton btnMain;

	public GameObject goNormal;

	public Image imgIcon;

	public GameObject goClose;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnMain = GetUIObjectByIndex<UIButton>(0);
		goNormal = GetUIObjectByIndex<Transform>(1).gameObject;
		imgIcon = GetUIObjectByIndex<Image>(2);
		goClose = GetUIObjectByIndex<Transform>(3).gameObject;
	}
}
