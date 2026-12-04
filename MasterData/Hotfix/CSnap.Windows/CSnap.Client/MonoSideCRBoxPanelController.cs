using UnityEngine;

namespace CSnap.Client;

public class MonoSideCRBoxPanelController : UIMonoBase
{
	public Transform transSFX;

	public Transform FxChestTail;

	public GameObject goPatLightTail;

	public GameObject goPatLightBursts;

	public Transform transSFXStartPos;

	public Transform transSFXEndPos;

	public UIScrollView scrollTreasureList;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transSFX = GetUIObjectByIndex<Transform>(0);
		FxChestTail = GetUIObjectByIndex<Transform>(1);
		goPatLightTail = GetUIObjectByIndex<Transform>(2).gameObject;
		goPatLightBursts = GetUIObjectByIndex<Transform>(3).gameObject;
		transSFXStartPos = GetUIObjectByIndex<Transform>(4);
		transSFXEndPos = GetUIObjectByIndex<Transform>(5);
		scrollTreasureList = GetUIObjectByIndex<UIScrollView>(6);
	}
}
