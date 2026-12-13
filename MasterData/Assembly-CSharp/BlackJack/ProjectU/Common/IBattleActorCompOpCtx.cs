using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompOpCtx
{
	List<BattleGridInfo4Move> _0024AjC();

	List<BattleGridInfo4Move> _0024FjC();

	List<BattleGridInfo4Select> _0024gjC();

	List<BattleGridInfo4Select> _0024GjC(ActorSkillBase _1);

	List<BattleGridInfo4Select> _0024hjC();

	List<BattleGridInfo4Select> _0024HjC(ActorSkillBase _1);

	List<BattleGridInfo4Attack> _0024ijC();

	List<BattleGridInfo4Attack> _0024IjC(ActorSkillBase _1);

	List<BattleGridInfo4Attack> _0024tIC();

	List<BattleGridInfo4Attack> _0024TIC(ActorSkillBase _1);

	BattleGrid _0024uIC(BattleGrid _1, Grid2D? _1);

	BattleGrid _0024UIC(BattleGrid _1, Grid2D? _1, ActorSkillBase _1);

	void _0024vIC(bool _1);
}
