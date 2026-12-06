public class MapStarCondition14 : MapStarConditionBase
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
		if (currentRound <= 1)
		{
			int enterCount = UnitManager.Inst.GetEnterCount();
			int num = int.Parse(_param);
			if (num < enterCount)
			{
				OnFailed();
			}
			else
			{
				OnCompleted();
			}
		}
	}
}
