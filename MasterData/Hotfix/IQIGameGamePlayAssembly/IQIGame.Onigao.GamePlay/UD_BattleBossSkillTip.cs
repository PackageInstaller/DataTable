using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_BattleBossSkillTip : UIBaseData
{
	public readonly struct SkillData(int skillID, int lv)
	{
		public readonly int skillID = skillID;

		public readonly int lv = lv;
	}

	public List<SkillData> skills = new List<SkillData>();

	public bool isSingleSkill;

	public override void OnPoolReset()
	{
		skills.Clear();
		isSingleSkill = false;
	}

	public static UD_BattleBossSkillTip Create(SkillViewComponent.SkillView skill)
	{
		UD_BattleBossSkillTip uD_BattleBossSkillTip = ClassPool<UD_BattleBossSkillTip>.Get();
		uD_BattleBossSkillTip.isSingleSkill = true;
		uD_BattleBossSkillTip.skills.Add(new SkillData(skill.skillID, skill.lv));
		return uD_BattleBossSkillTip;
	}

	public static UD_BattleBossSkillTip Create(List<SkillViewComponent.SkillView> skills)
	{
		UD_BattleBossSkillTip uD_BattleBossSkillTip = ClassPool<UD_BattleBossSkillTip>.Get();
		uD_BattleBossSkillTip.isSingleSkill = false;
		for (int i = 0; i < skills.Count; i++)
		{
			uD_BattleBossSkillTip.skills.Add(new SkillData(skills.get_Item(i).skillID, skills.get_Item(i).lv));
		}
		return uD_BattleBossSkillTip;
	}
}
