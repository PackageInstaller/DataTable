using Azur.Gameplay.UI;
using Lens.Gameplay.PriorityQueue;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.PlayerModule;

public class PageMultipleTeamChecker : IDequeueEventProvider
{
	private const string MULTIPLE_TEAM_PAGE_NAME = "PageMultipleTeam";

	public void OnDequeue(PriorityItem item)
	{
		if (!(item.name == "PageMultipleTeam"))
		{
			StoreManager.GetStore<TeamMatchStore>()?.Beh.Exit();
			UIManager.Dequeue("PageMultipleTeam");
		}
	}
}
