public class ShowHitEffectLogic : BaseSkillLogic
{
	private string _effectName = string.Empty;

	private bool _needTimelineEvent;

	private bool _isSplash;

	private bool _isRepair;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("effect_name"))
		{
			_effectName = data.SkillParamDic.get_Item("effect_name").ToString();
		}
		if (data.SkillParamDic.ContainsKey("need_timeline_event"))
		{
			_needTimelineEvent = data.SkillParamDic.get_Item("need_timeline_event").ToString() == "1";
		}
		if (data.SkillParamDic.ContainsKey("is_splash"))
		{
			_isSplash = data.SkillParamDic.get_Item("is_splash").ToString() == "1";
		}
		if (data.SkillParamDic.ContainsKey("is_repair"))
		{
			_isRepair = data.SkillParamDic.get_Item("is_repair").ToString() == "1";
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseUnitCtrl target = inputData.Target;
		HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		if (_needTimelineEvent)
		{
			string timelineEvent = ((!_isSplash) ? "hit" : "hitSplash");
			battleData.Init(_unit, target, timelineEvent, _isRepair);
			data.AppendPerform(battleData);
		}
		else if (!string.IsNullOrEmpty(_effectName))
		{
			battleData.InitWitoutEvent(_unit, target, _effectName, _isRepair);
			data.AppendPerform(battleData);
		}
		else
		{
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_effectName = string.Empty;
		_needTimelineEvent = false;
		_isSplash = false;
		_isRepair = false;
	}
}
