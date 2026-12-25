using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompBasicCtx : IBattleBasicCtx, IBattleCompBase, IBattleParamCtx
{
	ConfigDataBattleSceneInfo _0024yeC();

	uint _0024YeC();

	bool _0024fEC();

	bool _0024zeC();

	uint _0024ZeC();

	int _0024aEC(int p1);

	int _0024AEC();

	int _0024bEC(int p1, int p2);

	Func<int, int> _0024BEC();

	string _0024cEC();

	int _0024CEC();

	void _0024dEC(int p1);

	void _0024DEC(bool p1);

	bool _0024eEC();

	int _0024EEC();

	bool _0024gEC();
}
