public class FaceToData : BattlePerformData
{
	private BaseUnitCtrl _unit;

	private GridVector _pos;

	private bool _needForceFaceTo;

	private FaceTo _forceFaceTo;

	public void Init(BaseUnitCtrl unit, GridVector pos)
	{
		_unit = unit;
		_pos = pos;
	}

	public void Init(BaseUnitCtrl unit, FaceTo faceTo)
	{
		_unit = unit;
		_needForceFaceTo = true;
		_forceFaceTo = faceTo;
	}

	public override void OnPerform()
	{
		if (_unit != null)
		{
			if (_needForceFaceTo)
			{
				_unit.view.ChangeFaceTo(_forceFaceTo);
			}
			else
			{
				_unit.view.FaceToTarget(_pos);
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_pos = null;
		_needForceFaceTo = false;
	}

	public static void RawFaceToPos(PerformData performData, BaseUnitCtrl unit, GridVector pos)
	{
		FaceToData battleData = BattleDataPool.Inst.GetBattleData<FaceToData>();
		battleData.Init(unit, pos);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}

	public static void RawForceFaceTo(PerformData performData, BaseUnitCtrl unit, FaceTo faceTo)
	{
		FaceToData battleData = BattleDataPool.Inst.GetBattleData<FaceToData>();
		battleData.Init(unit, faceTo);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}
}
