using System.Collections.Generic;

public class MapStarCondition16 : MapStarConditionBase
{
	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		AddEventListener(0, OnRoundBegin);
	}

	public void OnRoundBegin(int id, IParam param)
	{
		if (_recordFinished)
		{
			return;
		}
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		int currentRound = battleRoundEvtParam.currentRound;
		if (currentRound > 1)
		{
			return;
		}
		List<string> list = new List<string>(_param.Split(','));
		List<BaseUnitCtrl> enterUnits = UnitManager.Inst.GetEnterUnits();
		bool flag = false;
		foreach (BaseUnitCtrl item in enterUnits)
		{
			if (flag)
			{
				break;
			}
			foreach (string item2 in list)
			{
				if (item.model.ArmyTypes.Contains((ArmyType)int.Parse(item2)))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			OnFailed();
		}
		else
		{
			OnCompleted();
		}
	}
}
