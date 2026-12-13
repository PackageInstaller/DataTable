using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSecretsDailyCopy
{
	void _0024VZd(SecretsCopyType _1, int _1, int _1 = 0);

	void _0024wZd(SecretsCopyType _1, int _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<int> _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, out SecretsDailyCopyFinishedInterfaceInfo _1, int _1);

	void _0024WZd(SecretsCopyType _1, int _1, bool _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, out SecretsDailyCopyFinishedInterfaceInfo _1);

	void _0024xZd(int _1, int _1);
}
