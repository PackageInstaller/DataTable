using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompSecretsDailyCopyBase : IGamePlayerComp, IGamePlayerSecretsDailyCopyBase
{
	void _0024REe(SecretsCopyType _1);

	bool _0024sEe(SecretsCopyType _1);

	bool _0024SEe(SecretsCopyType _1, int _1);

	void _0024tEe(SecretsCopyType _1, int _1, bool _1, List<int> _1, List<int> _1, List<int> _1, List<int> _1, bool _1, bool _1, bool _1, bool _1, int _1 = 0);

	void _0024TEe(SecretsCopyType _1, int _1);
}
