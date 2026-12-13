using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class LoaderCombatCharacter : LoaderBattleCharacter
{
	public LoaderCombatCharacter(int _1, int _1, int _1)
		: base(_1, _1, _1)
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

	protected override void CollectPositiveSkillResPath(int _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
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
				AddResourcePath(GetSkillEffectPath(_1, configDataSkillInfo.OnHitRestrainEffect));
			}
			if (configDataSkillInfo.OnHitDefenseEffect != 0)
			{
				AddResourcePath(GetSkillEffectPath(_1, configDataSkillInfo.OnHitDefenseEffect));
			}
		}
	}

	private void GetSkillBehaviorEffectPath(List<int> _1)
	{
		foreach (int item in _1)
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

	private string GetDramaEffectPath(int _1, int _1)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(_1);
		if (configDataCharacterEffectInfo == null)
		{
			Debug.LogError($"[Effect] DramaBehavior {_1} 的特效id不存在{_1}");
			return "";
		}
		return configDataCharacterEffectInfo.ResPath;
	}

	private string GetSkillEffectPath(int _1, int _1)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(_1);
		if (configDataCharacterEffectInfo == null)
		{
			Debug.LogError($"[Effect] 技能{_1}的特效id不存在{_1}");
			return "";
		}
		return configDataCharacterEffectInfo.ResPath;
	}
}
