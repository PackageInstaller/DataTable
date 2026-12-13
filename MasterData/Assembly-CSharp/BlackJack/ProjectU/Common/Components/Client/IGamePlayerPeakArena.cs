using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerPeakArena : IGamePlayerPeakArenaBase
{
	void _0024Azd(int _1, List<int> _1, List<int> _1);

	List<ChatInfo> _0024bzd(int _1);

	void _0024Bzd(int _1, ChatInfo _1);

	void _0024CYd(int _1);

	void _0024dYd(int _1);

	void _0024DYd(int _1);

	void _0024eYd(int _1);

	void _0024EYd(int _1, int _1);

	void _0024fYd(List<PeakArenaBattleReportInfo> _1, int _1);

	int _0024FYd();

	void _0024gYd(List<PeakArenaSelectedPublicBoxCharacterInfo> _1);

	List<PeakArenaSelectedPublicBoxCharacterInfo> _0024GYd();

	bool _0024hYd(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1);

	bool _0024HYd(string _1, List<int> _1, List<int> _1, List<int> _1);

	long _0024iYd();

	void _0024IYd(PeakArenaGlobalSeasonInfo _1, long _1);

	List<PeakArenaPlayOffMatchupInfo> _0024jYd(ArenaKnockoutsGroupType _1);

	List<PeakArenaPlayOffMatchupInfo> _0024JYd(int _1);

	ArenaKnockoutsMatchState _0024kYd(int _1);

	ArenaKnockoutsPlayerState _0024KYd(int _1, string _1);

	void _0024lYd(List<UserSummary> _1);

	UserSummary _0024LYd(ArenaKnockoutsGroupType _1, int _1, int _1);

	UserSummary _0024mYd(string _1);

	bool _0024MYd(ArenaKnockoutsGroupType _1, int _1);

	int _0024nYd(int _1, string _1);

	void _0024NYd(bool _1);

	ArenaKnockoutsGroupType _0024oYd();

	ArenaKnockoutsGroupType _0024OYd(string _1, bool _1);

	bool _0024pYd(string _1);

	void _0024PYd(int _1);

	long _0024qYd(int _1, string _1);

	int _0024QYd();

	int _0024rYd();

	int _0024RYd();

	void _0024sYd(PeakArenaBattleDataInfo _1);

	void _0024SYd(int _1, int _1);

	void _0024tYd(List<int> _1);

	IEnumerable<int> _0024TYd(string _1);
}
