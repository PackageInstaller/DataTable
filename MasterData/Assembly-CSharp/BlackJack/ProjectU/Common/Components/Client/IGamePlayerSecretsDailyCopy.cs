using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSecretsDailyCopy
{
	void _0024Lvd(SecretsCopyType _1, int _1, int _1 = 0);

	void _0024mvd(SecretsCopyType _1, int _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<int> _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, out SecretsDailyCopyFinishedInterfaceInfo _1, int _1);

	void _0024Mvd(SecretsCopyType _1, int _1, bool _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, out SecretsDailyCopyFinishedInterfaceInfo _1);

	void _0024nvd(int _1, int _1);
}
