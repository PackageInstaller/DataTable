using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompSkill : IBattleActorComp, ICommonActorComp, IBattleActorSkill
{
	IEnumerable<ActorSkillBase> _0024wLC();

	bool _0024VLC();

	void _0024xLC();

	void _0024XLC(TurnBackTimeSkillInfoOld _1);

	void _0024yLC(TurnBackTimeSkillInfoOld _1);

	void _0024YLC();

	bool _0024zLC(int _1);
}
