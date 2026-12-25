using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IYunShanDataContainer : IYunShanDataContainerBase
{
	IEnumerable<YunShanGuardInfo> _0024vgD(int p1);

	YunShanGuardInfo _0024VgD(int p1, int p2);

	YunShanClientData _0024wgD(int p1);
}
