using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorSkill4Char : IBattleActorSkill
{
	ActorSkillNormalAttackBase _0024MJC();

	List<BattleGridInfo4Select> _0024nJC(Grid2D p1);

	List<BattleGridInfo4Attack> _0024NJC(Grid2D p1);

	List<BattleGridInfo4Select> _0024oJC(Grid2D p1, ActorSkillBase p2);

	List<BattleGridInfo4Attack> _0024OJC(Grid2D p1, ActorSkillBase p2);

	ActorSkillBase _0024RJC(int p1, ActorBufBase p2);

	BattleActorChar _0024sJC(BattleActorBase p1);

	BattleActorChar _0024SJC(BattleActorBase p1, bool p2);

	CooperateAttackInfo _0024tJC();

	BattleActorChar _0024TJC(BattleActorChar p1, ActorSkillBase p2, out ActorBufCooperateBase p3);

	void _0024uJC(int p1);
}
