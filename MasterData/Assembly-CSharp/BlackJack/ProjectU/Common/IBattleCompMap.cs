using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.PathFinding;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompMap : IBattleCompBase
{
	BattleGrid _0024aeC(int _1, int _1);

	BattleGrid _0024AeC(Grid2D _1);

	IEnumerable<BattleGrid> _0024beC(Grid2D _1, int _1);

	IEnumerable<BattleGrid> _0024BeC(Grid2D _1, Grid2D _1);

	void _0024zDC();

	int _0024ZDC();

	Dijkstra _0024DeC();

	void _0024eeC(Action<BattleGrid> _1);

	bool _0024EeC(BattleActorBase _1, Grid2D _1, BattleDir _1);

	void _0024feC(BattleActorBase _1);

	void _0024FeC(BattleActorBase _1);

	void _0024geC(BattleActorBase _1, IEnumerable<BattleGrid> _1);

	void _0024GeC(BattleActorChar _1, Grid2D _1);

	void _0024heC(BattleActorChar _1, Grid2D _1, BattleDir? _1, bool _1, bool _1 = false);

	void _0024HeC(BattleActorChar _1, BattleGrid _1);

	BattleGrid[,] _0024ceC();

	IEnumerable<BattleGrid> _0024CeC();

	IEnumerable<BattleGrid> _0024deC(int _1);

	bool _0024ieC();

	void _0024IeC(bool _1);

	BattleFogVisualFieldRuleType _0024jeC();

	void _0024JeC(int _1);

	List<BattleGrid> _0024keC();

	void _0024meC(IEnumerable<BattleActorChar> _1, int _1);

	void _0024MeC(int _1, BattleGrid _1);

	bool _0024KeC(BattleActorChar _1);

	void _0024leC(BattleGrid _1, int _1, bool _1);

	void _0024LeC(BattleGrid _1, int _1);

	int _0024neC();

	void _0024NeC(int _1);

	void _0024oeC(int _1, IEnumerable<BattleGrid> _1, BattleActorChar _1, ActorSkillBase _1, BattleDir? _1, bool _1);

	void _0024OeC(int _1);

	void _0024yeC(int _1);

	void _0024YeC(BattleActorBase _1, BattleGrid _1);

	void _0024zeC(BattleActorBase _1, bool _1);

	void _0024ZeC(BattleActorBase _1);

	void _0024aEC();

	BattleGrid _0024AEC(BattleActorBase _1);

	void _0024bEC(BattleActorBase _1);

	void _0024BEC(IActorBufOnCharacterMove _1);

	void _0024cEC(IActorBufOnCharacterMove _1);

	void _0024CEC();
}
