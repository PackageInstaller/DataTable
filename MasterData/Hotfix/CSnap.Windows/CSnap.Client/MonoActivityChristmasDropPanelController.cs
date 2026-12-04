using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityChristmasDropPanelController : UIMonoBase
{
	public RawImage rawImgBg;

	public RawImage rawImgMascot;

	public RawImage rawImgDesc;

	public Transform transPlayGrp;

	public Transform transTitle;

	public Transform transFuncDrop;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawImgBg = GetUIObjectByIndex<RawImage>(0);
		rawImgMascot = GetUIObjectByIndex<RawImage>(1);
		rawImgDesc = GetUIObjectByIndex<RawImage>(2);
		transPlayGrp = GetUIObjectByIndex<Transform>(3);
		transTitle = GetUIObjectByIndex<Transform>(4);
		transFuncDrop = GetUIObjectByIndex<Transform>(8);
	}
}
