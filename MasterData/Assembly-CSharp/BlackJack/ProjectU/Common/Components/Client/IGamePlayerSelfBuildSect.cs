using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSelfBuildSect : IGamePlayerSelfBuildSectBase
{
	bool _0024GbD(int p1, out int p2, out int p3, out int p4);

	int _0024hbD(long p1);

	int _0024HbD(long p1);

	int _0024ibD();

	void _0024IbD(bool p1, List<SBSectCharacterInfo> p2);

	void _0024jbD();

	void _0024JbD();

	void _0024kbD(int p1);

	void _0024KbD(int p1);

	void _0024lbD(Dictionary<int, int> p1);

	void _0024LbD(int p1, int p2);

	void _0024mbD(int p1, int p2, bool p3, bool p4);

	void _0024MbD(int p1, int p2, bool p3, bool p4);

	void _0024nbD(int p1, long p2);

	void _0024NbD(int p1, CharacterEquipType p2);

	void _0024obD(int p1, long p2, int p3);

	void _0024ObD(int p1, long p2);

	void _0024pbD(int p1, SBSectSeasonStage p2, int p3);

	void _0024PbD(int p1, SBSectSeasonStage p2, int p3);

	void _0024qbD(int p1, SBSectSeasonStage p2);

	void _0024QbD(int p1);

	void _0024rbD(ulong p1, SBSectDefenceInfo p2, SBSectDefencePlayerSummaryInfo p3, DateTime p4, int p5);

	void _0024RbD(ulong p1, bool p2);

	void _0024sbD(ulong p1, SBSectDefenceInfo p2, SBSectDefencePlayerSummaryInfo p3, DateTime p4, int p5, ulong p6);

	void _0024SbD(int p1, List<BagItem> p2);

	IEnumerable<SBSectChallengeReportInfo> _0024tbD();

	void _0024TbD();

	IEnumerable<SBSectCityInfo> _0024ubD();

	bool _0024UbD();

	void _0024vbD(List<BagItem> p1);

	SBSectDefenceInfo _0024VbD();

	void _0024wbD(SBSectCityDefenceSimpleInfo p1);

	void _0024WbD(int p1, int p2);

	void _0024xbD(int p1, SBSectAttackCityBattleResult p2, BattleRecord p3, out List<int> p4);

	void _0024XbD();

	void _0024ybD(bool p1);

	bool _0024YbD(out FormationPlayerInfo p1, out List<PlayerTeamBattleFormationInfo.Item> p2);

	void _0024zbD(List<SBSectChallengeReportInfo> p1);

	bool _0024ZbD();

	DateTime _0024aBD();

	void _0024ABD(int p1, int p2);

	void _0024bBD(int p1);

	bool _0024BBD(out FormationPlayerInfo p1, out List<PlayerTeamBattleFormationInfo.Item> p2);

	void _0024CBD(long p1, List<ItemInfo> p2, int p3);

	void _0024dBD(long p1, List<int> p2, int p3, SBSectHuanShouCrystalTermInfo p4);

	void _0024DBD(long p1, int p2, SBSectHuanShouCrystalTermInfo p3);

	void _0024eBD(long p1, bool p2);

	void _0024EBD(int p1, int p2, long p3);

	void _0024fBD(int p1, int p2);

	void _0024FBD(int p1, int p2);

	void _0024gBD(int p1, string p2);

	void _0024GBD(int p1);

	void _0024hBD(int p1, int p2);

	void _0024HBD(int p1, string p2);

	void _0024iBD(int p1, int p2);

	void _0024IBD(int p1);

	void _0024jBD(int p1);

	void _0024JBD(List<long> p1);

	void _0024kBD(List<KeyValuePair<int, int>> p1);

	void _0024KBD(Dictionary<int, DateTime> p1);

	void _0024lBD(int p1);

	int _0024LBD(int p1);

	bool _0024mBD(int p1);

	void _0024MBD(int p1);

	PlayerTeamBattleFormationInfo.HuanShouItem _0024nBD();

	PlayerTeamBattleFormationInfo.HuanShouItem _0024NBD(int p1);

	int _0024oBD();

	List<SBSectHuanShouCrystalInstance> _0024OBD();
}
