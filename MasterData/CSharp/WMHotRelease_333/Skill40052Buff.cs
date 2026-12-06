public class Skill40052Buff : PassiveSkillCtrl
{
	private int _statusId;

	private int _addTimes;

	private SkillFlag _haveStatusFlag;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusId = int.Parse(_skill.skBase.SkillParameter[0]);
		_addTimes = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_haveStatusFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_haveStatusFlag.SetFlag(flag: false);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 0);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
	}

	private void OnBattleRound(int eventId, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (battleRoundEvtParam.currentRound == 1)
		{
			for (int i = 0; i < _skill.skBase.BuffData.Count; i++)
			{
				RawAddBuffCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(i));
			}
		}
	}

	private void OnStatusAdd(int eventId, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _statusId && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _dynamicId && !_haveStatusFlag.GetFlag())
		{
			RawCounterCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, _addTimes, TriggerFrom.Buff, _statusId, finishOnCount0: false);
			_haveStatusFlag.RawSetFlag(onStatusAddParam.PerformData, value: true);
		}
	}

	private void OnStatusEnd(int eventId, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId == _statusId)
		{
			_haveStatusFlag.RawSetFlag(onStatusEndParam.PerformData, value: false);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 0);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_haveStatusFlag.Clear();
	}
}
