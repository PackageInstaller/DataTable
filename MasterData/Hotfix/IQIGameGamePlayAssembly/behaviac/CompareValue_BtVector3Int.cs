namespace behaviac;

public class CompareValue_BtVector3Int : ICompareValue<BtVector3Int>
{
	public override bool Equal(BtVector3Int lhs, BtVector3Int rhs)
	{
		if (lhs.x == rhs.x && lhs.y == rhs.y)
		{
			return lhs.z == rhs.z;
		}
		return false;
	}

	public override bool NotEqual(BtVector3Int lhs, BtVector3Int rhs)
	{
		return !Equal(lhs, rhs);
	}
}
