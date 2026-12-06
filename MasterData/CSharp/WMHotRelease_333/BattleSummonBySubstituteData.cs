public class BattleSummonBySubstituteData : BattlePerformData
{
	private GridVector _pos = GridVector.zero;

	private CardBaseModel _cardBaseModel;

	private FaceTo _faceTo;

	private BaseUnitCtrl _tempUnit;

	public void Init(CardBaseModel cardBaseModel, GridVector gridPos, FaceTo faceTo)
	{
		_pos.x = gridPos.x;
		_pos.y = gridPos.y;
		_cardBaseModel = cardBaseModel;
		_faceTo = faceTo;
	}

	public override void PreExcute()
	{
		base.PreExcute();
		int unitDynamicId = UnitManager.CreateNewDynamicId();
		UnitInfo unitInfo = UnitInfo.CreateFromCard(_cardBaseModel, _pos, unitDynamicId);
		BattleVideoManager.Inst.Recorder.RecordUnitInfo(unitInfo);
		_tempUnit = UnitFactory.CreateCardCorpUnit(unitInfo, addToUnitManager: true);
	}

	public override void OnPerform()
	{
		PlayVoiceUtil.PlaySubstituteSuccessVoice(_tempUnit.model.cardId, _tempUnit.model.skinId);
		_tempUnit.ChangeFaceTo(_faceTo);
		_tempUnit.model.UpdateOriginFaceTo();
		_tempUnit.model.OnEnterBattle();
		_tempUnit.view.OnEnterBattle(null);
		_tempUnit.view.SetBottomBarState(show: true);
		BattleEventParam.BattleRoleEnterEvtPerformParam.DynamicId = _tempUnit.model.dynamicId;
		BattleEventParam.BattleRoleEnterEvtPerformParam.Force = _tempUnit.model.unitForce;
		BattleEventParam.BattleRoleEnterEvtPerformParam.CardId = _tempUnit.model.cardId;
		BattleEventSystem.Inst.DispatchEvent(118, BattleEventParam.BattleRoleEnterEvtPerformParam);
	}

	public override void Clear()
	{
		base.Clear();
		_pos.x = 0;
		_pos.y = 0;
		_cardBaseModel = null;
		_tempUnit = null;
	}

	public BaseUnitCtrl GetSummonUnit()
	{
		return _tempUnit;
	}
}
