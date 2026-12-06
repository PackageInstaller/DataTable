using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OptionalPackSelectResItemCtrl : HotBehaviour
{
	public RawImage ResIcon;

	public Image RarityLine;

	public Text CountText;

	public Text NameText;

	public GameObject NeedTag;

	public GameObject SelectedGo;

	public UIButtonLongPress LongPressBtn;

	private int _resId;

	private CallBackInt _onSelectedCb;

	private bool _duringLongPress;

	public static OptionalPackSelectResItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Storage/OptionalPackSelectResItem", -1, string.Empty).GetHotComponent<OptionalPackSelectResItemCtrl>();
	}

	public void Init(int resId, int count, bool isNeed, CallBackInt onSelectedCb, ScrollRect scrollCtrl)
	{
		_resId = resId;
		_onSelectedCb = onSelectedCb;
		RefreshUI(count, isNeed, scrollCtrl);
	}

	private void RefreshUI(int count, bool isNeed, ScrollRect scrollCtrl)
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(_resId);
		WMResourcesHelper.LoadTextureToRawImage(ResIcon, "ResTexture/Res96/" + readOnlyDictionary.get_Item("img") + ".png", (Texture tex) =>
		{
			ResIcon.SetNativeSize();
		});
		LogicUtils.RefreshRarityLineColor(RarityLine, readOnlyDictionary.get_Item("rarity"));
		CountText.text = count.ToString();
		NameText.text = readOnlyDictionary.get_Item("name");
		NeedTag.SetActive(isNeed);
		SelectedGo.SetActive(value: false);
		LongPressBtn.TriggerTime = 1f;
		LongPressBtn.LongPressed = OnLongPress;
		LongPressBtn.LongPressedUpCB = OnLongPressUp;
		LongPressBtn.OnPointerUpCB = OnPointerUp;
		LongPressBtn.SetScrollUI(scrollCtrl);
	}

	private void OnLongPress(float continueTime)
	{
		if (!_duringLongPress)
		{
			_duringLongPress = true;
			StorageResInfoDialogCtrl.GetDialog().Show(_resId, isJump: true, 0, hideFromOptionalPack: true);
		}
	}

	private void OnLongPressUp()
	{
		_duringLongPress = false;
	}

	private void OnPointerUp()
	{
		if (_onSelectedCb != null)
		{
			_onSelectedCb(_resId);
		}
	}
}
