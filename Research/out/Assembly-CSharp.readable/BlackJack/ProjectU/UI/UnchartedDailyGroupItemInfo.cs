namespace BlackJack.ProjectU.UI;

public abstract class UnchartedDailyGroupItemInfo : UnchartedGroupItemInfo
{
	public abstract int normalDrop { get; }

	public abstract int firstDrop { get; }

	public abstract int dailyDrop { get; }

	public abstract int newbeeDrop { get; }

	public abstract int battleSceneId { get; }

	public abstract int raidBuffId { get; }

	public virtual int openedLevel => 0;
}
