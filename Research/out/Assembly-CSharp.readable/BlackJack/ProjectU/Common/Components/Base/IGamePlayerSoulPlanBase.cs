using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerSoulPlanBase
{
	List<SoulPlanInfo> _0024tbe();

	SoulPlanInfo _0024Tbe(int p1);

	SoulPlanInfo _0024ube(int p1);

	List<SoulPlanInfo> _0024Ube(long p1);

	SoulPlanInfo _0024vbe(long[] p1, List<int> p2 = null);

	int _0024Vbe();

	bool _0024wbe(SoulPlanInfo p1, out int p2);

	bool _0024Wbe(int p1, out int p2);

	bool _0024xbe(int p1, int p2, out int p3);

	bool _0024Xbe(int p1, bool p2, out int p3);

	bool _0024ybe(SoulFilterPlanInfo p1, out int p2);

	bool _0024Ybe(int p1, SoulFilterPlanInfo p2, out int p3);

	bool _0024zbe(int p1, string p2, out int p3);

	bool _0024Zbe(int p1, out int p2);

	bool _0024aBe(List<SoulFilterPlanInfo> p1, out int p2);
}
