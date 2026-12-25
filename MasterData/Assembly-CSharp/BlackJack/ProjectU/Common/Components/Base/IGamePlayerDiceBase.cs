using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerDiceBase
{
	bool _0024cRD(int p1, out int p2);

	bool _0024CRD(int p1, out int p2);

	int _0024dRD();

	int _0024DRD();

	void _0024eRD(int p1);

	int _0024ERD();

	void _0024fRD(int p1);

	int _0024FRD();

	void _0024gRD(int p1);

	bool _0024GRD(int p1, out int p2);

	void _0024hRD(int p1);

	List<int> _0024HRD();

	void _0024iRD(int p1, bool p2);

	List<DiceHistoryInfo> _0024IRD();

	void _0024jRD(List<BagItem> p1, long p2);

	int _0024JRD();

	void _0024kRD(int p1);

	bool _0024KRD(int p1, bool p2, out int p3);

	int _0024lRD();
}
