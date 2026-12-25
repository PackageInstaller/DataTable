using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.PathFinding;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompMap : IBattleCompBase
{
	BattleGrid _0024VEC(int p1, int p2);

	BattleGrid _0024wEC(Grid2D p1);

	IEnumerable<BattleGrid> _0024WEC(Grid2D p1, int p2);

	IEnumerable<BattleGrid> _0024xEC(Grid2D p1, Grid2D p2);

	void _0024UEC();

	int _0024vEC();

	Dijkstra _0024zEC();

	void _0024ZEC(Action<BattleGrid> p1);

	bool _0024afC(BattleActorBase p1, Grid2D p2, BattleDir p3);

	void _0024AfC(BattleActorBase p1);

	void _0024bfC(BattleActorBase p1);

	void _0024BfC(BattleActorBase p1, IEnumerable<BattleGrid> p2);

	void _0024cfC(BattleActorChar p1, Grid2D p2);

	void _0024CfC(BattleActorChar p1, Grid2D p2, BattleDir? p3, bool p4, bool p5 = false);

	void _0024dfC(BattleActorChar p1, BattleGrid p2);

	BattleGrid[,] _0024XEC();

	IEnumerable<BattleGrid> _0024yEC();

	IEnumerable<BattleGrid> _0024YEC(int p1);

	bool _0024DfC();

	void _0024efC(bool p1);

	BattleFogVisualFieldRuleType _0024EfC();

	void _0024ffC(int p1);

	List<BattleGrid> _0024FfC();

	void _0024HfC(IEnumerable<BattleActorChar> p1, int p2);

	void _0024ifC(int p1, BattleGrid p2);

	bool _0024gfC(BattleActorChar p1);

	void _0024GfC(BattleGrid p1, int p2, bool p3);

	void _0024hfC(BattleGrid p1, int p2);

	int _0024IfC();

	void _0024jfC(int p1);

	int _0024Hbd();

	void _0024ibd(int p1);

	void _0024JfC(int p1, IEnumerable<BattleGrid> p2, BattleActorChar p3, ActorSkillBase p4, BattleDir? p5, bool p6);

	void _0024kfC(int p1);

	void _0024TfC(int p1);

	void _0024ufC(BattleActorBase p1, BattleGrid p2);

	void _0024UfC(BattleActorBase p1, bool p2);

	void _0024vfC(BattleActorBase p1);

	void _0024VfC();

	BattleGrid _0024wfC(BattleActorBase p1);

	void _0024WfC(BattleActorBase p1);

	void _0024xfC(IActorBufOnCharacterMove p1);

	void _0024XfC(IActorBufOnCharacterMove p1);

	void _0024yfC();
}
