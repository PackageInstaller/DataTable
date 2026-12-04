using System.Collections.Generic;

namespace Model;

public class RoleInfo : TrialCardItem
{
	public int id;

	public int grade;

	public long gradeExp;

	public long getTime;

	public int usingSkin;

	public int usingWeaponSkin;

	public int usingWeaponSkin_2;

	public List<int> listPassiveSkill;

	public List<int> listSkillRedPoint;

	public List<int> listRewardFlags;

	public bool isNew;

	public int trailingEffectId;

	public Dictionary<int, RoleWearADData> dicRoleWearADData;

	public bool IsSkillRed(int skillId)
	{
		return listSkillRedPoint.Contains(skillId);
	}
}
