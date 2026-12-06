public class MapStarCondition7 : MapStarConditionBase
{
	private int _reqRound;

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		_reqRound = int.Parse(param);
		AddEventListener(0, OnRoundBegin);
		AddEventListener(66, OnBattleEnd);
	}

	public override void Clear()
	{
		base.Clear();
		_reqRound = 0;
	}

	public void OnRoundBegin(int id, IParam param)
	{
		if (!_recordFinished)
		{
			BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
			int currentRound = battleRoundEvtParam.currentRound;
			if (_reqRound < currentRound)
			{
				OnFailed();
			}
		}
	}

	public void OnBattleEnd(int id, IParam param)
	{
		if (_recordFinished)
		{
			return;
		}
		BattleEndEvtParam battleEndEvtParam = param as BattleEndEvtParam;
		if (battleEndEvtParam.isVictory)
		{
			int curRound = RoundManager.inst.CurRound;
			if (_reqRound >= curRound)
			{
				OnCompleted();
			}
		}
	}
}
