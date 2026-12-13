using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorSkill4Char : IBattleActorSkill
{
	ActorSkillNormalAttackBase _0024UeC();

	List<BattleGridInfo4Select> _0024veC(Grid2D _1);

	List<BattleGridInfo4Attack> _0024VeC(Grid2D _1);

	List<BattleGridInfo4Select> _0024weC(Grid2D _1, ActorSkillBase _1);

	List<BattleGridInfo4Attack> _0024WeC(Grid2D _1, ActorSkillBase _1);

	ActorSkillBase _0024ZeC(int _1, ActorBufBase _1);

	BattleActorChar _0024aEC(BattleActorBase _1);

	BattleActorChar _0024AEC(BattleActorBase _1, bool _1);

	CooperateAttackInfo _0024bEC();

	BattleActorChar _0024BEC(BattleActorChar _1, ActorSkillBase _1, out ActorBufCooperateBase _1);

	void _0024cEC(int _1);
}
