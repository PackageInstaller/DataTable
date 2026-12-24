namespace YIUIFramework
{
	public interface IPreprocessParam<P1> : IPreprocessParam
	{
		ETTask<bool> OnPreprocessParam(P1 p1);
	}
}
