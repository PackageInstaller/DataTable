using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerOperationalActivity : IGamePlayerOperationalActivityBase, IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer
{
	bool _0024iTd(OperationalActivityInfoBase _1, out ILBOperationalActivityBase _1);

	bool _0024ITd(ProOperationalActivityBasInfo _1, out ILBOperationalActivityBase _1);

	void _0024jTd();

	void _0024JTd(int _1);

	void _0024kTd(int _1, int _1);

	void _0024KTd(ulong _1, RechargeBenefitLinkInfo _1);

	void _0024lTd(ulong _1);

	void _0024LTd(WebInfoShowControl _1);

	WebInfoShowControl _0024mTd();

	void _0024MTd(ulong _1);

	void _0024nTd(ulong _1, int _1);

	void _0024NTd(ulong _1, int _1);

	void _0024oTd();

	void _0024OTd(int _1);

	void _0024pTd(int _1);

	void _0024PTd(int _1);

	void _0024qTd(ulong _1, int _1);

	void _0024QTd(ulong _1, int _1, AccumulateSelectCardReceiveRewardType _1);

	bool _0024rTd(ulong _1);

	int _0024RTd(ulong _1);

	void _0024sTd(ulong _1);
}
