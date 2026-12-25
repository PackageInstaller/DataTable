using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompFightLingMaiGuanZhu
{
	int _0024pZC(BattleActorChar p1, ActorSkillBase p2, DamageInfo p3, bool p4);

	int _0024PZC(BattleActorChar p1, ActorSkillBase p2, DamageInfo p3, bool p4, out List<int> p5);

	int _0024nZC(BattleActorChar p1, ActorSkillBase p2, BattleGrid p3, BattleGrid p4, out List<int> p5);
}
