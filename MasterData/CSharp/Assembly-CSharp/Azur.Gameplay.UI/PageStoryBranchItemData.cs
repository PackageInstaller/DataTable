using System;

namespace Azur.Gameplay.UI;

public class PageStoryBranchItemData
{
	public int index;

	public string dialogButtonSelectText;

	public string dialogButtonUnSelectText;

	public Action<int> onPointEnterCallback;

	public Action clickCallback;

	public bool isGreyed;
}
