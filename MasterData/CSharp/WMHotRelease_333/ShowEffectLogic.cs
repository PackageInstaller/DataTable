public class ShowEffectLogic : BaseSkillLogic
{
	private string _effectName = string.Empty;

	private string _timelineEvent = string.Empty;

	private bool _isHit;

	private bool _coverEffect;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("effect_name"))
		{
			_effectName = data.SkillParamDic.get_Item("effect_name").ToString();
		}
		if (data.SkillParamDic.ContainsKey("timeline_event"))
		{
			_timelineEvent = data.SkillParamDic.get_Item("timeline_event").ToString();
		}
		if (data.SkillParamDic.ContainsKey("is_cover_effect"))
		{
			_coverEffect = data.SkillParamDic.get_Item("is_cover_effect").ToString() == "1";
		}
		if (data.SkillParamDic.ContainsKey("is_hit"))
		{
			_isHit = data.SkillParamDic.get_Item("is_hit").ToString() == "1";
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseUnitCtrl target = inputData.Target;
		if (_coverEffect)
		{
			RawShowEffectCommand.CreateAndExcute(data, target);
		}
		else if (!string.IsNullOrEmpty(_effectName))
		{
			BaseUnitCtrl attacker = ((_grid != null) ? null : _unit);
			if (_isHit)
			{
				RawShowEffectCommand.CreateAndExcute(data, attacker, target, _effectName, _timelineEvent);
			}
			else
			{
				RawShowEffectCommand.CreateAndExcute(data, attacker, target, _effectName, isRepair: true);
			}
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_effectName = string.Empty;
		_timelineEvent = string.Empty;
		_isHit = false;
		_coverEffect = false;
	}
}
