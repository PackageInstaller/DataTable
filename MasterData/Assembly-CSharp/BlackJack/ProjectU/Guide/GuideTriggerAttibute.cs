using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[AttributeUsage(AttributeTargets.Class)]
public class GuideTriggerAttibute : Attribute
{
	public UserGuideTriggerType type;

	public GuideTriggerAttibute(UserGuideTriggerType p1)
	{
		type = p1;
	}
}
