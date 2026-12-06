using UnityEngine;

public class RawCheckFirstStrikeCommand : RawPerformCommand
{
	private BaseUnitCtrl _attacker;

	private BaseUnitCtrl _target;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target)
	{
		RawCheckFirstStrikeCommand battleData = BattleDataPool.Inst.GetBattleData<RawCheckFirstStrikeCommand>();
		battleData.Init(attacker, target);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl attacker, BaseUnitCtrl target)
	{
		_attacker = attacker;
		_target = target;
	}

	public override void Clear()
	{
		base.Clear();
		_attacker = null;
		_target = null;
	}

	public override void PreExcute(PerformData performData)
	{
		if (performData.IsFirstStrike)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("已经触发了先攻，但还在检查是否触发先攻，检查逻辑是否出问题");
			}
			return;
		}
		FirstStrikeCheckParam eventParamData = BattleDataPool.Inst.GetEventParamData<FirstStrikeCheckParam>();
		eventParamData.Attacker = _attacker;
		eventParamData.Target = _target;
		eventParamData.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(46, eventParamData);
		if (performData.IsFirstStrike)
		{
			if (eventParamData.CommandData != null)
			{
				eventParamData.CommandData.PreExcute(performData);
				BattleDataPool.Inst.ClearBattleData(eventParamData.CommandData);
			}
			if (eventParamData.Attacker != null)
			{
				PlayAnimData.RawPlayUnitAnim(performData, eventParamData.Attacker, AnimState.idle, setDefultAnim: false);
			}
		}
		BattleDataPool.Inst.ClearEventParamData(eventParamData);
	}
}
