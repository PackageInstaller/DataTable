using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorBasicCtx : ICommonActorBasicCtx
{
	BattleActorSourceType _0024ZfC();

	BattleActorType _0024aFC();

	int _0024AFC();

	void _0024fFC(BattleTeamBase _1);

	int _0024FFC();

	BattleTeamType _0024gFC();

	BattleTeamBase _0024GFC();

	bool _0024HFC();

	bool _0024iFC();

	bool _0024IFC();

	List<int> _0024jFC();

	void _0024JFC(Grid2D _1, BattleDir _1);

	void _0024kFC(Grid2D _1);

	void _0024KFC(BattleDir _1);

	Grid2D _0024lFC();

	BattleDir _0024LFC();

	BattleDir _0024mFC(Grid2D _1);

	bool _0024MFC();

	bool _0024nFC();

	int _0024NFC();

	void _0024oFC(int _1);

	bool _0024OFC();

	void _0024pFC();
}
