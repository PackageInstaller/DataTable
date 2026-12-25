using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class LoaderCombatCharacter : LoaderBattleCharacter
{
	public LoaderCombatCharacter(int p1, int p2, int p3)
		: base(p1, p2, p3)
	{
	}

	protected override void CollectCharacterCommonResourcePath()
	{
		base.CollectCharacterCommonResourcePath();
		if (!string.IsNullOrEmpty(m_characterShowInfo.ResPath))
		{
			AddResourcePath(m_characterShowInfo.ResPath);
		}
		if (!CharacterMotionsSetting.LowMemory && !string.IsNullOrEmpty(m_characterShowInfo.MotionSettingPath))
		{
			AddResourcePath(m_characterShowInfo.MotionSettingPath);
		}
	}

	protected override void CollectCharacterModeResourcePath()
	{
		AddResourcePath(m_characterShowInfo.ResPath);
	}

	protected override void CollectPositiveSkillResourcePath()
	{
		CollectPositiveSkillResPath(m_characterInfo.InitNormalSkillId);
		foreach (int initSkillId in m_characterInfo.InitSkillIdList)
		{
			CollectPositiveSkillResPath(initSkillId);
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

	protected override void CollectPositiveSkillResPath(int p1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
		if (configDataSkillInfo != null)
		{
			AddResourcePath(configDataSkillInfo.Icon);
			GetSkillBehaviorEffectPath(configDataSkillInfo.NormalAttackBehaviorIds);
			GetSkillBehaviorEffectPath(configDataSkillInfo.FightBackBehaviorIds);
			GetSkillBehaviorEffectPath(configDataSkillInfo.DoubleHitBehaviorIds);
			GetSkillBehaviorEffectPath(configDataSkillInfo.ChasingStrikeBehaviorIds);
			GetSkillBehaviorEffectPath(configDataSkillInfo.CastSkillBehaviorIds);
			if (configDataSkillInfo.OnHitRestrainEffect != 0)
			{
				AddResourcePath(GetSkillEffectPath(p1, configDataSkillInfo.OnHitRestrainEffect));
			}
			if (configDataSkillInfo.OnHitDefenseEffect != 0)
			{
				AddResourcePath(GetSkillEffectPath(p1, configDataSkillInfo.OnHitDefenseEffect));
			}
		}
	}

	private void GetSkillBehaviorEffectPath(List<int> p1)
	{
		foreach (int item in p1)
		{
			ConfigDataDramaBehavior configDataDramaBehavior = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(item);
			if (configDataDramaBehavior == null)
			{
				continue;
			}
			foreach (int item2 in configDataDramaBehavior.CastEffect)
			{
				AddResourcePath(GetDramaEffectPath(item, item2));
			}
			foreach (int item3 in configDataDramaBehavior.OnHitEffect)
			{
				AddResourcePath(GetDramaEffectPath(item, item3));
			}
		}
	}

	private string GetDramaEffectPath(int p1, int p2)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(p2);
		if (configDataCharacterEffectInfo == null)
		{
			Debug.LogError($"[Effect] DramaBehavior {p1} 的特效id不存在{p2}");
			return "";
		}
		return configDataCharacterEffectInfo.ResPath;
	}

	private string GetSkillEffectPath(int p1, int p2)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(p2);
		if (configDataCharacterEffectInfo == null)
		{
			Debug.LogError($"[Effect] 技能{p1}的特效id不存在{p2}");
			return "";
		}
		return configDataCharacterEffectInfo.ResPath;
	}
}
