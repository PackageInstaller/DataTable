public class RawImgTipCommand : RawPerformCommand
{
	private ImgTipType _tipType;

	private BaseUnitCtrl _unit;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl unit, ImgTipType type)
	{
		RawImgTipCommand battleData = BattleDataPool.Inst.GetBattleData<RawImgTipCommand>();
		battleData.Init(unit, type);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl unit, ImgTipType type)
	{
		_tipType = type;
		_unit = unit;
	}

	public override void Clear()
	{
		base.Clear();
		_tipType = ImgTipType.None;
		_unit = null;
	}

	public override void PreExcute(PerformData performData)
	{
		ImgTipData battleData = BattleDataPool.Inst.GetBattleData<ImgTipData>();
		battleData.Init(_unit, _tipType);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}
}
