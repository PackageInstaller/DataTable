using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompMissionBase : IGamePlayerMissionBase, IGamePlayerComp
{
	event Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> EventOnMissionCompleted;

	bool _0024nIe(int p1);

	bool _0024MIe(int p1);

	bool _0024jIe(int p1);

	bool _0024JIe(int p1, out int p2, bool p3 = true);

	bool _0024kIe(int p1, out int p2);

	void _0024TIe(int p1);

	IEnumerable<ConfigDataMissionInfo> _0024KIe();

	bool _0024lIe(out int p1);

	void _0024LIe(MissionType p1, bool p2 = true);

	void _0024mIe(int p1, int p2, string p3);

	void _0024sIe(ILBGamePlayerProcessingMissionBase p1);

	void _0024SIe(ILBGamePlayerProcessingMissionBase p1, int p2);

	void _0024tIe(ILBGamePlayerProcessingMissionBase p1);

	bool _0024rIe(int p1, out int p2);

	bool _0024RIe(out int p1);

	void _0024qIe(int p1, int p2);

	void _0024QIe();

	void _0024NIe(int p1);
}
