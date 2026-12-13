using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleSouShenCardGroup
{
	List<BattleSouShenCard> _0024aVC(ControllerId _1);

	BattleSouShenCard _0024AVC(ControllerId _1, int _1);

	BattleSouShenCard _0024bVC(ControllerId _1, int _1);

	BattleActorBase _0024BVC(ControllerId _1, int _1);

	int _0024cVC(ControllerId _1);

	int _0024CVC(ControllerId _1);

	int _0024dVC(ControllerId _1);

	void _0024DVC(ControllerId _1, int _1);

	IEnumerable<CardRecord> _0024eVC();

	IEnumerable<CardRecord> _0024EVC(int _1);

	IEnumerable<SouShenCardStat> _0024fVC();

	bool _0024FVC(ControllerId _1, int _1, out int _1);

	void _0024gVC(ControllerId _1, int _1);

	void _0024GVC(ControllerId _1, int _1);

	void _0024hVC(ControllerId _1, int _1);

	int _0024HVC(ControllerId _1, BattleSouShenCard _1);

	IEnumerable<SouShenCardDebugInfo> _0024iVC(ControllerId _1);

	IEnumerable<SouShenCardDebugInfo> _0024IVC(ControllerId _1);

	IEnumerable<int> _0024jVC(ControllerId _1);

	List<int> _0024JVC(ControllerId _1, BattleSouShenCard _1);

	IEnumerable<XiyouRelicInfo> _0024kVC();
}
