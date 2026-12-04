using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityMouldPanelController : UIMonoBase
{
	public RawImage rawImgBg;

	public Transform transBg;

	public RawImage rawImgMascot;

	public Transform transTitlePos1;

	public Transform transTitlePos2;

	public Transform transTitlePos3;

	public Transform transTitlePos4;

	public Transform transPlayGrp;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawImgBg = GetUIObjectByIndex<RawImage>(0);
		transBg = GetUIObjectByIndex<Transform>(1);
		rawImgMascot = GetUIObjectByIndex<RawImage>(2);
		transTitlePos1 = GetUIObjectByIndex<Transform>(3);
		transTitlePos2 = GetUIObjectByIndex<Transform>(4);
		transTitlePos3 = GetUIObjectByIndex<Transform>(5);
		transTitlePos4 = GetUIObjectByIndex<Transform>(6);
		transPlayGrp = GetUIObjectByIndex<Transform>(7);
	}
}
