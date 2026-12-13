using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class SwordLevelMercenaryStaticActorPool : StaticActorPoolBase
{
	public SwordLevelMercenaryStaticActorPool(int _1, int _1)
	{
		ConfigDataSwordCompetitionBattleInfo configDataSwordCompetitionBattleInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionBattleInfo(_1);
		if (configDataSwordCompetitionBattleInfo == null)
		{
			return;
		}
		if (configDataSwordCompetitionBattleInfo.YongLevelInc > 0)
		{
			_1 += configDataSwordCompetitionBattleInfo.YongLevelInc;
		}
		if (_1 > ConfigDataCharacterLevelInfo.CharLevelMax)
		{
			_1 = ConfigDataCharacterLevelInfo.CharLevelMax;
		}
		foreach (int yongId in configDataSwordCompetitionBattleInfo.YongIds)
		{
			IStaticActor staticActor = StaticActor.Builder._0024TnB(yongId, _1, StaticActorSourceFromType.Mercenary);
			if (staticActor != null)
			{
				_0024bRb(staticActor);
				continue;
			}
			DebugUtility._0024Pdb("SwordLevelMercenaryStaticActorPool BuildCustomNpcInfo fail charId:{0}", yongId);
		}
	}

	public override bool _0024mld(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_SwordCompetitionMercenary;
	}
}
