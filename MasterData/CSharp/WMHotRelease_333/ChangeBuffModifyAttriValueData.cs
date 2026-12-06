using System.Collections.Generic;

public class ChangeBuffModifyAttriValueData : BattlePerformData
{
	public BaseUnitCtrl Unit;

	public int StatusId;

	public float Value;

	private List<float> _oldValues;

	public override void PreExcute()
	{
		IBuffModifyAttributeDataValueTag buffModifyAttributeDataValueTag = Unit.BuffContainer.GetStatus(StatusId) as IBuffModifyAttributeDataValueTag;
		_oldValues = buffModifyAttributeDataValueTag.GetCurModifyAttributeDataValues();
		List<float> list = new List<float>();
		while (list.Count < _oldValues.Count)
		{
			list.Add(Value);
		}
		buffModifyAttributeDataValueTag.ChangeModifyAttributeDataValues(list);
	}

	public override void Undo()
	{
		IBuffModifyAttributeDataValueTag buffModifyAttributeDataValueTag = Unit.BuffContainer.GetStatus(StatusId) as IBuffModifyAttributeDataValueTag;
		buffModifyAttributeDataValueTag.ChangeModifyAttributeDataValues(_oldValues);
	}

	public override void Clear()
	{
		base.Clear();
		Unit = null;
		StatusId = 0;
		Value = 0f;
		_oldValues.Clear();
	}
}
