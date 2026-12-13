using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleSouShenCardGroup
{
	List<BattleSouShenCard> _0024XQC(ControllerId _1);

	BattleSouShenCard _0024yQC(ControllerId _1, int _1);

	BattleSouShenCard _0024YQC(ControllerId _1, int _1);

	BattleActorBase _0024zQC(ControllerId _1, int _1);

	int _0024ZQC(ControllerId _1);

	int _0024arC(ControllerId _1);

	int _0024ArC(ControllerId _1);

	void _0024brC(ControllerId _1, int _1);

	IEnumerable<CardRecord> _0024BrC();

	IEnumerable<CardRecord> _0024crC(int _1);

	IEnumerable<SouShenCardStat> _0024CrC();

	bool _0024drC(ControllerId _1, int _1, out int _1);

	void _0024DrC(ControllerId _1, int _1);

	void _0024erC(ControllerId _1, int _1);

	void _0024ErC(ControllerId _1, int _1);

	int _0024frC(ControllerId _1, BattleSouShenCard _1);

	IEnumerable<SouShenCardDebugInfo> _0024FrC(ControllerId _1);

	IEnumerable<SouShenCardDebugInfo> _0024grC(ControllerId _1);

	IEnumerable<int> _0024GrC(ControllerId _1);

	List<int> _0024hrC(ControllerId _1, BattleSouShenCard _1);

	IEnumerable<XiyouRelicInfo> _0024HrC();
}
