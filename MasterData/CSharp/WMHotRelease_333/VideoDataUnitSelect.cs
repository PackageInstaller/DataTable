public class VideoDataUnitSelect : VideoEventData
{
	public UnitSelectEventType SelectType;

	public GridVector GridPos;

	public override void Init(string[] strArr)
	{
		base.Init(strArr);
		SelectType = (UnitSelectEventType)int.Parse(strArr[3]);
		GridPos = GridVector.FromString(strArr[4]);
	}

	public override void Excute()
	{
		switch (SelectType)
		{
		case UnitSelectEventType.Unit:
		{
			MapGridItemCtrl byPos4 = MapCtrl.inst.gridCtrl.GetByPos(GridPos);
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(byPos4.curUnit.dynamicId);
			BattleVideoManager.Inst.Player.OnExcuteUnitSelect(UnitSelectEventType.Unit, unitCtrl, GridPos);
			break;
		}
		case UnitSelectEventType.NormalGrid:
		{
			MapGridItemCtrl byPos3 = MapCtrl.inst.gridCtrl.GetByPos(GridPos);
			BattleVideoManager.Inst.Player.OnExcuteUnitSelect(UnitSelectEventType.NormalGrid, byPos3, GridPos);
			break;
		}
		case UnitSelectEventType.OptionGrid:
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(GridPos);
			BaseSelectGrid byPos2 = MapCtrl.inst.selectGrids.GetByPos(GridPos);
			BattleVideoManager.Inst.Player.OnExcuteUnitSelect(UnitSelectEventType.OptionGrid, byPos2, GridPos);
			break;
		}
		case UnitSelectEventType.Blank:
			BattleVideoManager.Inst.Player.OnExcuteUnitSelect(UnitSelectEventType.Blank, null, GridPos);
			break;
		}
	}
}
