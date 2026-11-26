using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoDuelData : ITransmitArgs
{
	public Dictionary<ulong, int> guid2EntityIdDict = new Dictionary<ulong, int>();
}
