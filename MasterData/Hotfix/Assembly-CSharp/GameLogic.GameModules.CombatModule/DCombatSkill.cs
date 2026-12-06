using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatSkill
{
	private DCombater _owner;

	private Skill _skill;

	private SkillAttribute _attributes;

	public List<int> ExecutedAuxSkillActionAfterCdReset = new List<int>();

	public int MaxCDAdd;

	public float MaxCDPercentAdd;

	public float CDAddSpeedUp;

	private static List<DCombatBuff> _tempGetSkillCostRatio = new List<DCombatBuff>();

	public Skill BindSkill => _skill;

	public DCombater dCombater => _owner;

	public float CurCD { get; private set; }

	public int CurUsageCount { get; private set; }

	public int MaxUsageCount
	{
		get
		{
			int num = _attributes.Get(SkillAttribKey.MaxUseCount);
			if (_owner != null && _skill != null && _skill.Data != null)
			{
				num += _owner.GetSkillUsageCountBonus(_skill.Data.alias);
			}
			return num;
		}
	}

	public int MaxCD
	{
		get
		{
			if (MaxCDAdd != 0 || MaxCDPercentAdd != 0f)
			{
				int num = _attributes.Get(SkillAttribKey.CD);
				num = ((MaxCDAdd == 0) ? (num + (int)((float)num * MaxCDPercentAdd)) : (num + MaxCDAdd));
				return Mathf.Max(0, num);
			}
			return _attributes.Get(SkillAttribKey.CD);
		}
	}

	public int UseRP => (int)((float)_attributes.Get(SkillAttribKey.RP) * GetSkillCostRatio(0));

	public int LaunchRP => (int)((float)_attributes.Get(SkillAttribKey.LaunchRP) * GetSkillCostRatio(0));

	public int UseSLP => (int)((float)_attributes.Get(SkillAttribKey.SLP) * GetSkillCostRatio(1));

	public DCombatSkill(DCombater owner, Skill skill)
	{
		_owner = owner;
		_skill = skill;
		_attributes = skill.GetAttributes();
		CurUsageCount = MaxUsageCount;
	}

	public void Update(float deltaTime)
	{
		GameData_Skill data = _skill.Data;
		if (data == null || (data.coolDownType != 0 && (data.coolDownType != 1 || !_owner.Valid) && (data.coolDownType != 2 || _owner.Valid)))
		{
			return;
		}
		float curCD = CurCD;
		curCD -= deltaTime * (1f + CDAddSpeedUp);
		curCD = Mathf.Clamp(curCD, 0f, float.PositiveInfinity);
		if (curCD == CurCD)
		{
			return;
		}
		CurCD = curCD;
		if (_owner.Team != null && _owner.Team.InManual)
		{
			if (CurCD <= 0f)
			{
				CurUsageCount = Mathf.Min(CurUsageCount + 1, MaxUsageCount);
				if (CurUsageCount < MaxUsageCount)
				{
					CurCD = (float)MaxCD * 0.001f;
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Combat__SkillCDEnd>()?.Invoke(_owner, data.ID);
				}
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Combat__SkillCDUpdate>()?.Invoke(_owner, data.ID, MaxCD, curCD);
			}
		}
		if (CurCD <= 0f && ExecutedAuxSkillActionAfterCdReset.Count > 0)
		{
			ExecutedAuxSkillActionAfterCdReset.Clear();
		}
	}

	public void ResetCD()
	{
		if (CurUsageCount > 0)
		{
			CurUsageCount--;
		}
		if (CurCD <= 0f)
		{
			CurCD = (float)MaxCD * 0.001f;
		}
		ExecutedAuxSkillActionAfterCdReset.Clear();
	}

	public void ChangeCurUsageCount(int change)
	{
		CurUsageCount += change;
		CurUsageCount = CurUsageCount.Between(0, MaxUsageCount);
	}

	public void ChangeSkillCd(float in_changeValue)
	{
		if (MaxUsageCount > 0 && CurUsageCount < MaxUsageCount && MaxCD > 0)
		{
			CurCD += in_changeValue;
			if (CurCD >= 0f)
			{
				CurCD = Mathf.Min(CurCD, (float)MaxCD * 0.001f);
				return;
			}
			while (CurUsageCount < MaxUsageCount)
			{
				CurUsageCount++;
				CurCD += MaxCD;
				if (CurCD > 0f)
				{
					break;
				}
			}
			if (CurUsageCount == MaxUsageCount)
			{
				CurCD = 0f;
				if (_skill.Data != null)
				{
					Singleton<SignalManager>.Get().Find<Signal_Combat__SkillCDEnd>()?.Invoke(_owner, _skill.Data.ID);
				}
			}
			CurCD = Mathf.Min(CurCD, (float)MaxCD * 0.001f);
		}
		else
		{
			CurCD += in_changeValue;
			CurCD = Mathf.Min(CurCD, (float)MaxCD * 0.001f);
		}
	}

	public float GetSkillCostRatio(int in_type)
	{
		if (_owner == null)
		{
			return 1f;
		}
		_tempGetSkillCostRatio.Clear();
		_owner.GetBuffOfType(62, _tempGetSkillCostRatio);
		if (_tempGetSkillCostRatio.Count > 0)
		{
			foreach (DCombatBuffSkillCostChange item in _tempGetSkillCostRatio)
			{
				if (item.skillId == _skill?.Data.ID && item.type == in_type)
				{
					_tempGetSkillCostRatio.Clear();
					return 1f + item.costRatio;
				}
			}
		}
		_tempGetSkillCostRatio.Clear();
		return 1f;
	}
}
