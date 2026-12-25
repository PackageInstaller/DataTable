using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public class LoaderBattleCharacter : LoaderCharacterBase
{
	public LoaderBattleCharacter(int p1, int p2, int p3)
		: base(p1, p2, p3)
	{
	}

	protected override void CollectCharacterModeResourcePath()
	{
		AddResourcePath(m_characterShowInfo.ResPath);
	}

	protected override void CollectCharacterCommonResourcePath()
	{
		AddResourcePath(CommonUtility.GetCareerPath(m_characterInfo.Career));
		AddResourcePath(CommonUtility.GetPropertyPath(m_characterInfo.ActorSign));
		AddResourcePath(m_characterShowInfo.Head);
	}

	protected override void CollectPositiveSkillResourcePath()
	{
		CollectPositiveSkillResPath(m_characterInfo.InitNormalSkillId);
		foreach (int initSkillId in m_characterInfo.InitSkillIdList)
		{
			CollectPositiveSkillResPath(initSkillId);
		}
	}

	protected virtual void CollectPositiveSkillResPath(int p1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
		if (configDataSkillInfo != null)
		{
			AddResourcePath(configDataSkillInfo.Icon);
		}
	}

	protected override void CollectPassiveSkillResourcePath()
	{
		foreach (int initPassiveSkillId in m_characterInfo.InitPassiveSkillIdList)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(initPassiveSkillId);
			if (configDataPassiveSkillInfo != null)
			{
				AddResourcePath(configDataPassiveSkillInfo.Icon);
			}
		}
	}
}
