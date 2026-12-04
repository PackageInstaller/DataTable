using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using cfg.common;

namespace Model;

public class ModelDialogue : ModelBase
{
	public enum DialogueSkipType
	{
		SkipDisabled,
		SkipCurIndex,
		SkipGroup
	}

	public enum DialogueShowType
	{
		IconText = 1,
		TextOnly,
		FullScreenText,
		IconTextClickScreen
	}

	private List<DialogueInfoData> _dialogueDataList;

	protected override void Ctor()
	{
		_dialogueDataList = new List<DialogueInfoData>();
		Signals.Get<DialogueAddSignal>().AddListener(OnDialogueAdd);
		Signals.Get<DialogueCloseSignal>().AddListener(OnDialogueRemove);
		Signals.Get<DialogueOpenUI>().AddListener(ShowDialogueWindow);
		Signals.Get<DialogueCloseUI>().AddListener(CloseDialogueWindow);
		Signals.Get<FlowDialogShowListenSignal>().AddListener(OnDialogueAddImmediately);
		Signals.Get<FlowDialogCloseListenSignal>().AddListener(OnDialogueRemoveImmediately);
		Signals.Get<FlowGuideDramaTextFinishSignal>().AddListener(OnDialogueRemoveImmediately);
		Signals.Get<FlowForceCompleteCurrentSignal>().AddListener(OnDialogueRemoveImmediately);
	}

	protected override void Dtor()
	{
		Signals.Get<DialogueAddSignal>().RemoveListener(OnDialogueAdd);
		Signals.Get<DialogueCloseSignal>().RemoveListener(OnDialogueRemove);
		Signals.Get<DialogueOpenUI>().RemoveListener(ShowDialogueWindow);
		Signals.Get<DialogueCloseUI>().RemoveListener(CloseDialogueWindow);
		Signals.Get<FlowDialogShowListenSignal>().RemoveListener(OnDialogueAddImmediately);
		Signals.Get<FlowDialogCloseListenSignal>().RemoveListener(OnDialogueRemoveImmediately);
		Signals.Get<FlowGuideDramaTextFinishSignal>().RemoveListener(OnDialogueRemoveImmediately);
		Signals.Get<FlowForceCompleteCurrentSignal>().RemoveListener(OnDialogueRemoveImmediately);
		_dialogueDataList.Clear();
	}

	protected override void OnReset()
	{
		_dialogueDataList.Clear();
	}

	public int GetNextDialogueStep(int dialogueGroupId, int dialogueStepId = -1, DialogueSkipType skipType = DialogueSkipType.SkipDisabled)
	{
		List<dialogueConfig> list = (from cfg in PbConfigManager.GetTables().TbdialogueConfig.DataList
			where cfg.Id == dialogueGroupId
			orderby cfg.Group
			select cfg).ToList();
		if (list.Count == 0)
		{
			return -1;
		}
		int num = ((dialogueStepId == -1) ? (-1) : list.FindIndex((dialogueConfig cfg) => cfg.Group == dialogueStepId));
		if (num == -1)
		{
			if (skipType != DialogueSkipType.SkipDisabled)
			{
				return -1;
			}
			return list.get_Item(0).Group;
		}
		if (num == list.Count - 1)
		{
			return -1;
		}
		return skipType switch
		{
			DialogueSkipType.SkipDisabled => list.get_Item(num + 1).Group, 
			DialogueSkipType.SkipCurIndex => list.get_Item(num + 1).Group, 
			DialogueSkipType.SkipGroup => -1, 
			_ => -1, 
		};
	}

	public bool CanSkipStep(int dialogueGroupId, int dialogueStepId)
	{
		dialogueConfig dialogueConfig2 = PbConfigManager.GetTables().TbdialogueConfig.Get(dialogueGroupId, dialogueStepId);
		if (dialogueConfig2 == null)
		{
			return false;
		}
		if (!(dialogueConfig2.Time <= 0f))
		{
			return dialogueConfig2.Skip != 0;
		}
		return true;
	}

	public bool CanSkipGroup(int dialogueGroupId, int dialogueIndex)
	{
		dialogueConfig dialogueConfig2 = PbConfigManager.GetTables().TbdialogueConfig.Get(dialogueGroupId, dialogueIndex);
		if (dialogueConfig2 == null)
		{
			return false;
		}
		return dialogueConfig2.Skip == 2;
	}

	public bool CanClickScreen(int dialogueGroupId, int dialogueIndex)
	{
		dialogueConfig dialogueConfig2 = PbConfigManager.GetTables().TbdialogueConfig.Get(dialogueGroupId, dialogueIndex);
		if (dialogueConfig2 == null)
		{
			return false;
		}
		return dialogueConfig2.Type == 4;
	}

	public void ShowDialogueWindow()
	{
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("DialoguePanelController"))
		{
			Signals.Get<DialogueRefreshUI>().Dispatch();
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("DialoguePanelController");
		}
	}

	public void CloseDialogueWindow()
	{
		MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("DialoguePanelController");
	}

	public void OnDialogueAdd(int groupId, int stepId = -1)
	{
		OnDialogueAdd(groupId, stepId, false);
	}

	public void OnDialogueRemove()
	{
		if (_dialogueDataList.Count > 0)
		{
			_dialogueDataList.RemoveAt(0);
		}
		if (_dialogueDataList.Count == 0)
		{
			Signals.Get<DialogueCloseUI>().Dispatch();
		}
	}

	public void OnDialogueAddImmediately(int groupId, int stepId = -1)
	{
		OnDialogueAdd(groupId, stepId, immediately: true);
	}

	public void OnDialogueRemoveImmediately()
	{
		CloseDialogueWindow();
		_dialogueDataList.Clear();
	}

	public DialogueInfoData GetCurDialogueData()
	{
		if (_dialogueDataList.Count == 0)
		{
			return null;
		}
		return _dialogueDataList.get_Item(0);
	}

	public void MoveToNextDialogueData()
	{
		if (_dialogueDataList.Count != 0)
		{
			if (!_dialogueDataList.get_Item(0).MoveToNext())
			{
				OnDialogueRemove();
			}
			if (_dialogueDataList.Count != 0)
			{
				Signals.Get<DialogueRefreshUI>().Dispatch();
			}
		}
	}

	public void SkipDialogueGroup(int groupId, int stepId)
	{
		if (CanSkipGroup(groupId, stepId))
		{
			OnDialogueRemove();
			if (_dialogueDataList.Count != 0)
			{
				Signals.Get<DialogueRefreshUI>().Dispatch();
			}
		}
	}

	public void SkipDialogueStep(int groupId, int stepId)
	{
		if (CanSkipStep(groupId, stepId))
		{
			MoveToNextDialogueData();
		}
	}

	private void OnDialogueAdd(int groupId, int stepId = -1, bool immediately = false)
	{
		if (immediately)
		{
			_dialogueDataList.Clear();
		}
		DialogueInfoData dialogueInfoData = new DialogueInfoData(groupId, stepId);
		if (!dialogueInfoData.isEmpty())
		{
			_dialogueDataList.Add(dialogueInfoData);
			if ((_dialogueDataList.Count >= 1 && !MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("DialoguePanelController")) | immediately)
			{
				Signals.Get<DialogueOpenUI>().Dispatch();
			}
		}
	}
}
