namespace VGame.Model
{
	public interface ICommandSequenceBuilder : IDisposable
	{
		CommandSequence Build();
	}
}
