using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardItemV3Ctrl : HotBehaviour
{
	public RawImage CardFace;

	public Image Frame;

	public Text Name;

	public Text Lv;

	public Image ArmySoldierIcon;

	public WmCommonButton WmBtn;

	public Image EliteImage;

	public List<GameObject> SpecifyPointList;

	public GameObject[] PotenIconArr;

	public Transform RedPostion;

	private int _cardId;

	private bool _potenUp;

	private bool _eliteUp;

	private bool _skillUp;

	private CallBackInt _onClick;

	public CardBaseModel CardModel { get; private set; }

	private void OnEnable()
	{
		ClientCache.GetCardDataContainer().OnOneCardRefreshed += RefreshLvAndElite;
	}

	private void OnDisable()
	{
		ClientCache.GetCardDataContainer().OnOneCardRefreshed -= RefreshLvAndElite;
	}

	private void Start()
	{
		WmBtn.onClick.AddListener(OnPointerUp);
	}

	private void Destory()
	{
		WmBtn.onClick.RemoveAllListeners();
	}

	public static CardItemV3Ctrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Card/CardItemV3.prefab", -1, string.Empty).GetHotComponent<CardItemV3Ctrl>();
	}

	public void ShowCard(CardBaseModel cardInfo, CallBackInt onClick)
	{
		RedPoint.Show(RedPostion);
		CardModel = cardInfo;
		_onClick = onClick;
		_cardId = cardInfo.CardId;
		Name.text = cardInfo.EliteStaticInfo.NumberBasic;
		Name.gameObject.SetActive(value: true);
		RefreshLevel();
		RefreshElite();
		WMResourcesHelper.LoadSpriteToImage(ArmySoldierIcon, "SoldierType", StringConcatCache.GetArmySoldierImgName(cardInfo.ArmySoldier));
		ArmySoldierIcon.SetNativeSize();
		ArmySoldierIcon.gameObject.SetActive(value: true);
		string path = "Textures/CardBookFace/dyjm-dy-" + cardInfo.CardId + "_" + cardInfo.SkinId + ".png";
		WMResourcesHelper.LoadTextureToRawImage(CardFace, path, (Texture rst) =>
		{
			CardFace.SetNativeSize();
		});
		LogicUtils.RefreshCardRarityLineColor(Frame, cardInfo.Stars);
		int armySpecify = (int)cardInfo.ArmySpecify;
		for (int num = 0; num < SpecifyPointList.Count; num++)
		{
			SpecifyPointList.get_Item(num).SetActive(num <= armySpecify);
		}
		if (cardInfo.Potential <= PotenIconArr.Length)
		{
			for (int num2 = 0; num2 < cardInfo.Potential; num2++)
			{
				PotenIconArr[num2].SetActive(value: true);
			}
			for (int num3 = cardInfo.Potential; num3 < PotenIconArr.Length; num3++)
			{
				PotenIconArr[num3].SetActive(value: false);
			}
		}
		else
		{
			Debug.LogError("当前卡牌潜能超出上限：" + cardInfo.CardId);
		}
	}

	public void ShowRedPoint(bool isNewCard, bool isnewMaterial, bool canUp)
	{
		bool active = canUp || isNewCard || isnewMaterial;
		RedPostion.gameObject.SetActive(active);
	}

	public void RefreshLvAndElite(int cardId, object obj)
	{
		if (_cardId == cardId)
		{
			CardModel = obj as CardBaseModel;
			RefreshLevel();
			RefreshElite();
		}
	}

	private void RefreshLevel()
	{
		Lv.text = string.Format(HotBehaviour.LANG("1639"), CardModel.Level.ToString());
	}

	private void RefreshElite()
	{
		if (CardModel.Elite > 0)
		{
			EliteImage.transform.parent.gameObject.SetActive(value: true);
			WMResourcesHelper.LoadSpriteToImage(EliteImage, "CardAttribute", StringConcatCache.GetEliteImgName(CardModel.Elite));
			EliteImage.SetNativeSize();
		}
		else
		{
			EliteImage.transform.parent.gameObject.SetActive(value: false);
		}
	}

	public void OnPointerUp()
	{
		if (_onClick != null)
		{
			_onClick(_cardId);
		}
	}
}
