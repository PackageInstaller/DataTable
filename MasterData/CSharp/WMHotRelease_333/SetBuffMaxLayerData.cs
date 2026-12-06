public class SetBuffMaxLayerData : BattlePerformData
{
	public BaseUnitCtrl Unit;

	public int StatusId;

	public int MaxLayer;

	private int _oldMaxLayer;

	public override void PreExcute()
	{
		BaseSkillStatus status = Unit.BuffContainer.GetStatus(StatusId);
		_oldMaxLayer = status.GetMaxLayer();
		status.SetMaxLayer(MaxLayer);
	}

	public override void Undo()
	{
		BaseSkillStatus status = Unit.BuffContainer.GetStatus(StatusId);
		status.SetMaxLayer(_oldMaxLayer);
	}

	public override void Clear()
	{
		base.Clear();
		Unit = null;
		StatusId = 0;
		MaxLayer = 0;
		_oldMaxLayer = 0;
	}
}
