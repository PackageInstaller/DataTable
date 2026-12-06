using UnityEngine;
using UnityEngine.UI;

public class TargetCardItemCtrl : HotBehaviour
{
	public Toggle CardToggle;

	public RawImage CardFace;

	public Image SoldierType;

	public Text CardName;

	public Image RarityLine;

	public GameObject SelectObj;

	public GameObject ChooseObj;

	private int _cardId;

	private CallBackInt _onCardClick;

	private bool _isSelected;

	public static TargetCardItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/DrawCard/GachaPanel/TargetCardItem.prefab", -1, string.Empty).GetHotComponent<TargetCardItemCtrl>();
	}

	public void Init(int cardId, CallBackInt onCardClick)
	{
		_cardId = cardId;
		_onCardClick = onCardClick;
		CardBaseModel cardBaseModel = new CardBaseModel().InitStaticModel(cardId, 0, 1);
		string path = "Textures/CardFace/zqbd-tx/zqbd-tx-" + cardBaseModel.CardId + "_" + cardBaseModel.SkinId + ".png";
		WMResourcesHelper.LoadTextureToRawImage(CardFace, path, (Texture tex) =>
		{
			CardFace.SetNativeSize();
		});
		CardName.text = cardBaseModel.EliteStaticInfo.NumberBasic;
		WMResourcesHelper.LoadSpriteToImage(SoldierType, "SoldierType", "trial_card_type_" + (int)cardBaseModel.ArmySoldier);
		LogicUtils.RefreshCardImageLineColor(RarityLine, cardBaseModel.Stars);
		CardToggle.onValueChanged.AddListener(OnCardToggle);
		CardToggle.isOn = false;
		SelectObj.SetActive(value: false);
		ChooseObj.SetActive(value: false);
	}

	public void OnCardToggle(bool isOn)
	{
		if (isOn == _isSelected)
		{
			return;
		}
		_isSelected = isOn;
		if (isOn)
		{
			if (_onCardClick != null)
			{
				_onCardClick(_cardId);
			}
			ChooseObj.SetActive(value: true);
		}
		else
		{
			ChooseObj.SetActive(value: false);
		}
	}

	public void SetSelectObj(bool isSelect)
	{
		SelectObj.SetActive(isSelect);
	}
}
