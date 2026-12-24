namespace RedSaw.CommandLineInterface.UnityImpl
{
	public class GameConsole : MonoBehaviour
	{
		[Header("Initialize Parameters")]
		[SerializeField]
		private GameConsoleRenderer consoleRenderer;

		[SerializeField]
		private GameConsoleHeader headerBar;

		[SerializeField]
		[Tooltip("the capacity of input history, at least 1")]
		private int inputHistoryCapacity = 20;

		[SerializeField]
		[Tooltip("the capacity of command query cache, at least 1")]
		private int commandQueryCacheCapacity = 20;

		[SerializeField]
		[Tooltip("alternative command options count, at least 1")]
		private int alternativeCommandCount = 8;

		[SerializeField]
		[Tooltip("should output with time information of [HH:mm:ss]")]
		private bool shouldOutputWithTime = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[SerializeField]
		[Tooltip("should record failed command input")]
		private bool shouldRecordFailedCommand = (byte)(1) != 0;

		[SerializeField]
		[Tooltip("should receive unity message")]
		private bool shouldReceiveUnityMessage = (byte)(1) != 0;

		[SerializeField]
		[Tooltip("[debug] output virtual machine exception call stack")]
		private bool shouldOutputVMExceptionStack;

		[SerializeField]
		[Tooltip("initialize on awake")]
		private bool initializeOnAwake = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private ConsoleController<LogType> console;

		private void Awake()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameConsole)(this)).Init();
					return;
				}
				if (initializeOnAwake)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void Init()
		{
			int num = 5;
			GameConsoleHeader gameConsoleHeader = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					GameConsoleHeader gameConsoleHeader2 = headerBar;
					if ((object)gameConsoleHeader2 == null)
					{
						gameConsoleHeader = gameConsoleHeader2;
						num = 0;
					}
					else
					{
						gameConsoleHeader = gameConsoleHeader2;
						num = 3;
					}
					break;
				}
				case 6:
					UnityEngine.Application.logMessageReceived += (UnityEngine.Application.LogCallback)(new UnityEngine.Application.LogCallback(UnityConsoleLog));
					goto IL_00f6;
				default:
					num = ((!(UnityEngine.Object)(consoleRenderer) == (UnityEngine.Object)(null)) ? 4 : 1);
					break;
				case 4:
					((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					console = new ConsoleController<LogType>(consoleRenderer, new UserInput(), -1, inputHistoryCapacity, commandQueryCacheCapacity, alternativeCommandCount, shouldRecordFailedCommand, shouldOutputWithTime, shouldOutputVMExceptionStack);
					if (shouldReceiveUnityMessage)
					{
						num = 6;
						break;
					}
					goto IL_00f6;
				case 1:
					UnityEngine.Debug.LogError(("ConsoleRenderer is missing!!"));
					((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 0:
					return;
				case 3:
					{
						((GameConsoleHeader)(gameConsoleHeader)).Init((RectTransform)((RectTransform)((UnityEngine.Component)(this)).transform));
						return;
					}
					IL_00f6:
					num = 2;
					break;
				}
			}
		}

		private void Update()
		{
			((ConsoleController<LogType>)(console)).Update();
		}

		private void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (shouldReceiveUnityMessage)
					{
						break;
					}
					return;
				case 1:
					UnityEngine.Application.logMessageReceived -= (UnityEngine.Application.LogCallback)(new UnityEngine.Application.LogCallback(UnityConsoleLog));
					return;
				}
				num = 1;
			}
		}

		private void UnityConsoleLog(string msg, string stack, LogType type)
		{
			((ConsoleController<LogType>)(console)).Output((string)(msg), (string)(((GameConsole)(this)).GetHexColor((LogType)((int)type))));
		}

		private string GetHexColor(LogType type)
		{
			int num;
			switch (type)
			{
			case LogType.Error:
			case LogType.Assert:
			case LogType.Exception:
				num = 0;
				goto IL_0008;
			default:
				return "#fffde3";
			case LogType.Warning:
				{
					num = 1;
					goto IL_0008;
				}
				IL_0008:
				return num switch
				{
					1 => "yellow", 
					_ => "#b13c45", 
				};
			}
		}

		public void RegisterCommand(Command command)
		{
			((ConsoleController<LogType>)(console)).RegisterCommand((Command)(command));
		}

		public void Submit(string inputContent)
		{
			((ConsoleController<LogType>)(console)).OnSubmit((string)(inputContent));
		}

		public void ClearOutput()
		{
			((ConsoleController<LogType>)(console)).ClearOutputPanel();
		}
	}
}
