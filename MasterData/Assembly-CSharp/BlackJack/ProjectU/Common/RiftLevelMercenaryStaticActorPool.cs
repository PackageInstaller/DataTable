using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class RiftLevelMercenaryStaticActorPool : StaticActorPoolBase
{
	public RiftLevelMercenaryStaticActorPool(int p1, int p2)
	{
		ConfigDataRiftLevelInfo configDataRiftLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(p2);
		if (configDataRiftLevelInfo == null)
		{
			return;
		}
		if (configDataRiftLevelInfo.YongLevelInc > 0)
		{
			p1 += configDataRiftLevelInfo.YongLevelInc;
		}
		if (p1 > ConfigDataCharacterLevelInfo.CharLevelMax)
		{
			p1 = ConfigDataCharacterLevelInfo.CharLevelMax;
		}
		foreach (int yongId in configDataRiftLevelInfo.YongIds)
		{
			IStaticActor staticActor = StaticActor.Builder._0024xOB(yongId, p1, StaticActorSourceFromType.Mercenary);
			if (staticActor != null)
			{
				_0024Lsb(staticActor);
				continue;
			}
			DebugUtility._0024WDb("RiftLevelMercenaryStaticActorPool BuildCustomNpcInfo fail charId:{0}", yongId);
		}
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		return p1 == StaticActorPoolType.StaticActorPoolType_RiftLevelMercenary;
	}
}
