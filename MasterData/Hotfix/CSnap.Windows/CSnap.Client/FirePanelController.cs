using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class FirePanelController : InputBattleBasePanelController
{
	private MonoFirePanelController monoData;

	private HudState _hudState = HudState.Count | HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.TimelineHideUI | HudState.FullScreenHideUI;

	private float _cacheMixFireAimDelay;

	private bool _isInMixFireProgress;

	private bool _cacheMixFireAimEnable;

	public float MixFireAimDelayTime = 0.3f;

	protected override EPropertyEnum Property => EPropertyEnum.BlockshootLabel;

	public override void SetUpInputServiceArea(bool setEnable)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			IInputService service = world.GetService<IInputService>(EServiceType.Input);
			if (service is InputService_Mobile inputService_Mobile)
			{
				inputService_Mobile.InitBtn(PlayerInputType.FireButton, GetFireBtnPos(), GetFireBtnSize(), setEnable);
				service?.SetMixAimFireEnable(HudConfig.MixFireAimEnable);
			}
		}
	}

	public override void SetUpInputServiceArea()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			IInputService service = world.GetService<IInputService>(EServiceType.Input);
			if (service is InputService_Mobile inputService_Mobile)
			{
				inputService_Mobile.InitBtn(PlayerInputType.FireButton, GetFireBtnPos(), GetFireBtnSize());
				service?.SetMixAimFireEnable(HudConfig.MixFireAimEnable);
			}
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

	private void ChangeMixFireAimBtn()
	{
		if (_cacheMixFireAimEnable == HudConfig.MixFireAimEnable)
		{
			return;
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			IInputService service = world.GetService<IInputService>(EServiceType.Input);
			if (service != null)
			{
				service.SetMixAimFireEnable(HudConfig.MixFireAimEnable);
				_cacheMixFireAimEnable = HudConfig.MixFireAimEnable;
			}
		}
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
		base.OnClose();
		Signals.Get<ReconnectBattleSignal>().RemoveListener(OnReconnectSuccess);
	}

	protected override void OnMobileDownInputSignal(int iBtnIdx)
	{
		if (iBtnIdx == 1)
		{
			monoData.imgBgPress.gameObject.SetActive(value: true);
		}
	}

	protected void IntoMixAimState()
	{
		MonoSingleton<UIViewManager>.Instance.SetMixAimFireUI(value: true);
	}

	protected void OutOfMixAimState()
	{
		MonoSingleton<UIViewManager>.Instance.SetMixAimFireUI(value: false);
	}

	protected override void OnBattleUpdate()
	{
		base.OnBattleUpdate();
		ChangeMixFireAimBtn();
		if (IsAimMixOpen())
		{
			World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world == null)
			{
				return;
			}
			IInputService service = world.GetService<IInputService>(EServiceType.Input);
			if (service == null)
			{
				return;
			}
			bool flag = true;
			bool flag2 = false;
			if (service is InputService_Mobile inputService_Mobile)
			{
				flag = inputService_Mobile.GetMixFireAimState();
				flag2 = inputService_Mobile.GetWaitingCancelStateFire();
			}
			bool mixAimFireRaising = service.GetMixAimFireRaising();
			bool mixAimFireBreaked = service.GetMixAimFireBreaked();
			if (mixAimFireRaising && !mixAimFireBreaked)
			{
				TryStartFireProgress();
				if (service.GetMixAimFireFinishDirect())
				{
					_cacheMixFireAimDelay += MixFireAimDelayTime;
				}
				else
				{
					_cacheMixFireAimDelay += Time.deltaTime;
				}
				XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity();
				if (_cacheMixFireAimDelay < MixFireAimDelayTime)
				{
					service.SetMixAimFireFinish(value: false);
				}
				else
				{
					service.SetMixAimFireFinish(value: true);
				}
			}
			else if (_isInMixFireProgress)
			{
				if ((WeaponStateUtil.GetWeaponIsAimState(XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity()) & flag) && !flag2)
				{
					_cacheMixFireAimDelay += Time.deltaTime;
					if (_cacheMixFireAimDelay < MixFireAimDelayTime)
					{
						service.SetMixAimFireFinish(value: false);
					}
					else
					{
						service.SetMixAimFireFinish(value: true);
					}
				}
				else
				{
					TryStopFireProgress();
					service.SetMixAimFireFinish(value: false);
					_cacheMixFireAimDelay = 0f;
				}
			}
			else if (WeaponStateUtil.GetWeaponIsAimState(XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity()))
			{
				MonoSingleton<UIViewManager>.Instance.SetMixAimFireUI(value: true);
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.SetMixAimFireUI(value: false);
			}
		}
		else
		{
			TryStopFireProgress();
		}
	}

	private bool IsAimMixOpen()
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

	private void TryStartFireProgress()
	{
		if (!_isInMixFireProgress)
		{
			MonoSingleton<UIViewManager>.Instance.SetMixAimFireUI(value: true);
			_isInMixFireProgress = true;
		}
	}

	private void TryStopFireProgress()
	{
		if (_isInMixFireProgress)
		{
			MonoSingleton<UIViewManager>.Instance.SetMixAimFireUI(value: false);
			_isInMixFireProgress = false;
		}
	}

	protected override void OnMobileUpInputSignal(int iBtnIdx)
	{
		if (iBtnIdx == 1)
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
			monoData = GetComponent<MonoFirePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
