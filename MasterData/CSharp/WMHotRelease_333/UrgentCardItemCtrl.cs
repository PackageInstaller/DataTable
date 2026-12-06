using UnityEngine;
using UnityEngine.UI;

public class UrgentCardItemCtrl : HotBehaviour
{
	public RawImage Background;

	public RawImage RoleRaw;

	public GameObject SelectEffect;

	public Toggle ToggleItem;

	public GameObject DefineEffect;

	private CallBackInt _callBackInt;

	private int _cardId;

	private bool _isSelect;

	public static UrgentCardItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddChild<UrgentCardItemCtrl>(parent, "ScenePrefabs/DrawCard/UrgentCardItem.prefab", -1, string.Empty, isSetSizeZero: false);
	}

	public void Init(int cardId, CallBackInt callBackInt)
	{
		_callBackInt = callBackInt;
		_cardId = cardId;
		WMResourcesHelper.LoadTextureToRawImage(RoleRaw, "Textures/CardBoardScene/CardSkinItem/pfzst_" + cardId + "_1.png");
		ToggleItem.onValueChanged.AddListener(ToggleChange);
	}

	public void ToggleChange(bool isChange)
	{
		if (isChange == _isSelect)
		{
			return;
		}
		_isSelect = isChange;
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

	public void SetSelectObj(bool isSelect)
	{
		DefineEffect.SetActive(isSelect);
	}
}
