using UnityEngine;

public class ReduceBuffLayerData : BattlePerformData
{
	public BaseUnitCtrl Unit;

	public int StatusId;

	public int ReduceLayer;

	private int _oldLayer;

	public override void PreExcute()
	{
		BaseSkillStatus status = Unit.BuffContainer.GetStatus(StatusId);
		if (status == null)
		{
			Debug.LogError(Unit.model.NumberBasic + "没有指定的buff");
			return;
		}
		_oldLayer = status.GetLayer();
		status.ReduceLayer(ReduceLayer);
	}

	public override void Undo()
	{
		Unit.BuffContainer.GetStatus(StatusId)?.RevertLayer(_oldLayer);
	}

	public override void Clear()
	{
		base.Clear();
		Unit = null;
		StatusId = 0;
		ReduceLayer = 0;
	}
}
