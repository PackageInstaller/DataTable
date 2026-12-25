using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSecretsDailyCopy
{
	void _0024XAD(SecretsCopyType p1, int p2, int p3 = 0);

	void _0024yAD(SecretsCopyType p1, int p2, int p3, BattleRecord p4, bool p5, List<int> p6, List<int> p7, List<BagItem> p8, List<BagItem> p9, List<BagItem> p10, out SecretsDailyCopyFinishedInterfaceInfo p11, int p12);

	void _0024YAD(SecretsCopyType p1, int p2, bool p3, List<BagItem> p4, List<BagItem> p5, List<BagItem> p6, out SecretsDailyCopyFinishedInterfaceInfo p7);

	void _0024zAD(int p1, int p2);
}
