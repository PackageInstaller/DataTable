using UnityEngine;

public class RawChangeBuffModifyAttriValueDataCommand : RawPerformCommand
{
	private BaseUnitCtrl _attacker;

	private BaseUnitCtrl _unit;

	private int _statusId;

	private float _value;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, int statusId, float value)
	{
		RawChangeBuffModifyAttriValueDataCommand battleData = BattleDataPool.Inst.GetBattleData<RawChangeBuffModifyAttriValueDataCommand>();
		battleData.Init(attacker, target, statusId, value);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl attacker, BaseUnitCtrl target, int statusID, float value)
	{
		_attacker = attacker;
		_unit = target;
		_statusId = statusID;
		_value = value;
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_statusId = 0;
		_value = 0f;
	}

	public override void PreExcute(PerformData performData)
	{
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(_statusId);
		if (status == null)
		{
			Debug.LogError(_unit.model.NumberBasic + "没有指定的buff");
		}
		else if (!(status is IBuffModifyAttributeDataValueTag))
		{
			Debug.LogError("状态" + _statusId + "没有继承自" + typeof(IBuffModifyAttributeDataValueTag).Name + "接口");
		}
		else
		{
			ChangeBuffModifyAttriValueData battleData = BattleDataPool.Inst.GetBattleData<ChangeBuffModifyAttriValueData>();
			battleData.Unit = _unit;
			battleData.StatusId = _statusId;
			battleData.Value = _value;
			battleData.PreExcute();
			performData.AppendPerform(battleData);
		}
	}
}
