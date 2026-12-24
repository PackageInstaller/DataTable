namespace YIUIFramework
{
	public interface IYIUIOpen<P1, P2, P3, P4, P5> : IYIUIOpen
	{
		ETTask<bool> OnOpen(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5);
	}
}
