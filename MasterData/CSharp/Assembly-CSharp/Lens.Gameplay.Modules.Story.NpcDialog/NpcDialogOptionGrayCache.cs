using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Story.NpcDialog;

public static class NpcDialogOptionGrayCache
{
	private static HashSet<(int storyId, int dialogId, int optionIndex)> s_ClickedSet = new HashSet<(int, int, int)>();

	private static List<(int storyId, int dialogId, int optionIndex)> s_ClickedList = new List<(int, int, int)>();

	public static void MarkClicked(int storyId, int dialogId, int optionIndex)
	{
		if (s_ClickedSet.Add((storyId, dialogId, optionIndex)))
		{
			s_ClickedList.Add((storyId, dialogId, optionIndex));
		}
	}

	public static bool IsClicked(int storyId, int dialogId, int optionIndex)
	{
		return s_ClickedSet.Contains((storyId, dialogId, optionIndex));
	}

	public static int GetGrayOrder(int storyId, int dialogId, int optionIndex)
	{
		return s_ClickedList.IndexOf((storyId, dialogId, optionIndex));
	}

	public static void Clear()
	{
		s_ClickedSet.Clear();
		s_ClickedList.Clear();
	}
}
