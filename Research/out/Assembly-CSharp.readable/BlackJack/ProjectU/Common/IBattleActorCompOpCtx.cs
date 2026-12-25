using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompOpCtx
{
	List<BattleGridInfo4Move> _0024WJC();

	List<BattleGridInfo4Move> _0024BkC();

	List<BattleGridInfo4Select> _0024ckC();

	List<BattleGridInfo4Select> _0024CkC(ActorSkillBase p1);

	List<BattleGridInfo4Select> _0024dkC();

	List<BattleGridInfo4Select> _0024DkC(ActorSkillBase p1);

	List<BattleGridInfo4Attack> _0024ekC();

	List<BattleGridInfo4Attack> _0024EkC(ActorSkillBase p1);

	List<BattleGridInfo4Attack> _0024pJC();

	List<BattleGridInfo4Attack> _0024PJC(ActorSkillBase p1);

	BattleGrid _0024qJC(BattleGrid p1, Grid2D? p2);

	BattleGrid _0024QJC(BattleGrid p1, Grid2D? p2, ActorSkillBase p3);

	void _0024rJC(bool p1);
}
