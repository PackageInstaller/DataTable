namespace CustomGamePlay;

public struct FBackPackItemInfo
{
	public int Id;

	public int Num;

	public bool TakeOut;

	public FBackPackItemInfo()
	{
		Id = 0;
		Num = 0;
		TakeOut = false;
	}

	public FBackPackItemInfo(FBackPackItemInfo rhs)
	{
		Id = rhs.Id;
		Num = rhs.Num;
		TakeOut = rhs.TakeOut;
	}
}
