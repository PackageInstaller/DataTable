using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerOperationalActivity : IGamePlayerOperationalActivityBase, IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer
{
	bool _0024syd(OperationalActivityInfoBase _1, out ILBOperationalActivityBase _1);

	bool _0024Syd(ProOperationalActivityBasInfo _1, out ILBOperationalActivityBase _1);

	void _0024tyd();

	void _0024Tyd(int _1);

	void _0024uyd(int _1, int _1);

	void _0024Uyd(ulong _1, RechargeBenefitLinkInfo _1);

	void _0024vyd(ulong _1);

	void _0024Vyd(WebInfoShowControl _1);

	WebInfoShowControl _0024wyd();

	void _0024Wyd(ulong _1);

	void _0024xyd(ulong _1, int _1);

	void _0024Xyd(ulong _1, int _1);

	void _0024yyd();

	void _0024Yyd(int _1);

	void _0024zyd(int _1);

	void _0024Zyd(int _1);

	void _0024aYd(ulong _1, int _1);

	void _0024AYd(ulong _1, int _1, AccumulateSelectCardReceiveRewardType _1);

	bool _0024bYd(ulong _1);

	int _0024BYd(ulong _1);

	void _0024cYd(ulong _1);
}
