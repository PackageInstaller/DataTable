using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoGetPropRewardItem : UIMonoBase
{
	public RawImage rawimgQuality;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtDesc;

	public UITextMeshPro txtNum;

	public Transform transComItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgQuality = GetUIObjectByIndex<RawImage>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(2);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(3);
		transComItem = GetUIObjectByIndex<Transform>(4);
	}
}
