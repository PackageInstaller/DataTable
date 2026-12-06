using System.Collections.Generic;

public class SkillStatus2 : BaseSkillStatus, ICounter
{
	private int _dodgeCount = 1;

	private int _leftCount;

	private bool _onPause;

	private List<int> _selfRecords = new List<int>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_dodgeCount = int.Parse(_statusInfo.ParamArr[0]);
		ResetLeftCount();
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 43);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 43);
	}

	public override void OnPause()
	{
		base.OnPause();
		_onPause = true;
	}

	public override bool OnPauseFinish()
	{
		bool flag = base.OnPauseFinish();
		if (flag)
		{
			_onPause = false;
		}
		return flag;
	}

	private void ResetLeftCount()
	{
		_leftCount = _dodgeCount;
	}

	public void OnBeforeDamage(int id, IParam param)
	{
		if (_onPause)
		{
			return;
		}
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			bool isDodge = previewUnit.IsDodge;
			previewUnit.IsDodge = true;
			ShowUnitTriggerBuffEffect();
			TwoIntNumberEvtParam twoIntNumberEvtParam = new TwoIntNumberEvtParam();
			twoIntNumberEvtParam.param1 = Target.model.dynamicId;
			twoIntNumberEvtParam.param2 = -1;
			twoIntNumberEvtParam.PerformData = beforeDamageParam.PerformData;
			TwoIntNumberEvtParam param2 = twoIntNumberEvtParam;
			BattleEventSystem.Inst.DispatchEvent(40, param2);
			if (!isDodge)
			{
				RawCounterCommand.CreateAndExcute(beforeDamageParam.PerformData, Target, -1, TriggerFrom.Buff, StatusId, finishOnCount0: true);
			}
		}
	}

	public void ChangeCount(int num)
	{
		_leftCount += num;
	}

	public void RevertCount(int num)
	{
		_leftCount -= num;
	}

	public int CurrentCount()
	{
		return _leftCount;
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int num = _selfRecords.Undo();
		if (num != -1)
		{
			_leftCount = num;
		}
	}

	public override void Record()
	{
		base.Record();
		_selfRecords.Record(_leftCount);
	}
}
