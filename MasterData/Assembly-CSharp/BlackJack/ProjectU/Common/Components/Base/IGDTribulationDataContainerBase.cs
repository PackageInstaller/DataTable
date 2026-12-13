using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGDTribulationDataContainerBase
{
	List<GDTribulationEntryInfo> _0024bte();

	void _0024Bte(int _1);

	GDTribulationEntryInfo _0024cte(int _1);

	GDTribulationEntryInfo _0024Cte(int _1, DateTime _1, int _1, List<int> _1, List<int> _1, bool _1);

	void _0024dte(int _1, int _1);

	void _0024Dte(int _1, int _1, DateTime _1);

	void _0024ete(int _1, int _1);

	void _0024Ete(int _1, int _1, int _1);

	void _0024fte(int _1, List<int> _1);

	void _0024Fte(int _1);

	void _0024gte(int _1, int _1);

	void _0024Gte(int _1, int _1, int _1);

	void _0024hte(int _1, int _1, int _1, bool _1);

	bool _0024Hte(int _1, int _1, int _1, bool _1);

	void _0024ite(int _1, int _1, int _1, bool _1, List<int> _1);

	void _0024Ite(int _1, int _1, List<int> _1);

	GDTribulationLevelInfo _0024jte(int _1, int _1, bool _1 = false);

	void _0024Jte(int _1, int _1);

	void _0024kte(int _1, int _1, GDTribulationBattleRecordInfo _1);

	void _0024Kte(int _1, int _1, int _1);

	void _0024lte(int _1, int _1, List<int> _1);

	void _0024Lte(int _1, int _1, int _1);

	void _0024mte(int _1, int _1);

	void _0024Mte(int _1, int _1);

	void _0024nte(int _1, int _1);

	int _0024Nte(int _1);

	int _0024ote(int _1, int _1);

	void _0024Ote(int _1, int _1);

	void _0024pte(int _1);

	GDTribulationChallengeActInfo _0024Pte(int _1, bool _1 = true);

	void _0024qte(int _1, int _1);

	void _0024Qte(int _1);

	void _0024rte(int _1, int _1);

	void _0024Rte(int _1);
}
