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

	bool _0024xdd(ITeamMember _1);

	bool _0024Xdd(string _1);

	bool _0024ydd(string _1);

	ITeamMember _0024Ydd(string _1);

	ITeamMember _0024zdd();

	IEnumerable<ITeamMember> _0024Zdd();

	int _0024aDd();

	bool _0024ADd(List<TeamMemberPositionInfo> _1, out int _1);

	List<TeamMemberPositionInfo> _0024bDd();

	bool _0024BDd();

	bool _0024cDd();

	bool _0024CDd(JoinTeamInfo _1, bool _1);

	void _0024dDd(Action<ITeamMember> _1);

	BattleType _0024DDd();

	int _0024eDd();

	int _0024EDd();

	void _0024fDd(FormationPlayerInfo _1, List<PlayerTeamBattleFormationInfo.Item> _1, PlayerEnvironmentInfo _1, List<PlayerTeamBattleFormationInfo.ReInforceItem> _1);
}
