public class MapStarCondition20 : MapStarConditionBase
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
		if (!_recordFinished)
		{
			BattleEndEvtParam battleEndEvtParam = param as BattleEndEvtParam;
			if (battleEndEvtParam.isVictory)
			{
				OnCompleted();
			}
		}
	}

	public void OnDamage(int markId)
	{
		if (!_recordFinished && markId == _markId)
		{
			OnFailed();
		}
	}
}
