using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityMouldThreeTabGroupItem : UIMonoBase
{
	public GameObject goLine;

	public Image imgBg;

	public UITextMeshPro txtTabName;

	public UITextMeshPro txtTabNameNoSel;

	public GameObject goRedDot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goLine = GetUIObjectByIndex<Transform>(0).gameObject;
		imgBg = GetUIObjectByIndex<Image>(1);
		txtTabName = GetUIObjectByIndex<UITextMeshPro>(2);
		txtTabNameNoSel = GetUIObjectByIndex<UITextMeshPro>(3);
		goRedDot = GetUIObjectByIndex<Transform>(4).gameObject;
	}
}
