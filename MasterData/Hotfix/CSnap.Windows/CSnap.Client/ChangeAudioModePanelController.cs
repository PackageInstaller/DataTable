using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class ChangeAudioModePanelController : APanelController
{
	private MonoChangeAudioModePanelController monoData;

	private bool _editingMic;

	protected override void OnOpen()
	{
		if (Data is ChangeAudioModePanelControllerData changeAudioModePanelControllerData)
		{
			_editingMic = changeAudioModePanelControllerData.EditMic;
			RefreshButton();
			RefreshPosition();
		}
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void ChangeModeAndClosePanel(ModelGME.AudioState newMode)
	{
		ModelGME model = ModelFacade4All.GetModel<ModelGME>();
		if (_editingMic)
		{
			model.SetMicStateWithPermission(newMode, null);
		}
		else
		{
			model.SetAudioState(newMode, model.currentMicState);
		}
		Close();
	}

	private void OnToggleCloseValueChanged(bool isOn)
	{
		ChangeModeAndClosePanel(ModelGME.AudioState.Off);
	}

	private void OnToggleTeamValueChanged(bool isOn)
	{
		ChangeModeAndClosePanel(ModelGME.AudioState.Team);
	}

	private void OnToggleAllValueChanged(bool isOn)
	{
		ChangeModeAndClosePanel(ModelGME.AudioState.All);
	}

	private void RefreshPosition()
	{
		RectTransform rectTransform = monoData.toggleClose.transform.parent as RectTransform;
		RectTransform rootTransform = rectTransform.parent as RectTransform;
		LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
		UIUtils.CalculateUIPanelPositionTemplate(rootTransform, rectTransform, (Data as ChangeAudioModePanelControllerData).AnchorTransform, 0f, 20f);
	}

	private void RefreshButton()
	{
		if (Data is ChangeAudioModePanelControllerData { ShowTeamButton: var showTeamButton })
		{
			monoData.toggleTeam.gameObject.SetActive(showTeamButton);
			ModelGME model = ModelFacade4All.GetModel<ModelGME>();
			ModelGME.AudioState audioState = (_editingMic ? model.currentMicState : model.currentSpeakerState);
			int iconId = (_editingMic ? 2632 : 2635);
			int iconId2 = (_editingMic ? 2633 : 2636);
			int iconId3 = (_editingMic ? 2634 : 2637);
			RefreshToggle(monoData.toggleClose, iconId, 2300uL, audioState == ModelGME.AudioState.Off);
			if (showTeamButton)
			{
				RefreshToggle(monoData.toggleTeam, iconId2, 2301uL, audioState == ModelGME.AudioState.Team);
			}
			RefreshToggle(monoData.toggleAll, iconId3, 2302uL, audioState == ModelGME.AudioState.All);
		}
		static void RefreshToggle(UIToggleEx target, int iconNormal, ulong labelId, bool isOn)
		{
			target.SetIcon(iconNormal);
			LocalizationManager.Instance.TryGetLanguage(labelId, out var value);
			target.SetText(value);
			target.SetIsOnWithoutNotify(isOn);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoChangeAudioModePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.toggleClose.onValueChanged.AddListener(OnToggleCloseValueChanged);
		monoData.toggleTeam.onValueChanged.AddListener(OnToggleTeamValueChanged);
		monoData.toggleAll.onValueChanged.AddListener(OnToggleAllValueChanged);
	}

	protected override void RemoveListeners()
	{
		monoData.toggleClose.onValueChanged.RemoveAllListeners();
		monoData.toggleTeam.onValueChanged.RemoveAllListeners();
		monoData.toggleAll.onValueChanged.RemoveAllListeners();
	}
}
