using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompBufTriggerProcess : IBattleActorComp, ICommonActorComp, ILogicEventListener
{
	void _0024FrC(BattleStageType _1, bool _1, int _1, BattleActorBase _1);

	bool _0024grC(List<ActorBufBase> _1, BufFuncType _1, Func<ActorBufBase, bool> _1 = null);

	void _0024hrC();

	void _0024GrC();

	bool _0024HrC(bool _1);

	void _0024irC();
}
