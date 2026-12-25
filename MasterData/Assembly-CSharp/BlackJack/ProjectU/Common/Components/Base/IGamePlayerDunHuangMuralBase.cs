using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerDunHuangMuralBase
{
	List<int> _0024mRD();

	bool _0024MRD(int p1);

	bool _0024nRD(int p1, bool p2, out int p3);

	List<DunHuangMuralRegionInfo> _0024NRD(int p1);

	bool _0024oRD(int p1, List<DunHuangMuralRegionInfo> p2, out int p3);

	bool _0024ORD(int p1, out int p2);

	bool _0024pRD(int p1);
}
