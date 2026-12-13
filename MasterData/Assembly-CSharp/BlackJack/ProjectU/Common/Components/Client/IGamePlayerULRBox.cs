using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerULRBox : IGamePlayerULRBoxBase
{
	IEnumerable<ULRBoxInfo> _0024DDD();

	bool _0024eDD(int _1, int _1);

	bool _0024EDD(int _1);

	int _0024fDD(int _1);
}
