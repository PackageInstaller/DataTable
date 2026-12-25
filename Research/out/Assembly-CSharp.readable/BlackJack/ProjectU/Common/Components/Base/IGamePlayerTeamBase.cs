using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerTeamBase
{
	bool _0024mzD(GameFunctionType p1, int p2, TeamSetting p3, out int p4);

	bool _0024MzD(GameFunctionType p1, int p2, out int p3);

	bool _0024nzD(GameFunctionType p1, int p2, int p3, out int p4);

	List<TeamViewInfo> _0024NzD(GameFunctionType p1, int p2, int p3);

	TeamSimpleInfo _0024ozD();

	void _0024KDD();

	int _0024OzD();

	bool _0024pzD();

	TeamSummary _0024PzD(GameFunctionType p1, int p2);

	bool _0024qzD();

	void _0024QzD(bool p1);
}
