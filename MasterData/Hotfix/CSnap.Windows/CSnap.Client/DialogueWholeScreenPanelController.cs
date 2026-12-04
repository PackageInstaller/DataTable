using System.Collections.Generic;
using System.Linq;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class DialogueWholeScreenPanelController : APanelController
{
	private MonoDialogueWholeScreenPanelController monoData;

	private ModelDialogue _modelDialogue;

	private List<dialogueConfig> _currentShowList;

	private int _currentIndex;

	private string totalText;

	protected override void OnOpen()
	{
		if (_modelDialogue == null)
		{
			_modelDialogue = ModelFacade4All.GetModel<ModelDialogue>();
		}
		Signals.Get<DialogueRefreshPanelUI>().AddListener(RefreshUI);
		RefreshUI();
	}

	protected override void OnClose()
	{
		Signals.Get<DialogueRefreshPanelUI>().RemoveListener(RefreshUI);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		monoData.txtMain.SetStopTyping();
	}

	private void RefreshUI()
	{
		DialogueInfoData curDialogueData = _modelDialogue.GetCurDialogueData();
		if (curDialogueData == null || curDialogueData.isEmpty())
		{
			return;
		}
		_currentShowList = (from cfg in PbConfigManager.GetTables().TbdialogueConfig.DataList
			where cfg.Id == curDialogueData.m_groupId
			orderby cfg.Group
			select cfg).ToList();
		if (_currentShowList.Count == 0)
		{
			return;
		}
		totalText = "";
		foreach (dialogueConfig currentShow in _currentShowList)
		{
			if (currentShow.Content >= 0)
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)currentShow.Content.Value, out var value);
				totalText += value;
			}
		}
		_currentIndex = 0;
		monoData.txtMain.SetText(totalText);
		monoData.txtMain.SetStopStrings("\n");
		monoData.txtMain.SetStopAction(Audio);
		monoData.txtMain.StartTyping();
	}

	private void OnBtnNextClick()
	{
		if (_currentIndex == _currentShowList.Count)
		{
			_currentIndex++;
		}
		else if (_currentIndex > _currentShowList.Count)
		{
			Signals.Get<FlowGuideTriggerSignal>().Dispatch();
			return;
		}
		monoData.txtMain.QuickTyping();
	}

	private void OnBtnSkipClick()
	{
		DialogueInfoData curDialogueData = _modelDialogue.GetCurDialogueData();
		if (curDialogueData == null)
		{
			Signals.Get<DialogueCloseUI>().Dispatch();
		}
		else
		{
			_modelDialogue.SkipDialogueGroup(curDialogueData.m_groupId, curDialogueData.m_stepId);
		}
	}

	private void Audio(int index)
	{
		if (_currentShowList.Count > index)
		{
			_currentIndex = index + 1;
			AudioManager.Instance.PostVFXEvent("stop_prologue");
			AudioManager.Instance.PostVFXEvent(_currentShowList.get_Item(index).Voice);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoDialogueWholeScreenPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnNext.onClick.AddListener(OnBtnNextClick);
		monoData.btnSkip.onClick.AddListener(OnBtnSkipClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnNext.onClick.RemoveListener(OnBtnNextClick);
		monoData.btnSkip.onClick.RemoveListener(OnBtnSkipClick);
	}
}
