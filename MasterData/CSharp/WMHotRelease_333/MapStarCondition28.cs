using System.Collections.Generic;

public class MapStarCondition28 : MapStarConditionBase
{
	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		AddEventListener(4, OnUnitDead);
	}

	public void OnUnitDead(int id, IParam param)
	{
		if (_recordFinished)
		{
			return;
		}
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(UnitForcesManager.Inst.playerUnitForces);
		bool flag = true;
		foreach (BaseUnitCtrl item in allAliveEnemy)
		{
			if (item.model.isBlock)
			{
				continue;
			}
			flag = false;
			break;
		}
		if (flag)
		{
			CreateAndExcuteTriggerCmd(battleUnitDeadEvtParam.PerformData);
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		if (!_recordFinished)
		{
			OnCompleted();
		}
	}
}
