using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Battle;

public class LoaderCharacterBase : LoaderBase
{
	protected ConfigDataCharacterInfo m_characterInfo;

	protected ConfigDataCharacterShowInfo m_characterShowInfo;

	protected int m_weaponGrade;

	protected int m_characterId;

	protected int m_characterShowId;

	public LoaderCharacterBase(int p1, int p2, int p3)
		: base(p3)
	{
		m_characterId = p1;
		m_weaponGrade = p2;
		m_characterShowId = p3;
	}

	protected override void CollectResource()
	{
		m_characterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_characterId);
		if (m_characterInfo == null)
		{
			Debug.LogError("[Error] Missing CharacterInfo:" + m_characterId);
			return;
		}
		if (m_characterShowId == 0)
		{
			m_characterShowId = m_characterInfo.CharacterShowId;
		}
		m_characterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(m_characterShowId);
		CollectCharacterCommonResourcePath();
		CollectCharacterModeResourcePath();
		CollectCharacterWeaponResourcePath();
		CollectPositiveSkillResourcePath();
		CollectPassiveSkillResourcePath();
	}

	protected virtual void CollectCharacterCommonResourcePath()
	{
	}

	protected virtual void CollectCharacterModeResourcePath()
	{
		AddResourcePath(m_characterShowInfo.GetCharSimpleResourcePath());
	}

	protected virtual void CollectCharacterWeaponResourcePath()
	{
		if (m_characterShowInfo.WeaponShowType == 2)
		{
			ConfigDataWeaponInfo configDataWeaponInfo = ConfigDataLoader.Instance.GetConfigDataWeaponInfo(m_characterShowInfo.GetCharWeaponInfoId(m_weaponGrade));
			if (configDataWeaponInfo != null)
			{
				AddResourcePath(configDataWeaponInfo.ResPath1);
				AddResourcePath(configDataWeaponInfo.ResPath2);
			}
		}
	}

	protected virtual void CollectPositiveSkillResourcePath()
	{
	}

	protected virtual void CollectPassiveSkillResourcePath()
	{
	}
}
