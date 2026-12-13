using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class CharacterInnerForceInfo
{
	public Dictionary<PropertiesId, int> TotalProperties = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	public List<int> ActiveArcaneSkillIds = new List<int>();

	public List<int> PassiveArcaneSkillIds = new List<int>();

	public int Point;

	[CompilerGenerated]
	private InnerForceRefinedInfo _0024KjA;

	public InnerForceRefinedInfo RefinedInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024KjA;
		}
		[CompilerGenerated]
		set
		{
			_0024KjA = value;
		}
	}

	public static CharacterInnerForceInfo _0024zIb(int _1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = new CharacterInnerForceInfo();
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(_1);
		if (configDataInnerForceCharacterInfo == null)
		{
			return characterInnerForceInfo;
		}
		foreach (CommonPropertyInfo totalProperty in ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(configDataInnerForceCharacterInfo.RefinedTemplateId).TotalProperties)
		{
			characterInnerForceInfo.TotalProperties.Add(totalProperty.Id, totalProperty.Value);
		}
		foreach (int arcaneSkill in configDataInnerForceCharacterInfo.ArcaneSkills)
		{
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(_1, arcaneSkill);
			if (configDataInnerForceArcaneSkillInfo.IsActive1)
			{
				characterInnerForceInfo.ActiveArcaneSkillIds.Add(configDataInnerForceArcaneSkillInfo.Skill1);
			}
			else
			{
				characterInnerForceInfo.PassiveArcaneSkillIds.Add(configDataInnerForceArcaneSkillInfo.Skill1);
			}
			if (configDataInnerForceArcaneSkillInfo.IsActive2)
			{
				characterInnerForceInfo.ActiveArcaneSkillIds.Add(configDataInnerForceArcaneSkillInfo.Skill2);
			}
			else
			{
				characterInnerForceInfo.PassiveArcaneSkillIds.Add(configDataInnerForceArcaneSkillInfo.Skill2);
			}
		}
		characterInnerForceInfo.Point = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_InnerForcePointMax);
		return characterInnerForceInfo;
	}

	public static CharacterInnerForceInfo _0024ZIb(CharInstanceInnerForceInfo _1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = new CharacterInnerForceInfo();
		foreach (KeyValuePair<PropertiesId, int> totalProperty in _1.TotalProperties)
		{
			characterInnerForceInfo.TotalProperties.Add(totalProperty.Key, totalProperty.Value);
		}
		characterInnerForceInfo.ActiveArcaneSkillIds.AddRange(_1.ActiveArcaneSkillIds);
		characterInnerForceInfo.PassiveArcaneSkillIds.AddRange(_1.PassiveArcaneSkillIds);
		characterInnerForceInfo.Point = _1.Point;
		return characterInnerForceInfo;
	}

	public void _0024ajb()
	{
		Point = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_InnerForcePointMax);
	}

	public CharacterInnerForceInfo _0024Ajb()
	{
		CharacterInnerForceInfo characterInnerForceInfo = new CharacterInnerForceInfo();
		foreach (KeyValuePair<PropertiesId, int> totalProperty in TotalProperties)
		{
			characterInnerForceInfo.TotalProperties.Add(totalProperty.Key, totalProperty.Value);
		}
		characterInnerForceInfo.ActiveArcaneSkillIds.AddRange(ActiveArcaneSkillIds);
		characterInnerForceInfo.PassiveArcaneSkillIds.AddRange(PassiveArcaneSkillIds);
		characterInnerForceInfo.Point = Point;
		if (RefinedInfo != null)
		{
			characterInnerForceInfo.RefinedInfo = RefinedInfo._0024bjb();
		}
		return characterInnerForceInfo;
	}

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this);
	}
}
