using GameLogic.Data;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAttribute
{
	private int[] _attributes = new int[6];

	public static SkillAttribute Sum(params SkillAttribute[] parts)
	{
		SkillAttribute skillAttribute = new SkillAttribute();
		for (int i = 0; i < parts.Length; i++)
		{
			for (int j = 0; j < skillAttribute._attributes.Length; j++)
			{
				skillAttribute._attributes[j] += parts[i]._attributes[j];
			}
		}
		return skillAttribute;
	}

	public static SkillAttribute Minus(SkillAttribute m1, SkillAttribute m2)
	{
		SkillAttribute skillAttribute = new SkillAttribute();
		if (m1 != null && m2 != null)
		{
			for (int i = 0; i < skillAttribute._attributes.Length; i++)
			{
				skillAttribute._attributes[i] = m1._attributes[i] - m2._attributes[i];
			}
		}
		return skillAttribute;
	}

	public int Get(SkillAttribKey key)
	{
		return _attributes[(int)key];
	}

	public void Set(SkillAttribKey key, int value)
	{
		_attributes[(int)key] = value;
	}

	public SkillAttribute Sum(SkillAttribute sa)
	{
		for (int i = 0; i < _attributes.Length; i++)
		{
			_attributes[i] += sa._attributes[i];
		}
		return this;
	}

	public void Refresh(SkillAttribute sa)
	{
		for (int i = 0; i < _attributes.Length; i++)
		{
			_attributes[i] = sa._attributes[i];
		}
	}

	public void Refresh(GameData_Skill skillData)
	{
		_attributes[0] = 0;
		_attributes[1] = skillData.cd;
		_attributes[2] = skillData.rp;
		_attributes[3] = skillData.launchRp;
		_attributes[4] = skillData.slp;
		_attributes[5] = Mathf.Max(skillData.maxUsageCount, 1);
	}

	public void Refresh(GameData_SkillLevel skillLevelData)
	{
		_attributes[0] = 0;
		_attributes[1] = skillLevelData.cd;
		_attributes[2] = skillLevelData.rp;
		_attributes[4] = skillLevelData.slp;
	}
}
