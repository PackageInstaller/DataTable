using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerTearlessGateBase
{
	TearlessGateGridInfo _0024ZBe(Grid2D _1);

	bool _0024ace(int _1, List<int> _1, out int _1);

	bool _0024Ace(out int _1);

	bool _0024bce(Grid2D _1, out int _1);

	bool _0024Bce(Grid2D _1, int _1, int _1, out int _1);

	bool _0024cce(Grid2D _1, List<int> _1, int _1, out int _1);

	bool _0024Cce(out int _1);

	bool _0024dce(Grid2D _1, out int _1);

	bool _0024Dce(Grid2D _1, out int _1);

	HashSet<int> _0024ece();

	int _0024Ece();

	bool _0024Fce(Grid2D _1, int _1, int _1, out TearlessGateStoreItem _1, out int _1);

	int _0024fce();

	bool _0024Gce(out int _1);

	bool _0024gce(out int _1);

	bool _0024hce(int _1, int _1, out TearlessGateStoreItem _1, out int _1);

	int _0024Hce(int _1);

	int _0024ice();

	bool _0024Ice(int _1);

	TearlessGateMonster _0024jce(Grid2D _1);

	bool _0024Jce(int _1, Grid2D _1, out int _1);

	int _0024kce(int _1);

	int _0024Kce();
}
