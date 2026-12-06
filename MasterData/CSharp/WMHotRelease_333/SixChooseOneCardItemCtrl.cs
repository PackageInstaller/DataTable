using UnityEngine;
using UnityEngine.UI;

public class SixChooseOneCardItemCtrl : HotBehaviour
{
	public RawImage Background;

	public RawImage RoleRaw;

	public GameObject SelectEffect;

	public Toggle ToggleItem;

	private CallBackInt _callBackInt;

	private int _cardId;

	private int _activityId;

	public static SixChooseOneCardItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddChild<SixChooseOneCardItemCtrl>(parent, "ScenePrefabs/ActivityScene/SixChooseOneCardItem.prefab", -1, string.Empty, isSetSizeZero: false);
	}

	public void Init(int cardId, int activityId, ToggleGroup group, CallBackInt callBackInt)
	{
		_callBackInt = callBackInt;
		_cardId = cardId;
		_activityId = activityId;
		WMResourcesHelper.LoadTextureToRawImage(RoleRaw, "Textures/CardBoardScene/CardSkinItem/pfzst_" + cardId + "_1.png");
		if (_activityId == 24)
		{
			WMResourcesHelper.LoadTextureToRawImage(Background, "Textures/Activity/ui-hd-zxjs-b3.jpg");
		}
		else if (_activityId == 28)
		{
			WMResourcesHelper.LoadTextureToRawImage(Background, "Textures/Activity/ui_hd_cjb_bg3.jpg");
			SelectEffect.SetActive(value: false);
		}
		ToggleItem.onValueChanged.AddListener(ToggleChange);
		ToggleItem.group = group;
	}

	public void ToggleChange(bool isChange)
	{
		if (_activityId == 24)
		{
			if (isChange)
			{
				WMResourcesHelper.LoadTextureToRawImage(Background, "Textures/Activity/ui-hd-zxjs-b2.jpg");
				SelectEffect.SetActive(value: true);
				if (_callBackInt != null)
				{
					_callBackInt(_cardId);
				}
			}
			else
			{
				WMResourcesHelper.LoadTextureToRawImage(Background, "Textures/Activity/ui-hd-zxjs-b3.jpg");
				SelectEffect.SetActive(value: false);
			}
		}
		else
		{
			if (_activityId != 28)
			{
				return;
			}
			if (isChange)
			{
				WMResourcesHelper.LoadTextureToRawImage(Background, "Textures/Activity/ui_hd_cjb_bg2.jpg");
				SelectEffect.SetActive(value: true);
				if (_callBackInt != null)
				{
					_callBackInt(_cardId);
				}
			}
			else
			{
				WMResourcesHelper.LoadTextureToRawImage(Background, "Textures/Activity/ui_hd_cjb_bg3.jpg");
				SelectEffect.SetActive(value: false);
			}
		}
	}
}
