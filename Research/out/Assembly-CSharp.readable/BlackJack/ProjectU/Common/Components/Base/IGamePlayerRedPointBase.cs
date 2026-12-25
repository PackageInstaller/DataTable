using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerRedPointBase
{
	bool _0024Dee();

	RedPointCharSetUpInfo _0024eee();

	bool _0024Eee(int p1, out bool p2, out bool p3, out Dictionary<int, bool> p4);

	bool _0024fee(RedPointCharSetUpInfo p1, out int p2);

	void _0024Fee(RedPointCharSetUpInfo p1);
}
