using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StorageResItemCtrl : HotBehaviour
{
	public enum StorageResItemType
	{
		Storage,
		Craft
	}

	public RawImage StorageResIcon;

	public Text CountTxt;

	public Text StorageCountTxt;

	public GameObject CountInfo;

	public WmCommonButton StorageButton;

	public Image RarityLine;

	private int _resId;

	private long _resCount;

	private bool _ignoreClick;

	private StorageResItemType _itemType;

	private CallBackInt _onClickItem;

	private void Start()
	{
		StorageButton.onClick.AddListener(OnClickResItem);
	}

	private void OnDestroy()
	{
		StorageButton.onClick.RemoveAllListeners();
	}

	public static StorageResItemCtrl GetItem(GameObject parent)
	{
		StorageResItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Storage/StorageResItem", -1, string.Empty).GetHotComponent<StorageResItemCtrl>();
		hotComponent._itemType = StorageResItemType.Storage;
		return hotComponent;
	}

	public static StorageResItemCtrl GetItemCraft(GameObject parent)
	{
		StorageResItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Storage/CraftResItem", -1, string.Empty).GetHotComponent<StorageResItemCtrl>();
		hotComponent._itemType = StorageResItemType.Craft;
		return hotComponent;
	}

	public void SetParent(Transform parent)
	{
		transform.SetParent(parent);
	}

	public void SetLocalPosition(Vector2 pos)
	{
		transform.localPosition = pos;
	}

	public void HideCount()
	{
		CountInfo.SetActive(value: false);
	}

	public void SetIgnoreClick()
	{
		_ignoreClick = true;
	}

	public void Init(int resId, CallBackInt onClickItem)
	{
		_resId = resId;
		_onClickItem = onClickItem;
		ResourceModel resById = ClientCache.GetResourceContainer().GetResById(resId);
		if (LogicCache.DicResInfo.get_Item(resId).get_Item("gather_in_storage") == "0")
		{
			_resCount = 1L;
		}
		else
		{
			_resCount = resById.r_num;
		}
		ShowResUI();
	}

	private void ShowResUI()
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(_resId);
		string path = "Textures/ResTexture/Res" + ((_itemType != StorageResItemType.Storage) ? "132" : "168") + "/" + readOnlyDictionary.get_Item("img") + ".png";
		LogicUtils.LoadTextureToRawImageSync(StorageResIcon, path);
		StorageResIcon.SetNativeSize();
		StorageCountTxt.gameObject.SetActive(value: true);
		StorageCountTxt.text = _resCount.ToString();
		LogicUtils.RefreshRarityLineColor(RarityLine, readOnlyDictionary.get_Item("rarity"));
	}

	public void Refresh(Vector2 pos)
	{
		transform.localPosition = pos;
	}

	public void RefreshCount()
	{
		_resCount = ClientCache.GetResourceContainer().GetResById(_resId).r_num;
		StorageCountTxt.text = _resCount.ToString();
	}

	public void OnClickResItem()
	{
		if (!_ignoreClick && _onClickItem != null)
		{
			_onClickItem(_resId);
		}
	}
}
