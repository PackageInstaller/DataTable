using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompSecretsDailyCopyBase : IGamePlayerComp, IGamePlayerSecretsDailyCopyBase
{
	void _0024Dle(SecretsCopyType _1);

	bool _0024ele(SecretsCopyType _1);

	bool _0024Ele(SecretsCopyType _1, int _1);

	void _0024fle(SecretsCopyType _1, int _1, bool _1, List<int> _1, List<int> _1, List<int> _1, List<int> _1, bool _1, bool _1, bool _1, bool _1, int _1 = 0);

	void _0024Fle(SecretsCopyType _1, int _1);
}
