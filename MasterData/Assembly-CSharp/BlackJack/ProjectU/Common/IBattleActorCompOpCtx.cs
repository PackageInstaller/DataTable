using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompOpCtx
{
	List<BattleGridInfo4Move> _0024EEC();

	List<BattleGridInfo4Move> _0024JEC();

	List<BattleGridInfo4Select> _0024kEC();

	List<BattleGridInfo4Select> _0024KEC(ActorSkillBase _1);

	List<BattleGridInfo4Select> _0024lEC();

	List<BattleGridInfo4Select> _0024LEC(ActorSkillBase _1);

	List<BattleGridInfo4Attack> _0024mEC();

	List<BattleGridInfo4Attack> _0024MEC(ActorSkillBase _1);

	List<BattleGridInfo4Attack> _0024xeC();

	List<BattleGridInfo4Attack> _0024XeC(ActorSkillBase _1);

	BattleGrid _0024yeC(BattleGrid _1, Grid2D? _1);

	BattleGrid _0024YeC(BattleGrid _1, Grid2D? _1, ActorSkillBase _1);

	void _0024zeC(bool _1);
}
