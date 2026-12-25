using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerOperationalActivity : IGamePlayerOperationalActivityBase, IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer
{
	bool _0024uzd(OperationalActivityInfoBase p1, out ILBOperationalActivityBase p2);

	bool _0024Uzd(ProOperationalActivityBasInfo p1, out ILBOperationalActivityBase p2);

	void _0024vzd();

	void _0024Vzd(int p1);

	void _0024wzd(int p1, int p2);

	void _0024Wzd(ulong p1, RechargeBenefitLinkInfo p2);

	void _0024xzd(ulong p1);

	void _0024Xzd(WebInfoShowControl p1);

	WebInfoShowControl _0024yzd();

	void _0024Yzd(ulong p1);

	void _0024zzd(ulong p1, int p2);

	void _0024Zzd(ulong p1, int p2);

	void _0024aZd();

	void _0024AZd(int p1);

	void _0024bZd(int p1);

	void _0024BZd(int p1);

	void _0024cZd(ulong p1, int p2);

	void _0024CZd(ulong p1, int p2, AccumulateSelectCardReceiveRewardType p3);

	bool _0024dZd(ulong p1);

	int _0024DZd(ulong p1);

	void _0024eZd(ulong p1);
}
