using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerMission : IGamePlayerMissionBase
{
	DateTime _0024rtd();

	void _0024Rtd(int _1);

	void _0024std(int _1, int _1, List<BagItem> _1);

	bool _0024Std(int _1, int _1);

	void _0024ttd(int _1, int _1, List<BagItem> _1);

	void _0024Ttd(MissionType _1, List<int> _1);

	void _0024utd(int _1, bool _1, List<BagItem> _1);

	int _0024Utd();

	void _0024vtd(bool _1, List<BagItem> _1);

	IEnumerable<int> _0024Vtd(bool _1);

	int _0024wtd();

	bool _0024Wtd(int _1);

	void _0024xtd(List<int> _1, List<BagItem> _1);
}
