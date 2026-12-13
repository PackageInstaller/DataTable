using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerTeamBase
{
	bool _0024kyD(GameFunctionType _1, int _1, TeamSetting _1, out int _1);

	bool _0024KyD(GameFunctionType _1, int _1, out int _1);

	bool _0024lyD(GameFunctionType _1, int _1, int _1, out int _1);

	List<TeamViewInfo> _0024LyD(GameFunctionType _1, int _1, int _1);

	TeamSimpleInfo _0024myD();

	void _0024ICD();

	int _0024MyD();

	bool _0024nyD();

	TeamSummary _0024NyD(GameFunctionType _1, int _1);

	bool _0024oyD();

	void _0024OyD(bool _1);
}
