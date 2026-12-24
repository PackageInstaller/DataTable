namespace VGame.Model
{
	public interface IPresentationAct
	{
		string DebugName { get; }

		int TimeoutMs { get; }

		ETTask<EActResult> Execute(PresentationContext context);
	}
}
