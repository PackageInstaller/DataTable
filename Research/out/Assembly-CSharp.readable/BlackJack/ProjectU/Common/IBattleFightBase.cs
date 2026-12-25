using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleFightBase
{
	int _0024jad();

	int _0024Jad();

	int _0024kad();

	int _0024Kad();

	int _0024LZC(BattleActorChar p1);

	int _0024mZC(BattleActorChar p1);

	int _0024MZC(BattleActorChar p1, out List<int> p2);

	int _0024nZC(BattleActorChar p1, ActorSkillBase p2, BattleGrid p3, BattleGrid p4, out List<int> p5);

	bool _0024qZC(BattleActorChar p1);

	int _0024NZC();

	int _0024OFd();

	List<LingMaiDamageRateInfo> _0024oZC();

	List<int> _0024OZC();

	int _0024RZC(int p1);

	int _0024sZC(int p1, out bool p2);

	bool _0024lad(ControllerId p1, int p2, out int p3);

	bool _0024Lad(ControllerId p1, int p2, Grid2D p3, out int p4);

	IEnumerable<BattleGrid> _0024mad(ControllerId p1, int p2);

	int _0024Mad(ControllerId p1);

	bool _0024UZC(ControllerId p1, int p2, out int p3, out List<Grid2D> p4);

	bool _0024vZC(ControllerId p1, int p2, Grid2D p3, out int p4, out List<Grid2D> p5);

	IEnumerable<Grid2D> _0024VZC(ControllerId p1, int p2, Grid2D p3);

	bool _0024wZC(ControllerId p1, out int p2, out List<Grid2D> p3);

	bool _0024WZC(ControllerId p1, Grid2D p2, out int p3, out List<Grid2D> p4);

	IEnumerable<Grid2D> _0024xZC(ControllerId p1, Grid2D p2);

	bool _0024XZC(ControllerId p1, Grid2D p2, Grid2D p3, out int p4);

	int _0024yZC(ControllerId p1, int p2);

	int _0024YZC(ControllerId p1);

	FightCmd _0024zZC(ControllerId p1, BattleActorChar p2);

	bool _0024Cad(ControllerId p1, Grid2D p2, Grid2D p3, out int p4);

	DateTime _0024JZC();

	int _0024nad();
}
