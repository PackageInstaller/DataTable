public class SkillDynamicParam : IBattleDataClear
{
	public IndicatorDir SkillDir { get; private set; } = IndicatorDir.None;

	public void Init(IndicatorDir skillDir)
	{
		SkillDir = skillDir;
	}

	public void Clear()
	{
		SkillDir = IndicatorDir.None;
	}
}
