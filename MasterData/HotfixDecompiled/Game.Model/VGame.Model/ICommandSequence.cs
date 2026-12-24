namespace VGame.Model
{
	public interface ICommandSequence : IDisposable
	{
		bool Executed { get; }

		void Register(ICommand command);

		void Deregister(ICommand command);

		void Execute();
	}
}
