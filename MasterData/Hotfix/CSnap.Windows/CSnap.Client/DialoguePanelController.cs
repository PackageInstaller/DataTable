using CSnap.Core;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class DialoguePanelController : APanelController
{
	private MonoDialoguePanelController monoData;

	private ModelDialogue _modelDialogue;

	private DialogueInfoData _dialogueData;

	private string currentDialogScreenID;

	private uint _dialogueTimer;

	protected override void OnOpen()
	{
		if (_modelDialogue == null)
		{
			_modelDialogue = ModelFacade4All.GetModel<ModelDialogue>();
		}
		Signals.Get<DialogueRefreshUI>().AddListener(OnReset);
		currentDialogScreenID = "";
	}

	protected override void OnReset()
	{
		UpdateDialogueData();
		RefreshDialoguePanel();
	}

	protected override void OnClose()
	{
		Signals.Get<DialogueRefreshUI>().RemoveListener(OnReset);
		DestroyDialogueTimer();
		currentDialogScreenID = "";
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void UpdateDialogueData()
	{
		_dialogueData = _modelDialogue.GetCurDialogueData();
		if (_dialogueData == null)
		{
			Signals.Get<DialogueCloseUI>().Dispatch();
			return;
		}
		while (_dialogueData != null && _dialogueData.isEmpty())
		{
			_modelDialogue.OnDialogueRemove();
			_dialogueData = _modelDialogue.GetCurDialogueData();
		}
	}

	private void RefreshDialoguePanel()
	{
		CreateDialogue(_dialogueData.m_dialogCfg.Type switch
		{
			1 => "DialoguePartScreenPanelController", 
			2 => "DialoguePartScreenPanelController", 
			3 => "DialogueWholeScreenPanelController", 
			4 => "DialoguePartScreenPanelController", 
			_ => "DialoguePartScreenPanelController", 
		});
		CreateDialogueTimer();
	}

	private void CreateDialogue(string screenID)
	{
		if (currentDialogScreenID == screenID)
		{
			Signals.Get<DialogueRefreshPanelUI>().Dispatch();
			return;
		}
		if (currentDialogScreenID != null)
		{
			MonoSingleton<UIViewManager>.Instance.SafeCloseScreen(currentDialogScreenID);
		}
		currentDialogScreenID = screenID;
		MonoSingleton<UIViewManager>.Instance.OpenScreen(screenID, "DialoguePanelController");
	}

	private void CreateDialogueTimer()
	{
		DestroyDialogueTimer();
		if (!_dialogueData.isEmpty() && !(_dialogueData.m_dialogCfg.Time <= 0f))
		{
			_dialogueTimer = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				_modelDialogue.MoveToNextDialogueData();
			}, _dialogueData.m_dialogCfg.Time);
		}
	}

	private void DestroyDialogueTimer()
	{
		if (_dialogueTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_dialogueTimer);
			_dialogueTimer = 0u;
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoDialoguePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
