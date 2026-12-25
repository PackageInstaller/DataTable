using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerFaBao : IGamePlayerFaBaoBase, IGamePlayerFaBaoConditionBase
{
	void _0024cxd(int p1);

	void _0024Cxd(int p1, int p2);

	void _0024dxd(int p1);

	void _0024Dxd(int p1, int p2);

	void _0024exd(int p1, int p2);

	void _0024Exd(int p1, int p2, int p3);

	void _0024fxd(int p1, int p2, int p3);

	void _0024Fxd(int p1, int p2, List<BagItem> p3, out Dictionary<int, int> p4, out int p5);

	void _0024Gxd(int p1, int p2);

	FaBaoFormationSetupActor _0024gxd(int p1);

	bool _0024hxd(BattleType p1, List<int> p2, out List<ConfigDataFaBaoAttachEnergyActivityInfo> p3, out int p4);

	void _0024Hxd(Dictionary<int, int> p1);

	int _0024ixd();

	IFaBaoActor _0024jxd(int p1, int p2);

	IFaBaoActor _0024Jxd(int p1, int p2, Dictionary<int, int> p3);
}
