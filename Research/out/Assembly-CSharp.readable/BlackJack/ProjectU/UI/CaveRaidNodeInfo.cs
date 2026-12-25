using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public abstract class CaveRaidNodeInfo
{
	public abstract MountainNodeType nodeType { get; }

	public abstract void Init(int p1);

	public abstract void SetInfo(MountainNodeInfo p1);
}
