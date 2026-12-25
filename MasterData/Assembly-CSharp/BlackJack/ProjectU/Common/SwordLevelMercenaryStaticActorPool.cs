using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class SwordLevelMercenaryStaticActorPool : StaticActorPoolBase
{
	public SwordLevelMercenaryStaticActorPool(int p1, int p2)
	{
		ConfigDataSwordCompetitionBattleInfo configDataSwordCompetitionBattleInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionBattleInfo(p2);
		if (configDataSwordCompetitionBattleInfo == null)
		{
			return;
		}
		if (configDataSwordCompetitionBattleInfo.YongLevelInc > 0)
		{
			p1 += configDataSwordCompetitionBattleInfo.YongLevelInc;
		}
		if (p1 > ConfigDataCharacterLevelInfo.CharLevelMax)
		{
			p1 = ConfigDataCharacterLevelInfo.CharLevelMax;
		}
		foreach (int yongId in configDataSwordCompetitionBattleInfo.YongIds)
		{
			IStaticActor staticActor = StaticActor.Builder._0024xOB(yongId, p1, StaticActorSourceFromType.Mercenary);
			if (staticActor != null)
			{
				_0024Lsb(staticActor);
				continue;
			}
			DebugUtility._0024WDb("SwordLevelMercenaryStaticActorPool BuildCustomNpcInfo fail charId:{0}", yongId);
		}
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		return p1 == StaticActorPoolType.StaticActorPoolType_SwordCompetitionMercenary;
	}
}
