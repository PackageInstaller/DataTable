using System;
using System.Collections.Generic;
using Azur.Core.Generic;
using Azur.Gameplay.UI;
using Cysharp.Text;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class InfoInputDebugPanel : MonoBehaviour, IPanelProvider
{
	private delegate void AssetInfoAction(ref Utf16ValueStringBuilder sb);

	public LButton pre_btn;

	public Transform btnRoot;

	public LTextMeshProUGUI logText;

	public LTextMeshProUGUI mouseText;

	public LTextMeshProUGUI richText;

	public LTextMeshProUGUI actionText;

	public LTextMeshProUGUI reasonText;

	public LToggle toggleLog;

	public LText toggleLabel;

	public Transform LogPanel;

	public Transform MouseTracePanel;

	public Transform inputActionPanel;

	public Transform forbidReasonPanel;

	public LInputField longTouchDeadZoneinputField;

	private int csvCount;

	private LButton requireSizeToCsv;

	private Utf16ValueStringBuilder content;

	private Utf16ValueStringBuilder inputActionContent;

	private Utf16ValueStringBuilder forbidReasonContent;

	private EditableTextString editableTextString;

	private EditableTextString editableInputActionString;

	private EditableTextString editableforbidReasonString;

	private Dictionary<string, AssetInfoAction> assetDic = new Dictionary<string, AssetInfoAction>();

	public void SetTitle(string title)
	{
	}

	public void SetText(string msg)
	{
	}

	private void OnEnable()
	{
		toggleLog.onValueChanged.AddListener((bool isOn) =>
		{
			InputManager.InputDebugEnabled = isOn;
		});
		if (!(longTouchDeadZoneinputField == null))
		{
			longTouchDeadZoneinputField.SetTextWithoutNotify(ScreenTouch.DeadZoneLongTouch.ToString("0.##"));
			longTouchDeadZoneinputField.onEndEdit.AddListener(OnLongTouchDeadZoneEndEdit);
		}
	}

	private void OnDisable()
	{
		toggleLog.onValueChanged.RemoveAllListeners();
		if (longTouchDeadZoneinputField != null)
		{
			longTouchDeadZoneinputField.onEndEdit.RemoveListener(OnLongTouchDeadZoneEndEdit);
		}
	}

	private void OnLongTouchDeadZoneEndEdit(string valueStr)
	{
		if (longTouchDeadZoneinputField == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(valueStr) || !float.TryParse(valueStr, out var result))
		{
			longTouchDeadZoneinputField.SetTextWithoutNotify(ScreenTouch.DeadZoneLongTouch.ToString("0.##"));
			return;
		}
		if (result < 0f)
		{
			result = 0f;
		}
		ScreenTouch.DeadZoneLongTouch = result;
		longTouchDeadZoneinputField.SetTextWithoutNotify(result.ToString("0.##"));
	}

	private void Awake()
	{
		InitButton();
		InitInputInfoDict();
		content = ZString.CreateStringBuilder();
		inputActionContent = ZString.CreateStringBuilder();
		forbidReasonContent = ZString.CreateStringBuilder();
		editableTextString = default;
		editableInputActionString = default;
		editableforbidReasonString = default;
	}

	private void Update()
	{
	}

	private void InitButton()
	{
		List<(string, UnityAction, Action<LButton>)> list = new List<(string, UnityAction, Action<LButton>)>
		{
			("查看输入日志", OnShowInputLogPanel, null),
			("有效的Action", OnShowOrHideActionPanel, null),
			("禁用的Reason", OnShowOrHideForbidReasonPanel, null),
			("鼠标显影堆栈", OnShowMouseLogPanel, null)
		};
		toggleLabel.text = "开启日志";
		foreach (var item in list)
		{
			LButton lButton = UnityEngine.Object.Instantiate(pre_btn, btnRoot);
			lButton.GetComponentInChildren<Text>().text = item.Item1;
			lButton.onClick.RemoveAllListeners();
			lButton.onClick.AddListener(item.Item2);
			item.Item3?.Invoke(lButton);
		}
		toggleLog.isOn = InputManager.InputDebugEnabled;
		toggleLog.onValueChanged.AddListener((bool isOn) =>
		{
			InputManager.InputDebugEnabled = isOn;
		});
		pre_btn.gameObject.SetActive(value: false);
	}

	private void InitInputInfoDict()
	{
		assetDic.Add("Forbid禁用Reason数:", ForbidReasonCount);
		assetDic.Add("UIMask开启状态：", UIMaskShow);
		assetDic.Add("当前点击的：", ClickObjShow);
	}

	public void UpdateInputInfoItem()
	{
		logText.text = InputManager.GetAllLogLines();
		mouseText.text = InputManager.GetLastMouseCallFalseStackTrack();
		foreach (KeyValuePair<string, AssetInfoAction> item in assetDic)
		{
			content.Append(item.Key);
			content.Append(":");
			item.Value(ref content);
			content.Append("\n");
		}
		richText.text = content.ToString();
		content.Clear();
		foreach (InputAction action in SingletonMono<InputManager>.Instance.GetPlayerInput().actions)
		{
			if (action.enabled)
			{
				inputActionContent.Append(action.name);
				inputActionContent.Append("\n");
			}
		}
		actionText.text = inputActionContent.ToString();
		inputActionContent.Clear();
		foreach (InputManager.EForbidInputReason item2 in InputManager.GetForbidReason())
		{
			forbidReasonContent.Append(item2.ToString());
			forbidReasonContent.Append("\n");
		}
		reasonText.text = forbidReasonContent.ToString();
		forbidReasonContent.Clear();
	}

	private void OnShowInputLogPanel()
	{
		MouseTracePanel.gameObject.SetActive(value: false);
		LogPanel.gameObject.SetActive(!LogPanel.gameObject.activeSelf);
	}

	private void OnShowOrHideActionPanel()
	{
		inputActionPanel.gameObject.SetActive(!inputActionPanel.gameObject.activeSelf);
	}

	private void OnShowOrHideForbidReasonPanel()
	{
		forbidReasonPanel.gameObject.SetActive(!forbidReasonPanel.gameObject.activeSelf);
	}

	private void OnShowMouseLogPanel()
	{
		LogPanel.gameObject.SetActive(value: false);
		MouseTracePanel.gameObject.SetActive(!MouseTracePanel.gameObject.activeSelf);
	}

	private void ForbidReasonCount(ref Utf16ValueStringBuilder sb)
	{
		int count = InputManager.GetForbidReason().Count;
		sb.Append(count);
	}

	private void UIMaskShow(ref Utf16ValueStringBuilder sb)
	{
		string value = (UIManager.recorder.mask.transform.gameObject.activeSelf ? "开启" : "关闭");
		sb.Append(value);
	}

	private void ClickObjShow(ref Utf16ValueStringBuilder sb)
	{
		string clickFullGameObjectPath = SingletonMono<InputManager>.Instance.GetClickFullGameObjectPath();
		sb.Append(clickFullGameObjectPath);
	}
}
