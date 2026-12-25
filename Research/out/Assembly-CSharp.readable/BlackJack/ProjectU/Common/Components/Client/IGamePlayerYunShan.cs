using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerYunShan : IGamePlayerYunShanBase
{
	void _0024mfD(int p1, int p2, bool p3, int p4);

	void _0024MfD(int p1, int p2, bool p3, int p4);

	void _0024nfD(int p1, List<BagItem> p2);

	YunShanActorInfo _0024NfD(int p1, int p2);

	IEnumerable<YunShanActorInfo> _0024ofD(int p1);

	void _0024OfD(int p1, int p2);

	void _0024pfD(int p1, List<BagItem> p2, YunShanEventBattleResult p3);

	IEnumerable<YunShanGuardInfo> _0024PfD(int p1);

	YunShanGuardInfo _0024qfD(int p1, int p2);

	void _0024QfD(int p1, int p2, ushort p3, int p4);

	void _0024rfD(int p1, int p2, ushort p3);

	void _0024RfD(int p1, int p2);

	void _0024sfD(int p1, bool p2, List<BagItem> p3, BattleRecord p4);

	void _0024SfD(int p1, List<BagItem> p2);

	YunShanClientData _0024tfD(int p1);

	void _0024TfD(int p1, YunShanRefineDemonSingleGameStatistic p2);
}
