public class Skill40114Buff : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	private StatusData _statusData;

	private int _addPower = 1;

	private bool _addBuff;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addPower = int.Parse(_skill.skBase.SkillParameter[0]);
		_statusData = new StatusData(_skill.skBase.BuffData.get_Item(0));
		if (GameCtrl.inst.MapInfo.battleTime == BattleTime.NighttimeWithSkill || GameCtrl.inst.MapInfo.battleTime == BattleTime.Nighttime)
		{
			_statusData.Layer++;
			_addPower++;
		}
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(137, OnSkill20110ReturnFinish, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 137);
	}

	private void OnSkill20110ReturnFinish(int eventId, IParam param)
	{
		OnlyUnitIdEvtParam onlyUnitIdEvtParam = param as OnlyUnitIdEvtParam;
		if (onlyUnitIdEvtParam.dynamicId == _dynamicId)
		{
			if (_unit.model.ActiveSkill.Count > 1)
			{
				int iD = _unit.model.ActiveSkill.get_Item(1).ID;
				ChargePowerData.RawChargePower(onlyUnitIdEvtParam.PerformData, _unit, iD, _addPower);
			}
			RawAddBuffCommand.CreateAndExcute(onlyUnitIdEvtParam.PerformData, _unit, _unit, _statusData);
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
		_skillEventListener.RawRemoveListener(performData, 137);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
