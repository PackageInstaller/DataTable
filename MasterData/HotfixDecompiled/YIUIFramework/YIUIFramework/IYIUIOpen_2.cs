namespace YIUIFramework
{
	public interface IYIUIOpen<P1> : IYIUIOpen
	{
		ETTask<bool> OnOpen(P1 p1);
	}
}
