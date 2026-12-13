using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerPeakArena : IGamePlayerPeakArenaBase
{
	void _0024Qud(int _1, List<int> _1, List<int> _1);

	List<ChatInfo> _0024rud(int _1);

	void _0024Rud(int _1, ChatInfo _1);

	void _0024STd(int _1);

	void _0024tTd(int _1);

	void _0024TTd(int _1);

	void _0024uTd(int _1);

	void _0024UTd(int _1, int _1);

	void _0024vTd(List<PeakArenaBattleReportInfo> _1, int _1);

	int _0024VTd();

	void _0024wTd(List<PeakArenaSelectedPublicBoxCharacterInfo> _1);

	List<PeakArenaSelectedPublicBoxCharacterInfo> _0024WTd();

	bool _0024xTd(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1);

	bool _0024XTd(string _1, List<int> _1, List<int> _1, List<int> _1);

	long _0024yTd();

	void _0024YTd(PeakArenaGlobalSeasonInfo _1, long _1);

	List<PeakArenaPlayOffMatchupInfo> _0024zTd(ArenaKnockoutsGroupType _1);

	List<PeakArenaPlayOffMatchupInfo> _0024ZTd(int _1);

	ArenaKnockoutsMatchState _0024aud(int _1);

	ArenaKnockoutsPlayerState _0024Aud(int _1, string _1);

	void _0024bud(List<UserSummary> _1);

	UserSummary _0024Bud(ArenaKnockoutsGroupType _1, int _1, int _1);

	UserSummary _0024cud(string _1);

	bool _0024Cud(ArenaKnockoutsGroupType _1, int _1);

	int _0024dud(int _1, string _1);

	void _0024Dud(bool _1);

	ArenaKnockoutsGroupType _0024eud();

	ArenaKnockoutsGroupType _0024Eud(string _1, bool _1);

	bool _0024fud(string _1);

	void _0024Fud(int _1);

	long _0024gud(int _1, string _1);

	int _0024Gud();

	int _0024hud();

	int _0024Hud();

	void _0024iud(PeakArenaBattleDataInfo _1);

	void _0024Iud(int _1, int _1);

	void _0024jud(List<int> _1);

	IEnumerable<int> _0024Jud(string _1);
}
