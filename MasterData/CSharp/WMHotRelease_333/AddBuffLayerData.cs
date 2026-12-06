public class AddBuffLayerData : BattlePerformData
{
	public BaseUnitCtrl Unit;

	public int StatusId;

	public int AddLayer;

	private int _oldLayer;

	public override void PreExcute()
	{
		BaseSkillStatus status = Unit.BuffContainer.GetStatus(StatusId);
		_oldLayer = status.GetLayer();
		status.AddLayer(AddLayer);
	}

	public override void Undo()
	{
		BaseSkillStatus status = Unit.BuffContainer.GetStatus(StatusId);
		status.RevertLayer(_oldLayer);
	}

	public override void Clear()
	{
		base.Clear();
		Unit = null;
		StatusId = 0;
		AddLayer = 0;
		_oldLayer = 0;
	}
}
