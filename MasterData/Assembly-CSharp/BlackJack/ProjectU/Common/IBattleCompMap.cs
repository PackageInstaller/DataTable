using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.PathFinding;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompMap : IBattleCompBase
{
	BattleGrid _0024EZc(int _1, int _1);

	BattleGrid _0024fZc(Grid2D _1);

	IEnumerable<BattleGrid> _0024FZc(Grid2D _1, int _1);

	IEnumerable<BattleGrid> _0024gZc(Grid2D _1, Grid2D _1);

	void _0024DZc();

	int _0024eZc();

	Dijkstra _0024iZc();

	void _0024IZc(Action<BattleGrid> _1);

	bool _0024jZc(BattleActorBase _1, Grid2D _1, BattleDir _1);

	void _0024JZc(BattleActorBase _1);

	void _0024kZc(BattleActorBase _1);

	void _0024KZc(BattleActorBase _1, IEnumerable<BattleGrid> _1);

	void _0024lZc(BattleActorChar _1, Grid2D _1);

	void _0024LZc(BattleActorChar _1, Grid2D _1, BattleDir? _1, bool _1, bool _1 = false);

	void _0024mZc(BattleActorChar _1, BattleGrid _1);

	BattleGrid[,] _0024GZc();

	IEnumerable<BattleGrid> _0024hZc();

	IEnumerable<BattleGrid> _0024HZc(int _1);

	bool _0024MZc();

	void _0024nZc(bool _1);

	BattleFogVisualFieldRuleType _0024NZc();

	void _0024oZc(int _1);

	List<BattleGrid> _0024OZc();

	void _0024QZc(IEnumerable<BattleActorChar> _1, int _1);

	void _0024rZc(int _1, BattleGrid _1);

	bool _0024pZc(BattleActorChar _1);

	void _0024PZc(BattleGrid _1, int _1, bool _1);

	void _0024qZc(BattleGrid _1, int _1);

	int _0024RZc();

	void _0024sZc(int _1);

	void _0024SZc(int _1, IEnumerable<BattleGrid> _1, BattleActorChar _1, ActorSkillBase _1, BattleDir? _1, bool _1);

	void _0024tZc(int _1);

	void _0024CaC(int _1);

	void _0024daC(BattleActorBase _1, BattleGrid _1);

	void _0024DaC(BattleActorBase _1, bool _1);

	void _0024eaC(BattleActorBase _1);

	void _0024EaC();

	BattleGrid _0024faC(BattleActorBase _1);

	void _0024FaC(BattleActorBase _1);

	void _0024gaC(IActorBufOnCharacterMove _1);

	void _0024GaC(IActorBufOnCharacterMove _1);

	void _0024haC();
}
