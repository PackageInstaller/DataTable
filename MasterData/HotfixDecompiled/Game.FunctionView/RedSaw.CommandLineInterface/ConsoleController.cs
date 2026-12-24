namespace RedSaw.CommandLineInterface
{
	public class ConsoleController<TLog> where TLog : Enum
	{
		private readonly IConsoleRenderer renderer;

		private readonly IConsoleInput userInput;

		private readonly CommandSystem commandSystem;

		private readonly LogManager<TLog> logManager;

		private readonly int alternativeCommandCount;

		private readonly bool shouldRecordFailedCommand;

		private readonly bool outputWithTime;

		private readonly bool outputStackTraceOfCommandExecution;

		private readonly InputHistory inputHistory;

		private readonly LinearSelector selector;

		private bool ignoreTextChanged;

		public event System.Action OnFocusOut;

		public event System.Action OnFocus;

		public ConsoleController(IConsoleRenderer renderer, IConsoleInput userInput, int logCapacity = -1, int inputHistoryCapacity = 20, int commandQueryCacheCapacity = 20, int alternativeCommandCount = 8, bool shouldRecordFailedCommand = true, bool outputWithTime = true, bool outputStackTraceOfCommandExecution = true)
		{
			this.renderer = renderer;
			((IConsoleRenderer)(renderer)).BindOnSubmit((Action<string>)(new Action<string>(OnSubmit)));
			((IConsoleRenderer)(renderer)).BindOnTextChanged((Action<string>)(new Action<string>(OnTextChanged)));
			this.userInput = userInput;
			commandSystem = new CommandSystem(1913848805, 1657413863, 1657413863, 20, commandQueryCacheCapacity, 20, (byte)(1) != 0, (byte)(1) != 0, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
			logManager = new LogManager<TLog>(logCapacity);
			logManager.OnReceivedMessage += (LogManager<TLog>.Log log) =>
			{
				if (log.HasColor)
				{
					((IConsoleRenderer)(renderer)).Output((string)(log.message), (string)(log.color));
				}
				else
				{
					((IConsoleRenderer)(renderer)).Output((string)(log.message));
				}
			};
			inputHistory = new InputHistory(Math.Max(inputHistoryCapacity, 2));
			selector = new LinearSelector();
			((LinearSelector)(selector)).OnSelectionChanged += (Action<int>)((Action<int>)((int idx) =>
			{
				((IConsoleRenderer)(renderer)).AlternativeOptionsIndex = (idx);
				((IConsoleRenderer)(renderer)).MoveCursorToEnd();
			}));
			this.alternativeCommandCount = Math.Max(alternativeCommandCount, 1);
			this.shouldRecordFailedCommand = shouldRecordFailedCommand;
			this.outputWithTime = outputWithTime;
			this.outputStackTraceOfCommandExecution = outputStackTraceOfCommandExecution;
		}

		public void Update()
		{
			if (((IConsoleInput)(userInput)).ShowOrHide)
			{
				((IConsoleRenderer)(renderer)).IsVisible = ((((((IConsoleRenderer)(renderer)).IsVisible ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0;
			}
			if (!((IConsoleRenderer)(renderer)).IsVisible)
			{
				return;
			}
			if (((IConsoleRenderer)(renderer)).IsInputFieldFocus)
			{
				if (((IConsoleInput)(userInput)).QuitFocus)
				{
					((IConsoleRenderer)(renderer)).QuitFocus();
					OnFocusOut?.Invoke();
				}
				else if (((IConsoleInput)(userInput)).MoveUp)
				{
					if (((IConsoleRenderer)(renderer)).IsAlternativeOptionsActive)
					{
						((LinearSelector)(selector)).MoveNext();
						return;
					}
					ignoreTextChanged = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((IConsoleRenderer)(renderer)).InputText = (string)(((InputHistory)(inputHistory)).Next);
					((IConsoleRenderer)(renderer)).MoveCursorToEnd();
				}
				else if (((IConsoleInput)(userInput)).MoveDown)
				{
					if (((IConsoleRenderer)(renderer)).IsAlternativeOptionsActive)
					{
						((LinearSelector)(selector)).MoveLast();
						return;
					}
					ignoreTextChanged = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((IConsoleRenderer)(renderer)).InputText = (string)(((InputHistory)(inputHistory)).Last);
					((IConsoleRenderer)(renderer)).MoveCursorToEnd();
				}
			}
			else if (((IConsoleInput)(userInput)).Focus)
			{
				((IConsoleRenderer)(renderer)).Focus();
				((IConsoleRenderer)(renderer)).ActivateInput();
				OnFocus?.Invoke();
			}
		}

		private string AddTimeInfo(string msg)
		{
			if (outputWithTime)
			{
				return ZString.Concat((string)(CLIUtils.TimeInfo), (string)(msg));
			}
			return msg;
		}

		private string[] AddTimeInfo(string[] msgs)
		{
			if (outputWithTime)
			{
				string text = CLIUtils.TimeInfo;
				for (int i = 0; i < msgs.Length; i += ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					msgs[i] = ZString.Concat((string)(text), (string)(msgs[i]));
				}
				return msgs;
			}
			return msgs;
		}

		public void Output(string msg)
		{
			logManager.Output(AddTimeInfo(msg));
		}

		public void Output(string msg, string color = "#ffffff")
		{
			logManager.Output(AddTimeInfo(msg), color);
		}

		public void Output(string[] msgs, string color = "#ffffff")
		{
			string[] array = AddTimeInfo(msgs);
			for (int num = ExprUtility.Multiply((-1691519837), (0)); num < array.Length; num = ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525)))))
			{
				string info = array[num];
				logManager.Output(info, color);
			}
		}

		public void Output(string[] msgs)
		{
			string[] array = AddTimeInfo(msgs);
			for (int i = 0; i < array.Length; i += 1)
			{
				string info = array[i];
				logManager.Output(info);
			}
		}

		public void ClearOutputPanel()
		{
			((IConsoleRenderer)(renderer)).Clear();
		}

		public void OnTextChanged(string text)
		{
			if (ignoreTextChanged)
			{
				ignoreTextChanged = (byte)(0) != 0;
				return;
			}
			string text2 = ((IConsoleRenderer)(renderer)).InputText;
			Suggestion[] array = ((CommandSystem)(commandSystem)).GetCurrentSuggestions((string)(text2), (alternativeCommandCount), (Func<string, string, float>)(new Func<string, string, float>(CLIUtils.FindSimilarityStartWith)));
			if (array.Length == 0)
			{
				if (((IConsoleRenderer)(renderer)).IsAlternativeOptionsActive)
				{
					((IConsoleRenderer)(renderer)).IsAlternativeOptionsActive = (((byte)(0))) != 0;
				}
				return;
			}
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			Suggestion[] array2 = array;
			for (int num = ExprUtility.Multiply((-1691519837), (0)); num < array2.Length; num = ExprUtility.Add((num), (1)))
			{
				Suggestion suggestion = array2[num];
				list.Add(suggestion.primary);
				list2.Add(suggestion.ToString());
			}
			if (!((IConsoleRenderer)(renderer)).IsAlternativeOptionsActive)
			{
				((IConsoleRenderer)(renderer)).IsAlternativeOptionsActive = (((byte)(1))) != 0;
			}
			((LinearSelector)(selector)).LoadOptions((List<string>)(list));
			((IConsoleRenderer)(renderer)).AlternativeOptions = (List<string>)(list2);
			((IConsoleRenderer)(renderer)).AlternativeOptionsIndex = (((LinearSelector)(selector)).SelectionIndex);
		}

		public unsafe void OnSubmit(string text)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			string text2 = default;
			if (((IConsoleRenderer)(renderer)).IsAlternativeOptionsActive && ((LinearSelector)(selector)).GetCurrentSelection(out *(string*)((UIntPtr)(&text2))))
			{
				((IConsoleRenderer)(renderer)).InputText = (string)(((CommandSystem)(commandSystem)).TakeSuggestion((string)(((IConsoleRenderer)(renderer)).InputText), (string)(text2)));
				((IConsoleRenderer)(renderer)).IsAlternativeOptionsActive = (((byte)(0))) != 0;
				((IConsoleRenderer)(renderer)).ActivateInput();
				((IConsoleRenderer)(renderer)).SetInputCursorPosition((((IConsoleRenderer)(renderer)).InputText.Length));
				return;
			}
			if (((IConsoleRenderer)(renderer)).IsAlternativeOptionsActive)
			{
				((IConsoleRenderer)(renderer)).IsAlternativeOptionsActive = (((byte)(0))) != 0;
			}
			Output(text);
			if (text.Length > 0)
			{
				object instance = default;
				Exception ex = ((CommandSystem)(commandSystem)).Execute((string)(text), out *(object*)((UIntPtr)(&instance)));
				if (ex == null)
				{
					((InputHistory)(inputHistory)).Record((string)(text));
					OutputResult(instance);
				}
				else
				{
					if (shouldRecordFailedCommand)
					{
						((InputHistory)(inputHistory)).Record((string)(text));
					}
					Output(ex.Message, "#f27a5f");
					if (outputStackTraceOfCommandExecution)
					{
						Output(ex.StackTrace, "#f27a5f");
					}
				}
				((IConsoleRenderer)(renderer)).InputText = (string)(string.Empty);
			}
			((IConsoleRenderer)(renderer)).MoveScrollBarToEnd();
			((IConsoleRenderer)(renderer)).ActivateInput();
		}

		private void OutputResult(object instance)
		{
			if (instance == null)
			{
				return;
			}
			if (CustomAttributeExtensions.GetCustomAttribute<DebugInfoAttribute>(instance.GetType()) == null)
			{
				Output(instance.ToString());
				return;
			}
			(string, string)[] array = (instance).GetDebugInfos((0), (5), (string)(null));
			if (array.Length != 0)
			{
				Output(ZString.Format((string)("---------- {0} start ----------"), (instance)));
				(string, string)[] array2 = array;
				for (int i = 0; i < array2.Length; i += 1)
				{
					var (msg, color) = array2[i];
					Output(msg, color);
				}
				Output(ZString.Format((string)("---------- {0} end ----------"), (instance)));
			}
		}

		public void RegisterCommand(Command command)
		{
			((CommandSystem)(commandSystem)).RegisterCommand((Command)(command));
		}
	}
}
