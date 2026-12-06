using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HeadImageItemCtrl : HotBehaviour
{
	public RawImage HeadImage;

	public GameObject Lock;

	public Text NameText;

	public GameObject Name;

	public Transform RpAnchor;

	private bool _isLock;

	private int _headImageId;

	private int _orderId;

	private bool _isUse;

	private int _cardId;

	private CallBackIntInt _onClick;

	private GameObject _rp;

	public static HeadImageItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/PersonalInfo/HeadImageItem.prefab", -1, string.Empty).GetHotComponent<HeadImageItemCtrl>();
	}

	public void Show(IReadOnlyDictionary<string, string> headImageInfo, int orderId, CallBackIntInt onClick, int cardId = 0, bool showRp = false)
	{
		_orderId = orderId;
		_onClick = onClick;
		_headImageId = int.Parse(headImageInfo.get_Item("id").ToString());
		_cardId = cardId;
		WMResourcesHelper.LoadTextureToRawImage(HeadImage, HomePageCtrl.GetHeadImgPath(_headImageId), (Texture tex) =>
		{
			HeadImage.SetNativeSize();
		});
		if (showRp)
		{
			ShowRedPoint();
		}
		gameObject.GetComponent<Button>().onClick.AddListener(() =>
		{
			if (_onClick != null)
			{
				_onClick(_headImageId, _orderId);
			}
		});
	}

	public void ShowTips()
	{
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardCommanderConfig = LogicCache.DicCardCommanderConfig;
		AlertManager.ShowMini(dicCardCommanderConfig.get_Item(_cardId).get_Item("get_precondition_language"));
	}

	public void ShowRedPoint()
	{
		if (_rp == null)
		{
			_rp = RedPoint.Show(RpAnchor);
		}
		_rp.SetActive(value: true);
	}

	public void HideRedPoint()
	{
		if (!(_rp == null))
		{
			_rp.SetActive(value: false);
		}
	}

	public void GetCardId(int cardId)
	{
		_cardId = cardId;
	}
}
