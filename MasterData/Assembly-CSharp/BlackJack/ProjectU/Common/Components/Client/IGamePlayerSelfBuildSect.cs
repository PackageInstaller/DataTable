using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSelfBuildSect : IGamePlayerSelfBuildSectBase
{
	bool _0024EaD(int _1, out int _1, out int _1, out int _1);

	int _0024faD(long _1);

	int _0024FaD(long _1);

	int _0024gaD();

	void _0024GaD(bool _1, List<SBSectCharacterInfo> _1);

	void _0024haD();

	void _0024HaD();

	void _0024iaD(int _1);

	void _0024IaD(int _1);

	void _0024jaD(Dictionary<int, int> _1);

	void _0024JaD(int _1, int _1);

	void _0024kaD(int _1, int _1, bool _1, bool _1);

	void _0024KaD(int _1, int _1, bool _1, bool _1);

	void _0024laD(int _1, long _1);

	void _0024LaD(int _1, CharacterEquipType _1);

	void _0024maD(int _1, long _1, int _1);

	void _0024MaD(int _1, long _1);

	void _0024naD(int _1, SBSectSeasonStage _1, int _1);

	void _0024NaD(int _1, SBSectSeasonStage _1, int _1);

	void _0024oaD(int _1, SBSectSeasonStage _1);

	void _0024OaD(int _1);

	void _0024paD(ulong _1, SBSectDefenceInfo _1, SBSectDefencePlayerSummaryInfo _1, DateTime _1, int _1);

	void _0024PaD(ulong _1, bool _1);

	void _0024qaD(ulong _1, SBSectDefenceInfo _1, SBSectDefencePlayerSummaryInfo _1, DateTime _1, int _1, ulong _1);

	void _0024QaD(int _1, List<BagItem> _1);

	IEnumerable<SBSectChallengeReportInfo> _0024raD();

	void _0024RaD();

	IEnumerable<SBSectCityInfo> _0024saD();

	bool _0024SaD();

	void _0024taD(List<BagItem> _1);

	SBSectDefenceInfo _0024TaD();

	void _0024uaD(SBSectCityDefenceSimpleInfo _1);

	void _0024UaD(int _1, int _1);

	void _0024vaD(int _1, SBSectAttackCityBattleResult _1, BattleRecord _1, out List<int> _1);

	void _0024VaD();

	void _0024waD(bool _1);

	bool _0024WaD(out FormationPlayerInfo _1, out List<PlayerTeamBattleFormationInfo.Item> _1);

	void _0024xaD(List<SBSectChallengeReportInfo> _1);

	bool _0024XaD();

	DateTime _0024yaD();

	void _0024YaD(int _1, int _1);

	void _0024zaD(int _1);

	bool _0024ZaD(out FormationPlayerInfo _1, out List<PlayerTeamBattleFormationInfo.Item> _1);

	void _0024AAD(long _1, List<ItemInfo> _1, int _1);

	void _0024bAD(long _1, List<int> _1, int _1, SBSectHuanShouCrystalTermInfo _1);

	void _0024BAD(long _1, int _1, SBSectHuanShouCrystalTermInfo _1);

	void _0024cAD(long _1, bool _1);

	void _0024CAD(int _1, int _1, long _1);

	void _0024dAD(int _1, int _1);

	void _0024DAD(int _1, int _1);

	void _0024eAD(int _1, string _1);

	void _0024EAD(int _1);

	void _0024fAD(int _1, int _1);

	void _0024FAD(int _1, string _1);

	void _0024gAD(int _1, int _1);

	void _0024GAD(int _1);

	void _0024hAD(int _1);

	void _0024HAD(List<long> _1);

	void _0024iAD(List<KeyValuePair<int, int>> _1);

	void _0024IAD(Dictionary<int, DateTime> _1);

	void _0024jAD(int _1);

	int _0024JAD(int _1);

	bool _0024kAD(int _1);

	void _0024KAD(int _1);

	PlayerTeamBattleFormationInfo.HuanShouItem _0024lAD();

	PlayerTeamBattleFormationInfo.HuanShouItem _0024LAD(int _1);

	int _0024mAD();

	List<SBSectHuanShouCrystalInstance> _0024MAD();
}
