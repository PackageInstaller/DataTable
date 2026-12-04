namespace Model;

public class RoleUpgradeItem
{
	public int roleId;

	public int grade;

	public int itemId;

	public long curNum;

	public int tarNum;

	public int cond;

	public int[] targetParam;

	public RoleUpgradeItem(int cond, params int[] param)
	{
		this.cond = cond;
		targetParam = param;
	}

	public RoleUpgradeItem(int itemId, int tarNum)
	{
		this.itemId = itemId;
		curNum = ModelFacade4All.GetModel<ModelItem>().GetItemCount(itemId);
		this.tarNum = tarNum;
	}

	public bool IsEnough()
	{
		return curNum >= tarNum;
	}
}
