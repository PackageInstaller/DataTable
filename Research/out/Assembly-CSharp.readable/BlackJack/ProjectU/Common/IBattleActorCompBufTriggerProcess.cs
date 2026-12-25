using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompBufTriggerProcess : IBattleActorComp, ICommonActorComp, ILogicEventListener
{
	void _0024esC(BattleStageType p1, bool p2, int p3, BattleActorBase p4);

	bool _0024EsC(List<ActorBufBase> p1, BufFuncType p2, Func<ActorBufBase, bool> p3 = null);

	void _0024FsC();

	void _0024fsC();

	bool _0024gsC(bool p1);

	void _0024GsC();
}
