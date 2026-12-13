using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorBasicCtx : ICommonActorBasicCtx
{
	BattleActorSourceType _0024DbC();

	BattleActorType _0024ebC();

	int _0024EbC();

	void _0024jbC(BattleTeamBase _1);

	int _0024JbC();

	BattleTeamType _0024kbC();

	BattleTeamBase _0024KbC();

	bool _0024LbC();

	bool _0024mbC();

	bool _0024MbC();

	List<int> _0024nbC();

	void _0024NbC(Grid2D _1, BattleDir _1);

	void _0024obC(Grid2D _1);

	void _0024ObC(BattleDir _1);

	Grid2D _0024pbC();

	BattleDir _0024PbC();

	BattleDir _0024qbC(Grid2D _1);

	bool _0024QbC();

	bool _0024rbC();

	int _0024RbC();

	void _0024sbC(int _1);

	bool _0024SbC();

	void _0024tbC();
}
