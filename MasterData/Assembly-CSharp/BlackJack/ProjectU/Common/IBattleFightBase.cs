using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleFightBase
{
	int _0024izC();

	int _0024IzC();

	int _0024jzC();

	int _0024JzC();

	int _0024KYC(BattleActorChar _1);

	int _0024lYC(BattleActorChar _1);

	int _0024LYC(BattleActorChar _1, out List<int> _1);

	int _0024mYC(BattleActorChar _1, ActorSkillBase _1, BattleGrid _1, BattleGrid _1, out List<int> _1);

	bool _0024pYC(BattleActorChar _1);

	int _0024MYC();

	List<LingMaiDamageRateInfo> _0024nYC();

	List<int> _0024NYC();

	int _0024QYC(int _1);

	int _0024rYC(int _1, out bool _1);

	bool _0024kzC(ControllerId _1, int _1, out int _1);

	bool _0024KzC(ControllerId _1, int _1, Grid2D _1, out int _1);

	IEnumerable<BattleGrid> _0024lzC(ControllerId _1, int _1);

	int _0024LzC(ControllerId _1);

	bool _0024TYC(ControllerId _1, int _1, out int _1, out List<Grid2D> _1);

	bool _0024uYC(ControllerId _1, int _1, Grid2D _1, out int _1, out List<Grid2D> _1);

	IEnumerable<Grid2D> _0024UYC(ControllerId _1, int _1, Grid2D _1);

	bool _0024vYC(ControllerId _1, out int _1, out List<Grid2D> _1);

	bool _0024VYC(ControllerId _1, Grid2D _1, out int _1, out List<Grid2D> _1);

	IEnumerable<Grid2D> _0024wYC(ControllerId _1, Grid2D _1);

	bool _0024WYC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1);

	int _0024xYC(ControllerId _1, int _1);

	int _0024XYC(ControllerId _1);

	FightCmd _0024yYC(ControllerId _1, BattleActorChar _1);

	bool _0024BzC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1);

	DateTime _0024IYC();

	int _0024mzC();
}
