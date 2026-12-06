using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;

namespace GameLogic.GameModules.CharacterModule;

public class SkillInput
{
	private enum enumBuffCheckType
	{
		CheckSelf,
		CheckTarget
	}

	public Skill Skill;

	public GameData_CharacterInput InputData;

	public int Key;

	public int BuffId1;

	public int BuffId2;

	public int BuffId3;

	public int BuffCheckType;

	public int Priority;

	public int ExpectSpPoints;

	public SkillInput(GameData_CharacterInput characterInput)
	{
		GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(characterInput.skillId);
		if (data != null)
		{
			Skill = new Skill(data);
		}
		InputData = characterInput;
		Key = characterInput.key;
		BuffId1 = characterInput.buffId1;
		BuffId2 = characterInput.buffId2;
		BuffId3 = characterInput.buffId3;
		BuffCheckType = characterInput.buffCheckType;
		Priority = characterInput.priority;
		ExpectSpPoints = characterInput.expectSpPoints;
	}

	public bool CanRelease(DCombater combater)
	{
		if (BuffId1 != 0)
		{
			if (BuffCheckType == 0)
			{
				if (!combater.HasBuff(BuffId1))
				{
					return false;
				}
			}
			else if (combater.SkillTarget == null || !combater.SkillTarget.HasBuff(BuffId1))
			{
				return false;
			}
		}
		if (BuffId2 != 0)
		{
			if (BuffCheckType == 0)
			{
				if (!combater.HasBuff(BuffId2))
				{
					return false;
				}
			}
			else if (combater.SkillTarget == null || !combater.SkillTarget.HasBuff(BuffId2))
			{
				return false;
			}
		}
		if (BuffId3 != 0)
		{
			if (BuffCheckType == 0)
			{
				if (!combater.HasBuff(BuffId3))
				{
					return false;
				}
			}
			else if (combater.SkillTarget == null || !combater.SkillTarget.HasBuff(BuffId3))
			{
				return false;
			}
		}
		return true;
	}
}
