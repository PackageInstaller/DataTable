using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerTearlessGateBase
{
	TearlessGateGridInfo _0024Bde(Grid2D p1);

	bool _0024cde(int p1, List<int> p2, out int p3);

	bool _0024Cde(out int p1);

	bool _0024dde(Grid2D p1, out int p2);

	bool _0024Dde(Grid2D p1, int p2, int p3, out int p4);

	bool _0024ede(Grid2D p1, List<int> p2, int p3, out int p4);

	bool _0024Ede(out int p1);

	bool _0024fde(Grid2D p1, out int p2);

	bool _0024Fde(Grid2D p1, out int p2);

	HashSet<int> _0024gde();

	int _0024Gde();

	bool _0024Hde(Grid2D p1, int p2, int p3, out TearlessGateStoreItem p4, out int p5);

	int _0024hde();

	bool _0024Ide(out int p1);

	bool _0024ide(out int p1);

	bool _0024jde(int p1, int p2, out TearlessGateStoreItem p3, out int p4);

	int _0024Jde(int p1);

	int _0024kde();

	bool _0024Kde(int p1);

	TearlessGateMonster _0024lde(Grid2D p1);

	bool _0024Lde(int p1, Grid2D p2, out int p3);

	int _0024mde(int p1);

	int _0024Mde();
}
