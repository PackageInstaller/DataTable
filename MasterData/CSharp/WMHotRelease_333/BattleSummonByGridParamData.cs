public class BattleSummonByGridParamData : BattlePerformData
{
	private GridVector _pos = GridVector.zero;

	private string _unitParams = string.Empty;

	private BaseUnitCtrl _tempUnit;

	public void Init(string unitParams, GridVector gridPos)
	{
		_pos.x = gridPos.x;
		_pos.y = gridPos.y;
		_unitParams = unitParams;
	}

	public override void PreExcute()
	{
		base.PreExcute();
		int unitDynamicId = UnitManager.CreateNewDynamicId();
		MapPointUnitData mapPointUnitData = MapPointUnitData.DeSerialize(1000, _unitParams, '&');
		mapPointUnitData.pos = _pos;
		mapPointUnitData.gridsPos.Add(_pos);
		MapData mapData = MapCtrl.inst.mapData;
		int lv = ((mapPointUnitData.lv != 0) ? mapPointUnitData.lv : mapData.recommendLevel);
		int elite = ((mapPointUnitData.elite != -1) ? mapPointUnitData.elite : mapData.recommendElite);
		UnitInfo unitInfo;
		if (Define.CardIdIsSelf(mapPointUnitData.cardId))
		{
			CardBaseModel card = new CardBaseModel().InitStaticModel(mapPointUnitData.cardId, elite, lv, mapPointUnitData.skinId);
			unitInfo = UnitInfo.CreateFromCard(card, _pos, unitDynamicId);
		}
		else
		{
			unitInfo = UnitInfo.CreateFromMonster(new MonsterStaticModel(mapPointUnitData.cardId, elite, lv), _pos, unitDynamicId);
		}
		_tempUnit = UnitFactory.CreateMapSetUnit(unitInfo.ResPath, unitInfo, mapPointUnitData);
		_tempUnit.view.HideContent();
	}

	public override void OnPerform()
	{
		_tempUnit.model.OnEnterBattle();
		_tempUnit.model.RegisterGrid();
		_tempUnit.view.OnEnterBattle(null);
		_tempUnit.view.SetBottomBarState(show: true);
		BattleEventParam.BattleRoleEnterEvtPerformParam.DynamicId = _tempUnit.model.dynamicId;
		BattleEventParam.BattleRoleEnterEvtPerformParam.Force = _tempUnit.model.unitForce;
		BattleEventParam.BattleRoleEnterEvtPerformParam.CardId = _tempUnit.model.cardId;
		BattleEventSystem.Inst.DispatchEvent(118, BattleEventParam.BattleRoleEnterEvtPerformParam);
		if (!UnitForcesManager.Inst.IsPlayerFriend(_tempUnit.model.unitForce))
		{
			BattleUI.inst.UpdateShowEnemyCount(newEnemyEntry: true);
		}
	}

	public override void Undo()
	{
		base.Undo();
		_tempUnit.Remove(needDestroy: true);
	}

	public override void Clear()
	{
		base.Clear();
		_pos.x = 0;
		_pos.y = 0;
		_unitParams = string.Empty;
		_tempUnit = null;
	}

	public BaseUnitCtrl GetSummonUnit()
	{
		return _tempUnit;
	}
}
