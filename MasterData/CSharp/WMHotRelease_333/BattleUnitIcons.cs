using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Spine.Unity;
using UnityEngine;

public class BattleUnitIcons : ITrigger
{
	public enum UnitIconState
	{
		InBattle,
		Substitude,
		Retreat,
		Defeated,
		Rest
	}

	private List<int> _cardIdList = new List<int>();

	private Dictionary<int, int> _sameCardIdRecord = new Dictionary<int, int>();

	private Dictionary<int, BattleUnitIconCtrl> _dicCharacterIconCtrls;

	private Dictionary<int, BattleUnitIconCtrl> _dicFriendIconCtrls;

	private GameObject _charaterIcons;

	private GameObject _friendIcons;

	private MapData _mapData;

	private SkeletonGraphic _dragUnitOnUI;

	private int _nullIndex = -1;

	public static BattleUnitIcons inst
	{
		[CompilerGenerated]
		get
		{
			return BattleUI.inst.battleUnitIconManager;
		}
	}

	public BattleUnitIcons(RectTransform charaterIconsAnchor, RectTransform friendIconsAnchor)
	{
		Init(charaterIconsAnchor, friendIconsAnchor);
		BattleEventSystem.Inst.AddEventListener(4, UpdateIconSortOnUnitDead, this);
		BattleEventSystem.Inst.AddEventListener(118, UpdateIconSortOnUnitEntry, this);
		BattleEventSystem.Inst.AddEventListener(10, UpdateIconOnBattleTurn, this);
	}

	private void Init(RectTransform charaterIconsAnchor, RectTransform friendIconsAnchor)
	{
		_mapData = MapCtrl.inst.mapData;
		_charaterIcons = charaterIconsAnchor.gameObject;
		_friendIcons = friendIconsAnchor.gameObject;
		_dragUnitOnUI = LogicUtils.AddGameObjectChild(charaterIconsAnchor.parent, "ScenePrefabs/Battle/BattleUI/UnitOnUI.prefab", -1, string.Empty).GetComponent<SkeletonGraphic>();
		_dragUnitOnUI.transform.position = Define.HIDE_POS;
		_dragUnitOnUI.transform.localScale = Vector3.one * 0.7f;
		_dragUnitOnUI.skeletonDataAsset = null;
		_dicCharacterIconCtrls = new Dictionary<int, BattleUnitIconCtrl>();
		_dicFriendIconCtrls = new Dictionary<int, BattleUnitIconCtrl>();
		List<CardBaseModel> list = new List<CardBaseModel>();
		if (_mapData.isLockUnits)
		{
			AddMapSetUnitIcon(list);
		}
		else
		{
			if (BaseBattleScene.inst.FromVideo)
			{
				IReadOnlyList<UnitInfo> unitInfo = BattleVideoManager.Inst.Player.GetUnitInfo();
				for (int i = 0; i < unitInfo.Count; i++)
				{
					int cardId = unitInfo.get_Item(i).cardId;
					CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(cardId);
					cardByCardId = CardBaseModel.CheckIntoBattle(_mapData, cardByCardId);
					list.Add(cardByCardId);
				}
			}
			else
			{
				List<int> cardList = CardGroupManager.Inst.DicNormalGroups.get_Item(GameCtrl.inst.BattleTeamId).CardList;
				for (int j = 0; j < cardList.Count; j++)
				{
					int cardId2 = cardList.get_Item(j);
					CardBaseModel cardByCardId2 = CardManager.Inst.GetCardByCardId(cardId2);
					cardByCardId2 = CardBaseModel.CheckIntoBattle(_mapData, cardByCardId2);
					list.Add(cardByCardId2);
				}
				if (_mapData.supportCard != null)
				{
					list.Insert(0, _mapData.supportCard);
				}
			}
			AddMapSetUnitIcon(list);
		}
		for (int k = 0; k < list.Count; k++)
		{
			CardBaseModel cardBaseModel = list.get_Item(k);
			BattleUnitIconCtrl battleUnitIconCtrl = BattleUnitIconCtrl.Show(charaterIconsAnchor, cardBaseModel, _dragUnitOnUI);
			int cardId3 = cardBaseModel.CardId;
			RecordSameCardId(cardId3);
			BaseUnitCtrl unitCtrlByCardId = GetUnitCtrlByCardId(cardId3, _sameCardIdRecord.get_Item(cardId3));
			battleUnitIconCtrl.SetUnitCtrl(unitCtrlByCardId);
			battleUnitIconCtrl.SetIconState(UnitIconState.Substitude);
			if (unitCtrlByCardId != null)
			{
				_dicCharacterIconCtrls.set_Item(unitCtrlByCardId.model.dynamicId, battleUnitIconCtrl);
			}
			else
			{
				_dicCharacterIconCtrls.set_Item(_nullIndex--, battleUnitIconCtrl);
			}
			_cardIdList.Add(cardId3);
		}
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces);
		for (int l = 0; l < allAliveUnitByType.Count; l++)
		{
			int dynamicId = allAliveUnitByType.get_Item(l).model.dynamicId;
			if (_dicCharacterIconCtrls.ContainsKey(dynamicId))
			{
				_dicCharacterIconCtrls.get_Item(dynamicId).SetIconState(UnitIconState.InBattle);
			}
		}
		UpdateCharacterIconsSort();
		_friendIcons.SetActive(value: false);
	}

	private void RecordSameCardId(int cardId)
	{
		if (_sameCardIdRecord.ContainsKey(cardId))
		{
			_sameCardIdRecord.get_Item(cardId)++;
		}
		else
		{
			_sameCardIdRecord.set_Item(cardId, 0);
		}
	}

	private BaseUnitCtrl GetUnitCtrlByCardId(int cardId, int index)
	{
		int num = 0;
		Dictionary<int, BaseUnitCtrl> dicUnits = UnitManager.Inst.DicUnits;
		foreach (KeyValuePair<int, BaseUnitCtrl> item in dicUnits)
		{
			BaseUnitModel model = item.Value.model;
			if (model.cardId == cardId && model.isShowHead)
			{
				if (num == index)
				{
					return item.Value;
				}
				num++;
			}
		}
		return null;
	}

	public BattleUnitIconCtrl GetIconCtrlByCardId(int cardId)
	{
		foreach (KeyValuePair<int, BattleUnitIconCtrl> dicCharacterIconCtrl in _dicCharacterIconCtrls)
		{
			BattleUnitIconCtrl value = dicCharacterIconCtrl.Value;
			if (value.cardBaseModel.CardId == cardId)
			{
				return value;
			}
		}
		return null;
	}

	private void AddMapSetUnitIcon(List<CardBaseModel> cardList)
	{
		List<MapPointUnitData> dicMonsterPoints = MapGridLayout.inst.gridData.dicMonsterPoints;
		for (int i = 0; i < dicMonsterPoints.Count; i++)
		{
			MapPointUnitData mapPointUnitData = dicMonsterPoints.get_Item(i);
			if (!mapPointUnitData.isMonster && mapPointUnitData.needUnitIcon && mapPointUnitData.aiType != AIType.AttackableDecorationBaseAI)
			{
				int lv = ((mapPointUnitData.lv != 0) ? mapPointUnitData.lv : _mapData.recommendLevel);
				int elite = ((mapPointUnitData.elite != -1) ? mapPointUnitData.elite : _mapData.recommendElite);
				CardBaseModel item = new CardBaseModel().InitStaticModel(mapPointUnitData.cardId, elite, lv, mapPointUnitData.skinId);
				cardList.Add(item);
			}
		}
	}

	public void SetIconsClickState(bool canClick)
	{
		foreach (KeyValuePair<int, BattleUnitIconCtrl> dicCharacterIconCtrl in _dicCharacterIconCtrls)
		{
			dicCharacterIconCtrl.Value.SetClickState(canClick);
		}
		foreach (KeyValuePair<int, BattleUnitIconCtrl> dicFriendIconCtrl in _dicFriendIconCtrls)
		{
			dicFriendIconCtrl.Value.SetClickState(canClick);
		}
	}

	public BattleUnitIconCtrl GetIconCtrlByDynamicId(int dynamicId)
	{
		if (_dicCharacterIconCtrls.ContainsKey(dynamicId))
		{
			return _dicCharacterIconCtrls.get_Item(dynamicId);
		}
		return null;
	}

	public void OnBattleFinish()
	{
		BattleEventSystem.Inst.RemoveEventListener(4, UpdateIconSortOnUnitDead, this);
		BattleEventSystem.Inst.RemoveEventListener(118, UpdateIconSortOnUnitEntry, this);
		BattleEventSystem.Inst.RemoveEventListener(10, UpdateIconOnBattleTurn, this);
	}

	private void UpdateIconSortOnUnitDead(int eventId, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (unitCtrl.model.ArmySoldier != ArmySoldier.BlockUnit && UnitForcesManager.Inst.IsPlayerFriend(unitCtrl.model.unitForce) && _dicCharacterIconCtrls.ContainsKey(unitCtrl.model.dynamicId))
		{
			TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData.IntValue = unitCtrl.model.dynamicId;
			RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, TriggerFrom.BattleUnitIcon, 0, 0, battleData, finishOnTrigger: false);
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		int intValue = param.IntValue;
		BattleUnitIconCtrl battleUnitIconCtrl = null;
		foreach (KeyValuePair<int, BattleUnitIconCtrl> dicCharacterIconCtrl in _dicCharacterIconCtrls)
		{
			if (dicCharacterIconCtrl.Value.dynamic == intValue)
			{
				battleUnitIconCtrl = dicCharacterIconCtrl.Value;
				break;
			}
		}
		if (battleUnitIconCtrl != null)
		{
			battleUnitIconCtrl.SetIconState(UnitIconState.Defeated);
			_cardIdList.Remove(battleUnitIconCtrl.cardBaseModel.CardId);
			battleUnitIconCtrl.Dead();
			battleUnitIconCtrl.SetClickState(canClick: false);
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	private void UpdateIconSortOnUnitEntry(int eventId, IParam param)
	{
		BattleRoleEnterEvtPerformParam battleRoleEnterEvtPerformParam = param as BattleRoleEnterEvtPerformParam;
		if (battleRoleEnterEvtPerformParam.Force != UnitForcesManager.Inst.playerUnitForces)
		{
			return;
		}
		int cardId = battleRoleEnterEvtPerformParam.CardId;
		int dynamicId = battleRoleEnterEvtPerformParam.DynamicId;
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces, exceptBlock: true);
		foreach (BaseUnitCtrl item in allAliveUnitByType)
		{
			if (item.model.cardId == cardId && !_cardIdList.Contains(cardId) && !item.model.IsSummoned && item.model.isShowHead)
			{
				CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(cardId, item.model.Info.Elite, item.model.Info.level, initNew: true);
				BattleUnitIconCtrl battleUnitIconCtrl = BattleUnitIconCtrl.Show(_charaterIcons.GetComponent<RectTransform>(), cardByCardId, _dragUnitOnUI);
				battleUnitIconCtrl.SetUnitCtrl(item);
				battleUnitIconCtrl.SetIconState(UnitIconState.Substitude);
				_dicCharacterIconCtrls.set_Item(dynamicId, battleUnitIconCtrl);
				_cardIdList.Add(cardId);
				break;
			}
		}
		if (!_sameCardIdRecord.ContainsKey(cardId) || _sameCardIdRecord.get_Item(cardId) <= 0)
		{
			BattleUnitIconCtrl iconCtrlByCardId = GetIconCtrlByCardId(cardId);
			if (iconCtrlByCardId == null)
			{
				return;
			}
			iconCtrlByCardId.SetUnitCtrl(UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtPerformParam.DynamicId));
			iconCtrlByCardId.SetIconState(UnitIconState.InBattle);
		}
		UpdateCharacterIconsSort();
	}

	private void UpdateIconOnBattleTurn(int eventId, IParam param)
	{
		if (!_mapData.isLockUnits)
		{
			BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
			if (UnitForcesManager.Inst.IsPlayerFriend(battleTurnEvtParam.turn))
			{
				_charaterIcons.SetActive(value: true);
				_friendIcons.SetActive(value: false);
			}
		}
	}

	private void UpdateCharacterIconsSort()
	{
		_cardIdList.Sort((int a, int b) =>
		{
			BattleUnitIconCtrl iconCtrlByCardId = GetIconCtrlByCardId(a);
			BattleUnitIconCtrl iconCtrlByCardId2 = GetIconCtrlByCardId(b);
			if (iconCtrlByCardId.cardBaseModel.IsSupportCard)
			{
				return -1;
			}
			if (iconCtrlByCardId2.cardBaseModel.IsSupportCard)
			{
				return 1;
			}
			return (iconCtrlByCardId.CurrentState > iconCtrlByCardId2.CurrentState) ? 1 : (-1);
		});
		for (int num = 0; num < _cardIdList.Count; num++)
		{
			GetIconCtrlByCardId(_cardIdList.get_Item(num)).transform.SetSiblingIndex(num);
		}
	}
}
