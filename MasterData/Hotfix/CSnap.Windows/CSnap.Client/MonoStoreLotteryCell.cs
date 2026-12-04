using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStoreLotteryCell : UIMonoBase
{
	public RawImage rawimgShowIcon;

	public GameObject goNew;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgShowIcon = GetUIObjectByIndex<RawImage>(0);
		goNew = GetUIObjectByIndex<Transform>(1).gameObject;
	}
}
