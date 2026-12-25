using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompSkill : IBattleActorComp, ICommonActorComp, IBattleActorSkill
{
	IEnumerable<ActorSkillBase> _0024rrC();

	bool _0024QrC();

	void _0024srC();

	void _0024SrC(TurnBackTimeSkillInfoOld p1);

	void _0024trC(TurnBackTimeSkillInfoOld p1);

	void _0024TrC();

	bool _0024urC(int p1);
}
