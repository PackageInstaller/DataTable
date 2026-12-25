using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[AttributeUsage(AttributeTargets.Class)]
public class GuideActionAttibute : Attribute
{
	public UserGuideTriggerActionType type;

	public GuideActionAttibute(UserGuideTriggerActionType p1)
	{
		type = p1;
	}
}
