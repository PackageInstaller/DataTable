using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ITeam
{
	GameSessionInitInfo GameSession { get; set; }

	DateTime PrepareTimeout { get; set; }

	int InstanceId { get; }

	int Capacity { get; }

	TeamStatus Status { get; set; }

	bool _0024bjd(ITeamMember p1);

	bool _0024Bjd(string p1);

	bool _0024cjd(string p1);

	ITeamMember _0024Cjd(string p1);

	ITeamMember _0024djd();

	IEnumerable<ITeamMember> _0024Djd();

	int _0024ejd();

	bool _0024Ejd(List<TeamMemberPositionInfo> p1, out int p2);

	List<TeamMemberPositionInfo> _0024fjd();

	bool _0024Fjd();

	bool _0024gjd();

	bool _0024Gjd(JoinTeamInfo p1, bool p2);

	void _0024hjd(Action<ITeamMember> p1);

	BattleType _0024Hjd();

	int _0024ijd();

	int _0024Ijd();

	void _0024jjd(FormationPlayerInfo p1, List<PlayerTeamBattleFormationInfo.Item> p2, PlayerEnvironmentInfo p3, List<PlayerTeamBattleFormationInfo.ReInforceItem> p4);
}
