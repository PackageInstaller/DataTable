using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompSecretsDailyCopyBase : IGamePlayerComp, IGamePlayerSecretsDailyCopyBase
{
	void _0024Sme(SecretsCopyType p1);

	bool _0024tme(SecretsCopyType p1);

	bool _0024Tme(SecretsCopyType p1, int p2);

	void _0024ume(SecretsCopyType p1, int p2, bool p3, List<int> p4, List<int> p5, List<int> p6, List<int> p7, bool p8, bool p9, bool p10, bool p11, int p12 = 0);

	void _0024Ume(SecretsCopyType p1, int p2);
}
