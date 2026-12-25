using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorCompPresetPropertiesProvider : ActorCompPropertiesProvider
{
	public ActorCompPresetPropertiesProvider(ICommonActorCompOwner p1, Dictionary<PropertiesId, Fix64> p2)
		: base(p1)
	{
	}
}
