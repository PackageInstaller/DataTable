namespace FrameSync.Utils
{
	public class ConsoleInput
	{
		private enum InputState
		{
			Idle,
			Inputing
		}

		public static readonly Signal<string> onInputLine = new Signal<string>();

		public static readonly Signal<ConsoleKey> onInputKey = new Signal<ConsoleKey>();

		private static InputState ms_InputState = InputState.Idle;

		private static string ms_InputBuffer = "";

		public static void Tick()
		{
			if (!Console.KeyAvailable)
			{
				return;
			}
			ConsoleKeyInfo consoleKeyInfo = Console.ReadKey();
			if (ms_InputState == InputState.Inputing)
			{
				if (consoleKeyInfo.Key == ConsoleKey.Enter)
				{
					ms_InputState = InputState.Idle;
					Console.WriteLine();
					onInputLine.Invoke(ms_InputBuffer);
				}
				else if (consoleKeyInfo.Key == ConsoleKey.Escape)
				{
					ms_InputState = InputState.Idle;
					Console.WriteLine();
				}
				else if (consoleKeyInfo.Key >= ConsoleKey.A && consoleKeyInfo.Key <= ConsoleKey.Z)
				{
					ms_InputBuffer += consoleKeyInfo.KeyChar;
				}
				else if (consoleKeyInfo.Key >= ConsoleKey.D0 && consoleKeyInfo.Key <= ConsoleKey.D9)
				{
					ms_InputBuffer += consoleKeyInfo.KeyChar;
				}
				else
				{
					ms_InputBuffer += consoleKeyInfo.KeyChar;
				}
			}
			else if (ms_InputState == InputState.Idle)
			{
				onInputKey.Invoke(consoleKeyInfo.Key);
				if (consoleKeyInfo.Key == ConsoleKey.Enter)
				{
					ms_InputState = InputState.Inputing;
					ms_InputBuffer = "";
					Console.Write("Input:");
				}
			}
		}
	}
}
