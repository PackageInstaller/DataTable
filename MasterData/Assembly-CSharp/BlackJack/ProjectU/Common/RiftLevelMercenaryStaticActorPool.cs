using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class RiftLevelMercenaryStaticActorPool : StaticActorPoolBase
{
	public RiftLevelMercenaryStaticActorPool(int _1, int _1)
	{
		ConfigDataRiftLevelInfo configDataRiftLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(_1);
		if (configDataRiftLevelInfo == null)
		{
			return;
		}
		if (configDataRiftLevelInfo.YongLevelInc > 0)
		{
			_1 += configDataRiftLevelInfo.YongLevelInc;
		}
		if (_1 > ConfigDataCharacterLevelInfo.CharLevelMax)
		{
			_1 = ConfigDataCharacterLevelInfo.CharLevelMax;
		}
		foreach (int yongId in configDataRiftLevelInfo.YongIds)
		{
			IStaticActor staticActor = StaticActor.Builder._0024OoB(yongId, _1, StaticActorSourceFromType.Mercenary);
			if (staticActor != null)
			{
				_0024eRb(staticActor);
				continue;
			}
			DebugUtility._0024rdb("RiftLevelMercenaryStaticActorPool BuildCustomNpcInfo fail charId:{0}", yongId);
		}
	}

	public override bool _0024pPd(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_RiftLevelMercenary;
	}
}
