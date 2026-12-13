using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime.Resource;
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class CommandLineCore : MonoBehaviour
{
	[Header("Basic Settings")]
	[Tooltip("Leave empty if you don't want a hotkey.")]
	public string openWindowHotkey = "]";

	[Tooltip("Leave empty if you don't want a hotkey.")]
	public string closeWindowHotkey = "escape";

	[Tooltip("The transparency of the CLIU window.")]
	[Range(0f, 1f)]
	public float defaultOpacity = 1f;

	[Tooltip("If enabled, the CLIU Window will automatically close when the game starts.")]
	public bool startHidden = true;

	[Tooltip("If enabled, the CLIU Window will NOT appear while the game is not running.")]
	public bool hideIfNotRunning;

	[Tooltip("If enabled, the 'Open CLIU' button will never appear on the screen.")]
	public bool hideOpenWindowButton;

	[Tooltip("If enabled, you'll be able to drag the CLIU Window around by holding the white bar.")]
	public bool draggableWindow = true;

	[Header("Advanced Settings")]
	[Tooltip("Reset the CLIU window to its initial position. Leave empty if you don't want a hotkey.")]
	public string resetWindowHotkey = "";

	[Tooltip("If disabled, loading other scenes will NOT destroy the CLIU gameObject.")]
	public bool destroyOnSceneLoad;

	[Tooltip("If enabled, the GUI will NEVER appear on your game at all. This setting overrides the 'Open Window Hotkey', 'Start Hidden' and 'Hide Open Window Button' settings.\n\nTo keep using CLIU with the window hidden use RunCommand() via script.")]
	public bool noGUI;

	[Tooltip("If enabled, the GUI will NEVER appear on your game builds, but will still appear while you are using Unity. This setting overrides the 'Open Window Hotkey', 'Start Hidden' and 'Hide Open Window Button' settings.\n\nTo keep using CLIU with the window hidden use RunCommand() via script.")]
	public bool noGUIOutsideUnity;

	[Tooltip("If disabled, the placeholder text for the input will NOT change while a module is on focus.")]
	public bool showFocusedModule = true;

	[Tooltip("When CLIU initializes, the module speficied will be automatically focused. Leave empty if you don't want the automatic focus to happen.")]
	public string focusByDefault = "";

	[Tooltip("If enabled, CLIU will NEVER be able to remove the focus from a module.")]
	public bool preventUnfocus;

	[HideInInspector]
	public Vector3 initPos;

	private GameObject modulesParent;

	private GameObject window;

	private CommandLineInputField inputField;

	private CommandLineModule[] commandLineModules;

	private List<CommandLineModuleSettings> moduleSettings;

	private List<string> moduleNames = new List<string>();

	private GameObject buttonOpenWindow;

	private CommandLineWindowManager windowManager;

	private Text placeholderText;

	private string initialPlaceholderText;

	private string focusedModule = "";

	private CanvasGroup canvasGroup;

	public static Action<string, string> PrintAction;

	private void Start()
	{
		if (Application.isPlaying)
		{
			InitiateCore();
			InitiateModules();
			SettingBasedProcedures();
		}
	}

	public void RunCommand(string[] _1)
	{
		try
		{
			if (focusedModule == "")
			{
				string text = _1[0].ToLower();
				switch (text)
				{
				case "help":
				case "h":
				case "-h":
					ShowHelp(_1);
					break;
				case "modules":
				case "m":
					ShowModulesLoaded();
					break;
				case "hide":
				case "close":
					windowManager.CloseCLIUWindow();
					break;
				case "exit":
					Application.Quit();
					break;
				case "clear":
					inputField.Clear();
					break;
				case "reset":
					ResetWindow();
					break;
				case "focus":
					if (_1.Length > 1)
					{
						SetFocus(_1[1].ToLower());
					}
					break;
				case "alpha":
					window.GetComponent<CanvasGroup>().alpha = float.Parse(_1[1]);
					break;
				default:
					if (_1.Length > 1 && moduleNames.Contains(text))
					{
						SendCommandTo(text, "Execute", _1);
					}
					else
					{
						SendCommandToAllModules("Execute", _1);
					}
					break;
				}
			}
			else if (_1[0].ToLower() == "focus")
			{
				if (_1.Length > 1)
				{
					SetFocus(_1[1].ToLower());
				}
				else if (!preventUnfocus)
				{
					RemoveFocus();
				}
			}
			else
			{
				string[] array = new string[_1.Length + 1];
				array[0] = "";
				for (int i = 1; i < array.Length; i++)
				{
					array[i] = _1[i - 1];
				}
				SendCommandTo(focusedModule, "Execute", array);
			}
		}
		catch (Exception ex)
		{
			PrintError("Error on CLIU Core: " + ex.ToString());
		}
	}

	public void ShowHelp(string[] _1)
	{
		if (_1.Length > 1)
		{
			SendCommandTo(_1[1].ToLower(), "help", _1);
			return;
		}
		Print("help: show this message\nmodules: List the code of all the modules running\nhelp moduleCode: show the help message of the module specified\nhide: Hide the CLIU window\nexit: Exit the entire application/game\nclear: Clear all the text on the output\nreset: Returns the CLIU window to its initial position\nfocus moduleCode: specify a module so only its commands can be executed (even Core commands won’t run). Enter focus again to return to the normal CLIU behaviour.\nalpha value: sets the transparency of the window");
		Print("Be sure to check the documentation PDF if you need more help.");
	}

	public static void Print(string _1)
	{
		GameObject gameObject = GameObject.Find("CLIU-InputField");
		if (gameObject != null)
		{
			CommandLineInputField component = gameObject.GetComponent<CommandLineInputField>();
			if (component != null)
			{
				component.PrintOutputOnView(_1);
			}
		}
		if (PrintAction != null)
		{
			PrintAction(_1, string.Empty);
		}
	}

	public static void Print(string _1, string _1)
	{
		GameObject gameObject = GameObject.Find("CLIU-InputField");
		if (gameObject != null)
		{
			CommandLineInputField component = gameObject.GetComponent<CommandLineInputField>();
			if (component != null)
			{
				component.PrintColoredOutputOnView(_1, _1);
			}
		}
		if (PrintAction != null)
		{
			PrintAction(_1, _1);
		}
	}

	public static void PrintError(string _1)
	{
		Print(_1, "#ff0000ff");
	}

	public static void PrintWarning(string _1)
	{
		Print(_1, "#ffff00ff");
	}

	public static void PrintSuccess(string _1)
	{
		Print(_1, "#008000ff");
	}

	public static string StringWithSpaces(string[] _1, int _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = _1; i < _1.Length; i++)
		{
			stringBuilder.Append(_1[i]);
			if (i + 1 < _1.Length)
			{
				stringBuilder.Append(" ");
			}
		}
		return stringBuilder.ToString();
	}

	public static string StringWithPipes(string _1)
	{
		return _1.Replace('|', ' ');
	}

	public void ResetSettings()
	{
		openWindowHotkey = "]";
		closeWindowHotkey = "escape";
		startHidden = true;
		defaultOpacity = 1f;
		hideIfNotRunning = false;
		hideOpenWindowButton = false;
		draggableWindow = true;
		resetWindowHotkey = "";
		destroyOnSceneLoad = false;
		noGUI = false;
		noGUIOutsideUnity = false;
		showFocusedModule = true;
		focusByDefault = "";
		preventUnfocus = false;
	}

	private void ShowModulesLoaded()
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < moduleNames.Count; i++)
		{
			stringBuilder.Append(moduleNames.get_Item(i));
			if (i < moduleNames.Count - 1)
			{
				stringBuilder.Append(", ");
			}
			else
			{
				stringBuilder.Append(".");
			}
		}
		Print("Modules loaded: " + stringBuilder.ToString());
	}

	private void SendCommandToAllModules(string _1, string[] _1)
	{
		string[] array = new string[_1.Length + 1];
		array[0] = "";
		for (int i = 1; i < array.Length; i++)
		{
			array[i] = _1[i - 1];
		}
		for (int j = 0; j < commandLineModules.Length; j++)
		{
			commandLineModules[j].Execute(array);
		}
	}

	private void SendCommandTo(string _1, string _1, string[] _1)
	{
		for (int i = 0; i < commandLineModules.Length; i++)
		{
			if (moduleNames.get_Item(i) == _1)
			{
				commandLineModules[i].Execute(_1);
				i = commandLineModules.Length;
			}
		}
	}

	private void InitiateCore()
	{
		try
		{
			buttonOpenWindow = GameObject.Find("CLIU-OpenCLIUButton");
			window = GameObject.Find("CLIU-Window").gameObject;
			windowManager = UnityEngine.Object.FindObjectOfType<CommandLineWindowManager>();
			inputField = UnityEngine.Object.FindObjectOfType<CommandLineInputField>();
			placeholderText = GameObject.Find("CLIU-InputPlaceholderText").GetComponent<Text>();
			initialPlaceholderText = placeholderText.text;
			canvasGroup = GetComponent<CanvasGroup>();
		}
		catch (Exception ex)
		{
			Debug.LogError("CLIU could not Initiate!\n" + ex.ToString());
		}
	}

	private void InitiateModules()
	{
		try
		{
			UnityEngine.Object[] array = LoadAllModules();
			commandLineModules = new CommandLineModule[array.Length];
			moduleSettings = new List<CommandLineModuleSettings>();
			modulesParent = transform.Find("CLIU-Modules").gameObject;
			for (int i = 0; i < array.Length; i++)
			{
				GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(array[i], modulesParent.transform);
				commandLineModules[i] = gameObject.GetComponent<CommandLineModule>();
			}
			for (int j = 0; j < commandLineModules.Length; j++)
			{
				moduleSettings.Add(commandLineModules[j].GetComponent<CommandLineModuleSettings>());
				moduleNames.Add(moduleSettings.get_Item(j).moduleInternalCode.ToLower());
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("CLIU could not Initiate its modules properly!\n" + ex.ToString());
		}
	}

	private UnityEngine.Object[] LoadAllModules()
	{
		List<string> list = new List<string>
		{
			"Assets/GameProject/RuntimeAssets/Resources_ABS/CLIU Modules/CLIU-Camera.prefab", "Assets/GameProject/RuntimeAssets/Resources_ABS/CLIU Modules/CLIU-CookingGame.prefab", "Assets/GameProject/RuntimeAssets/Resources_ABS/CLIU Modules/CLIU-Net.prefab", "Assets/GameProject/RuntimeAssets/Resources_ABS/CLIU Modules/CLIU-Objects.prefab", "Assets/GameProject/RuntimeAssets/Resources_ABS/CLIU Modules/CLIU-Other.prefab", "Assets/GameProject/RuntimeAssets/Resources_ABS/CLIU Modules/CLIU-PlayerPrefs.prefab", "Assets/GameProject/RuntimeAssets/Resources_ABS/CLIU Modules/CLIU-ResourceManager.prefab", "Assets/GameProject/RuntimeAssets/Resources_ABS/CLIU Modules/CLIU-Scene.prefab", "Assets/GameProject/RuntimeAssets/Resources_ABS/CLIU Modules/CLIU-SDK.prefab", "Assets/GameProject/RuntimeAssets/Resources_ABS/CLIU Modules/CLIU-Setting.prefab",
			"Assets/GameProject/RuntimeAssets/Resources_ABS/CLIU Modules/CLIU-Time.prefab", "Assets/GameProject/RuntimeAssets/Resources_ABS/CLIU Modules/CLIU-Transform.prefab", "Assets/GameProject/RuntimeAssets/Resources_ABS/CLIU Modules/CLIU_MakeMoneyGame.prefab"
		};
		UnityEngine.Object[] array = new UnityEngine.Object[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			string text = list.get_Item(i);
			array[i] = ResourceManager.Instance.LoadAssetSync<GameObject>(text);
		}
		return array;
	}

	private void SettingBasedProcedures()
	{
		focusedModule = focusByDefault;
		if (focusedModule != "")
		{
			SetFocus(focusedModule);
		}
		if (noGUI || (!Application.isEditor && noGUIOutsideUnity))
		{
			GetComponent<Canvas>().enabled = false;
			openWindowHotkey = "";
			startHidden = true;
			hideOpenWindowButton = true;
		}
		if (destroyOnSceneLoad)
		{
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
		canvasGroup.alpha = defaultOpacity;
		if (startHidden)
		{
			window.SetActive(value: false);
			if (hideOpenWindowButton)
			{
				buttonOpenWindow.SetActive(value: false);
			}
		}
		else
		{
			buttonOpenWindow.SetActive(value: false);
		}
	}

	private void ResetWindow()
	{
		window.transform.position = initPos;
	}

	private void SetFocus(string _1)
	{
		if (moduleNames.Contains(_1))
		{
			focusedModule = _1.ToLower();
			if (showFocusedModule)
			{
				placeholderText.text = "Focused Module: " + _1.ToLower();
			}
		}
		else
		{
			PrintError("Could not focus because the module was not found!");
		}
	}

	private void RemoveFocus()
	{
		focusedModule = "";
		placeholderText.text = initialPlaceholderText;
	}
}
