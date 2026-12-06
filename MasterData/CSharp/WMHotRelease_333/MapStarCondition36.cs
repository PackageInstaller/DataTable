using System.Collections.Generic;

public class MapStarCondition36 : MapStarConditionBase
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
		List<DefenceArea> list2 = new List<DefenceArea>();
		for (int i = 0; i < enterUnits.Count; i++)
		{
			DefenceArea defenceArea = enterUnits.get_Item(i).model.DefenceArea;
			if (!list2.Contains(defenceArea))
			{
				list2.Add(defenceArea);
			}
		}
		bool flag = true;
		foreach (string item in list)
		{
			if (!list2.Contains((DefenceArea)int.Parse(item)))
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
