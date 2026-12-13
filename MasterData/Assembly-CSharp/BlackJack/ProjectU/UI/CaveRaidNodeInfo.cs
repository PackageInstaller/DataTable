using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public abstract class CaveRaidNodeInfo
{
	public abstract MountainNodeType nodeType { get; }

	public abstract void Init(int _1);

	public abstract void SetInfo(MountainNodeInfo _1);
}
