using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompMissionBase : IGamePlayerMissionBase, IGamePlayerComp
{
	event Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> EventOnMissionCompleted;

	bool _0024mbe(int _1);

	bool _0024Lbe(int _1);

	bool _0024ibe(int _1);

	bool _0024Ibe(int _1, out int _1, bool _1 = true);

	bool _0024jbe(int _1, out int _1);

	void _0024Sbe(int _1);

	IEnumerable<ConfigDataMissionInfo> _0024Jbe();

	bool _0024kbe(out int _1);

	void _0024Kbe(MissionType _1, bool _1 = true);

	void _0024lbe(int _1, int _1, string _1);

	void _0024rbe(ILBGamePlayerProcessingMissionBase _1);

	void _0024Rbe(ILBGamePlayerProcessingMissionBase _1, int _1);

	void _0024sbe(ILBGamePlayerProcessingMissionBase _1);

	bool _0024qbe(int _1, out int _1);

	bool _0024Qbe(out int _1);

	void _0024pbe(int _1, int _1);

	void _0024Pbe();

	void _0024Mbe(int _1);
}
