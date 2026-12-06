public class RemoveEffectLogic : BaseSkillLogic
{
	private bool _coverEffect;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("is_cover_effect"))
		{
			_coverEffect = data.SkillParamDic.get_Item("is_cover_effect").ToString() == "1";
		}
		else
		{
			_coverEffect = true;
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		RemoveEffectData battleData = BattleDataPool.Inst.GetBattleData<RemoveEffectData>();
		battleData.Init(inputData.Target, _coverEffect);
		battleData.PreExcute();
		data.AppendPerform(battleData);
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_coverEffect = false;
	}
}
