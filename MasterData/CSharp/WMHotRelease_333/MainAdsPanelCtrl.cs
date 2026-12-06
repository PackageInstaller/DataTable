using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainAdsPanelCtrl : WMBaseDialog
{
	public Toggle TipToggle;

	public RawImage AdsRawImage;

	public Image Tip;

	public GameObject LeftBtn;

	public GameObject RightBtn;

	public Text Time;

	private List<int> _adsList = new List<int>();

	private int _showIndex;

	private CallbackVoid _callback;

	private bool _isSign;

	private float _moveX;

	public static MainAdsPanelCtrl Show()
	{
		return LogicUtils.AddChild<MainAdsPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/MainScene/MainAdsPanel", -1, string.Empty);
	}

	public void Init(CallbackVoid callback)
	{
		Cookie.SetPrivate("NeedShowMainAds", "false");
		TipToggle.onValueChanged.AddListener(OnClickTip);
		_callback = callback;
		string[] array = LogicCache.GetDicByKey(0, LogicCache.DicMainAdsRoundConfig).get_Item("notice_round").Split(';');
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicMainAdsConfig = LogicCache.DicMainAdsConfig;
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (string.IsNullOrEmpty(text) || !dicMainAdsConfig.ContainsKey(int.Parse(text)))
			{
				continue;
			}
			IReadOnlyDictionary<string, string> readOnlyDictionary = dicMainAdsConfig.get_Item(int.Parse(text));
			LeftNoticeType leftNoticeType = (LeftNoticeType)int.Parse(readOnlyDictionary.get_Item("type"));
			if (leftNoticeType == LeftNoticeType.Train || leftNoticeType == LeftNoticeType.Activity || leftNoticeType == LeftNoticeType.Extra)
			{
				if (!ActivitySceneCtrl.CheckActivityIsOpen(int.Parse(readOnlyDictionary.get_Item("activity_id"))))
				{
					continue;
				}
			}
			else
			{
				if ((leftNoticeType == LeftNoticeType.BigMonth && !AdvMonthCardSceneCtrl.CheckAdvMonthIsOpen()) || (leftNoticeType == LeftNoticeType.CardPool && !MainSceneNoticeUICtrl.CheckDrawCardPool(int.Parse(readOnlyDictionary.get_Item("param")))))
				{
					continue;
				}
				if (leftNoticeType == LeftNoticeType.Goods)
				{
					string dateStr = LogicCache.DicGoodsConfig.get_Item(readOnlyDictionary.get_Item("goods_id")).get_Item("sell_time");
					long num = LogicUtils.DateTimeToUnixTimeStamp(dateStr);
					long num2 = num + int.Parse(LogicCache.DicGoodsConfig.get_Item(readOnlyDictionary.get_Item("goods_id")).get_Item("limited_time")) * 3600;
					if (num2 <= RpcClient.inst.ServerTime || RpcClient.inst.ServerTime < num)
					{
						continue;
					}
				}
			}
			if ((leftNoticeType != LeftNoticeType.Train || !FeatureUnlockManager.FeatureLocked(FeatureType.NewSoldierTraining)) && (leftNoticeType != LeftNoticeType.Activity || !FeatureUnlockManager.FeatureLocked(FeatureType.ActivityChapter)) && (leftNoticeType != LeftNoticeType.Extra || !FeatureUnlockManager.FeatureLocked(FeatureType.ActivityChapter)))
			{
				_adsList.Add(int.Parse(text));
			}
		}
		if (_adsList.Count <= 0)
		{
			_isSign = true;
			OnClickClose();
		}
		else
		{
			_showIndex = 0;
			OnClickLeft();
		}
	}

	public void OnClickClose()
	{
		HideDialog();
		if (_isSign)
		{
			Cookie.SetPrivate("MainAdsTipTime", RpcClient.inst.ServerTime.ToString());
		}
		if (_callback != null)
		{
			_callback();
		}
	}

	public void OnClickTip(bool isChange)
	{
		if (isChange)
		{
			WMResourcesHelper.LoadSpriteToImage(Tip, "SignIn", "ui-sy-tkgg-gx2");
		}
		else
		{
			WMResourcesHelper.LoadSpriteToImage(Tip, "SignIn", "ui-sy-tkgg-gx1");
		}
		_isSign = isChange;
	}

	public void OnClickLeft()
	{
		_showIndex = ((_showIndex - 1 >= 0) ? (_showIndex - 1) : 0);
		int key = _adsList.get_Item(_showIndex);
		IReadOnlyDictionary<string, string> config = LogicCache.DicMainAdsConfig.get_Item(key);
		WMClientLanguage.SetLanguageTexture(AdsRawImage, "Textures/SignIn/" + config.get_Item("path") + ".png", (Texture tex) =>
		{
			AdsRawImage.transform.localPosition = LogicUtils.StringToVector2(config.get_Item("main_pos"), ",");
			if (!string.IsNullOrEmpty(config.get_Item("open_time")))
			{
				string[] array = config.get_Item("open_time").Split('-', ' ', ':');
				string[] array2 = config.get_Item("close_time").Split('-', ' ', ':');
				string[] array3 = config.get_Item("position").Split(':');
				Time.text = string.Format(HotBehaviour.LANG("2161"), string.Format(HotBehaviour.LANG("2162"), array[1], array[2], array[3], array[4]) + " ~ " + string.Format(HotBehaviour.LANG("2162"), array2[1], array2[2], array2[3], array2[4]));
				Time.GetComponent<RectTransform>().localPosition = new Vector2(float.Parse(array3[0]), float.Parse(array3[1]));
			}
		});
		LeftBtn.SetActive(_showIndex != 0);
		RightBtn.SetActive(_showIndex != _adsList.Count - 1);
	}

	public void OnClickRight()
	{
		_showIndex = ((_showIndex + 1 <= _adsList.Count - 1) ? (_showIndex + 1) : (_adsList.Count - 1));
		int key = _adsList.get_Item(_showIndex);
		IReadOnlyDictionary<string, string> config = LogicCache.DicMainAdsConfig.get_Item(key);
		WMClientLanguage.SetLanguageTexture(AdsRawImage, "Textures/SignIn/" + config.get_Item("path") + ".png", (Texture tex) =>
		{
			AdsRawImage.transform.localPosition = LogicUtils.StringToVector2(config.get_Item("main_pos"), ",");
			if (!string.IsNullOrEmpty(config.get_Item("open_time")))
			{
				Time.gameObject.SetActive(value: true);
				string[] array = config.get_Item("open_time").Split('-', ' ', ':');
				string[] array2 = config.get_Item("close_time").Split('-', ' ', ':');
				string[] array3 = config.get_Item("position").Split(':');
				Time.text = string.Format(HotBehaviour.LANG("2161"), string.Format(HotBehaviour.LANG("2162"), array[1], array[2], array[3], array[4]) + " ~ " + string.Format(HotBehaviour.LANG("2162"), array2[1], array2[2], array2[3], array2[4]));
				Time.GetComponent<RectTransform>().localPosition = new Vector2(float.Parse(array3[0]), float.Parse(array3[1]));
			}
			else
			{
				Time.gameObject.SetActive(value: false);
			}
		});
		LeftBtn.SetActive(_showIndex != 0);
		RightBtn.SetActive(_showIndex != _adsList.Count - 1);
	}

	public void GotoAds()
	{
		int key = _adsList.get_Item(_showIndex);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicMainAdsConfig.get_Item(key);
		GotoManager.CheckGotoCondition((GotoType)int.Parse(readOnlyDictionary.get_Item("way")), readOnlyDictionary.get_Item("param"), (bool back) =>
		{
			AlertManager.ShowMini(HotBehaviour.LANG("432"));
		});
		OnClickClose();
	}

	private void OnDrag(PointerEventData eventData)
	{
		_moveX = eventData.delta.x;
	}

	private void OnEndDrag(PointerEventData eventData)
	{
		if (Mathf.Abs(eventData.delta.x) >= Mathf.Abs(eventData.delta.y))
		{
			if (_moveX < 0f)
			{
				OnClickRight();
			}
			else if (_moveX > 0f)
			{
				OnClickLeft();
			}
		}
	}
}
