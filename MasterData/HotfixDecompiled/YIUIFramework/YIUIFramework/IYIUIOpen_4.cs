namespace YIUIFramework
{
	public interface IYIUIOpen<P1, P2, P3> : IYIUIOpen
	{
		ETTask<bool> OnOpen(P1 p1, P2 p2, P3 p3);
	}
}
