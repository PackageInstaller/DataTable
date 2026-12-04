using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoManyDaysTaskAccumItem : UIMonoBase
{
	public Transform grpAward;

	public UITextMeshPro txtIntegral;

	public Slider sliderAccum;

	public UIList_New listAwardList;

	public override void RegisterUI()
	{
		base.RegisterUI();
		grpAward = GetUIObjectByIndex<Transform>(0);
		txtIntegral = GetUIObjectByIndex<UITextMeshPro>(1);
		sliderAccum = GetUIObjectByIndex<Slider>(2);
		listAwardList = GetUIObjectByIndex<UIList_New>(3);
	}
}
