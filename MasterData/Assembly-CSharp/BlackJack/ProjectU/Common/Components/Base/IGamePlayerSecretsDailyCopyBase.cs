using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerSecretsDailyCopyBase
{
	bool _0024VXD(SecretsCopyType _1);

	List<int> _0024wXD(SecretsCopyType _1);

	bool _0024WXD(SecretsCopyType _1, int _1);

	List<int> _0024xXD(SecretsCopyType _1);

	bool _0024XXD(SecretsCopyType _1, int _1, out int _1, int _1 = 0);

	bool _0024yXD(SecretsCopyType _1, int _1, bool _1, out int _1);

	bool _0024YXD(SecretsCopyType _1, int _1);

	int _0024zXD(SecretsCopyType _1);

	int _0024ZXD(SecretsCopyType _1);

	int _0024ayD();

	int _0024AyD();

	int _0024byD(SecretsCopyType _1);

	int _0024ByD(SecretsCopyType _1);

	bool _0024cyD(SecretsCopyType _1, int _1);

	int _0024CyD(int _1);

	SecretsDailyCopyCalcConfigInfo _0024dyD(SecretsCopyType _1, int _1);

	void _0024DyD(SecretsCopyType _1);

	bool _0024eyD(int _1, int _1, out int _1);

	bool _0024EyD(out int _1, out int _1);

	bool _0024fyD(out int _1, out int _1);
}
