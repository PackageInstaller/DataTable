using CSnap.UIFramework;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class IngameMicModePanelController : APanelController
{
	private MonoIngameMicModePanelController monoData;

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
		RefreshPosition();
		ReloadButtons();
	}

	protected override void OnHide()
	{
	}

	private void RefreshPosition()
	{
		RectTransform rectTransform = monoData.toggleClose.transform.parent as RectTransform;
		bool flag = ModelFacade4All.GetModel<ModelGME>().CurrentEnterBattleState == ModelGME.EnterBattleState.TeamMultiPlayer;
		rectTransform.sizeDelta = new Vector2(370f, flag ? 180 : 120);
		(monoData.toggleAll.transform as RectTransform).anchoredPosition = new Vector2(0f, flag ? (-120) : (-60));
		UIUtils.CalculateUIPanelPosition(rectTransform.parent as RectTransform, rectTransform, (Data as ChangeAudioModePanelControllerData).AnchorTransform);
	}

	private void ReloadButtons()
	{
		ModelGME model = ModelFacade4All.GetModel<ModelGME>();
		bool flag = model.CurrentEnterBattleState == ModelGME.EnterBattleState.TeamMultiPlayer;
		monoData.toggleTeam.gameObject.SetActive(flag);
		RefreshToggle(monoData.toggleClose, 2632, 2300uL, model.currentMicState == ModelGME.AudioState.Off);
		if (flag)
		{
			RefreshToggle(monoData.toggleTeam, 2633, 2301uL, model.currentMicState == ModelGME.AudioState.Team);
		}
		RefreshToggle(monoData.toggleAll, 2634, 2302uL, model.currentMicState == ModelGME.AudioState.All);
		static void RefreshToggle(UIToggleEx target, int iconId, ulong labelId, bool isOn)
		{
			target.SetIcon(iconId);
			LocalizationManager.Instance.TryGetLanguage(labelId, out var value);
			target.SetText(value);
			target.SetIsOnWithoutNotify(isOn);
		}
	}

	private void ChangeModeAndClosePanel(ModelGME.AudioState newMode)
	{
		Close();
		ModelFacade4All.GetModel<ModelGME>().SetMicStateWithPermission(newMode, (bool enable) =>
		{
			Signals.Get<GMEOnSwitchMicMode>().Dispatch();
		});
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

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoIngameMicModePanelController>();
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
