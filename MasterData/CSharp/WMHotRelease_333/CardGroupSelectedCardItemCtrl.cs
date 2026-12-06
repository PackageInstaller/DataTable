using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CardGroupSelectedCardItemCtrl : HotBehaviour
{
	public RawImage CardFace;

	public RawImage CardFace2;

	public Text Name;

	public Text Lv;

	public UIButtonLongPress LongPressBtn;

	public GameObject ForbidUI;

	public GameObject FixedImg;

	public Image EliteImage;

	public GameObject ChoseMask;

	public GameObject FixedIcon;

	public GameObject InTeamIcon;

	public GameObject UseMask;

	public GameObject TryTip;

	private int _cardId;

	public Image Frame;

	public Image ArmySoldierIcon;

	public GameObject FitLvUp;

	public GameObject FriendTip;

	public GameObject ForBidToGoUI;

	private CallBackInt _onClick;

	private CallBackInt _onLongPressClick;

	private float keepTime = 2.5f;

	private float switchDuration = 1f;

	private Sequence _seq;

	private SupportCardData _supportCardData;

	private CallBackBoolobject _onClickField;

	private CallBackBoolobject _onLongPressClickField;

	private bool _isTry;

	private string _LvColor = "<color=#FAF7EF>";

	private bool _duringLongPress;

	public CardBaseModel CardModel { get; private set; }

	public static CardGroupSelectedCardItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/CardGroupV2/CardGroupSelectedCardItem.prefab", -1, string.Empty).GetHotComponent<CardGroupSelectedCardItemCtrl>();
	}

	public void ShowCard(CardBaseModel cardInfo, CallBackInt onClick, CallBackInt onLongPressClick, ScrollRect scrollCtrl, bool isFixed = false)
	{
		CardModel = cardInfo;
		_onClick = onClick;
		_onLongPressClick = onLongPressClick;
		FixedImg.SetActive(isFixed);
		LongPressBtn.TriggerTime = 1f;
		LongPressBtn.LongPressed = OnLongpress;
		LongPressBtn.OnPointerUpCB = OnPointerUp;
		LongPressBtn.SetScrollUI(scrollCtrl);
		RefreshUI();
	}

	public void ShowCardField(CardBaseModel cardModel, CallBackBoolobject onClick, CallBackBoolobject onLongPressClick, ScrollRect scrollCtrl, bool isForbidToGo = false)
	{
		CardModel = cardModel;
		_supportCardData = null;
		_onClickField = onClick;
		_onLongPressClickField = onLongPressClick;
		FixedImg.SetActive(value: false);
		LongPressBtn.TriggerTime = 1f;
		LongPressBtn.LongPressed = OnLongPressField;
		LongPressBtn.LongPressedUpCB = OnLongPressUpField;
		LongPressBtn.OnPointerUpCB = OnPointerUpField;
		LongPressBtn.SetScrollUI(scrollCtrl);
		ForBidToGoUI.SetActive(isForbidToGo);
		RefreshUI();
	}

	public void ShowCardField(SupportCardData supportCardData, CallBackBoolobject onClick, CallBackBoolobject onLongPressClick, ScrollRect scrollCtrl)
	{
		CardModel = supportCardData.CardModel;
		_supportCardData = supportCardData;
		_onClickField = onClick;
		_onLongPressClickField = onLongPressClick;
		FixedImg.SetActive(value: false);
		LongPressBtn.TriggerTime = 1f;
		LongPressBtn.LongPressed = OnLongPressField;
		LongPressBtn.LongPressedUpCB = OnLongPressUpField;
		LongPressBtn.OnPointerUpCB = OnPointerUpField;
		LongPressBtn.SetScrollUI(scrollCtrl);
		_isTry = false;
		RefreshUI();
		if (supportCardData.IsFriend)
		{
			FriendTip.SetActive(value: true);
		}
	}

	public void ShowMopUp(CardBaseModel cardInfo)
	{
		CardModel = cardInfo;
		_isTry = false;
		FitLvUp.SetActive(value: false);
		FixedImg.SetActive(value: false);
		RefreshUI();
		HideName();
	}

	private void RefreshUI()
	{
		if ((object)ChoseMask != null)
		{
			ChoseMask.SetActive(value: false);
		}
		if ((object)UseMask != null)
		{
			UseMask.SetActive(value: false);
		}
		if ((object)TryTip != null)
		{
			TryTip.SetActive(value: false);
		}
		ForbidUI.SetActive(value: false);
		if ((object)FriendTip != null)
		{
			FriendTip.SetActive(value: false);
		}
		_cardId = CardModel.CardId;
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
			Name.resizeTextForBestFit = true;
		}
		Name.transform.parent.gameObject.SetActive(value: true);
		Name.text = CardModel.EliteStaticInfo.NumberBasic;
		LogicUtils.RefreshCardImageLineColor(Frame, CardModel.Stars);
		WMResourcesHelper.LoadSpriteToImage(ArmySoldierIcon, "SoldierType", "trial_card_type_" + (int)CardModel.ArmySoldier);
		RefreshLevel(CardModel.Level, CardModel.Elite);
		SetHeadImg();
	}

	public void HideName()
	{
		Name.transform.parent.gameObject.SetActive(value: false);
	}

	private void SetHeadImg()
	{
		WMResourcesHelper.LoadTextureToRawImage(CardFace, CardModel.SkinInfo.BattleSmallHeadPath, (Texture tex) =>
		{
			string text2 = "zqbd-tx-" + CardModel.CardId + "_" + CardModel.SkinId;
			if (text2 != CardFace.texture.name)
			{
				WMResourcesHelper.LoadTextureToRawImage(CardFace, CardModel.SkinInfo.BattleSmallHeadPath);
			}
		});
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(CardModel.CardId);
		string text = readOnlyDictionary.get_Item("is_exchange_face");
		if (string.IsNullOrEmpty(text) || int.Parse(text) != 1)
		{
			CardFace2.color = new Color(1f, 1f, 1f, 0f);
			CardFace.color = new Color(1f, 1f, 1f, 1f);
			_seq.Pause();
			return;
		}
		Texture texture = WMResources.Load<Texture>($"Textures/CardFace/zqbd-tx/zqbd-tx-{CardModel.CardId}_10{CardModel.SkinId}.png", showErrorIfNotExisted: false);
		if ((bool)texture)
		{
			CardFace2.texture = texture;
			CardFace2.color = new Color(1f, 1f, 1f, 0f);
			CardFace2.gameObject.SetActive(value: true);
			if (_seq == null)
			{
				_seq = DOTween.Sequence();
			}
			_seq.Play();
			_seq.AppendInterval(keepTime);
			_seq.Append(CardFace.DOFade(0f, switchDuration));
			_seq.Join(CardFace2.DOFade(1f, switchDuration));
			_seq.AppendInterval(keepTime);
			_seq.Append(CardFace.DOFade(1f, switchDuration));
			_seq.Join(CardFace2.DOFade(0f, switchDuration));
			_seq.SetLoops(-1);
		}
	}

	public void RefreshLvAndElite(int cardId, object obj)
	{
		if (_cardId == cardId)
		{
			CardModel = obj as CardBaseModel;
			RefreshLevel(CardModel.Level, CardModel.Elite);
		}
	}

	private void OnPointerUp()
	{
		if (_onClick != null)
		{
			_onClick(_cardId);
		}
	}

	private void OnLongpress(float continueTime)
	{
		if (_onLongPressClick != null)
		{
			_onLongPressClick(_cardId);
		}
	}

	public void ShowForbidUI(bool isShow)
	{
		ForbidUI.SetActive(isShow);
	}

	private void OnPointerUpField()
	{
		if (_supportCardData == null)
		{
			if (_onClickField != null)
			{
				_onClickField(_isTry, _cardId);
			}
		}
		else if (_onClickField != null)
		{
			_onClickField(value: false, _supportCardData);
		}
	}

	private void OnLongPressField(float continueTime)
	{
		if (_duringLongPress)
		{
			return;
		}
		if (_supportCardData == null)
		{
			if (_onLongPressClickField != null)
			{
				_onLongPressClickField(_isTry, _cardId);
			}
		}
		else if (_onLongPressClickField != null)
		{
			_onLongPressClickField(value: false, _supportCardData);
		}
		_duringLongPress = true;
	}

	private void OnLongPressUpField()
	{
		_duringLongPress = false;
	}

	public void ShowMask(bool isShow)
	{
		ChoseMask.SetActive(isShow);
	}

	public void ShowFixed(bool isShow)
	{
		FixedIcon.SetActive(isShow);
	}

	public void ShowInTeam(bool isShow)
	{
		InTeamIcon.SetActive(isShow);
	}

	public void ShowUseMask(bool isShow)
	{
		if ((object)UseMask != null)
		{
			UseMask.SetActive(isShow);
		}
		if (isShow)
		{
			LongPressBtn.OnPointerUpCB = () =>
			{
				AlertManager.ShowMini("卡牌已被禁用");
			};
		}
		else
		{
			LongPressBtn.OnPointerUpCB = OnPointerUpField;
		}
	}

	private void OnEnable()
	{
		ClientCache.GetCardDataContainer().OnOneCardRefreshed += OnCardLevelChanged;
	}

	private void OnDisable()
	{
		ClientCache.GetCardDataContainer().OnOneCardRefreshed -= OnCardLevelChanged;
	}

	private void OnCardLevelChanged(int cardId, object obj)
	{
		if (_cardId == cardId)
		{
			CardModel = obj as CardBaseModel;
			RefreshLevel(CardModel.Level, CardModel.Elite);
			SetHeadImg();
		}
	}

	private void RefreshLevel(int level, int elite)
	{
		Lv.text = _LvColor + string.Format(HotBehaviour.LANG("1639"), level) + "</color>";
		if (elite > 0)
		{
			WMResourcesHelper.LoadSpriteToImage(EliteImage, "CardGroupV3", "ui-zy-cj-sx-icon-" + elite);
			EliteImage.SetNativeSize();
		}
		else
		{
			EliteImage.gameObject.SetActive(value: false);
		}
	}

	public void ShowTryTip()
	{
		if ((object)TryTip != null)
		{
			TryTip.SetActive(value: true);
		}
		_isTry = true;
	}

	public void ShowFitLvUp(bool isShow)
	{
		FitLvUp.SetActive(isShow);
	}

	public void ChangeLvColor(bool isBalance)
	{
		_LvColor = ((!isBalance) ? "<color=#FAF7EF>" : "<color=#69ac51>");
	}

	public void HideHead()
	{
		CardFace.texture = null;
		CardFace.gameObject.SetActive(value: false);
		CardModel = null;
	}
}
