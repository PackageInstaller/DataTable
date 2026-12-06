using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ChangeBgPanelCtrl : HotBehaviour
{
	public Toggle Indoor;

	public GameObject IndoorSelect;

	public GameObject IndoorUnSelect;

	public Toggle Outdoor;

	public GameObject OutdoorSelect;

	public GameObject OutdoorUnSelect;

	public GameObject Parent;

	public GameObject BgChangePanel;

	public GameObject PositionAdjustment;

	public Text CroodText;

	public Text ScaleNumber;

	public GameObject OnIcon;

	public GameObject OFFIcon;

	public GameObject Hilight;

	public Text BgText;

	public WMSliderWithEndDrag SliderBar;

	private Dictionary<string, string> _gotBgIdDic = new Dictionary<string, string>();

	private List<int> _haveBgIdList = new List<int>();

	private List<int> _notHaveBgIdList = new List<int>();

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _bgConfig;

	private int _chooseBgId;

	private Dictionary<int, ChangeBgThumbnailCtrl> _allBgItemDic = new Dictionary<int, ChangeBgThumbnailCtrl>();

	private UIItemPoolComponent<ChangeBgThumbnailCtrl> _ChangeBgThumbnail;

	private List<ChangeBgThumbnailCtrl> _itemList = new List<ChangeBgThumbnailCtrl>();

	private MainScene _mainSceneCtrl;

	private CardBoardSceneCtrl _cardBoardSceneCtrl;

	private List<int> _getNewBgIdList = new List<int>();

	private CardBaseModel _model;

	private bool _indoorChange;

	private bool _outdoorChange;

	private Transform _moveHero;

	private SkinInfo _skinInfo;

	public bool IsShowAdjustment { get; private set; }

	public bool IsShowMain { get; private set; }

	private void Awake()
	{
		_ChangeBgThumbnail = new UIItemPoolComponent<ChangeBgThumbnailCtrl>();
		_ChangeBgThumbnail.Init(CreateChangeBgThumbnail, HideChangeBgThumbnail);
	}

	private void OnDestroy()
	{
		_ChangeBgThumbnail.Clear();
	}

	private ChangeBgThumbnailCtrl CreateChangeBgThumbnail()
	{
		return ChangeBgThumbnailCtrl.GetDialog(Parent);
	}

	private void HideChangeBgThumbnail(ChangeBgThumbnailCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}

	public static ChangeBgPanelCtrl Show(Transform parent)
	{
		ChangeBgPanelCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/CardMainScene/ChangeBgPanel.prefab", -1, string.Empty).GetHotComponent<ChangeBgPanelCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init(CardBoardSceneCtrl cardBoardSceneCtrl, MainScene mainSceneCtrl)
	{
		_mainSceneCtrl = mainSceneCtrl;
		_cardBoardSceneCtrl = cardBoardSceneCtrl;
		_bgConfig = LogicCache.DicBackgroundInfos;
		_chooseBgId = LocalPlayer.inst.model.bgSelectId;
		_model = _cardBoardSceneCtrl.NowSelcetModel;
		_skinInfo = CardBaseModel.ChangeSkinInfo(_model.CardId.ToString(), _model.SkinId.ToString());
		RpcClient.inst.RpcWait("main.logic_player_information.get_bg_information", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary2 = dictionary.get_Item("bgInformation") as Dictionary<string, object>;
			List<object> list = dictionary.get_Item("getNewBg") as List<object>;
			foreach (KeyValuePair<string, object> item in dictionary2)
			{
				_gotBgIdDic.Add(item.Key, item.Value.ToString());
			}
			foreach (object item2 in list)
			{
				_getNewBgIdList.Add(int.Parse(item2.ToString()));
			}
			foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item3 in _bgConfig)
			{
				if (_gotBgIdDic.ContainsKey(item3.Key.ToString()) || _bgConfig.get_Item(item3.Key).get_Item("unlock_type") == "0")
				{
					_haveBgIdList.Add(item3.Key);
				}
				else
				{
					_notHaveBgIdList.Add(item3.Key);
				}
			}
			Indoor.onValueChanged.AddListener(ToggleIndoor);
			Outdoor.onValueChanged.AddListener(ToggleOutdoor);
			Indoor.isOn = true;
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
		SliderBar.onValueChanged.AddListener(OnUIAdaptationSliderChange);
	}

	public void RefreshPanel()
	{
		Hilight.SetActive(value: false);
		_model = _cardBoardSceneCtrl.NowSelcetModel;
		_skinInfo = CardBaseModel.ChangeSkinInfo(_model.CardId.ToString(), _model.SkinId.ToString());
		_chooseBgId = LocalPlayer.inst.model.bgSelectId;
		Indoor.transform.parent.GetComponent<ToggleGroup>().allowSwitchOff = true;
		Outdoor.isOn = false;
		Indoor.isOn = false;
		Indoor.transform.parent.GetComponent<ToggleGroup>().allowSwitchOff = false;
		Indoor.isOn = true;
	}

	private void ToggleIndoor(bool isChange)
	{
		if (isChange != _indoorChange)
		{
			_indoorChange = isChange;
			IndoorSelect.SetActive(isChange);
			IndoorUnSelect.SetActive(!isChange);
			ShowBgPreviewPicture(0);
		}
	}

	private void ToggleOutdoor(bool isChange)
	{
		if (isChange != _outdoorChange)
		{
			_outdoorChange = isChange;
			OutdoorSelect.SetActive(isChange);
			OutdoorUnSelect.SetActive(!isChange);
			ShowBgPreviewPicture(1);
		}
	}

	private void ShowBgPreviewPicture(int classify)
	{
		for (int i = 0; i < _itemList.Count; i++)
		{
			_ChangeBgThumbnail.HideObject(_itemList.get_Item(i));
		}
		_itemList.Clear();
		Hilight.SetActive(value: false);
		foreach (int haveBgId in _haveBgIdList)
		{
			if (_bgConfig.get_Item(haveBgId).get_Item("classify") == classify.ToString())
			{
				bool isNew = false;
				if (_getNewBgIdList.Contains(haveBgId))
				{
					isNew = true;
				}
				ChangeBgThumbnailCtrl changeBgThumbnailCtrl = _ChangeBgThumbnail.GetObject();
				changeBgThumbnailCtrl.Init(haveBgId, _bgConfig.get_Item(haveBgId).get_Item("preview_picture_name"), _bgConfig.get_Item(haveBgId).get_Item("picture_name"), isLock: false, _bgConfig.get_Item(haveBgId).get_Item("access"), ClickCallBack, isNew, _bgConfig.get_Item(haveBgId).get_Item("bg_description"));
				changeBgThumbnailCtrl.gameObject.SetActive(value: true);
				if (_chooseBgId == haveBgId)
				{
					OnSelectBg(changeBgThumbnailCtrl);
				}
				if (!_allBgItemDic.ContainsKey(haveBgId))
				{
					_allBgItemDic.Add(haveBgId, changeBgThumbnailCtrl);
				}
				_itemList.Add(changeBgThumbnailCtrl);
			}
		}
	}

	public void OnClickConfirm()
	{
		_cardBoardSceneCtrl.NetChangeRoleOrSkinOrBg(_cardBoardSceneCtrl.NowSelcetModel.SkinId, _chooseBgId, () =>
		{
			_cardBoardSceneCtrl.OnClickReturnMainscene();
		});
	}

	public void ClickCallBack(int id)
	{
		if (!_allBgItemDic.ContainsKey(id))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1657"));
			return;
		}
		_chooseBgId = id;
		OnSelectBg(_allBgItemDic.get_Item(id));
		_mainSceneCtrl.mainSceneBgCtrl.ChangeBackground(id);
	}

	private void OnSelectBg(ChangeBgThumbnailCtrl bg)
	{
		if (!Hilight.activeSelf)
		{
			Hilight.SetActive(value: true);
		}
		Hilight.transform.SetParent(bg.Choose);
		Hilight.transform.localPosition = Vector3.zero;
		BgText.text = bg.GetBgDescription();
	}

	private void OnUIAdaptationSliderChange(float value)
	{
		if ((_cardBoardSceneCtrl.NowSelcetActive && _skinInfo.IsUseLv2D) || (_cardBoardSceneCtrl.NowSelcetActive && _skinInfo.IsUseArmouredLv2D))
		{
			_cardBoardSceneCtrl.GetSpineHero().localScale = new Vector2(value, value);
		}
		else if (_cardBoardSceneCtrl.NowSelcetArmoured)
		{
			_mainSceneCtrl.CardPainting.transform.localScale = new Vector2(value, value);
		}
		else
		{
			_mainSceneCtrl.CardPainting.transform.localScale = new Vector2(value, value);
		}
		ScaleNumber.text = (int)(value * 100f + 0.5f)/*cast due to constrained. prefix*/ + "%";
		if (Math.Abs(_moveHero.localPosition.y) > 810f * SliderBar.value)
		{
			if (_moveHero.localPosition.y > 0f)
			{
				_moveHero.localPosition = new Vector3(_moveHero.localPosition.x, 810f * SliderBar.value, 0f);
			}
			else
			{
				_moveHero.localPosition = new Vector3(_moveHero.localPosition.x, -810f * SliderBar.value, 0f);
			}
		}
	}

	public void BeginDrag(PointerEventData eventData)
	{
	}

	public void DragRole(PointerEventData eventData)
	{
		if (!(Math.Abs(eventData.delta.x + _moveHero.localPosition.x) > Math.Abs(_mainSceneCtrl.Hero.rect.width / 2f)) && !(Math.Abs(eventData.delta.y + _moveHero.localPosition.y) > 810f * SliderBar.value))
		{
			_moveHero.localPosition = new Vector3(eventData.delta.x + _moveHero.localPosition.x, eventData.delta.y + _moveHero.localPosition.y, 0f);
			CroodText.text = string.Format(HotBehaviour.LANG("1653"), (int)_moveHero.localPosition.x, (int)_moveHero.localPosition.y);
		}
	}

	public void SkipToPositionAdjustment()
	{
		if (_model.SkinPositionScaleInfoDic == null)
		{
			Debug.LogError("当前未拥有此卡牌，无法自定义：" + _model.CardId);
			return;
		}
		IsShowAdjustment = true;
		BgChangePanel.SetActive(value: false);
		PositionAdjustment.SetActive(value: true);
		if (_cardBoardSceneCtrl.NowSelcetActive && !_cardBoardSceneCtrl.NowSelcetArmoured && _skinInfo.IsUseLv2D)
		{
			_moveHero = _cardBoardSceneCtrl.GetSpineHero().transform;
			if (_model.SkinPositionScaleInfoDic.ContainsKey(_model.SkinId) && (double)_model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).spineScale >= 0.3)
			{
				SliderBar.value = _model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).spineScale;
			}
			else
			{
				SliderBar.value = _skinInfo.SpineScaleSY.x;
			}
		}
		else if (_cardBoardSceneCtrl.NowSelcetActive && _cardBoardSceneCtrl.NowSelcetArmoured && _skinInfo.IsUseArmouredLv2D)
		{
			_moveHero = _cardBoardSceneCtrl.GetSpineHero().transform;
			if (_model.SkinPositionScaleInfoDic.ContainsKey(_model.SkinId) && (double)_model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).armouredSpineScale >= 0.3)
			{
				SliderBar.value = _model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).armouredSpineScale;
			}
			else
			{
				SliderBar.value = _skinInfo.ArmouredSpineScaleSy.x;
			}
		}
		else if (!_cardBoardSceneCtrl.NowSelcetActive && _cardBoardSceneCtrl.NowSelcetArmoured)
		{
			_moveHero = _mainSceneCtrl.CardPainting.transform;
			if (_model.SkinPositionScaleInfoDic.ContainsKey(_model.SkinId) && (double)_model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).armouredScale >= 0.3)
			{
				SliderBar.value = _model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).armouredScale;
			}
			else
			{
				SliderBar.value = _skinInfo.ArmouredScaleSy.x;
			}
		}
		else
		{
			_moveHero = _mainSceneCtrl.CardPainting.transform;
			if (_model.SkinPositionScaleInfoDic.ContainsKey(_model.SkinId) && (double)_model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).commonScale >= 0.3)
			{
				SliderBar.value = _model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).commonScale;
			}
			else
			{
				SliderBar.value = _skinInfo.PaintingScaleSY.x;
			}
		}
		CroodText.text = string.Format(HotBehaviour.LANG("1653"), (int)_moveHero.localPosition.x, (int)_moveHero.localPosition.y);
		ScaleNumber.text = (int)(SliderBar.value * 100f + 0.5f)/*cast due to constrained. prefix*/ + "%";
	}

	public void RevertBgPanel()
	{
		IsShowAdjustment = false;
		BgChangePanel.SetActive(value: true);
		PositionAdjustment.SetActive(value: false);
		CardBoardSceneCtrl.RefreshClickRolePainting(_model.CardId, _model.SkinId, _cardBoardSceneCtrl.NowSelcetArmoured, _cardBoardSceneCtrl.NowSelcetActive, _cardBoardSceneCtrl.CardPainting, _cardBoardSceneCtrl.HeroSpine);
	}

	public void ResetCustomPainting()
	{
		CardBoardSceneCtrl.RefreshClickRolePainting(_model.CardId, _model.SkinId, _cardBoardSceneCtrl.NowSelcetArmoured, _cardBoardSceneCtrl.NowSelcetActive, _cardBoardSceneCtrl.CardPainting, _cardBoardSceneCtrl.HeroSpine, isReset: true);
		if ((_cardBoardSceneCtrl.NowSelcetActive && _skinInfo.IsUseLv2D) || (_cardBoardSceneCtrl.NowSelcetActive && _skinInfo.IsUseArmouredLv2D))
		{
			_moveHero = _cardBoardSceneCtrl.GetSpineHero().transform;
		}
		else if (_cardBoardSceneCtrl.NowSelcetArmoured)
		{
			_moveHero = _mainSceneCtrl.CardPainting.transform;
		}
		else
		{
			_moveHero = _mainSceneCtrl.CardPainting.transform;
		}
		SliderBar.onValueChanged.RemoveListener(OnUIAdaptationSliderChange);
		SliderBar.value = Mathf.Round(_moveHero.localScale.x * 100f) / 100f;
		SliderBar.onValueChanged.AddListener(OnUIAdaptationSliderChange);
		ScaleNumber.text = (int)(SliderBar.value * 100f + 0.5f)/*cast due to constrained. prefix*/ + "%";
		CroodText.text = string.Format(HotBehaviour.LANG("1653"), (int)_moveHero.localPosition.x, (int)_moveHero.localPosition.y);
	}

	public void OnClickCustomPainting()
	{
		_cardBoardSceneCtrl.NetChangeRoleOrSkinOrBg(_cardBoardSceneCtrl.NowSelcetModel.SkinId, _chooseBgId, () =>
		{
			Dictionary<string, object> dicSend = new Dictionary<string, object>();
			if (_cardBoardSceneCtrl.NowSelcetActive && !_cardBoardSceneCtrl.NowSelcetArmoured && _skinInfo.IsUseLv2D)
			{
				dicSend.set_Item("coordinateType", (object)0);
			}
			else if (!_cardBoardSceneCtrl.NowSelcetActive && _cardBoardSceneCtrl.NowSelcetArmoured)
			{
				dicSend.set_Item("coordinateType", (object)1);
			}
			else if (_cardBoardSceneCtrl.NowSelcetActive && _cardBoardSceneCtrl.NowSelcetArmoured && _skinInfo.IsUseArmouredLv2D)
			{
				dicSend.set_Item("coordinateType", (object)3);
			}
			else
			{
				dicSend.set_Item("coordinateType", (object)2);
			}
			string value = _moveHero.localPosition.x + ";" + _moveHero.localPosition.y;
			dicSend.set_Item("scale", (object)SliderBar.value);
			dicSend.set_Item("position", (object)value);
			dicSend.set_Item("cardId", (object)_model.CardId);
			dicSend.set_Item("skinId", (object)_model.SkinId);
			RpcClient.inst.RpcWait("main.logic_card.on_changePositionScale", dicSend, (object rst) =>
			{
				if (!_model.SkinPositionScaleInfoDic.ContainsKey(_model.SkinId))
				{
					Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
					Dictionary<string, object> obj = dictionary.get_Item("skin_show_data") as Dictionary<string, object>;
					Debug.LogError(WMJson.Serialize(obj));
					SkinPositionScaleInfo value2 = new SkinPositionScaleInfo(obj);
					_model.SkinPositionScaleInfoDic.Add(_model.SkinId, value2);
				}
				else
				{
					switch ((int)dicSend.get_Item("coordinateType"))
					{
					case 0:
						_model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).isSpineScaleCustom = true;
						_model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).spinePosition = _moveHero.localPosition;
						_model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).spineScale = SliderBar.value;
						break;
					case 1:
						_model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).isArmouredScaleCustom = true;
						_model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).armouredPosition = _moveHero.localPosition;
						_model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).armouredScale = SliderBar.value;
						break;
					case 2:
						_model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).isCommonCustom = true;
						_model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).commonPosition = _moveHero.localPosition;
						_model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).commonScale = SliderBar.value;
						break;
					case 3:
						_model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).isArmouredSpineScaleCustom = true;
						_model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).armouredSpinePosition = _moveHero.localPosition;
						_model.SkinPositionScaleInfoDic.get_Item(_model.SkinId).armouredSpineScale = SliderBar.value;
						break;
					}
				}
				_cardBoardSceneCtrl.OnClickReturnMainscene();
			}, (string ex) =>
			{
				AlertManager.ShowMini(ex.ToString());
			});
		});
	}

	public void ToMainPageOnClick()
	{
		if (IsShowMain)
		{
			OFFIcon.SetActive(value: true);
			OnIcon.SetActive(value: false);
			IsShowMain = false;
			_mainSceneCtrl.OnClickHideUIPanel();
		}
		else
		{
			OFFIcon.SetActive(value: false);
			OnIcon.SetActive(value: true);
			IsShowMain = true;
			_mainSceneCtrl.OnClickShowUIPanel();
		}
	}
}
