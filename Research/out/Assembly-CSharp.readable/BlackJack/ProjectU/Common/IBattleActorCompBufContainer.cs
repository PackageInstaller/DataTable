using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompBufContainer : IBattleActorComp, ICommonActorComp, IBattleActorBufContainer, ICommonActorCompBufContainer
{
	bool _0024jbd(int p1, bool p2, out bool p3);

	void _0024PQC();

	bool _0024lQC();

	void _0024wQC();

	bool _0024WQC();

	bool _0024xQC();

	bool _0024XQC();

	bool _0024uQC();

	bool _0024UQC();

	bool _0024vQC();

	Grid2D? _0024grC();

	List<BattleGrid> _0024GrC();

	void _0024hrC();

	bool _0024VQC();

	int _0024drC();

	void _0024DrC(ActorBufBase p1, int p2);

	List<BattleGrid> _0024NrC();

	bool _0024orC();

	void _0024FrC(BattleEvent p1);
}
