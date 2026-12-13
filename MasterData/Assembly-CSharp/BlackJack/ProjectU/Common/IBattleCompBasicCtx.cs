using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompBasicCtx : IBattleBasicCtx, IBattleCompBase, IBattleParamCtx
{
	ConfigDataBattleSceneInfo _0024dDC();

	uint _0024DDC();

	bool _0024kDC();

	bool _0024eDC();

	uint _0024EDC();

	int _0024fDC(int _1);

	int _0024FDC();

	int _0024gDC(int _1, int _1);

	Func<int, int> _0024GDC();

	string _0024hDC();

	int _0024HDC();

	void _0024iDC(int _1);

	void _0024IDC(bool _1);

	bool _0024jDC();

	int _0024JDC();

	bool _0024lDC();
}
