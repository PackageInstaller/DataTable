using Azur.Gameplay.InsertionDialogue;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Description("通过剧情id播放剧情")]
[Name("播放剧情", 0)]
public class PlayStoryById : CommonOneBaseAction
{
	public BBParameter<int> storyId;

	protected override bool OnPlay()
	{
		if (storyId == null)
		{
			return false;
		}
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(storyId.value);
		if (data == null)
		{
			return false;
		}
		if (data.storyType == 2)
		{
			return InsertionDialogueHelper.PlayStoryLeftInsertionDialogue(storyId.value);
		}
		AzurWorld.StoryMgr.PlayStory(storyId.value);
		return true;
	}
}
