namespace VGame.FunctionView
{
	public interface ICutToStrategy
	{
		ETTask BeforeTransition(CutToNode node);

		ETTask AfterTransition(CutToNode node);
	}
}
