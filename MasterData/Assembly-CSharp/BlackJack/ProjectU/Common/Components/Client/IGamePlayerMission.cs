using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerMission : IGamePlayerMissionBase
{
	DateTime _0024byd();

	void _0024Byd(int _1);

	void _0024cyd(int _1, int _1, List<BagItem> _1);

	bool _0024Cyd(int _1, int _1);

	void _0024dyd(int _1, int _1, List<BagItem> _1);

	void _0024Dyd(MissionType _1, List<int> _1);

	void _0024eyd(int _1, bool _1, List<BagItem> _1);

	int _0024Eyd();

	void _0024fyd(bool _1, List<BagItem> _1);

	IEnumerable<int> _0024Fyd(bool _1);

	int _0024gyd();

	bool _0024Gyd(int _1);

	void _0024hyd(List<int> _1, List<BagItem> _1);
}
