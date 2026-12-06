namespace GameLogic.UI;

public class DList_WeaponCharacter : DynamicListBase
{
	private static readonly int BUDDY_SHOW_COUNT_MAX = 4;

	public override void InitList()
	{
		InitList(BUDDY_SHOW_COUNT_MAX);
	}

	public void RefreshList()
	{
		ResetList();
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
	}
}
