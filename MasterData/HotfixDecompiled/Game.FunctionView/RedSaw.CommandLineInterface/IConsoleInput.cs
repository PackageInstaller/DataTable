namespace RedSaw.CommandLineInterface
{
	public interface IConsoleInput
	{
		bool MoveUp { get; }

		bool MoveDown { get; }

		bool Focus { get; }

		bool QuitFocus { get; }

		bool ShowOrHide { get; }
	}
}
