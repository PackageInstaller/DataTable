using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompBasicCtx : IBattleBasicCtx, IBattleCompBase, IBattleParamCtx
{
	ConfigDataBattleSceneInfo _0024hzc();

	uint _0024Hzc();

	bool _0024ozc();

	bool _0024izc();

	uint _0024Izc();

	int _0024jzc(int _1);

	int _0024Jzc();

	int _0024kzc(int _1, int _1);

	Func<int, int> _0024Kzc();

	string _0024lzc();

	int _0024Lzc();

	void _0024mzc(int _1);

	void _0024Mzc(bool _1);

	bool _0024nzc();

	int _0024Nzc();

	bool _0024pzc();
}
