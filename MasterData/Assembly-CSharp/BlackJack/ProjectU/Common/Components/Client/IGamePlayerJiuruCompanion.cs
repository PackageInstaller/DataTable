using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerJiuruCompanion : IGamePlayerJiuruCompanionBase
{
	void _0024mXd(int _1, int _1);

	void _0024MXd(int _1, bool _1, List<BagItem> _1, List<int> _1, BattleRecord _1);

	void _0024nXd(int _1, List<BagItem> _1, List<int> _1);

	void _0024NXd();

	int _0024oXd();

	HashSet<int> _0024OXd();

	Dictionary<int, JiuruCompanionEnterInfo> _0024pXd();

	HashSet<int> _0024PXd();

	JiuruCompanionEnterInfo _0024qXd(int _1);
}
