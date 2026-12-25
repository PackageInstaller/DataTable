using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerArenaBase
{
	bool _0024nHD(out int p1);

	ArenaPlayerInfo _0024lHD();

	ArenaBattleInfo _0024sHD();

	ArenaBattleInfo _0024hHD();

	bool _0024SHD();

	bool _0024LHD(out int p1);

	int _0024mHD();

	void _0024MHD(int p1);

	void _0024gHD(int p1);

	bool _0024dHD(ArenaDefensiveInfo p1, out int p2);

	List<ArenaBattleReportInfo> _0024DHD();

	int _0024eHD();

	DateTime _0024EHD();

	void _0024oHD(ArenaDefensiveInfo p1);

	int _0024OHD();

	int _0024tHD();

	int _0024THD();

	bool _0024uHD(out int p1);

	ConfigDataArenaTicketPriceInfo _0024VHD();

	bool _0024iHD();

	void _0024wHD(int p1, int p2, List<int> p3);

	void _0024WHD();

	ArenaDefensiveInfo _0024vHD();

	void _0024IHD(int p1);

	void _0024XHD(int p1);

	void _0024yHD(int p1);

	int _0024pHD();

	bool _0024PHD(ulong p1, out int p2);

	void _0024qHD(ulong p1);

	int _0024xHD();

	void _0024BiD(ArenaBattleReportInfo p1, int p2, ushort p3);

	ArenaBattleReportInfo _0024jHD(ulong p1);

	bool _0024ciD(ulong p1, out int p2);

	void _0024CiD(ulong p1);

	DateTime _0024kHD();

	DateTime _0024fHD();

	bool _0024JHD();
}
