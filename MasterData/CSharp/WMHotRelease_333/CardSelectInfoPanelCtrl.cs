using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardSelectInfoPanelCtrl : WMBaseDialog
{
	public GameObject CardSelect;

	public GameObject NotOwnedCards;

	public VerticalLayoutGroup NotOwnedCardsVLG;

	public GameObject OwnedCards;

	public VerticalLayoutGroup OwnedCardsVLG;

	public GameObject CardContentLine;

	public Transform NotOwnedCardAnchor;

	public GridLayoutGroup NotOwnedCardGLG;

	public Transform OwnedCardAnchor;

	public GridLayoutGroup OwnedCardGLG;

	public RectTransform CardSelectContentRectTrans;

	public VerticalLayoutGroup CardSelectContentVLG;

	public GameObject CardInfo;

	public RawImage CardSkinImg;

	public Image CardSoldierImg;

	public Image CardStarsImg;

	public Image EliteImage;

	public Text CodeNameText;

	public Text TipsText;

	public Text DescText;

	private int _resId;

	private int _curCardId;

	private CallBackVoid _onCloseCb;

	private string[] _cardIdStrArr;

	private string[] _isUseCardPool;

	public static CardSelectInfoPanelCtrl Show(int resId, CallBackVoid onCloseCb, int poolId = 0, string[] isUseCardPool = null)
	{
		CardSelectInfoPanelCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Storage/CardSelectInfoPanel", -1, string.Empty).GetHotComponent<CardSelectInfoPanelCtrl>();
		Common.InitFullRect(hotComponent.transform);
		hotComponent.Init(resId, onCloseCb, poolId, isUseCardPool);
		return hotComponent;
	}

	private void Init(int resId, CallBackVoid onCloseCb, int poolId = 0, string[] isUseCardPool = null)
	{
		_resId = resId;
		_onCloseCb = onCloseCb;
		_isUseCardPool = isUseCardPool;
		if (_isUseCardPool == null)
		{
			string text = LogicCache.DicResInfo.get_Item(resId).get_Item("paras");
			_cardIdStrArr = text.Split(';');
		}
		else
		{
			_cardIdStrArr = isUseCardPool;
		}
		List<CardBaseModel> list = new List<CardBaseModel>();
		List<CardBaseModel> list2 = new List<CardBaseModel>();
		for (int i = 0; i < _cardIdStrArr.Length; i++)
		{
			int num = int.Parse(_cardIdStrArr[i]);
			CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(num, 0, 1, initNew: true);
			if (CardManager.Inst.DicCardIdCards.ContainsKey(num))
			{
				list2.Add(cardByCardId);
			}
			else
			{
				list.Add(cardByCardId);
			}
		}
		ChangeRolePanelCtrl.SetDescendingParam();
		list2.Sort(ChangeRolePanelCtrl.SortByElite);
		list.Sort(ChangeRolePanelCtrl.SortByStarAndCardId);
		CardSelect.SetActive(value: true);
		CardInfo.SetActive(value: false);
		NotOwnedCardAnchor.GetComponent<GridLayoutGroup>().padding.bottom = ((list2.Count <= 0) ? 62 : 0);
		CardContentLine.SetActive(list.Count > 0 && list2.Count > 0);
		NotOwnedCards.SetActive(list.Count > 0);
		OwnedCards.SetActive(list2.Count > 0);
		OwnedCardsVLG.padding.top = (CardContentLine.activeInHierarchy ? (-1) : 0);
		for (int j = 0; j < list.Count; j++)
		{
			CardSelectItemCtrl item = CardSelectItemCtrl.GetItem(NotOwnedCardAnchor);
			item.Init(list.get_Item(j), (object obj) =>
			{
				OnClickCard((CardBaseModel)obj);
			});
		}
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			CardSelectItemCtrl item2 = CardSelectItemCtrl.GetItem(OwnedCardAnchor);
			item2.Init(list2.get_Item(num2), (object obj) =>
			{
				OnClickCard((CardBaseModel)obj);
			});
		}
		StartCoroutine(AdapterHeight());
	}

	private IEnumerator AdapterHeight()
	{
		yield return 0;
		(NotOwnedCardGLG.transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, NotOwnedCardGLG.preferredHeight + 1f);
		(OwnedCardGLG.transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, OwnedCardGLG.preferredHeight + 1f);
		float totalHeight = 0f;
		int childCount;
		if (NotOwnedCards.activeInHierarchy)
		{
			float num = 0f;
			RectTransform areaRootRectTrans = NotOwnedCards.transform as RectTransform;
			childCount = areaRootRectTrans.childCount;
			for (int i = 0; i < childCount; i++)
			{
				RectTransform childRectTrans = areaRootRectTrans.GetChild(i) as RectTransform;
				num += childRectTrans.rect.size.y;
			}
			num += (float)(childCount - 1) * NotOwnedCardsVLG.spacing + (float)NotOwnedCardsVLG.padding.top + (float)NotOwnedCardsVLG.padding.bottom;
			areaRootRectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num);
		}
		if (OwnedCards.activeInHierarchy)
		{
			float num2 = 0f;
			RectTransform areaRootRectTrans = OwnedCards.transform as RectTransform;
			childCount = areaRootRectTrans.childCount;
			for (int j = 0; j < childCount; j++)
			{
				RectTransform childRectTrans = areaRootRectTrans.GetChild(j) as RectTransform;
				num2 += childRectTrans.rect.size.y;
			}
			num2 += (float)(childCount - 1) * OwnedCardsVLG.spacing + (float)OwnedCardsVLG.padding.top + (float)OwnedCardsVLG.padding.bottom;
			areaRootRectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num2);
		}
		childCount = CardSelectContentRectTrans.childCount;
		int childActiveCount = 0;
		for (int k = 0; k < childCount; k++)
		{
			RectTransform childRectTrans = CardSelectContentRectTrans.GetChild(k) as RectTransform;
			if (childRectTrans.gameObject.activeInHierarchy)
			{
				childActiveCount++;
				totalHeight += childRectTrans.rect.size.y;
			}
		}
		totalHeight += (float)(childActiveCount - 1) * CardSelectContentVLG.spacing + (float)CardSelectContentVLG.padding.top + (float)CardSelectContentVLG.padding.bottom;
		float scrollAreaHeight = (CardSelectContentRectTrans.parent as RectTransform).rect.size.y;
		totalHeight = Mathf.Max(totalHeight, scrollAreaHeight);
		CardSelectContentRectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, totalHeight);
	}

	private void OnClickCard(CardBaseModel cardModel)
	{
		_curCardId = cardModel.CardId;
		CardSelect.SetActive(value: false);
		CardInfo.SetActive(value: true);
		WMResourcesHelper.LoadTextureToRawImage(CardSkinImg, "Textures/CardBoardScene/CardSkinItem/pfzst_" + LogicUtils.JoinString(_curCardId.ToString(), cardModel.SkinId.ToString()) + ".png");
		WMResourcesHelper.LoadSpriteToImage(CardSoldierImg, "SoldierType", "soldier_new_type_" + (int)cardModel.ArmySoldier);
		CardSoldierImg.SetNativeSize();
		CodeNameText.text = cardModel.EliteStaticInfo.NumberBasic;
		CodeNameText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Min(CodeNameText.preferredWidth, 200f));
		if (cardModel.Elite > 0)
		{
			WMResourcesHelper.LoadSpriteToImage(EliteImage, "CardAttribute", StringConcatCache.GetEliteImgName(cardModel.Elite));
			EliteImage.SetNativeSize();
		}
		else
		{
			EliteImage.gameObject.SetActive(value: false);
		}
		WMResourcesHelper.LoadSpriteToImage(CardStarsImg, "Storage", "ui-dddy-" + cardModel.Stars);
		if (_isUseCardPool == null)
		{
			TipsText.text = string.Format(HotBehaviour.LANG("1391"), LogicCache.DicResInfo.get_Item(_resId).get_Item("name"), cardModel.EliteStaticInfo.NumberBasic);
		}
		else
		{
			TipsText.gameObject.SetActive(value: false);
		}
		DescText.text = LogicCache.DicCardConfig.get_Item(_curCardId).get_Item("greet");
	}

	private void OnClickPreview()
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(_curCardId);
	}

	private void OnClickCancel()
	{
		CardSelect.SetActive(value: true);
		CardInfo.SetActive(value: false);
	}

	private void OnClickConfirm()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (_isUseCardPool == null)
		{
			dictionary.set_Item("paras", (object)(LogicCache.DicResInfo.get_Item(_resId).get_Item("r_type") + "-" + _resId + "-1"));
			dictionary.set_Item("cardId", (object)_curCardId);
			RpcClient.inst.RpcWait("main.logic_res.on_subRes", dictionary, (object rst) =>
			{
				Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
				ResFinalData data = new ResFinalData
				{
					ResList = (dictionary2.get_Item("resList") as List<object>)
				};
				CommonResSceneCtrl.inst.ShowAll(data, (bool isBoo) =>
				{
					if (_onCloseCb != null)
					{
						_onCloseCb();
					}
					HideDialog();
				}, isDrawCard: false);
			}, (string ex) =>
			{
				AlertManager.ShowMini(ex.ToString());
				Debug.LogError("CardSelectInfoPanelCtrl.OnClickConfirm error: " + ex.ToString());
			});
			return;
		}
		dictionary.set_Item("cardId", (object)_curCardId);
		RpcClient.inst.RpcWait("main.logic_res.on_full_degree_get_Card", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			ResFinalData data = new ResFinalData
			{
				ResList = (dictionary2.get_Item("resList") as List<object>)
			};
			LocalPlayer.inst.model.RefreshPresenterCard(isGet: true);
			CommonResSceneCtrl.inst.ShowAll(data, (bool isBoo) =>
			{
				if (_onCloseCb != null)
				{
					_onCloseCb();
				}
				HideDialog();
			}, isDrawCard: false);
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
			Debug.LogError("CardSelectInfoPanelCtrl.OnClickConfirm error: " + ex.ToString());
		});
	}

	private void OnClickMask()
	{
		HideDialog();
	}
}
