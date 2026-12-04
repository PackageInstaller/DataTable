using System;
using CSnap.Client;
using CSnap.Core;
using CustomGamePlay;
using TMPro;

public class PropertySetController : LobbyBasePanelController
{
	public TMP_InputField inputField;

	public UIButton btnSetTarget;

	public UIButton btnClosePanel;

	public TextMeshProUGUI logText;

	private string targetId = "";

	protected override void AddListeners()
	{
		btnSetTarget.onClick.AddListener(OnClickOpenDebugPanel);
		inputField.onValueChanged.AddListener(OnInputValueChanged);
	}

	protected override void RemoveListeners()
	{
		btnSetTarget.onClick.RemoveAllListeners();
		inputField.onValueChanged.RemoveAllListeners();
	}

	private void OnClickOpenDebugPanel()
	{
		targetId = targetId.Trim();
		if (!string.IsNullOrEmpty(targetId))
		{
			if (!uint.TryParse(targetId, out var result))
			{
				logText.text = $"{DateTime.Now}输入的ID无效，请输入一个有效的数字ID";
				return;
			}
			MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<PropertyDebugComponent>().debugEntityId = result;
		}
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("PropertyDebugController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("PropertyDebugController");
		}
		logText.text = $"{DateTime.Now}属性界面已打开";
	}

	private void OnInputValueChanged(string str)
	{
		targetId = str;
	}
}
