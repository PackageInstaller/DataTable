using System.Collections.Generic;
using System.Linq;
using CSnap.UIFramework;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class DramaTextPanelController : APanelController
{
	private MonoDramaTextPanelController monoData;

	private List<dialogueConfig> _currentShowList;

	private int _currentIndex;

	private string totalText;

	protected override void OnOpen()
	{
		GuideTipPanelParameterData guideTipPanelParameterData = (GuideTipPanelParameterData)Data;
		InforFull(guideTipPanelParameterData.data);
		Signals.Get<DialogueInforFull>().AddListener(InforFull);
	}

	protected override void OnClose()
	{
		Signals.Get<DialogueInforFull>().RemoveListener(InforFull);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		monoData.txtMain.SetStopTyping();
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

	private void InforFull(dialogueConfig data)
	{
		if (data == null)
		{
			return;
		}
		_currentShowList = (from cfg in PbConfigManager.GetTables().TbdialogueConfig.DataList
			where cfg.Id == data.Id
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

	private void InforFull(dialogueConfig data, Transform _transform)
	{
		if (transform != null)
		{
			transform.SetParent(_transform);
			transform.localPosition = data.DialoguePos;
		}
		InforFull(data);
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
			monoData = GetComponent<MonoDramaTextPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnNext.onClick.AddListener(OnBtnNextClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnNext.onClick.RemoveListener(OnBtnNextClick);
	}
}
