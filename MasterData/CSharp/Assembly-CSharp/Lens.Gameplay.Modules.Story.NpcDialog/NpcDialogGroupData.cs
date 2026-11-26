using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Story.NpcDialog;

public struct NpcDialogGroupData
{
	public int storyId;

	public Dictionary<int, NpcDialogItemData> dialogDataDict;

	public List<int> dialogIdList;

	public bool forceDismount;

	public bool forceSwitchProtagonist;

	public NpcDialogItemData GetDataById(int id)
	{
		if (dialogDataDict == null)
		{
			return default;
		}
		if (!dialogDataDict.TryGetValue(id, out var value))
		{
			return default;
		}
		return value;
	}

	public NpcDialogItemData GetFirstItem()
	{
		return GetDataById(dialogIdList.get_Item(0));
	}
}
