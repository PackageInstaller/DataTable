using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerSecretsDailyCopyBase
{
	bool _0024eSD(SecretsCopyType _1);

	List<int> _0024ESD(SecretsCopyType _1);

	bool _0024fSD(SecretsCopyType _1, int _1);

	List<int> _0024FSD(SecretsCopyType _1);

	bool _0024gSD(SecretsCopyType _1, int _1, out int _1, int _1 = 0);

	bool _0024GSD(SecretsCopyType _1, int _1, bool _1, out int _1);

	bool _0024hSD(SecretsCopyType _1, int _1);

	int _0024HSD(SecretsCopyType _1);

	int _0024iSD(SecretsCopyType _1);

	int _0024ISD();

	int _0024jSD();

	int _0024JSD(SecretsCopyType _1);

	int _0024kSD(SecretsCopyType _1);

	bool _0024KSD(SecretsCopyType _1, int _1);

	int _0024lSD(int _1);

	SecretsDailyCopyCalcConfigInfo _0024LSD(SecretsCopyType _1, int _1);

	void _0024mSD(SecretsCopyType _1);

	bool _0024MSD(int _1, int _1, out int _1);

	bool _0024nSD(out int _1, out int _1);

	bool _0024NSD(out int _1, out int _1);
}
