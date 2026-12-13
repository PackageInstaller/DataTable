using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerArenaBase
{
	bool _0024MBD(out int _1);

	ArenaPlayerInfo _0024KBD();

	ArenaBattleInfo _0024RBD();

	ArenaBattleInfo _0024GBD();

	bool _0024sBD();

	bool _0024lBD(out int _1);

	int _0024LBD();

	void _0024mBD(int _1);

	void _0024FBD(int _1);

	bool _0024CBD(ArenaDefensiveInfo _1, out int _1);

	List<ArenaBattleReportInfo> _0024dBD();

	int _0024DBD();

	DateTime _0024eBD();

	void _0024NBD(ArenaDefensiveInfo _1);

	int _0024oBD();

	int _0024SBD();

	int _0024tBD();

	bool _0024TBD(out int _1);

	ConfigDataArenaTicketPriceInfo _0024vBD();

	bool _0024HBD();

	void _0024VBD(int _1, int _1, List<int> _1);

	void _0024wBD();

	ArenaDefensiveInfo _0024UBD();

	void _0024iBD(int _1);

	void _0024xBD(int _1);

	void _0024XBD(int _1);

	int _0024OBD();

	bool _0024pBD(ulong _1, out int _1);

	void _0024PBD(ulong _1);

	int _0024WBD();

	void _0024bcD(ArenaBattleReportInfo _1, int _1, ushort _1);

	ArenaBattleReportInfo _0024IBD(ulong _1);

	bool _0024BcD(ulong _1, out int _1);

	void _0024ccD(ulong _1);

	DateTime _0024JBD();

	DateTime _0024EBD();

	bool _0024jBD();
}
