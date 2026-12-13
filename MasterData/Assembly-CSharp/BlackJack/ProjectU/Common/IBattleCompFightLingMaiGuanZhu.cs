using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompFightLingMaiGuanZhu
{
	int _0024oYC(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1);

	int _0024OYC(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1, out List<int> _1);

	int _0024mYC(BattleActorChar _1, ActorSkillBase _1, BattleGrid _1, BattleGrid _1, out List<int> _1);
}
