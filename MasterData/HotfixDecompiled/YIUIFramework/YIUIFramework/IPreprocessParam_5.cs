namespace YIUIFramework
{
	public interface IPreprocessParam<P1, P2, P3, P4> : IPreprocessParam
	{
		ETTask<bool> OnPreprocessParam(P1 p1, P2 p2, P3 p3, P4 p4);
	}
}
