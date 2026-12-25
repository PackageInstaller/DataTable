using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerPeakArena : IGamePlayerPeakArenaBase
{
	void _0024CaD(int p1, List<int> p2, List<int> p3);

	List<ChatInfo> _0024daD(int p1);

	void _0024DaD(int p1, ChatInfo p2);

	void _0024EZd(int p1);

	void _0024fZd(int p1);

	void _0024FZd(int p1);

	void _0024gZd(int p1);

	void _0024GZd(int p1, int p2);

	void _0024hZd(List<PeakArenaBattleReportInfo> p1, int p2);

	int _0024HZd();

	void _0024iZd(List<PeakArenaSelectedPublicBoxCharacterInfo> p1);

	List<PeakArenaSelectedPublicBoxCharacterInfo> _0024IZd();

	bool _0024jZd(string p1, List<CharInstanceInfo> p2, List<CharInstanceInfo> p3, List<CharInstanceInfo> p4);

	bool _0024JZd(string p1, List<int> p2, List<int> p3, List<int> p4);

	long _0024kZd();

	void _0024KZd(PeakArenaGlobalSeasonInfo p1, long p2);

	List<PeakArenaPlayOffMatchupInfo> _0024lZd(ArenaKnockoutsGroupType p1);

	List<PeakArenaPlayOffMatchupInfo> _0024LZd(int p1);

	ArenaKnockoutsMatchState _0024mZd(int p1);

	ArenaKnockoutsPlayerState _0024MZd(int p1, string p2);

	void _0024nZd(List<UserSummary> p1);

	UserSummary _0024NZd(ArenaKnockoutsGroupType p1, int p2, int p3);

	UserSummary _0024oZd(string p1);

	bool _0024OZd(ArenaKnockoutsGroupType p1, int p2);

	int _0024pZd(int p1, string p2);

	void _0024PZd(bool p1);

	ArenaKnockoutsGroupType _0024qZd();

	ArenaKnockoutsGroupType _0024QZd(string p1, bool p2);

	bool _0024rZd(string p1);

	void _0024RZd(int p1);

	long _0024sZd(int p1, string p2);

	int _0024SZd();

	int _0024tZd();

	int _0024TZd();

	void _0024uZd(PeakArenaBattleDataInfo p1);

	void _0024UZd(int p1, int p2);

	void _0024vZd(List<int> p1);

	IEnumerable<int> _0024VZd(string p1);
}
