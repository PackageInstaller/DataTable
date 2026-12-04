using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_HeroSkillLvPreview : UIBaseData
{
	private HeroSkill _heroSkill;

	public HeroData heroData { get; set; }

	public int skillCid { get; set; }

	public HeroSkill heroSkill => _heroSkill;

	public UD_HeroSkillLvPreview Sync(HeroData heroData, int skilCid)
	{
		this.heroData = heroData;
		skillCid = skilCid;
		heroData.skills.TryGetValue(skillCid, out _heroSkill);
		return this;
	}

	public void Clear()
	{
		heroData = null;
		skillCid = 0;
		_heroSkill = null;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_HeroSkillLvPreview NewFromPool()
	{
		return ClassPool<UD_HeroSkillLvPreview>.Get();
	}
}
