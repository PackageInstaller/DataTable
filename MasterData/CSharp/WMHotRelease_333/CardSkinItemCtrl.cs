using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardSkinItemCtrl : HotBehaviour
{
	public delegate void WMCallBackIntInt(int value, int value2);

	public Text SkinName;

	public RawImage SkinImg;

	public GameObject NoSelectMask;

	private WMCallBackInt _onClickCb;

	public bool _isEmpty { get; set; }

	public int _index { get; set; }

	public int _skinId { get; set; }

	public static CardSkinItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/CardMainScene/CardSkinItem", -1, string.Empty).GetHotComponent<CardSkinItemCtrl>();
	}

	public void Init(int cardId, int skinId, bool isEmpty, int index, WMCallBackInt onClickCb)
	{
		_index = index;
		_isEmpty = isEmpty;
		_onClickCb = onClickCb;
		_skinId = skinId;
		if (!isEmpty)
		{
			string text = cardId + "_" + skinId;
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardSkinConfig.get_Item(text);
			SkinName.text = readOnlyDictionary.get_Item("aide_picture_name");
			SkinName.transform.parent.gameObject.SetActive(value: true);
			WMResourcesHelper.LoadTextureToRawImage(SkinImg, "Textures/CardBoardScene/CardSkinItem/pfzst_" + text + ".png", (Texture texture) =>
			{
				SkinImg.SetNativeSize();
			});
			GetComponent<Button>().onClick.AddListener(OnClick);
		}
		else
		{
			WMResourcesHelper.LoadTextureToRawImage(SkinImg, "Textures/CardBoardScene/CardSkinItem/empty.png", (Texture texture) =>
			{
				SkinImg.SetNativeSize();
			});
			NoSelectMask.SetActive(value: true);
		}
	}

	public void OnClick()
	{
		if (_onClickCb != null)
		{
			_onClickCb(_index);
		}
	}
}
