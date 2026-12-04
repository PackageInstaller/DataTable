using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class SwitchAutoAimAimAssistPanelController : LobbyBasePanelController
{
	private MonoSwitchAutoAimAimAssistPanelController monoData;

	private HudState _hudState = HudState.ShowMiniMap | HudState.PlayerDead | HudState.GameResultHideUI;

	private const ulong id_txt_AutoAim = 44000uL;

	private const ulong id_txt_AimAssist = 44001uL;

	private string txt_AutoAim;

	private string txt_AimAssist;

	[SerializeField]
	private Sprite sprite_AutoAim;

	[SerializeField]
	private Sprite sprite_AimAssist;

	protected override void OnOpen()
	{
		base.OnOpen();
		LocalizationManager.Instance.TryGetLanguage(44000uL, out var value);
		txt_AutoAim = value;
		LocalizationManager.Instance.TryGetLanguage(44001uL, out value);
		txt_AimAssist = value;
		bool autoAimActive_Internal = MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<AimHelperDataComponent>().AutoAimActive_Internal;
		UpdateAutoAimAimAssistUI(autoAimActive_Internal);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		base.OnClose();
	}

	private void SwitchAutoAimAimAssist()
	{
		bool bAutoAimInsteadOfAimAssist = ChangeAutoAimAimAssist();
		UpdateAutoAimAimAssistUI(bAutoAimInsteadOfAimAssist);
	}

	private bool ChangeAutoAimAimAssist()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world.GetSingletonComponent<AimHelperDataComponent>().AutoAimActive_Internal)
		{
			AimHelperSystemUtil.ChangeAutoAim(world, newValue: false);
			AimHelperSystemUtil.ChangeAimAssist(world, newValue: true);
			return false;
		}
		AimHelperSystemUtil.ChangeAutoAim(world, newValue: true);
		AimHelperSystemUtil.ChangeAimAssist(world, newValue: false);
		return true;
	}

	private void UpdateAutoAimAimAssistUI(bool bAutoAimInsteadOfAimAssist)
	{
		if (bAutoAimInsteadOfAimAssist)
		{
			monoData.txtName.text = txt_AutoAim;
			monoData.imgIcon.sprite = sprite_AutoAim;
		}
		else
		{
			monoData.txtName.text = txt_AimAssist;
			monoData.imgIcon.sprite = sprite_AimAssist;
		}
	}

	private void OnBtnSwitchAutoAimAimAssistClick()
	{
		SwitchAutoAimAimAssist();
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSwitchAutoAimAimAssistPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnSwitchAutoAimAimAssist.onClick.AddListener(OnBtnSwitchAutoAimAimAssistClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnSwitchAutoAimAimAssist.onClick.RemoveListener(OnBtnSwitchAutoAimAimAssistClick);
	}
}
