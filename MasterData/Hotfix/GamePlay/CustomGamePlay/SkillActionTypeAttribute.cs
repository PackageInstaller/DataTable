using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Class)]
public class SkillActionTypeAttribute : Attribute
{
	public ESkillActionType SkillActionType;

	public SkillActionTypeAttribute(ESkillActionType skillActionType)
	{
		SkillActionType = skillActionType;
	}
}
