using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class SkillInitData
{
	public int attackSkillId;

	public int attackSkillIdLevel;

	public List<SkillBaseData> passiveSkillList;

	public List<SkillBaseData> skillList;

	public List<SkillBaseData> backupSkillList;

	public List<SkillBaseData> kiBoVersusSkillList;

	public List<SkillBaseData> popperPartySkillList;

	public void OnReset()
	{
		attackSkillIdLevel = 0;
		attackSkillId = 0;
		passiveSkillList.Clear();
		skillList.Clear();
		backupSkillList.Clear();
		kiBoVersusSkillList.Clear();
		popperPartySkillList.Clear();
	}
}
