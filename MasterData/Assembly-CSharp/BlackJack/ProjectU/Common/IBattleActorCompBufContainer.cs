using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompBufContainer : IBattleActorComp, ICommonActorComp, IBattleActorBufContainer, ICommonActorCompBufContainer
{
	void _0024UlC();

	bool _0024qlC();

	void _0024bLC();

	bool _0024BLC();

	bool _0024cLC();

	bool _0024CLC();

	bool _0024zlC();

	bool _0024ZlC();

	bool _0024aLC();

	Grid2D? _0024lLC();

	List<BattleGrid> _0024LLC();

	void _0024mLC();

	bool _0024ALC();

	int _0024iLC();

	void _0024ILC(ActorBufBase _1, int _1);

	List<BattleGrid> _0024SLC();

	bool _0024tLC();

	void _0024KLC(BattleEvent _1);
}
