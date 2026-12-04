using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RightCancelTotalPanelController : InputBattleBasePanelController
{
	private MonoRightCancelTotalPanelController monoData;

	private HudState _hudState = HudState.Count | HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.TimelineHideUI;

	protected override EPropertyEnum Property => EPropertyEnum.None;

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

	public override void SetUpInputServiceArea(bool setEnable)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			InputService_Mobile inputService = world.GetService<IInputService>(EServiceType.Input) as InputService_Mobile;
			if (setEnable)
			{
				SetUpInputServiceArea(inputService, monoData.rectCancelSkill, PlayerInputType.RightCancelBigSkill, MonoSingleton<UIViewManager>.Instance.IsInSkillPrepare);
				SetUpInputServiceArea(inputService, monoData.rectCharge, PlayerInputType.RightCancelCharge, MonoSingleton<UIViewManager>.Instance.IsInWeaponCharge);
				SetUpInputServiceArea(inputService, monoData.rectMixAimFire, PlayerInputType.RightCancelMixFireAim, MonoSingleton<UIViewManager>.Instance.IsInMixFireAim);
			}
			else
			{
				SetUpInputServiceArea(inputService, monoData.rectCancelSkill, PlayerInputType.RightCancelBigSkill, isEnable: false);
				SetUpInputServiceArea(inputService, monoData.rectCharge, PlayerInputType.RightCancelCharge, isEnable: false);
				SetUpInputServiceArea(inputService, monoData.rectMixAimFire, PlayerInputType.RightCancelMixFireAim, isEnable: false);
			}
		}
	}

	public override void SetUpInputServiceArea()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			InputService_Mobile inputService = world.GetService<IInputService>(EServiceType.Input) as InputService_Mobile;
			SetUpInputServiceArea(inputService, monoData.rectCancelSkill, PlayerInputType.RightCancelBigSkill);
			SetUpInputServiceArea(inputService, monoData.rectCharge, PlayerInputType.RightCancelCharge);
			SetUpInputServiceArea(inputService, monoData.rectMixAimFire, PlayerInputType.RightCancelMixFireAim);
		}
	}

	private void SetUpInputServiceArea(InputService_Mobile inputService, RectTransform btn, PlayerInputType index, bool isEnable)
	{
		btn.gameObject.SetActive(isEnable);
		inputService?.InitBtn(index, GetBtnPos(transform as RectTransform), GetBtnSize(transform as RectTransform), isEnable);
	}

	private void SetUpInputServiceArea(InputService_Mobile inputService, RectTransform btn, PlayerInputType index)
	{
		inputService?.InitBtn(index, GetBtnPos(transform as RectTransform), GetBtnSize(transform as RectTransform));
	}

	public Vector2 GetBtnSize(RectTransform rectTransform)
	{
		return GetScreenSize(rectTransform);
	}

	public Vector2 GetBtnPos(RectTransform rectTransform)
	{
		return GetScreenPos(rectTransform);
	}

	protected override void OnBattleDelayOpen()
	{
		base.OnBattleDelayOpen();
		SetUpInputServiceArea(setEnable: true);
		Signals.Get<CancelBtnStateChangeSignal>().AddListener(BtnStateChange);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	private void BtnStateChange()
	{
		SetUpInputServiceArea(setEnable: true);
	}

	protected override void OnClose()
	{
		Signals.Get<CancelBtnStateChangeSignal>().RemoveListener(BtnStateChange);
		SetUpInputServiceArea(setEnable: false);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		base.OnClose();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRightCancelTotalPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
