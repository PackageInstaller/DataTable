using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerMajorBattleField : IGamePlayerMajorBattleFieldBase
{
	bool _0024xYd(int p1, List<int> p2, List<int> p3, out MajorBattleFieldOperationResultInfo p4);

	bool _0024XYd(int p1, int p2, List<int> p3);

	bool _0024yYd(int p1, int p2);

	bool _0024YYd(int p1, int p2, List<int> p3, out MajorBattleFieldOperationResultInfo p4);

	bool _0024zYd(int p1, int p2, MajorBattleFieldTeamBattleInfo p3, int p4);

	bool _0024SOE(int p1, int p2, bool p3, int p4, Dictionary<int, int> p5, List<int> p6, BattleRecord p7, BattleStatisticsInfo p8, out MajorBattleFieldOperationResultInfo p9);

	bool _0024azd(int p1, out MajorBattleFieldOperationResultInfo p2);

	bool _0024Azd(int p1, int p2);

	bool _0024bzd(int p1);

	bool _0024Bzd(int p1, int p2, List<BagItem> p3);

	bool _0024czd(int p1, int p2, List<BagItem> p3);
}
