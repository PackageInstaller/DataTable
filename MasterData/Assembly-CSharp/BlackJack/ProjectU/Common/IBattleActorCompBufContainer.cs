using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompBufContainer : IBattleActorComp, ICommonActorComp, IBattleActorBufContainer, ICommonActorCompBufContainer
{
	void _0024rPC();

	bool _0024MPC();

	void _0024XPC();

	bool _0024yPC();

	bool _0024YPC();

	bool _0024zPC();

	bool _0024VPC();

	bool _0024wPC();

	bool _0024WPC();

	Grid2D? _0024HqC();

	List<BattleGrid> _0024iqC();

	void _0024IqC();

	bool _0024xPC();

	int _0024EqC();

	void _0024fqC(ActorBufBase _1, int _1);

	List<BattleGrid> _0024pqC();

	bool _0024PqC();

	void _0024hqC(BattleEvent _1);
}
