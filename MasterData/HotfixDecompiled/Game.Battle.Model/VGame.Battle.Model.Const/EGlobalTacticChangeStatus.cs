namespace VGame.Battle.Model.Const
{
	[Flags]
	public enum EGlobalTacticChangeStatus
	{
		None = 0,
		AnyStart = 1,
		AllStart = 2,
		AnyEnd = 4,
		AllEnd = 8
	}
}
