using System.Collections.Generic;

public class MapStarCondition27 : MapStarConditionBase
{
	private int _markId;

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		_markId = int.Parse(param);
		AddEventListener(66, OnBattleEnd);
	}

	public override void Clear()
	{
		base.Clear();
		_markId = 0;
	}

	public void OnBattleEnd(int id, IParam param)
	{
		BattleEndEvtParam battleEndEvtParam = param as BattleEndEvtParam;
		if (!battleEndEvtParam.isVictory)
		{
			return;
		}
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(UnitForcesManager.Inst.playerUnitForces);
		bool flag = false;
		foreach (BaseUnitCtrl item in allAliveEnemy)
		{
			if (item.model.isBlock || item.model.markId == _markId)
			{
				continue;
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			OnCompleted();
		}
	}
}
