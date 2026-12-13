using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerTeamBase
{
	bool _0024SSD(GameFunctionType _1, int _1, TeamSetting _1, out int _1);

	bool _0024tSD(GameFunctionType _1, int _1, out int _1);

	bool _0024TSD(GameFunctionType _1, int _1, int _1, out int _1);

	List<TeamViewInfo> _0024uSD(GameFunctionType _1, int _1, int _1);

	TeamSimpleInfo _0024USD();

	void _0024YXd();

	int _0024vSD();

	bool _0024VSD();

	TeamSummary _0024wSD(GameFunctionType _1, int _1);

	bool _0024WSD();

	void _0024xSD(bool _1);
}
