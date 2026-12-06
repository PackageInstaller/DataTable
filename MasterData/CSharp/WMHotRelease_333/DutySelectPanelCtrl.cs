using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DutySelectPanelCtrl : HotBehaviour
{
	public GameObject Group;

	public RawImage CardItemImg;

	public Text CardName;

	public GameObject[] Skill;

	public Text[] SkillName;

	public Text[] SkillDesc;

	public Text WorkPlace;

	public GameObject CardInfo;

	public GameObject ShowInfo;

	public Text NowPlatform;

	public Image StateImg;

	public Text StateText;

	public GameObject SkillTitle;

	public Text FitValue;

	public RectTransform FitFillRect;

	private PlatformBaseData _platformData;

	private int _platformChildId = -1;

	private Dictionary<int, WorkCardItemCtrl> _cardDic = new Dictionary<int, WorkCardItemCtrl>();

	private Dictionary<int, int> _selectCardDic = new Dictionary<int, int>();

	private Dictionary<int, int> _oldSelectCardDic = new Dictionary<int, int>();

	private int _maxCanWorkNum;

	private UIItemPoolComponentV2 _itemPool;

	private void Awake()
	{
		_itemPool = new UIItemPoolComponentV2(CreateCardItem);
	}

	private void OnDestroy()
	{
		_itemPool.Clear();
	}

	private WorkCardItemCtrl CreateCardItem()
	{
		return WorkCardItemCtrl.GetItem(Group);
	}

	public static DutySelectPanelCtrl Show()
	{
		if (InfrasMainScenceCtrl.inst.dutySelectPanelCtrl == null)
		{
			DutySelectPanelCtrl dutySelectPanelCtrl = LogicUtils.AddChild<DutySelectPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Infrastructure/DutySelectPanel.prefab", -1, string.Empty);
			InfrasMainScenceCtrl.inst.dutySelectPanelCtrl = dutySelectPanelCtrl;
			return dutySelectPanelCtrl;
		}
		DutySelectPanelCtrl dutySelectPanelCtrl2 = InfrasMainScenceCtrl.inst.dutySelectPanelCtrl;
		dutySelectPanelCtrl2.transform.localScale = Vector3.one;
		dutySelectPanelCtrl2.transform.SetAsLastSibling();
		ScrollRect componentInChildren = dutySelectPanelCtrl2.gameObject.GetComponentInChildren<ScrollRect>();
		componentInChildren.verticalNormalizedPosition = 1f;
		return dutySelectPanelCtrl2;
	}

	public void Init(PlatformType platformType, int platformChildId = -1)
	{
		ShowInfo.SetActive(value: true);
		CardInfo.SetActive(value: false);
		CancelNewPlatSelect();
		_platformData = InfrastructController.Inst.GetPlatformData(platformType);
		_platformChildId = platformChildId;
		NowPlatform.text = _platformData.PlatformConfig.get_Item("name") + string.Format("LV.{0}", _platformData.Lv.ToString("00"));
		Dictionary<int, PlatformDutyPosInfo> dictionary = ((_platformChildId != -1) ? _platformData.ChildDataDic.get_Item(platformChildId).DutyPosInfos : _platformData.DutyPosInfo);
		_maxCanWorkNum = 0;
		foreach (PlatformDutyPosInfo value in dictionary.Values)
		{
			if (value.IsUnlock)
			{
				_maxCanWorkNum++;
			}
			if (value.IsUnlock && value.CardId != 0)
			{
				_selectCardDic.Add(value.PosId, value.CardId);
				_oldSelectCardDic.Add(value.PosId, value.CardId);
			}
		}
		LoadCardItem();
		foreach (KeyValuePair<int, int> item in _selectCardDic)
		{
			if (_cardDic.ContainsKey(item.Value))
			{
				_cardDic.get_Item(item.Value).ChangeSelect(isShow: true, item.Key);
			}
		}
	}

	public void LoadCardItem()
	{
		_itemPool.RecycleAll();
		_cardDic.Clear();
		List<int> defaultSortCardList = GetDefaultSortCardList();
		foreach (int item in defaultSortCardList)
		{
			WorkCardItemCtrl workCardItemCtrl = _itemPool.GetObject() as WorkCardItemCtrl;
			workCardItemCtrl.Show(item, ClickBackSelect, isShowFitValue: true);
			workCardItemCtrl.ShowWorkType(_selectCardDic.ContainsValue(item));
			_cardDic.Add(item, workCardItemCtrl);
		}
	}

	private void CancelNewPlatSelect()
	{
		foreach (int value in _selectCardDic.Values)
		{
			_cardDic.get_Item(value).ChangeSelect(isShow: false);
		}
		_selectCardDic.Clear();
		_oldSelectCardDic.Clear();
	}

	public void ClickBackSelect(int cardId)
	{
		ShowCardInfo(cardId);
		if (InfrastructController.Inst.infrastructDataModel.cardDutyDic.ContainsKey(cardId) && !_oldSelectCardDic.ContainsValue(cardId))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2199"));
			return;
		}
		bool flag = false;
		int num = 0;
		foreach (KeyValuePair<int, int> item in _selectCardDic)
		{
			if (item.Value == cardId)
			{
				flag = true;
				num = item.Key;
				break;
			}
		}
		if (flag)
		{
			_selectCardDic.Remove(num);
			_cardDic.get_Item(cardId).ChangeSelect(isShow: false);
			return;
		}
		for (int i = 1; i <= _maxCanWorkNum; i++)
		{
			if (!_selectCardDic.ContainsKey(i))
			{
				num = i;
				break;
			}
		}
		if (num != 0)
		{
			_selectCardDic.Add(num, cardId);
			_cardDic.get_Item(cardId).ChangeSelect(isShow: true, num);
		}
	}

	public void ShowCardInfo(int cardId)
	{
		CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(cardId);
		CardInfo.SetActive(value: true);
		ShowInfo.SetActive(value: false);
		CardName.text = cardByCardId.EliteStaticInfo.NumberBasic;
		WMResourcesHelper.LoadTextureToRawImage(CardItemImg, cardByCardId.SkinInfo.BattleSmallHeadPath, (Texture tex) =>
		{
			CardItemImg.SetNativeSize();
		});
		PlatformType cardState = PlatformType.No;
		if (InfrastructController.Inst.infrastructDataModel.cardDutyDic.ContainsKey(cardId))
		{
			cardState = InfrastructController.Inst.infrastructDataModel.cardDutyDic.get_Item(cardId);
		}
		SetCardState(cardState);
		int exp = cardByCardId.FitInfo.Exp;
		int num = 600;
		float num2 = (float)exp / (float)num;
		int num3 = Mathf.FloorToInt(num2 * 100f);
		FitValue.text = num3 + "%";
		FitFillRect.sizeDelta = new Vector2(204 * exp / 1800, FitFillRect.sizeDelta.y);
	}

	public void SetCardState(PlatformType cardWorkType)
	{
		switch (cardWorkType)
		{
		case PlatformType.No:
			StateText.text = HotBehaviour.LANG("1464");
			WMResourcesHelper.LoadSpriteToImage(StateImg, "InfrastructureMainScene", "ui-zbtp-5");
			WorkPlace.text = string.Empty;
			break;
		case PlatformType.Dormitory:
			StateText.text = HotBehaviour.LANG("1460");
			WMResourcesHelper.LoadSpriteToImage(StateImg, "InfrastructureMainScene", "ui-zbtp-1");
			WorkPlace.text = InfrastructController.Inst.GetPlatformData(cardWorkType).PlatformConfig.get_Item("name");
			break;
		default:
			StateText.text = HotBehaviour.LANG("1462");
			WMResourcesHelper.LoadSpriteToImage(StateImg, "InfrastructureMainScene", "ui-zbtp-3");
			WorkPlace.text = InfrastructController.Inst.GetPlatformData(cardWorkType).PlatformConfig.get_Item("name");
			break;
		}
	}

	public void OnClickChange()
	{
		SendWok();
		OnClickClose();
	}

	private void SendWok()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("platformId", (object)(int)_platformData.TypeId);
		dictionary.set_Item("dutyCard", (object)_selectCardDic);
		if (_platformChildId != -1)
		{
			dictionary.set_Item("childId", (object)_platformChildId);
		}
		RpcClient.inst.RpcWait("main.logic_new_infrastructure.on_change_dutyCard", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	public void OnClickClose()
	{
		transform.localScale = Vector3.zero;
	}

	public static List<int> GetRecommendCard(int needRecommendNum)
	{
		int num = 0;
		List<int> list = new List<int>();
		foreach (int key in CardManager.Inst.DicCardIdCards.Keys)
		{
			if (num >= needRecommendNum)
			{
				break;
			}
			if (!LogicCache.DicCardCommanderConfig.ContainsKey(key) && !InfrastructController.Inst.infrastructDataModel.cardDutyDic.ContainsKey(key) && !list.Contains(key))
			{
				list.Add(key);
				num++;
			}
		}
		return list;
	}

	public List<int> GetDefaultSortCardList()
	{
		List<int> list = new List<int>();
		Dictionary<int, PlatformDutyPosInfo> dictionary = ((_platformChildId != -1) ? _platformData.ChildDataDic.get_Item(_platformChildId).DutyPosInfos : _platformData.DutyPosInfo);
		foreach (PlatformDutyPosInfo value in dictionary.Values)
		{
			if (value.IsUnlock && value.CardId != 0 && !list.Contains(value.CardId))
			{
				list.Add(value.CardId);
			}
		}
		foreach (int key in CardManager.Inst.DicCardIdCards.Keys)
		{
			if (!LogicCache.DicCardCommanderConfig.ContainsKey(key) && !list.Contains(key))
			{
				list.Add(key);
			}
		}
		return list;
	}
}
