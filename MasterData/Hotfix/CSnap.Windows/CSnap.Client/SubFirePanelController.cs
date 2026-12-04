using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class SubFirePanelController : InputBattleBasePanelController
{
	private MonoSubFirePanelController monoData;

	private HudState _hudState = HudState.Count | HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.TimelineHideUI | HudState.FullScreenHideUI;

	protected override EPropertyEnum Property => EPropertyEnum.BlockshootLabel;

	public override void SetUpInputServiceArea(bool setEnable)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			inputService_Mobile.InitBtn(PlayerInputType.SubFireButton, GetFireBtnPos(), GetFireBtnSize(), setEnable);
		}
	}

	public override void SetUpInputServiceArea()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			inputService_Mobile.InitBtn(PlayerInputType.SubFireButton, GetFireBtnPos(), GetFireBtnSize());
		}
	}

	public Vector2 GetFireBtnSize()
	{
		RectTransform trans = transform as RectTransform;
		return GetScreenSize(trans);
	}

	public Vector2 GetFireBtnPos()
	{
		RectTransform trans = transform as RectTransform;
		return GetScreenPos(trans);
	}

	protected override void OnBattleDelayOpen()
	{
		base.OnBattleDelayOpen();
		SetUpInputServiceArea(setEnable: true);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		Signals.Get<ReconnectBattleSignal>().AddListener(OnReconnectSuccess);
		Refresh();
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		SetUpInputServiceArea(setEnable: false);
		base.OnClose();
		Signals.Get<ReconnectBattleSignal>().RemoveListener(OnReconnectSuccess);
	}

	protected override void OnMobileDownInputSignal(int iBtnIdx)
	{
		if (iBtnIdx == 18)
		{
			monoData.imgBgPress.gameObject.SetActive(value: true);
		}
	}

	protected override void OnMobileUpInputSignal(int iBtnIdx)
	{
		if (iBtnIdx == 18)
		{
			monoData.imgBgPress.gameObject.SetActive(value: false);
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
		monoData.imgBgPress.gameObject.SetActive(value: false);
	}

	protected override void OnForbiddenChange(bool bForbidden)
	{
		if (bForbidden)
		{
			monoData.imgForbiden.enabled = true;
		}
		else
		{
			monoData.imgForbiden.enabled = false;
		}
		UIUtils.SetImageAlpha(monoData.imgIcon, bForbidden ? 0.15f : 1f);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSubFirePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
