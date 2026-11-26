using Azur.Gameplay.Dungeon;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageDungeonMultiplayerVoteData : UIOptions
{
	public IMultipleDungeonVoteHandler multipleVoteHandler;

	public override void OnReset()
	{
		base.OnReset();
		multipleVoteHandler = null;
	}
}
