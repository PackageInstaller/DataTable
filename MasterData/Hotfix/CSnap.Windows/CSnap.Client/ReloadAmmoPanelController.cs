using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ReloadAmmoPanelController : InputBattleBasePanelController
{
	private HudState _hudState = HudState.Count | HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.TimelineHideUI | HudState.FullScreenHideUI;

	private bool m_bPlayEffect;

	private MonoReloadAmmoPanelController monoData;

	protected override EPropertyEnum Property => EPropertyEnum.BlockReloadLabel;

	protected override void OnBattleDelayOpen()
	{
		base.OnBattleDelayOpen();
		SetUpInputServiceArea(setEnable: true);
		MonoSingleton<UIViewManager>.Instance.GetMessageService()?.AddListenerCB<uint, uint>(5001u, OnCharacterChangeNotify);
		Signals.Get<ReconnectBattleSignal>().AddListener(OnReconnectSuccess);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		MonoSingleton<UIViewManager>.Instance.GetMessageService()?.RemoveListenerCB<uint, uint>(5001u, OnCharacterChangeNotify);
		SetUpInputServiceArea(setEnable: false);
		Signals.Get<ReconnectBattleSignal>().RemoveListener(OnReconnectSuccess);
		base.OnClose();
	}

	protected override void OnBattleUpdate()
	{
		base.OnBattleUpdate();
		float deltaTime = Time.deltaTime;
		if (currentCdTime < maxCdTime)
		{
			monoData.imgTime.fillAmount = 1f - currentCdTime / maxCdTime;
			if (maxCdTime - currentCdTime > 1f)
			{
				monoData.txtTime.text = IntToStringCache.ToStringCached(Mathf.CeilToInt(maxCdTime - currentCdTime)) + "s";
			}
			else
			{
				monoData.txtTime.text = (maxCdTime - currentCdTime).ToString("F1") + "s";
			}
			if (currentCdTime + Mathf.Max(0.033f, deltaTime) >= maxCdTime)
			{
				OnCoolDown();
			}
			else
			{
				UIUtils.SetImageAlpha(monoData.imgIcon, 0.15f);
			}
		}
		else if (m_bPlayEffect)
		{
			OnCoolDown();
		}
	}

	private void OnCoolDown()
	{
		monoData.txtTime.text = "";
		monoData.imgTime.fillAmount = 0f;
		if (m_bPlayEffect)
		{
			PlayAnimationExitCd();
			m_bPlayEffect = false;
		}
		UIUtils.SetImageAlpha(monoData.imgIcon, IsForbidden ? 0.15f : 1f);
	}

	private void BreakCoolDown()
	{
		m_bPlayEffect = false;
		currentCdTime = maxCdTime;
		monoData.txtTime.text = "";
		monoData.imgTime.fillAmount = 0f;
		UIUtils.SetImageAlpha(monoData.imgIcon, IsForbidden ? 0.15f : 1f);
	}

	protected override void OnRefreshButtonCD(FRefreshButtonCD info)
	{
		if (info.CdButtonType == ECdButtonType.ReloadButton)
		{
			currentCdTime = info.CurrentCDTime;
			maxCdTime = info.MaxCDTime;
			m_bPlayEffect = true;
			PlayAnimationEnterCd();
		}
	}

	public override void SetUpInputServiceArea(bool setEnable)
	{
		if (MonoSingleton<UIViewManager>.Instance.GetWorld() != null)
		{
			IInputService service = MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IInputService>(EServiceType.Input);
			if (service != null && service is InputService_Mobile inputService_Mobile)
			{
				RectTransform trans = monoData.btnButton.transform as RectTransform;
				inputService_Mobile.InitBtn(PlayerInputType.ReloadButton, GetScreenPos(trans), GetScreenSize(trans), setEnable);
			}
		}
	}

	public override void SetUpInputServiceArea()
	{
		if (MonoSingleton<UIViewManager>.Instance.GetWorld() != null)
		{
			IInputService service = MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IInputService>(EServiceType.Input);
			if (service != null && service is InputService_Mobile inputService_Mobile)
			{
				RectTransform trans = transform as RectTransform;
				inputService_Mobile.InitBtn(PlayerInputType.ReloadButton, GetScreenPos(trans), GetScreenSize(trans));
			}
		}
	}

	protected override void OnMobileDownInputSignal(int iBtnIdx)
	{
		if (iBtnIdx == 11)
		{
			monoData.selectableContent.SetState(UISelectable.UIState.Pressed);
		}
	}

	protected override void OnMobileUpInputSignal(int iBtnIdx)
	{
		if (iBtnIdx == 11)
		{
			monoData.selectableContent.SetState(UISelectable.UIState.Normal);
		}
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

	protected override void Refresh()
	{
		base.Refresh();
	}

	protected override void OnReconnectSuccess(bool bValue)
	{
		base.OnReconnectSuccess(bValue);
	}

	private void OnCharacterChangeNotify(uint oldEntityId, uint newEntityId)
	{
		currentCdTime = maxCdTime;
		monoData.txtTime.SetText(string.Empty);
		monoData.imgTime.fillAmount = 0f;
		UIUtils.SetImageAlpha(monoData.imgIcon, 1f);
	}

	protected override void OnForbiddenChange(bool bForbidden)
	{
		SetSkillIconForbidden(bForbidden);
	}

	private void SetSkillIconForbidden(bool bValue)
	{
		if (monoData != null)
		{
			monoData.imgForbiden.enabled = bValue;
			UIUtils.SetImageAlpha(monoData.imgIcon, bValue ? 0.15f : 1f);
		}
	}

	private void PlayAnimationEnterCd()
	{
	}

	private void PlayAnimationExitCd()
	{
	}

	protected override void AddMonoData()
	{
		monoData = GetComponent<MonoReloadAmmoPanelController>();
	}
}
