using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSelfBuildSect : IGamePlayerSelfBuildSectBase
{
	bool _0024Uvd(int _1, out int _1, out int _1, out int _1);

	int _0024vvd(long _1);

	int _0024Vvd(long _1);

	int _0024wvd();

	void _0024Wvd(bool _1, List<SBSectCharacterInfo> _1);

	void _0024xvd();

	void _0024Xvd();

	void _0024yvd(int _1);

	void _0024Yvd(int _1);

	void _0024zvd(Dictionary<int, int> _1);

	void _0024Zvd(int _1, int _1);

	void _0024aVd(int _1, int _1, bool _1, bool _1);

	void _0024AVd(int _1, int _1, bool _1, bool _1);

	void _0024bVd(int _1, long _1);

	void _0024BVd(int _1, CharacterEquipType _1);

	void _0024cVd(int _1, long _1, int _1);

	void _0024CVd(int _1, long _1);

	void _0024dVd(int _1, SBSectSeasonStage _1, int _1);

	void _0024DVd(int _1, SBSectSeasonStage _1, int _1);

	void _0024eVd(int _1, SBSectSeasonStage _1);

	void _0024EVd(int _1);

	void _0024fVd(ulong _1, SBSectDefenceInfo _1, SBSectDefencePlayerSummaryInfo _1, DateTime _1, int _1);

	void _0024FVd(ulong _1, bool _1);

	void _0024gVd(ulong _1, SBSectDefenceInfo _1, SBSectDefencePlayerSummaryInfo _1, DateTime _1, int _1, ulong _1);

	void _0024GVd(int _1, List<BagItem> _1);

	IEnumerable<SBSectChallengeReportInfo> _0024hVd();

	void _0024HVd();

	IEnumerable<SBSectCityInfo> _0024iVd();

	bool _0024IVd();

	void _0024jVd(List<BagItem> _1);

	SBSectDefenceInfo _0024JVd();

	void _0024kVd(SBSectCityDefenceSimpleInfo _1);

	void _0024KVd(int _1, int _1);

	void _0024lVd(int _1, SBSectAttackCityBattleResult _1, BattleRecord _1, out List<int> _1);

	void _0024LVd();

	void _0024mVd(bool _1);

	bool _0024MVd(out FormationPlayerInfo _1, out List<PlayerTeamBattleFormationInfo.Item> _1);

	void _0024nVd(List<SBSectChallengeReportInfo> _1);

	bool _0024NVd();

	DateTime _0024oVd();

	void _0024OVd(int _1, int _1);

	void _0024pVd(int _1);

	bool _0024PVd(out FormationPlayerInfo _1, out List<PlayerTeamBattleFormationInfo.Item> _1);

	void _0024QVd(long _1, List<ItemInfo> _1, int _1);

	void _0024rVd(long _1, List<int> _1, int _1, SBSectHuanShouCrystalTermInfo _1);

	void _0024RVd(long _1, int _1, SBSectHuanShouCrystalTermInfo _1);

	void _0024sVd(long _1, bool _1);

	void _0024SVd(int _1, int _1, long _1);

	void _0024tVd(int _1, int _1);

	void _0024TVd(int _1, int _1);

	void _0024uVd(int _1, string _1);

	void _0024UVd(int _1);

	void _0024vVd(int _1, int _1);

	void _0024VVd(int _1, string _1);

	void _0024wVd(int _1, int _1);

	void _0024WVd(int _1);

	void _0024xVd(int _1);

	void _0024XVd(List<long> _1);

	void _0024yVd(List<KeyValuePair<int, int>> _1);

	void _0024YVd(Dictionary<int, DateTime> _1);

	void _0024zVd(int _1);

	int _0024ZVd(int _1);

	bool _0024awd(int _1);

	void _0024Awd(int _1);

	PlayerTeamBattleFormationInfo.HuanShouItem _0024bwd();

	PlayerTeamBattleFormationInfo.HuanShouItem _0024Bwd(int _1);

	int _0024cwd();

	List<SBSectHuanShouCrystalInstance> _0024Cwd();
}
