using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_SkillTip : UIBaseData
{
	public SkillBaseData skillData { get; private set; }

	private void Init(SkillBaseData skillData)
	{
		this.skillData = skillData;
	}

	public static UD_SkillTip Create(SkillBaseData skillData)
	{
		UD_SkillTip uD_SkillTip = ClassPool<UD_SkillTip>.Get();
		uD_SkillTip.Init(skillData);
		return uD_SkillTip;
	}

	public override void OnPoolReset()
	{
		skillData = null;
	}
}
