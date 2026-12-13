using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerGDTribulation : IGamePlayerGDTribulationBase
{
	void _0024qWd(int _1, int _1, int _1, List<BagItem> _1);

	void _0024QWd(int _1, int _1, List<int> _1, List<BagItem> _1, BattleRecord _1, BattleResultStatInfo _1);

	void _0024rWd(int _1, int _1, int _1);

	void _0024RWd(int _1, int _1, int _1, List<BagItem> _1);

	void _0024sWd(int _1, int _1, List<BagItem> _1);

	void _0024SWd(int _1, int _1);

	void _0024tWd(int _1, int _1, int _1);

	void _0024TWd(int _1, int _1);

	void _0024uWd(int _1, int _1);

	void _0024UWd(int _1, int _1, int _1, bool _1);

	void _0024vWd(int _1, int _1, int _1, bool _1, List<int> _1);

	void _0024VWd(int _1, int _1, List<int> _1);

	void _0024wWd(int _1, List<BagItem> _1);

	void _0024WWd(int _1, int _1);

	GDTribulationEntryInfo _0024xWd(int _1);

	GDTribulationEntryInfo _0024XWd();

	GDTribulationEntryInfo _0024yWd(int _1);

	GDTribulationLevelInfo _0024YWd(int _1, int _1);

	int _0024zWd();

	int _0024ZWd();

	int _0024axd();

	bool _0024Axd(int _1, out int _1, out int _1, out Dictionary<int, int> _1);

	int _0024Cxd(GDTribulationEntryInfo _1, GDTribulationFabaoStrengthType _1);

	void _0024bxd(PlayerTeamBattleFormationInfo _1, ConfigDataBattleSceneInfo _1);

	bool _0024Bxd(ConfigDataBattleSceneInfo _1, out int _1, out Grid2D _1);

	bool _0024cxd(int _1);
}
