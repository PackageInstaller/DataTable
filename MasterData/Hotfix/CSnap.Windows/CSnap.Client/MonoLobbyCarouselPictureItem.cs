using UnityEngine;

namespace CSnap.Client;

public class MonoLobbyCarouselPictureItem : UIMonoBase
{
	public Transform LobbyCarouselPictureCell;

	public GameObject goNew;

	public GameObject goHot;

	public UITextMeshPro txtTitle;

	public Transform CarouselIndicatorItem;

	public UIButton btnMain;

	public override void RegisterUI()
	{
		base.RegisterUI();
		LobbyCarouselPictureCell = GetUIObjectByIndex<Transform>(0);
		goNew = GetUIObjectByIndex<Transform>(2).gameObject;
		goHot = GetUIObjectByIndex<Transform>(3).gameObject;
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(4);
		CarouselIndicatorItem = GetUIObjectByIndex<Transform>(5);
		btnMain = GetUIObjectByIndex<UIButton>(8);
	}
}
