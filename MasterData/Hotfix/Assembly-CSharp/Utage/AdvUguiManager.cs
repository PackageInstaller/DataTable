using CommonFrameWork;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Utage;

[AddComponentMenu("Utage/ADV/AdvUguiManager")]
public class AdvUguiManager : AdvUiManager
{
	[SerializeField]
	protected AdvUguiSelectionManager selection;

	[SerializeField]
	protected AdvUguiBackLogCtrl backLog;

	[SerializeField]
	protected AdvUguiAllSkipManager allSkip;

	[SerializeField]
	protected bool disableMouseWheelBackLog;

	public AdvUguiMessageWindowManager MessageWindow => Engine.MessageWindowManager.UiMessageWindowManager as AdvUguiMessageWindowManager;

	public bool DisableMouseWheelBackLog
	{
		get
		{
			return disableMouseWheelBackLog;
		}
		set
		{
			disableMouseWheelBackLog = value;
		}
	}

	private void Start()
	{
		if (NCLIFGJMABN.HMPIAHGAOHN())
		{
			PS5Logic();
			DisableAVGEventSystem();
		}
		if (NCLIFGJMABN.OEJDGJCOJKK())
		{
			DisableAVGEventSystem();
		}
	}

	private void PS5Logic()
	{
		if (!NCLIFGJMABN.HMPIAHGAOHN())
		{
			return;
		}
		StandaloneInputModule[] array = Object.FindObjectsOfType<StandaloneInputModule>();
		if (array == null)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].enabled)
			{
				array[i].KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	private void DisableAVGEventSystem()
	{
		EventSystem eventSystem = Singleton<KOOODOBOGBA>.Instance?.BAEBDOKBFOI;
		if (eventSystem == null)
		{
			return;
		}
		StandaloneInputModule[] array = Object.FindObjectsOfType<StandaloneInputModule>();
		if (array == null)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if ((bool)array[i] && array[i].enabled && array[i].gameObject != eventSystem.gameObject)
			{
				array[i].KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	public override void Open()
	{
		gameObject.SetActive(value: true);
		ChangeStatus(UiStatus.Default);
	}

	public override void Close()
	{
		gameObject.SetActive(value: false);
		MessageWindow.Close();
		if (selection != null)
		{
			selection.Close();
		}
		if (backLog != null)
		{
			backLog.Close();
		}
	}

	protected override void ChangeStatus(UiStatus newStatus)
	{
		switch (newStatus)
		{
		case UiStatus.Backlog:
			if (backLog == null)
			{
				return;
			}
			MessageWindow.Close();
			if (selection != null)
			{
				selection.Close();
			}
			if (allSkip != null)
			{
				allSkip.Close();
			}
			if (backLog != null)
			{
				backLog.Open();
			}
			Engine.Config.IsSkip = false;
			break;
		case UiStatus.AllSkip:
			if (allSkip == null)
			{
				return;
			}
			MessageWindow.Pause();
			if (selection != null)
			{
				selection.Close();
			}
			if (backLog != null)
			{
				backLog.Close();
			}
			if (allSkip != null)
			{
				allSkip.Open();
			}
			Engine.Config.IsSkip = false;
			break;
		case UiStatus.HideMessageWindow:
			if (selection != null)
			{
				selection.Close();
			}
			if (backLog != null)
			{
				backLog.Close();
			}
			Engine.Config.IsSkip = false;
			if (!Engine.Config.IsSkip && Engine.Page.IsSendChar)
			{
				Engine.Page.InputSendMessage();
			}
			Engine.MessageWindowManager.CurrentWindow.FadeOut(() =>
			{
				MessageWindow.Close();
				if (status == UiStatus.Default)
				{
					MessageWindow.Open();
					if (selection != null)
					{
						selection.Open();
					}
					if (backLog != null)
					{
						backLog.Close();
					}
					AdvEngineController.IMEHFOJFKKB.BOMPOBOAJCD();
				}
				else if (status == UiStatus.HideMessageWindow)
				{
					if (AdvEngineController.IMEHFOJFKKB.isAutoPlay)
					{
						AdvEngineController.IMEHFOJFKKB.OnTapAuto();
					}
					else
					{
						AdvEngineController.IMEHFOJFKKB.BOMPOBOAJCD();
					}
				}
			});
			break;
		case UiStatus.Default:
			if (selection != null)
			{
				selection.Open();
			}
			if (backLog != null)
			{
				backLog.Close();
			}
			if (allSkip != null)
			{
				allSkip.Close();
			}
			MessageWindow.Open();
			AdvEngineController.IMEHFOJFKKB.BOMPOBOAJCD();
			break;
		}
		status = newStatus;
	}

	protected virtual void OnTapCloseWindow()
	{
		Status = UiStatus.HideMessageWindow;
	}

	protected virtual void Update()
	{
		bool flag = (Engine.Config.IsMouseWheelSendMessage && InputUtil.IsInputScrollWheelDown()) || InputUtil.IsInputKeyboadReturnDown() || InputUtil.IsInputKeyboardSpaceDown();
		switch (Status)
		{
		case UiStatus.HideMessageWindow:
			if (InputUtil.IsMouseRightButtonDown() || (NCLIFGJMABN.HMPIAHGAOHN() && Singleton<NNIJOGMCHKA>.Instance.IPAOLJKABNI))
			{
				Status = UiStatus.Default;
			}
			else if (!disableMouseWheelBackLog && InputUtil.IsInputScrollWheelUp())
			{
				Status = UiStatus.Backlog;
			}
			break;
		case UiStatus.Default:
			if (IsShowingMessageWindow)
			{
				Engine.Page.UpdateText();
			}
			if (IsShowingMessageWindow || Engine.SelectionManager.IsWaitInput)
			{
				if (InputUtil.IsMouseRightButtonDown())
				{
					Status = UiStatus.HideMessageWindow;
				}
				else if (!disableMouseWheelBackLog && InputUtil.IsInputScrollWheelUp())
				{
					Status = UiStatus.Backlog;
				}
				else if (flag)
				{
					Engine.Page.InputSendMessage();
					base.IsInputTrig = true;
				}
			}
			else if (flag)
			{
				base.IsInputTrig = false;
			}
			break;
		case UiStatus.Backlog:
		case UiStatus.AllSkip:
			break;
		}
	}

	public virtual void OnPointerDown(BaseEventData data)
	{
		if (data == null || !(data is PointerEventData) || (data as PointerEventData).button == PointerEventData.InputButton.Left)
		{
			OnInput(data);
		}
	}

	public virtual void OnInput(BaseEventData data = null)
	{
		switch (Status)
		{
		case UiStatus.HideMessageWindow:
			Status = UiStatus.Default;
			if (!Engine.Config.IsSkip && Engine.Page.IsSendChar)
			{
				Engine.Page.InputSendMessage();
			}
			break;
		case UiStatus.Default:
			Status = UiStatus.Default;
			if (Engine.Config.IsSkip)
			{
				Engine.Config.ToggleSkip();
				break;
			}
			if (IsShowingMessageWindow && !Engine.Config.IsSkip)
			{
				Engine.Page.InputSendMessage();
			}
			if (data != null && data is PointerEventData)
			{
				base.OnPointerDown(data as PointerEventData);
			}
			break;
		case UiStatus.Backlog:
		case UiStatus.AllSkip:
			break;
		}
	}
}
