using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IYunShanDataContainer : IYunShanDataContainerBase
{
	IEnumerable<YunShanGuardInfo> _0024tfD(int _1);

	YunShanGuardInfo _0024TfD(int _1, int _1);

	YunShanClientData _0024ufD(int _1);
}
