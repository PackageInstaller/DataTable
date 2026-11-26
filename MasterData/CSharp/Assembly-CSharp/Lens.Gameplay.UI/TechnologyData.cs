using Azur.Gameplay.Table;

namespace Lens.Gameplay.UI;

public class TechnologyData
{
	public int subType;

	public int subLevel;

	public int maxSubLevel;

	public long lastTime;

	public bool isOpened;

	public TechnologyNodeStatus status;

	public TDHomeTechnologyTree treeTpl => TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(subType);

	public bool NeedUnlockShow
	{
		get
		{
			if (treeTpl.isAutoUnlock == 1 && subLevel > 0)
			{
				return !isOpened;
			}
			return false;
		}
	}
}
