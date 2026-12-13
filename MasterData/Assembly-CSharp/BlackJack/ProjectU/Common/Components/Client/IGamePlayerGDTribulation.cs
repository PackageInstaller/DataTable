using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerGDTribulation : IGamePlayerGDTribulationBase
{
	void _0024msd(int _1, int _1, int _1, List<BagItem> _1);

	void _0024Msd(int _1, int _1, List<int> _1, List<BagItem> _1, BattleRecord _1, BattleResultStatInfo _1);

	void _0024nsd(int _1, int _1, int _1);

	void _0024Nsd(int _1, int _1, int _1, List<BagItem> _1);

	void _0024osd(int _1, int _1, List<BagItem> _1);

	void _0024Osd(int _1, int _1);

	void _0024psd(int _1, int _1, int _1);

	void _0024Psd(int _1, int _1);

	void _0024qsd(int _1, int _1);

	void _0024Qsd(int _1, int _1, int _1, bool _1);

	void _0024rsd(int _1, int _1, int _1, bool _1, List<int> _1);

	void _0024Rsd(int _1, int _1, List<int> _1);

	void _0024ssd(int _1, List<BagItem> _1);

	void _0024Ssd(int _1, int _1);

	GDTribulationEntryInfo _0024tsd(int _1);

	GDTribulationEntryInfo _0024Tsd();

	GDTribulationEntryInfo _0024usd(int _1);

	GDTribulationLevelInfo _0024Usd(int _1, int _1);

	int _0024vsd();

	int _0024Vsd();

	int _0024wsd();

	bool _0024Wsd(int _1, out int _1, out int _1, out Dictionary<int, int> _1);

	int _0024Ysd(GDTribulationEntryInfo _1, GDTribulationFabaoStrengthType _1);

	void _0024xsd(PlayerTeamBattleFormationInfo _1, ConfigDataBattleSceneInfo _1);

	bool _0024Xsd(ConfigDataBattleSceneInfo _1, out int _1, out Grid2D _1);

	bool _0024ysd(int _1);
}
