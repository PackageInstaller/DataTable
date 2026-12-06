using System.Collections.Generic;
using UnityEngine;

public class MapStarCondition39 : MapStarConditionBase
{
	private int _type = -1;

	private int _markIdOrCardId;

	private int _specSkillId;

	private int _reqUseNum;

	private int _useNum;

	private List<int> _selfRecord = new List<int>();

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		string[] array = param.Split(';');
		_type = int.Parse(array[0]);
		_markIdOrCardId = int.Parse(array[1]);
		_specSkillId = int.Parse(array[2]);
		_reqUseNum = int.Parse(array[3]);
		if (_type != 1 && _type != 2)
		{
			Debug.LogError("MapStarCondition39.Init : error ID type " + _type);
		}
		else
		{
			AddEventListener(47, OnProcessEnd);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_type = -1;
		_markIdOrCardId = 0;
		_specSkillId = 0;
		_reqUseNum = 0;
		_useNum = 0;
	}

	public void OnProcessEnd(int eventId, IParam param)
	{
		if (!_recordFinished)
		{
			BattleProcessEndParam battleProcessEndParam = param as BattleProcessEndParam;
			if (UnitForcesManager.Inst.IsPlayerCorps(battleProcessEndParam.Actor.model.unitForcesData) && battleProcessEndParam.Type == PerformProcessType.Skill && battleProcessEndParam.SkillId != -1 && battleProcessEndParam.SkillId == _specSkillId && (_type != 1 || battleProcessEndParam.Actor.model.markId == _markIdOrCardId) && (_type != 2 || battleProcessEndParam.Actor.model.cardId == _markIdOrCardId))
			{
				CreateAndExcuteTriggerCmd(battleProcessEndParam.PerformData);
			}
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		if (!_recordFinished)
		{
			_useNum++;
			OnProgress("(" + _useNum + "/" + _reqUseNum + ")");
			if (_useNum >= _reqUseNum)
			{
				OnCompleted();
			}
		}
	}

	public override void Record()
	{
		base.Record();
		_selfRecord.Record(_useNum);
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int num = _selfRecord.Undo();
		if (num != -1 && num != _useNum)
		{
			_useNum = num;
			OnProgress("(" + _useNum + "/" + _reqUseNum + ")");
		}
	}
}
