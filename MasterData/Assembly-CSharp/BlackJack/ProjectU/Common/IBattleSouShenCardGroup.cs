using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleSouShenCardGroup
{
	List<BattleSouShenCard> _0024AWC(ControllerId p1);

	BattleSouShenCard _0024bWC(ControllerId p1, int p2);

	BattleSouShenCard _0024BWC(ControllerId p1, int p2);

	BattleActorBase _0024cWC(ControllerId p1, int p2);

	int _0024CWC(ControllerId p1);

	int _0024dWC(ControllerId p1);

	int _0024DWC(ControllerId p1);

	void _0024eWC(ControllerId p1, int p2);

	IEnumerable<CardRecord> _0024EWC();

	IEnumerable<CardRecord> _0024fWC(int p1);

	IEnumerable<SouShenCardStat> _0024FWC();

	bool _0024gWC(ControllerId p1, int p2, out int p3);

	void _0024GWC(ControllerId p1, int p2);

	void _0024hWC(ControllerId p1, int p2);

	void _0024HWC(ControllerId p1, int p2);

	int _0024iWC(ControllerId p1, BattleSouShenCard p2);

	IEnumerable<SouShenCardDebugInfo> _0024IWC(ControllerId p1);

	IEnumerable<SouShenCardDebugInfo> _0024jWC(ControllerId p1);

	IEnumerable<int> _0024JWC(ControllerId p1);

	List<int> _0024kWC(ControllerId p1, BattleSouShenCard p2);

	IEnumerable<XiyouRelicInfo> _0024KWC();
}
