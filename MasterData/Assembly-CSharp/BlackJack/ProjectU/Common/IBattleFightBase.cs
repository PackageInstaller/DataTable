using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleFightBase
{
	int _0024gUC();

	int _0024GUC();

	int _0024hUC();

	int _0024HUC();

	int _0024IuC(BattleActorChar _1);

	int _0024juC(BattleActorChar _1);

	int _0024JuC(BattleActorChar _1, out List<int> _1);

	int _0024kuC(BattleActorChar _1, ActorSkillBase _1, BattleGrid _1, BattleGrid _1, out List<int> _1);

	bool _0024nuC(BattleActorChar _1);

	int _0024KuC();

	List<LingMaiDamageRateInfo> _0024luC();

	List<int> _0024LuC();

	int _0024OuC(int _1);

	int _0024puC(int _1, out bool _1);

	bool _0024iUC(ControllerId _1, int _1, out int _1);

	bool _0024IUC(ControllerId _1, int _1, Grid2D _1, out int _1);

	IEnumerable<BattleGrid> _0024jUC(ControllerId _1, int _1);

	int _0024JUC(ControllerId _1);

	bool _0024RuC(ControllerId _1, int _1, out int _1, out List<Grid2D> _1);

	bool _0024suC(ControllerId _1, int _1, Grid2D _1, out int _1, out List<Grid2D> _1);

	IEnumerable<Grid2D> _0024SuC(ControllerId _1, int _1, Grid2D _1);

	bool _0024tuC(ControllerId _1, out int _1, out List<Grid2D> _1);

	bool _0024TuC(ControllerId _1, Grid2D _1, out int _1, out List<Grid2D> _1);

	IEnumerable<Grid2D> _0024uuC(ControllerId _1, Grid2D _1);

	bool _0024UuC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1);

	int _0024vuC(ControllerId _1, int _1);

	int _0024VuC(ControllerId _1);

	FightCmd _0024wuC(ControllerId _1, BattleActorChar _1);

	bool _0024ZuC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1);

	DateTime _0024GuC();

	int _0024kUC();
}
