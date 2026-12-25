using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerGDTribulation : IGamePlayerGDTribulationBase
{
	void _0024sXd(int p1, int p2, int p3, List<BagItem> p4);

	void _0024SXd(int p1, int p2, List<int> p3, List<BagItem> p4, BattleRecord p5, BattleResultStatInfo p6);

	void _0024tXd(int p1, int p2, int p3);

	void _0024TXd(int p1, int p2, int p3, List<BagItem> p4);

	void _0024uXd(int p1, int p2, List<BagItem> p3);

	void _0024UXd(int p1, int p2);

	void _0024vXd(int p1, int p2, int p3);

	void _0024VXd(int p1, int p2);

	void _0024wXd(int p1, int p2);

	void _0024WXd(int p1, int p2, int p3, bool p4);

	void _0024xXd(int p1, int p2, int p3, bool p4, List<int> p5);

	void _0024XXd(int p1, int p2, List<int> p3);

	void _0024yXd(int p1, List<BagItem> p2);

	void _0024YXd(int p1, int p2);

	GDTribulationEntryInfo _0024zXd(int p1);

	GDTribulationEntryInfo _0024ZXd();

	GDTribulationEntryInfo _0024ayd(int p1);

	GDTribulationLevelInfo _0024Ayd(int p1, int p2);

	int _0024byd();

	int _0024Byd();

	int _0024cyd();

	bool _0024Cyd(int p1, out int p2, out int p3, out Dictionary<int, int> p4);

	int _0024Eyd(GDTribulationEntryInfo p1, GDTribulationFabaoStrengthType p2);

	void _0024dyd(PlayerTeamBattleFormationInfo p1, ConfigDataBattleSceneInfo p2);

	bool _0024Dyd(ConfigDataBattleSceneInfo p1, out int p2, out Grid2D p3);

	bool _0024eyd(int p1);
}
