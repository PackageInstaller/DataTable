using Lens.Gameplay.Story;

namespace Azur.Gameplay.Table;

public class StoryBranchOption
{
	public string content;

	public int optionIndex;

	public int nextId;

	public bool isGreyed;

	public bool isLocked;

	public EStoryIconType IconType;

	public StoryBranchOption(string c, int id, int optionIndex)
	{
		content = c;
		nextId = id;
		this.optionIndex = optionIndex;
	}
}
