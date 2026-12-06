using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitsFrameLoader : HotBehaviour
{
	public bool totalFinish;

	public float progress;

	private bool _finishOneStep;

	private int _totalCount;

	private int _finishedCount;

	private float _lastTick;

	private MapData _mapInfo;

	private void UpdateFinishSign(bool finish)
	{
		_finishOneStep = finish;
	}

	private void UpdateLastTick()
	{
		_lastTick = WMUtils.Tick;
	}

	private void AfterUnitLoaded(BaseUnitCtrl unit)
	{
		_finishedCount++;
		progress = (float)_finishedCount * 1f / (float)_totalCount;
		if (unit.model.needHideWhenStart || !MapCtrl.inst.IsGridVisible(unit.model))
		{
			unit.view.HideContent();
		}
	}

	private bool NeedYield(int cardId)
	{
		if ((float)WMUtils.Tick - _lastTick > Define.LoadPerFrameCost)
		{
			_lastTick = WMUtils.Tick;
			return true;
		}
		return false;
	}

	public void Init(MapData mapData)
	{
		_mapInfo = mapData;
	}

	private void CalcTotalCount()
	{
		if (!_mapInfo.isLockUnits)
		{
			if (BaseBattleScene.inst.FromVideo)
			{
				_totalCount += BattleVideoManager.Inst.Player.GetUnitInfo().Count;
			}
			else
			{
				_totalCount += CardGroupManager.Inst.DicNormalGroups.get_Item(GameCtrl.inst.BattleTeamId).CardList.Count;
			}
		}
		_totalCount += MapCtrl.inst.gridCtrl.gridData.dicMonsterPoints.Count;
	}

	public void CreateUnitsInMap(string teamUnitPos, int recommendLevel, int recommendElite)
	{
		StartCoroutine(CreateUnitsInMapInternal(teamUnitPos, recommendLevel, recommendElite));
	}

	private IEnumerator CreateUnitsInMapInternal(string teamUnitPos, int recommendLevel, int recommendElite)
	{
		totalFinish = false;
		CalcTotalCount();
		UpdateLastTick();
		if (!_mapInfo.isLockUnits)
		{
			if (BaseBattleScene.inst.FromVideo)
			{
				StartCoroutine(CreateCardCorpUnitForVideo());
			}
			else
			{
				StartCoroutine(CreateCardCorpUnitInternal(teamUnitPos));
			}
			while (!_finishOneStep)
			{
				yield return 0;
			}
		}
		StartCoroutine(CreateMapSetUnit(recommendLevel, recommendElite));
		while (!_finishOneStep)
		{
			yield return 0;
		}
		StartCoroutine(CreateBlocks());
		while (!_finishOneStep)
		{
			yield return 0;
		}
		totalFinish = true;
	}

	private IEnumerator CreateCardCorpUnitInternal(string unitPos)
	{
		UpdateFinishSign(finish: false);
		List<int> cardList = CardGroupManager.Inst.DicNormalGroups.get_Item(GameCtrl.inst.BattleTeamId).CardList;
		List<CardBaseModel> cardInfoList = new List<CardBaseModel>();
		for (int i = 0; i < cardList.Count; i++)
		{
			cardInfoList.Add(CardManager.Inst.GetCardByCardId(cardList.get_Item(i)));
		}
		if (_mapInfo.supportCard != null)
		{
			cardInfoList.Add(_mapInfo.supportCard);
		}
		List<MapGridItemData> allGrid = MapGridLayout.inst.gridData.lstDatas;
		List<MapGridItemData> originPos = new List<MapGridItemData>();
		for (int j = 0; j < allGrid.Count; j++)
		{
			if (allGrid.get_Item(j).enableForm)
			{
				originPos.Add(allGrid.get_Item(j));
			}
		}
		originPos.Sort(SortOriginToFront);
		if (string.IsNullOrEmpty(unitPos))
		{
			StartCoroutine(CreateUnitList(cardInfoList, originPos));
			yield break;
		}
		Dictionary<string, object> posInfo = WMJson.Deserialize(unitPos) as Dictionary<string, object>;
		Dictionary<int, MapGridItemData> cardPos = new Dictionary<int, MapGridItemData>();
		foreach (KeyValuePair<string, object> item in posInfo)
		{
			int key = int.Parse(item.Key);
			GridVector pos = GridVector.FromString(item.Value.ToString());
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(pos);
			if (byPos != null && byPos.data.enableForm)
			{
				cardPos.Add(key, byPos.data);
			}
		}
		List<CardBaseModel> notCreateCard = new List<CardBaseModel>();
		List<MapGridItemData> tempItemData = new List<MapGridItemData>();
		int createCount = Mathf.Min(cardInfoList.Count, MapGridLayout.inst.gridData.GetMaxUnitCount());
		for (int k = 0; k < createCount; k++)
		{
			tempItemData.Clear();
			CardBaseModel card = cardInfoList.get_Item(k);
			int cardId = card.CardId;
			if (_mapInfo.fixedCardPos.ContainsKey(cardId))
			{
				CreateFixedUnit(card);
				if (NeedYield(cardId))
				{
					yield return 0;
				}
			}
			else if (cardPos.ContainsKey(cardId))
			{
				if (originPos.Count == 0)
				{
					continue;
				}
				tempItemData.Add(cardPos.get_Item(cardId));
				int posIndex = GetCardAddToGridPos(card, tempItemData);
				if (posIndex >= 0)
				{
					GridVector pos2 = tempItemData.get_Item(posIndex).pos;
					originPos.Remove(tempItemData.get_Item(posIndex));
					BaseUnitCtrl unit = CreateUnit(card, pos2);
					AfterUnitLoaded(unit);
					if (NeedYield(cardId))
					{
						yield return 0;
					}
				}
				else
				{
					notCreateCard.Add(card);
				}
			}
			else
			{
				notCreateCard.Add(card);
			}
		}
		if (originPos.Count > 0)
		{
			StartCoroutine(CreateUnitList(notCreateCard, originPos));
		}
		else
		{
			UpdateFinishSign(finish: true);
		}
	}

	private IEnumerator CreateCardCorpUnitForVideo()
	{
		UpdateFinishSign(finish: false);
		IReadOnlyList<UnitInfo> infoList = BattleVideoManager.Inst.Player.GetUnitInfo();
		for (int i = 0; i < infoList.Count; i++)
		{
			yield return new WaitForEndOfFrame();
			CreateUnitForVideo(infoList.get_Item(i));
		}
		UpdateFinishSign(finish: true);
	}

	private void CreateFixedUnit(CardBaseModel cardBaseModel)
	{
		int cardId = cardBaseModel.CardId;
		GridVector gridVector = _mapInfo.fixedCardPos.get_Item(cardId);
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(gridVector);
		byPos.data.faceTo = _mapInfo.fixedCardFaceTo.get_Item(cardId);
		BaseUnitCtrl baseUnitCtrl = CreateUnit(cardBaseModel, gridVector);
		baseUnitCtrl.model.isMapConfigCard = true;
		baseUnitCtrl.model.SetDeadFinishType(_mapInfo.fixedCardDeadFinishType.get_Item(cardId));
		AfterUnitLoaded(baseUnitCtrl);
	}

	private int SortOriginToFront(MapGridItemData a, MapGridItemData b)
	{
		if (a.isOriginPos && !b.isOriginPos)
		{
			return -1;
		}
		if (!a.isOriginPos && b.isOriginPos)
		{
			return 1;
		}
		return 0;
	}

	private IEnumerator CreateUnitList(List<CardBaseModel> unitList, List<MapGridItemData> originPos)
	{
		int createCount = Mathf.Min(unitList.Count, MapGridLayout.inst.gridData.GetMaxUnitCount());
		for (int i = 0; i < createCount; i++)
		{
			CardBaseModel card = unitList.get_Item(i);
			int cardId = card.CardId;
			if (_mapInfo.fixedCardPos.ContainsKey(cardId))
			{
				CreateFixedUnit(card);
				if (NeedYield(cardId))
				{
					yield return 0;
				}
			}
			else
			{
				if (originPos.Count == 0)
				{
					continue;
				}
				int posIndex = GetCardAddToGridPos(card, originPos);
				if (posIndex >= 0)
				{
					GridVector pos = originPos.get_Item(posIndex).pos;
					originPos.RemoveAt(posIndex);
					BaseUnitCtrl unit = CreateUnit(card, pos);
					AfterUnitLoaded(unit);
					if (NeedYield(cardId))
					{
						yield return 0;
					}
				}
			}
		}
		UpdateFinishSign(finish: true);
	}

	private int GetCardAddToGridPos(CardBaseModel card, List<MapGridItemData> originPos)
	{
		int result = -1;
		for (int i = 0; i < originPos.Count; i++)
		{
			if (!originPos.get_Item(i).IsCannotStay(card.ArmyTypes, UnitForcesManager.Inst.playerUnitForces, canWalkOnTheSea: false))
			{
				result = i;
				break;
			}
		}
		return result;
	}

	private BaseUnitCtrl CreateUnit(CardBaseModel cardInfo, GridVector cardPos)
	{
		cardInfo = CardBaseModel.CheckIntoBattle(_mapInfo, cardInfo);
		int unitDynamicId = UnitManager.CreateNewDynamicId();
		UnitInfo unitInfo = UnitInfo.CreateFromCard(cardInfo, cardPos, unitDynamicId);
		if (!cardInfo.IsSelfCard() && !_mapInfo.tryCardList.Contains(cardInfo.CardId) && !_mapInfo.useBalance)
		{
			unitInfo.InitSkillFromConfig();
		}
		if (_mapInfo.fixedCardToMaxSkillLevel.Contains(cardInfo.CardId))
		{
			unitInfo.UpdateSkillLV2Max();
		}
		BaseUnitCtrl baseUnitCtrl = UnitFactory.CreateCardCorpUnit(unitInfo, addToUnitManager: true);
		MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(cardPos);
		FaceTo faceTo = byPos.data.faceTo;
		baseUnitCtrl.ChangeFaceTo(faceTo);
		baseUnitCtrl.model.UpdateOriginFaceTo();
		GameCtrl.inst.AfterOnCropsUnitCreate(cardInfo);
		return baseUnitCtrl;
	}

	private BaseUnitCtrl CreateUnitForVideo(UnitInfo info)
	{
		int num = UnitManager.CreateNewDynamicId();
		BaseUnitCtrl baseUnitCtrl = UnitFactory.CreateCardCorpUnit(info, addToUnitManager: true);
		FaceTo faceTo = FaceTo.Right;
		if (_mapInfo.fixedCardFaceTo.ContainsKey(info.cardId))
		{
			faceTo = _mapInfo.fixedCardFaceTo.get_Item(info.cardId);
		}
		else
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(info.InitPos);
			faceTo = byPos.data.faceTo;
		}
		baseUnitCtrl.ChangeFaceTo(faceTo);
		baseUnitCtrl.model.UpdateOriginFaceTo();
		return baseUnitCtrl;
	}

	private IEnumerator CreateMapSetUnit(int recommendLevel, int recommendElite)
	{
		UpdateFinishSign(finish: false);
		List<MapPointUnitData> dicMonsterPoints = MapCtrl.inst.gridCtrl.gridData.dicMonsterPoints;
		for (int i = 0; i < dicMonsterPoints.Count; i++)
		{
			MapPointUnitData point = dicMonsterPoints.get_Item(i);
			if (!LogicCache.DicCardConfig.ContainsKey(point.cardId) && !LogicCache.DicMonsterConfig.ContainsKey(point.cardId))
			{
				Debug.LogError("无此卡牌ID：" + point.cardId);
				continue;
			}
			List<GridVector> gridsPos = new List<GridVector>();
			gridsPos.AddRange(point.gridsPos);
			gridsPos.OffsetNegative(point.pos);
			GridVector gridPos = point.pos;
			int dynamicId = UnitManager.CreateNewDynamicId();
			int unitLevel = ((point.lv != 0) ? point.lv : recommendLevel);
			int unitElite = ((point.elite != -1) ? point.elite : recommendElite);
			BaseUnitCtrl unit;
			if (Define.CardIdIsSelf(point.cardId))
			{
				CardBaseModel card = new CardBaseModel().InitStaticModel(point.cardId, unitElite, unitLevel, point.skinId);
				UnitInfo info = UnitInfo.CreateFromCard(card, gridPos, dynamicId);
				unit = UnitFactory.CreateMapSetUnit(info.ResPath, info, point);
				GameCtrl.inst.AfterOnMapUnitsCreate(point.corpsIndex, card, unit.model.isShowHead);
			}
			else
			{
				MonsterStaticModel card2 = new MonsterStaticModel(point.cardId, unitElite, unitLevel);
				UnitInfo info = UnitInfo.CreateFromMonster(card2, gridPos, dynamicId);
				unit = UnitFactory.CreateMapSetUnit(info.ResPath, info, point);
			}
			AfterUnitLoaded(unit);
			if (NeedYield(point.cardId))
			{
				yield return 0;
			}
		}
		UpdateFinishSign(finish: true);
	}

	private IEnumerator CreateBlocks()
	{
		UpdateFinishSign(finish: false);
		List<MapPointBlockData> dicBlocks = MapGridLayout.inst.gridData.dicBlocksPoints;
		int wzdCount = 0;
		for (int i = 0; i < dicBlocks.Count; i++)
		{
			MapPointBlockData data = dicBlocks.get_Item(i);
			MapGridItemCtrl gridItemCtrl = MapGridLayout.inst.GetByPos(data.pos);
			if (gridItemCtrl == null)
			{
				continue;
			}
			BlockUnitStaticModel staticModel = new BlockUnitStaticModel(data.cardId);
			UnitInfo info = UnitInfo.CreateFromBlockUnit(unitDynamicId: UnitManager.CreateNewDynamicId(), card: staticModel, initPos: data.pos);
			if (gridItemCtrl.data.HasEffect(GridEffect.DX54))
			{
				int wZDId = gridItemCtrl.data.GetWZDId();
				if (wZDId == -1 || (!MapCtrl.inst.mapData.WZDCanReGet(wZDId) && MapData.wzdServerRecord.Contains(wZDId)))
				{
					continue;
				}
				wzdCount++;
			}
			BlockUnitCtrl block = UnitFactory.CreateBlock(staticModel.battleModel, info, data);
			gridItemCtrl.data.UpdateGridMobilityCost(staticModel.gridMobilityCostData);
			if (block.model.isCannotBeDestroyBlock)
			{
				gridItemCtrl.RegisterCannotDestroyBlock(block);
			}
			AfterUnitLoaded(block);
			if (NeedYield(block.model.cardId))
			{
				yield return 0;
			}
		}
		UnitManager.Inst.maxWZDCount = wzdCount;
		UpdateFinishSign(finish: true);
	}
}
