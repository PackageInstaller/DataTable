using System.Collections.Generic;
using UnityEngine;

public class ChangeRolePanelCtrl : HotBehaviour
{
	public ChangeOrderingMethodBtnCtrl LevelBtn;

	public ChangeOrderingMethodBtnCtrl StarBtn;

	public ChangeOrderingMethodBtnCtrl GetTimeBtn;

	public ChangeOrderingMethodBtnCtrl ArmySoldierBtn;

	public GameObject ContentGrid;

	public Transform HideHighLightParent;

	public GameObject NewBgRedPoint;

	private GameObject _hilight;

	private CardSort _cardSort;

	private List<CardBaseModel> _haveCardModels = new List<CardBaseModel>();

	private List<int> _haveCardIds = new List<int>();

	private Dictionary<int, Transform> _dicShowCards = new Dictionary<int, Transform>();

	private CardBoardSceneCtrl _cardBoardSceneCtrl;

	private List<int> _levelSortCondition = new List<int> { 0, 1, 14, 10 };

	private static int param1;

	private static int param2;

	public static ChangeRolePanelCtrl Show(Transform parent)
	{
		ChangeRolePanelCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/CardMainScene/ChangeRolePanel.prefab", -1, string.Empty).GetHotComponent<ChangeRolePanelCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init(CardBoardSceneCtrl cardBoardSceneCtrl)
	{
		_cardBoardSceneCtrl = cardBoardSceneCtrl;
		RedPoint.Show(NewBgRedPoint.transform);
		NewBgRedPoint.SetActive(value: false);
		_cardSort = new CardSort();
		IEnumerator<KeyValuePair<int, CardBaseModel>> enumerator = CardManager.Inst.DicCardIdCards.GetEnumerator();
		while (enumerator.MoveNext())
		{
			int cardId = enumerator.Current.Value.CardId;
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(cardId);
			if (readOnlyDictionary.get_Item("is_open") == "0")
			{
				continue;
			}
			PaintingItemCtrl paintingItemCtrl = PaintingItemCtrl.Show(ContentGrid, enumerator.Current.Value, (PaintingItemCtrl paintingItemCtrl2) =>
			{
				int cardId2 = paintingItemCtrl2.CardModel.CardId;
				if (_cardBoardSceneCtrl.NowSelcetModel.CardId != cardId2)
				{
					OnSelectCard(paintingItemCtrl2);
					RefreshRolePainting(cardId2);
				}
			});
			if (_cardBoardSceneCtrl.NowSelcetModel.CardId == cardId)
			{
				OnSelectCard(paintingItemCtrl);
			}
			_haveCardIds.Add(cardId);
			_haveCardModels.Add(enumerator.Current.Value);
			_dicShowCards.Add(cardId, paintingItemCtrl.transform);
		}
		LevelBtn.Init(OnClickSortByLevel, OnClickSortByLevelDual);
		StarBtn.Init(OnClickSortByStar, OnClickSortByStarDual);
		GetTimeBtn.Init(OnClickSortByGetTime, OnClickSortByGetTimeDual);
		ArmySoldierBtn.Init(OnClickSortByArmySoldier, OnClickSortByArmySoldierDual);
		LevelBtn.BtnToggle.isOn = true;
	}

	private void OnSelectCard(PaintingItemCtrl card)
	{
		if (_hilight == null)
		{
			_hilight = LogicUtils.AddGameObjectChild(HideHighLightParent, "ScenePrefabs/Card/CardHighLightForPaintingScene.prefab", -1, string.Empty);
		}
		_hilight.transform.SetParent(card.transform);
		_hilight.transform.localPosition = Vector3.zero;
	}

	private void RefreshRolePainting(int newCardId)
	{
		_cardBoardSceneCtrl.NowSelcetModel = CardManager.Inst.GetCardByCardId(newCardId);
		_cardBoardSceneCtrl.RefreshCardShow();
	}

	public void OnClickChangeRole()
	{
		_cardBoardSceneCtrl.NetChangeRoleOrSkinOrBg(_cardBoardSceneCtrl.NowSelcetModel.SkinId, LocalPlayer.inst.model.bgSelectId, () =>
		{
			_cardBoardSceneCtrl.OnClickReturnMainscene();
		});
	}

	public void LoadChangeSkinPanel()
	{
		_cardBoardSceneCtrl.LoadChangeSkinPanel();
	}

	public void LoadChangeBgPanel()
	{
		_cardBoardSceneCtrl.LoadChangeBgPanel();
	}

	public void OnClickSortLv()
	{
		_cardSort.SortCardId(_haveCardIds, _levelSortCondition);
		for (int i = 0; i < _haveCardIds.Count; i++)
		{
			_dicShowCards.get_Item(_haveCardIds.get_Item(i)).SetSiblingIndex(i);
		}
	}

	public void OnClickSortStar()
	{
		for (int i = 0; i < _haveCardModels.Count; i++)
		{
			_dicShowCards.get_Item(_haveCardModels.get_Item(i).CardId).SetSiblingIndex(i);
		}
	}

	private void OnClickSortByLevel(bool isOn)
	{
		if (isOn)
		{
			SetDescendingParam();
			_haveCardModels.Sort(SortByLevel);
			OnClickSortStar();
		}
	}

	private void OnClickSortByLevelDual()
	{
		SetAscendingParam();
		_haveCardModels.Sort(SortByLevel);
		OnClickSortStar();
	}

	private void OnClickSortByStar(bool isOn)
	{
		if (isOn)
		{
			SetDescendingParam();
			_haveCardModels.Sort(SortByStar);
			OnClickSortStar();
		}
	}

	private void OnClickSortByStarDual()
	{
		SetAscendingParam();
		_haveCardModels.Sort(SortByStar);
		OnClickSortStar();
	}

	private void OnClickSortByGetTime(bool isOn)
	{
		if (isOn)
		{
			SetDescendingParam();
			_haveCardModels.Sort(SortByGetTime);
			OnClickSortStar();
		}
	}

	private void OnClickSortByGetTimeDual()
	{
		SetAscendingParam();
		_haveCardModels.Sort(SortByGetTime);
		OnClickSortStar();
	}

	private void OnClickSortByArmySoldier(bool isOn)
	{
		if (isOn)
		{
			SetDescendingParam();
			_haveCardModels.Sort(SortByArmySoldier);
			OnClickSortStar();
		}
	}

	private void OnClickSortByArmySoldierDual()
	{
		SetAscendingParam();
		_haveCardModels.Sort(SortByArmySoldier);
		OnClickSortStar();
	}

	private void SetAscendingParam()
	{
		param1 = -1;
		param2 = 1;
	}

	public static void SetDescendingParam()
	{
		param1 = 1;
		param2 = -1;
	}

	private int SortByLevel(CardBaseModel a, CardBaseModel b)
	{
		if (a.Level < b.Level)
		{
			return param1;
		}
		if (a.Level > b.Level)
		{
			return param2;
		}
		if (a.Elite < b.Elite)
		{
			return param1;
		}
		if (a.Elite > b.Elite)
		{
			return param2;
		}
		if (a.Stars < b.Stars)
		{
			return param1;
		}
		if (a.Stars > b.Stars)
		{
			return param2;
		}
		if (a.CardId < b.CardId)
		{
			return -1;
		}
		return 1;
	}

	public static int SortByStar(CardBaseModel a, CardBaseModel b)
	{
		if (a.Stars < b.Stars)
		{
			return param1;
		}
		if (a.Stars > b.Stars)
		{
			return param2;
		}
		if (a.Elite < b.Elite)
		{
			return param1;
		}
		if (a.Elite > b.Elite)
		{
			return param2;
		}
		if (a.Level < b.Level)
		{
			return param1;
		}
		if (a.Level > b.Level)
		{
			return param2;
		}
		if (a.CardId < b.CardId)
		{
			return -1;
		}
		return 1;
	}

	private int SortByGetTime(CardBaseModel a, CardBaseModel b)
	{
		if (a.GetTime < b.GetTime)
		{
			return param1;
		}
		if (a.GetTime > b.GetTime)
		{
			return param2;
		}
		if (a.Stars < b.Stars)
		{
			return param1;
		}
		if (a.Stars > b.Stars)
		{
			return param2;
		}
		if (a.Elite < b.Elite)
		{
			return param1;
		}
		if (a.Elite > b.Elite)
		{
			return param2;
		}
		if (a.Level < b.Level)
		{
			return param1;
		}
		if (a.Level > b.Level)
		{
			return param2;
		}
		if (a.CardId < b.CardId)
		{
			return -1;
		}
		return 1;
	}

	private int SortByArmySoldier(CardBaseModel a, CardBaseModel b)
	{
		if (a.ArmySoldier < b.ArmySoldier)
		{
			return param1;
		}
		if (a.ArmySoldier > b.ArmySoldier)
		{
			return param2;
		}
		if (a.Stars < b.Stars)
		{
			return param1;
		}
		if (a.Stars > b.Stars)
		{
			return param2;
		}
		if (a.Elite < b.Elite)
		{
			return param1;
		}
		if (a.Elite > b.Elite)
		{
			return param2;
		}
		if (a.Level < b.Level)
		{
			return param1;
		}
		if (a.Level > b.Level)
		{
			return param2;
		}
		if (a.CardId < b.CardId)
		{
			return -1;
		}
		return 1;
	}

	public static int SortByElite(CardBaseModel a, CardBaseModel b)
	{
		if (a.Elite < b.Elite)
		{
			return param1;
		}
		if (a.Elite > b.Elite)
		{
			return param2;
		}
		if (a.Stars < b.Stars)
		{
			return param1;
		}
		if (a.Stars > b.Stars)
		{
			return param2;
		}
		if (a.Level < b.Level)
		{
			return param1;
		}
		if (a.Level > b.Level)
		{
			return param2;
		}
		if (a.CardId < b.CardId)
		{
			return -1;
		}
		return 1;
	}

	public static int SortByStarAndCardId(CardBaseModel a, CardBaseModel b)
	{
		if (a.Stars < b.Stars)
		{
			return param1;
		}
		if (a.Stars > b.Stars)
		{
			return param2;
		}
		if (a.CardId < b.CardId)
		{
			return -1;
		}
		return 1;
	}
}
