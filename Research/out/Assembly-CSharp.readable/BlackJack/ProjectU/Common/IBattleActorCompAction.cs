using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompAction : IBattleActorComp, ICommonActorComp, IBattleActorAction
{
	void _0024zRC();

	void _0024dsC(int p1);

	void _0024DsC();

	void _0024asC();

	void _0024csC(bool p1);

	void _0024WRC(int p1);

	void _0024xRC(int p1);

	void _0024yRC(bool p1);

	void _0024YRC();

	void _0024tRC(bool p1 = false, BattleActorBase p2 = null);

	void _0024TRC(bool p1 = false, BattleActorBase p2 = null);

	void _0024uRC(int p1, bool p2 = false);

	void _0024wRC(int p1, IEnumerable<int> p2);

	void _0024vRC(int p1, IEnumerable<int> p2, ActorBufBase p3);

	void _0024VRC(int p1);

	void _0024URC(int p1);

	void _0024ZRC();

	void _0024CsC(string p1 = "");

	void _0024BsC();

	void _0024XRC(int p1);

	void _0024AsC();

	void _0024bsC();
}
