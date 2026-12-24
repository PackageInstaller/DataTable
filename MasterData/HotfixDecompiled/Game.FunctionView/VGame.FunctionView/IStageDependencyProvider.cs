namespace VGame.FunctionView
{
	public interface IStageDependencyProvider
	{
		void GetStageDependencies(StageActorNode node, List<string> lstRes);
	}
}
