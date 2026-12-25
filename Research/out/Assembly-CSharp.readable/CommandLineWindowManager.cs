using UnityEngine;

public class CommandLineWindowManager : MonoBehaviour
{
	public GameObject window;

	public CommandLineCore commandLineCore;

	public GameObject buttonOpenWindow;

	private void Update()
	{
		if (commandLineCore.openWindowHotkey != "" && commandLineCore.openWindowHotkey != null && !window.activeSelf && Input.GetKeyDown(commandLineCore.openWindowHotkey))
		{
			OpenCLIUWindow();
		}
		if (commandLineCore.closeWindowHotkey != "" && commandLineCore.closeWindowHotkey != null && window.activeSelf && Input.GetKeyDown(commandLineCore.closeWindowHotkey))
		{
			CloseCLIUWindow();
		}
		if (commandLineCore.resetWindowHotkey != "" && commandLineCore.resetWindowHotkey != null && Input.GetKeyDown(commandLineCore.resetWindowHotkey))
		{
			commandLineCore.RunCommand(new string[1] { "reset" });
		}
	}

	public void OpenCLIUWindow()
	{
		window.SetActive(value: true);
		buttonOpenWindow.SetActive(value: false);
	}

	public void CloseCLIUWindow()
	{
		window.SetActive(value: false);
		if (!commandLineCore.hideOpenWindowButton)
		{
			buttonOpenWindow.SetActive(value: true);
		}
	}
}
