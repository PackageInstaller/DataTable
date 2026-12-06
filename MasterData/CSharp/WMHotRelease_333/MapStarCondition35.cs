using System.Collections.Generic;

public class MapStarCondition35 : MapStarConditionBase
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
		List<ArmySoldier> list2 = new List<ArmySoldier>();
		for (int i = 0; i < enterUnits.Count; i++)
		{
			ArmySoldier armySoldier = enterUnits.get_Item(i).model.ArmySoldier;
			if (!list2.Contains(armySoldier))
			{
				list2.Add(armySoldier);
			}
		}
		bool flag = true;
		foreach (string item in list)
		{
			if (!list2.Contains((ArmySoldier)int.Parse(item)))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			OnCompleted();
		}
		else
		{
			OnFailed();
		}
	}
}
