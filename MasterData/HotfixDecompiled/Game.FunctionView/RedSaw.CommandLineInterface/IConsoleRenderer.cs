namespace RedSaw.CommandLineInterface
{
	public interface IConsoleRenderer
	{
		int OutputPanelCapacity { get; }

		bool IsVisible { get; set; }

		bool IsInputFieldFocus { get; }

		string InputText { get; set; }

		string InputTextToCursor { get; set; }

		bool IsAlternativeOptionsActive { get; set; }

		List<string> AlternativeOptions { set; }

		int AlternativeOptionsIndex { set; }

		void Focus();

		void ActivateInput();

		void QuitFocus();

		void BindOnTextChanged(Action<string> callback);

		void BindOnSubmit(Action<string> callback);

		void SetInputCursorPosition(int pos);

		void MoveScrollBarToEnd();

		void MoveCursorToEnd()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((IConsoleRenderer)(this)).InputText != null)
					{
						break;
					}
					return;
				case 0:
					((IConsoleRenderer)(this)).SetInputCursorPosition((((IConsoleRenderer)(this)).InputText.Length));
					return;
				}
				num = 0;
			}
		}

		void Output(string msg);

		void Output(string[] msg);

		void Output(string msg, string color = "#ffffff");

		void Output(string[] msg, string color = "#ffffff");

		void Clear();
	}
}
