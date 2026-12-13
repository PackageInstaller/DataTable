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

	bool _0024zHd(ITeamMember _1);

	bool _0024ZHd(string _1);

	bool _0024aid(string _1);

	ITeamMember _0024Aid(string _1);

	ITeamMember _0024bid();

	IEnumerable<ITeamMember> _0024Bid();

	int _0024cid();

	bool _0024Cid(List<TeamMemberPositionInfo> _1, out int _1);

	List<TeamMemberPositionInfo> _0024did();

	bool _0024Did();

	bool _0024eid();

	bool _0024Eid(JoinTeamInfo _1, bool _1);

	void _0024fid(Action<ITeamMember> _1);

	BattleType _0024Fid();

	int _0024gid();

	int _0024Gid();

	void _0024hid(FormationPlayerInfo _1, List<PlayerTeamBattleFormationInfo.Item> _1, PlayerEnvironmentInfo _1, List<PlayerTeamBattleFormationInfo.ReInforceItem> _1);
}
