namespace CSnap.Client;

public class SortSkinData
{
	public int skinId;

	public int listNum;

	public bool bOwned;

	public bool bIsUsing;

	public SortSkinData(int skinId, int listNum, bool bOwned = false, bool bIsUsing = false)
	{
		this.skinId = skinId;
		this.listNum = listNum;
		this.bOwned = bOwned;
		this.bIsUsing = bIsUsing;
	}
}
