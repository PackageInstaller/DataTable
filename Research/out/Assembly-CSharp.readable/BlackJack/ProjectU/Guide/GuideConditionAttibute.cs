using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[AttributeUsage(AttributeTargets.Class)]
public class GuideConditionAttibute : Attribute
{
	public UserGuideTriggerConditionType type;

	public GuideConditionAttibute(UserGuideTriggerConditionType p1)
	{
		type = p1;
	}
}
