using UnityEngine;
using UnityEngine.UI;

public class WorkCardItemCtrl : HotBehaviour
{
	public Image CardBG;

	public Button ClickBtn;

	public RawImage CardFace;

	public Image WorkType;

	public Text PlatFormName;

	public GameObject Select;

	public Text SelectNum;

	public Text FitValue;

	private CallBackInt _onclickBack;

	private CardBaseModel _cardInfo;

	private bool _isShowFitValue;

	public static WorkCardItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Infrastructure/WorkCardItem", -1, string.Empty).GetHotComponent<WorkCardItemCtrl>();
	}

	private void Start()
	{
		ClickBtn.onClick.AddListener(OnClick);
	}

	private void OnDestroy()
	{
		ClickBtn.onClick.RemoveAllListeners();
	}

	public void Show(int cardId, CallBackInt onclickBack, bool isShowFitValue = false)
	{
		_onclickBack = onclickBack;
		_isShowFitValue = isShowFitValue;
		Refresh(cardId);
	}

	public void Refresh(int cardId)
	{
		if (cardId == 0)
		{
			transform.localScale = Vector3.zero;
			return;
		}
		_cardInfo = CardManager.Inst.GetCardByCardId(cardId);
		WMResourcesHelper.LoadTextureToRawImage(CardFace, _cardInfo.SkinInfo.BattleSmallHeadPath, (Texture tex) =>
		{
			CardFace.SetNativeSize();
		});
		WorkType.gameObject.SetActive(value: false);
		FitValue.gameObject.SetActive(_isShowFitValue);
		if (_isShowFitValue)
		{
			int exp = _cardInfo.FitInfo.Exp;
			int num = 600;
			float num2 = (float)exp / (float)num;
			int num3 = Mathf.FloorToInt(num2 * 100f);
			FitValue.text = num3 + "%";
		}
	}

	public void ShowWorkType(bool isSelfPlatform)
	{
		if (isSelfPlatform)
		{
			WorkType.gameObject.SetActive(value: false);
		}
		else if (InfrastructController.Inst.infrastructDataModel.cardDutyDic.ContainsKey(_cardInfo.CardId))
		{
			PlatformType platformType = InfrastructController.Inst.infrastructDataModel.cardDutyDic.get_Item(_cardInfo.CardId);
			WMResourcesHelper.LoadSpriteToImage(WorkType, "InfrastructureMainScene", "jj-pt" + (int)platformType);
			PlatFormName.text = InfrastructController.Inst.GetPlatformData(platformType).PlatformConfig.get_Item("name");
		}
	}

	public void OnClick()
	{
		if (_onclickBack != null)
		{
			_onclickBack(_cardInfo.CardId);
		}
	}

	public void ChangeSelect(bool isShow, int index = 0)
	{
		Select.SetActive(isShow);
		SelectNum.gameObject.SetActive(index != 0);
		if (index != 0)
		{
			SelectNum.text = index.ToString();
		}
	}
}
