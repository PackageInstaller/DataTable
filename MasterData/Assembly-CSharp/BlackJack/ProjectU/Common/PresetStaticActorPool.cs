using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class PresetStaticActorPool : StaticActorPoolBase
{
	public PresetStaticActorPool(IEnumerable<int> p1, int p2)
	{
		foreach (int item in p1)
		{
			IStaticActor staticActor = StaticActor.Builder._0024WOB(item, p2, StaticActorSourceFromType.PresetLevelActorPool);
			if (staticActor != null)
			{
				_0024Lsb(staticActor);
				continue;
			}
			DebugUtility._0024WDb("GamePlayerCompCharacterBase::CreateStaticActor actor init fail charId:{0}", item);
		}
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		return p1 == StaticActorPoolType.StaticActorPoolType_PresetLevel;
	}
}
