using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerJiuruCompanion : IGamePlayerJiuruCompanionBase
{
	void _0024Htd(int _1, int _1);

	void _0024itd(int _1, bool _1, List<BagItem> _1, List<int> _1, BattleRecord _1);

	void _0024Itd(int _1, List<BagItem> _1, List<int> _1);

	void _0024jtd();

	int _0024Jtd();

	HashSet<int> _0024ktd();

	Dictionary<int, JiuruCompanionEnterInfo> _0024Ktd();

	HashSet<int> _0024ltd();

	JiuruCompanionEnterInfo _0024Ltd(int _1);
}
