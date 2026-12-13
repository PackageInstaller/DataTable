using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class PresetStaticActorPool : StaticActorPoolBase
{
	public PresetStaticActorPool(IEnumerable<int> _1, int _1)
	{
		foreach (int item in _1)
		{
			IStaticActor staticActor = StaticActor.Builder._0024ooB(item, _1, StaticActorSourceFromType.PresetLevelActorPool);
			if (staticActor != null)
			{
				_0024eRb(staticActor);
				continue;
			}
			DebugUtility._0024rdb("GamePlayerCompCharacterBase::CreateStaticActor actor init fail charId:{0}", item);
		}
	}

	public override bool _0024pPd(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_PresetLevel;
	}
}
