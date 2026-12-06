using UnityEngine;
using UnityEngine.UI;

public class SupportCardItemCtrl : HotBehaviour
{
	public Text Level;

	public Image EliteImage;

	public RawImage CardFace;

	public GameObject Select;

	public GameObject Bg;

	public GameObject EmptyBg;

	public Empty4Raycast Raycast;

	public Image Frame;

	public Image ArmySoldierIcon;

	private int _stars;

	private ArmySoldier _armySoldier;

	private int _cardId;

	private CallBackInt _onClickSelect;

	public static SupportCardItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/PersonalInfo/SupportCardItem", -1, string.Empty).GetHotComponent<SupportCardItemCtrl>();
	}

	public void Show(int cardId, int skinId, int level, int elite, int stars, ArmySoldier armySoldier, CallBackInt onClickSelect = null)
	{
		_cardId = cardId;
		_onClickSelect = onClickSelect;
		_stars = stars;
		_armySoldier = armySoldier;
		RefreshCardFace(cardId, skinId);
		RefreshLevelAndElite(level, elite);
		if (onClickSelect != null)
		{
			Button component = GetComponent<Button>();
			component.onClick.RemoveAllListeners();
			component.onClick.AddListener(OnClick);
		}
		WMResourcesHelper.LoadSpriteToImage(ArmySoldierIcon, "SoldierType", "trial_card_type_" + (int)_armySoldier);
		ArmySoldierIcon.SetNativeSize();
		ArmySoldierIcon.gameObject.SetActive(value: true);
		LogicUtils.RefreshCardRarityLineColor(Frame, _stars);
		Frame.gameObject.SetActive(value: true);
		Raycast.raycastTarget = onClickSelect != null;
	}

	public void ShowEmpty()
	{
		Frame.gameObject.SetActive(value: false);
		ArmySoldierIcon.gameObject.SetActive(value: false);
		Level.gameObject.SetActive(value: false);
		Bg.SetActive(value: false);
		EmptyBg.SetActive(value: true);
		Raycast.raycastTarget = false;
	}

	public void Refresh(int cardId, int skinId, int level, int elite)
	{
		_cardId = cardId;
		Bg.SetActive(value: true);
		RefreshCardFace(cardId, skinId);
		RefreshLevelAndElite(level, elite);
		CardBaseModel cardBaseModel = CardManager.Inst.DicCardIdCards.get_Item(_cardId);
		WMResourcesHelper.LoadSpriteToImage(ArmySoldierIcon, "SoldierType", "trial_card_type_" + (int)cardBaseModel.ArmySoldier);
		ArmySoldierIcon.SetNativeSize();
		ArmySoldierIcon.gameObject.SetActive(value: true);
		LogicUtils.RefreshCardRarityLineColor(Frame, cardBaseModel.Stars);
		Frame.gameObject.SetActive(value: true);
		Raycast.raycastTarget = true;
	}

	public void RefreshEmpty()
	{
		Frame.gameObject.SetActive(value: false);
		ArmySoldierIcon.gameObject.SetActive(value: false);
		CardFace.gameObject.SetActive(value: false);
		EliteImage.gameObject.SetActive(value: false);
		Level.gameObject.SetActive(value: false);
		Bg.SetActive(value: false);
		EmptyBg.SetActive(value: true);
		Raycast.raycastTarget = false;
	}

	private void RefreshCardFace(int cardId, int skinId)
	{
		WMResourcesHelper.LoadTextureToRawImage(CardFace, "CardFace/zqbd-tx/zqbd-tx-" + cardId + "_" + skinId + ".png", (Texture tex) =>
		{
			CardFace.SetNativeSize();
		});
	}

	private void RefreshLevelAndElite(int level, int elite)
	{
		Level.text = string.Format(HotBehaviour.LANG("1639"), level);
		Level.gameObject.SetActive(value: true);
		if (elite > 0)
		{
			WMResourcesHelper.LoadSpriteToImage(EliteImage, "CardAttribute", StringConcatCache.GetEliteImgName(elite));
			EliteImage.SetNativeSize();
		}
		else
		{
			EliteImage.gameObject.SetActive(value: false);
		}
	}

	public void ChangeSelect(bool isShow)
	{
		Select.SetActive(isShow);
	}

	private void OnClick()
	{
		if (_onClickSelect != null)
		{
			_onClickSelect(_cardId);
		}
	}
}
