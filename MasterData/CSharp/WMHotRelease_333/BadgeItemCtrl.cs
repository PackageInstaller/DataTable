using UnityEngine;
using UnityEngine.UI;

public class BadgeItemCtrl : HotBehaviour
{
	public Text BadgeName;

	public RawImage BadgeImage;

	public UIButtonLongPress LongPressBtn;

	private CallBackIntInt _onClick;

	private CallBackInt _onLongPressClick;

	private int _order;

	public int _badgeId { get; private set; }

	public bool _haveShow { get; set; }

	public static BadgeItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/PersonalInfo/BadgeItem.prefab", -1, string.Empty).GetHotComponent<BadgeItemCtrl>();
	}

	public void Show(int badgeId, string badgeName, string imagePath, int order, CallBackIntInt onClick, CallBackInt onLongPressClick, ScrollRect scrollCtrl)
	{
		_onLongPressClick = onLongPressClick;
		_onClick = onClick;
		_order = order;
		_badgeId = badgeId;
		BadgeName.text = badgeName;
		WMResourcesHelper.LoadTextureToRawImage(BadgeImage, "Textures/PersonalInfoScene/Badge/" + imagePath + ".png", (Texture text) =>
		{
			BadgeImage.SetNativeSize();
		});
		LongPressBtn.TriggerTime = 1f;
		LongPressBtn.LongPressed = OnLongpress;
		LongPressBtn.OnPointerUpCB = OnPointerUp;
		LongPressBtn.SetScrollUI(scrollCtrl);
	}

	private void OnPointerUp()
	{
		if (_onClick != null)
		{
			_onClick(_badgeId, _order);
		}
	}

	private void OnLongpress(float continueTime)
	{
		if (!_haveShow)
		{
			if (_onLongPressClick != null)
			{
				_onLongPressClick(_badgeId);
			}
			_haveShow = true;
		}
	}
}
