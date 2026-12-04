namespace IQIGame.Onigao.GamePlay;

public class HeroSkill : SkillBaseData
{
	public HeroData belongHero { get; private set; }

	public HeroSkill Sync(int skillCid, int skillLev, bool isUnlock, HeroData belongHero)
	{
		Sync(skillCid, skillLev, isUnlock);
		this.belongHero = belongHero;
		return this;
	}

	protected override void OnClear()
	{
		belongHero = null;
	}

	public new static HeroSkill NewInstance()
	{
		return new HeroSkill();
	}
}
