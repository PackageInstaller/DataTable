using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorSkill4Char : IBattleActorSkill
{
	ActorSkillNormalAttackBase _0024QIC();

	List<BattleGridInfo4Select> _0024rIC(Grid2D _1);

	List<BattleGridInfo4Attack> _0024RIC(Grid2D _1);

	List<BattleGridInfo4Select> _0024sIC(Grid2D _1, ActorSkillBase _1);

	List<BattleGridInfo4Attack> _0024SIC(Grid2D _1, ActorSkillBase _1);

	ActorSkillBase _0024VIC(int _1, ActorBufBase _1);

	BattleActorChar _0024wIC(BattleActorBase _1);

	BattleActorChar _0024WIC(BattleActorBase _1, bool _1);

	CooperateAttackInfo _0024xIC();

	BattleActorChar _0024XIC(BattleActorChar _1, ActorSkillBase _1, out ActorBufCooperateBase _1);

	void _0024yIC(int _1);
}
