using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerMission : IGamePlayerMissionBase
{
	DateTime _0024dzd();

	void _0024Dzd(int p1);

	void _0024ezd(int p1, int p2, List<BagItem> p3);

	bool _0024Ezd(int p1, int p2);

	void _0024fzd(int p1, int p2, List<BagItem> p3);

	void _0024Fzd(MissionType p1, List<int> p2);

	void _0024gzd(int p1, bool p2, List<BagItem> p3);

	int _0024Gzd();

	void _0024hzd(bool p1, List<BagItem> p2);

	IEnumerable<int> _0024Hzd(bool p1);

	int _0024izd();

	bool _0024Izd(int p1);

	void _0024jzd(List<int> p1, List<BagItem> p2);
}
