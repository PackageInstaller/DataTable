using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using Main.Client;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class AimPanelController : InputBattleBasePanelController
{
	private MonoAimPanelController monoData;

	private HudState _hudState = HudState.Count | HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.TimelineHideUI | HudState.FullScreenHideUI;

	protected override EPropertyEnum Property => EPropertyEnum.None;

	protected override void OnBattleDelayOpen()
	{
		base.OnBattleDelayOpen();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 3)
		{
			IMessageSystem service = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IMessageSystem>("MessageService");
			service.AddListenerCB<FAimStateChangeInfo>(8005u, PlayerChangeAimState);
			service.AddListenerCB<uint, uint>(5001u, OnCharacterChangeNotify);
			Signals.Get<OperationAimMixIsChangeSignal>().AddListener(CheckNeedHide);
			Signals.Get<WeaponAimStateChangeSignal>().AddListener(OnWeaponAimStateChangeSignal);
			PlayAimAnimation();
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
			InitElement();
			CheckNeedHide();
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 3)
		{
			IMessageSystem service = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IMessageSystem>("MessageService");
			service.RemoveListenerCB<FAimStateChangeInfo>(8005u, PlayerChangeAimState);
			service.RemoveListenerCB<uint, uint>(5001u, OnCharacterChangeNotify);
			Signals.Get<OperationAimMixIsChangeSignal>().RemoveListener(CheckNeedHide);
			Signals.Get<WeaponAimStateChangeSignal>().RemoveListener(OnWeaponAimStateChangeSignal);
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		}
	}

	protected override void Refresh()
	{
		SetUpInputServiceArea(!IsForbidden && !IsNeedHide());
		RefreshProperty();
	}

	public override void SetUpInputServiceArea(bool setEnable)
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			inputService_Mobile.InitBtn(PlayerInputType.ZoomButton, GetAimBtnPos(), GetAimBtnSize(), setEnable);
		}
	}

	public override void SetUpInputServiceArea()
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			inputService_Mobile.InitBtn(PlayerInputType.ZoomButton, GetAimBtnPos(), GetAimBtnSize());
		}
	}

	public void SetUpBtnEnabled(bool setEnable)
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			inputService_Mobile.SetBtnEnable(PlayerInputType.ZoomButton, setEnable);
		}
	}

	public Vector2 GetAimBtnSize()
	{
		RectTransform trans = transform as RectTransform;
		return GetScreenSize(trans);
	}

	public Vector2 GetAimBtnPos()
	{
		RectTransform trans = transform as RectTransform;
		return GetScreenPos(trans);
	}

	private void PlayerChangeAimState(FAimStateChangeInfo aimStateChangeInfo)
	{
		if (aimStateChangeInfo.IsEnter)
		{
			monoData.animation.Play("Ani_Battle_Btn_Aim_NormalToSelect");
		}
		else
		{
			monoData.animation.Play("Ani_Battle_Btn_Aim_SelectToNormal");
		}
	}

	private void OnCharacterChangeNotify(uint oldEntityId, uint newEntityId)
	{
		monoData.animation.Play("Ani_Battle_Btn_Aim_Normal");
	}

	private void OnWeaponAimStateChangeSignal()
	{
		PlayAimAnimation();
	}

	public override void OnBattleUIShutDown()
	{
		base.OnBattleUIShutDown();
		AnimCommonUtil.StopAndResetAnim(monoData.animation);
	}

	public override void OnBattleUIDisconnect()
	{
		base.OnBattleUIDisconnect();
		AnimCommonUtil.StopAndResetAnim(monoData.animation);
	}

	private void PlayAimAnimation()
	{
		EWeaponUpperAdditiveStateType currentPlayerWeaponAdditiveStateType = PawnUtil.GetCurrentPlayerWeaponAdditiveStateType(CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (currentPlayerWeaponAdditiveStateType == EWeaponUpperAdditiveStateType.Aim || currentPlayerWeaponAdditiveStateType == EWeaponUpperAdditiveStateType.AdsActive || currentPlayerWeaponAdditiveStateType == EWeaponUpperAdditiveStateType.Zooming)
		{
			monoData.animation.Play("Ani_Battle_Btn_Aim_NormalToSelect");
		}
		else
		{
			monoData.animation.Play("Ani_Battle_Btn_Aim_Normal");
		}
	}

	protected override void OnHide()
	{
		base.OnHide();
		SetUpBtnEnabled(setEnable: false);
	}

	protected override void OnShow()
	{
		base.OnShow();
		if (!IsForbidden && !IsNeedHide())
		{
			SetUpBtnEnabled(setEnable: true);
		}
	}

	public bool IsAimMixOpen()
	{
		Entity currentWeaponEntity = XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity();
		if (currentWeaponEntity == null)
		{
			return false;
		}
		if (HudConfig.IsQuickAimAndFireActive(WeaponTypeUtil.GetMainWeaponSubType2(currentWeaponEntity)))
		{
			return HudConfig.MixFireAimEnable;
		}
		return false;
	}

	public override void OnMonitoredHudStateChange()
	{
		base.OnMonitoredHudStateChange();
		CheckNeedHide();
	}

	protected bool IsNeedHide()
	{
		if (!IsAimMixOpen())
		{
			return !CSnap.Core.MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId);
		}
		return true;
	}

	protected void CheckNeedHide()
	{
		if (IsNeedHide())
		{
			SetUpBtnEnabled(setEnable: false);
			Hide();
		}
		else
		{
			SetUpBtnEnabled(setEnable: true);
			Show();
		}
	}

	protected override void InitElement()
	{
		if (monoData.imgForbiden.enabled)
		{
			monoData.imgForbiden.enabled = false;
		}
	}

	protected override void OnForbiddenChange(bool bForbidden)
	{
		if (bForbidden)
		{
			monoData.imgForbiden.enabled = true;
			monoData.imgOpenIcon.enabled = false;
			SetUpBtnEnabled(setEnable: false);
			return;
		}
		monoData.imgForbiden.enabled = false;
		monoData.imgOpenIcon.enabled = true;
		if (IsShow)
		{
			SetUpBtnEnabled(setEnable: true);
		}
		CheckNeedHide();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoAimPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
