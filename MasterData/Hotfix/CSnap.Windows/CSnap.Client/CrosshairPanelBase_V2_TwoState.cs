#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.Serialization;

namespace CSnap.Client;

public class CrosshairPanelBase_V2_TwoState : CrosshairPanelBase_V2
{
	protected UTCAController _NormalUtcaController = new UTCAController();

	protected UTCAController _SecondUtcaController = new UTCAController();

	protected UTCAController _CommonUtcaController = new UTCAController();

	[FormerlySerializedAs("SecondTextCg")]
	[Header("通用文字部分Cg")]
	public CanvasGroup CommonTextCg;

	public CanvasGroup Normal_TextCg;

	public CanvasGroup Second_TextCg;

	[Header("通用部分CanvasGroup")]
	public CanvasGroup CommonCrosshairCg;

	private bool curIsInGeneralAdsOrAimState;

	protected override void InitController()
	{
		Initialize();
		NormalUTCAInitialize();
		SecondUTCAInitialize();
		CommonUTCAInitialize();
		ToggleControllersEnable(bForceRefresh: true);
	}

	protected void NormalUTCAInitialize()
	{
		_NormalUtcaController.Bind(this);
		RegisterNormalProgress(_NormalUtcaController);
		_NormalUtcaController.OnInit();
	}

	protected void SecondUTCAInitialize()
	{
		_SecondUtcaController.Bind(this);
		RegisterSecondProgress(_SecondUtcaController);
		_SecondUtcaController.OnInit();
	}

	protected void CommonUTCAInitialize()
	{
		_CommonUtcaController.Bind(this);
		RegisterCommonProgress(_CommonUtcaController);
		_CommonUtcaController.OnInit();
		SetControllerEnable(_CommonUtcaController, enable: true);
	}

	protected virtual void RegisterNormalProgress(UTCAController normal)
	{
	}

	protected virtual void RegisterSecondProgress(UTCAController second)
	{
	}

	protected virtual void RegisterCommonProgress(UTCAController second)
	{
	}

	protected override void UpdateControllers()
	{
		ToggleControllersEnable();
		_NormalUtcaController.OnUpdate();
		_SecondUtcaController?.OnUpdate();
		_CommonUtcaController?.OnUpdate();
	}

	protected void ToggleControllersEnable(bool bForceRefresh = false)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity != null)
		{
			bool weaponIsInGeneralAdsOrAimState = WeaponStateUtil.GetWeaponIsInGeneralAdsOrAimState(PawnUtil.GetCurrentWeaponEntity(entity, world));
			if (bForceRefresh || weaponIsInGeneralAdsOrAimState != curIsInGeneralAdsOrAimState)
			{
				curIsInGeneralAdsOrAimState = weaponIsInGeneralAdsOrAimState;
				SetControllerEnable(_NormalUtcaController, !weaponIsInGeneralAdsOrAimState);
				SetControllerEnable(_SecondUtcaController, weaponIsInGeneralAdsOrAimState);
				Signals.Get<WeaponAimStateChangeSignal>().Dispatch();
				ChangeViewState(weaponIsInGeneralAdsOrAimState);
			}
		}
	}

	protected void SetControllerEnable(UTCAController controller, bool enable)
	{
		if (controller.GetIsEnabled() != enable)
		{
			if (enable)
			{
				controller.OnEnable();
			}
			else
			{
				controller.OnDisable();
			}
		}
	}

	protected virtual void ChangeViewState(bool isInGeneralAdsOrAimState)
	{
		Log.Publish($"[Crosshair] isInGeneralAdsOrAimState={isInGeneralAdsOrAimState}");
		if (isInGeneralAdsOrAimState)
		{
			SecondCrosshairCg.alpha = 1f;
			if (CommonTextCg != null)
			{
				CommonTextCg.alpha = 1f;
			}
			if (Normal_TextCg != null)
			{
				Normal_TextCg.alpha = 0f;
			}
			if (Second_TextCg != null)
			{
				Second_TextCg.alpha = 1f;
			}
			NormalCrosshairCg.alpha = 0f;
		}
		else
		{
			NormalCrosshairCg.alpha = 1f;
			SecondCrosshairCg.alpha = 0f;
			if (Normal_TextCg != null)
			{
				Normal_TextCg.alpha = 1f;
			}
			if (Second_TextCg != null)
			{
				Second_TextCg.alpha = 0f;
			}
			if (CommonTextCg != null)
			{
				CommonTextCg.alpha = 1f;
			}
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		Log.Publish("[Crosshair] OnOpen trigger.");
	}

	protected override void OnHide()
	{
		base.OnHide();
		Log.Publish("[Crosshair] OnHide trigger.");
	}

	protected override void OnShow()
	{
		base.OnShow();
		Log.Publish("[Crosshair] OnShow trigger.");
	}

	protected override void OnClose()
	{
		base.OnClose();
		_NormalUtcaController.OnUTCADispose();
		_SecondUtcaController.OnUTCADispose();
		_CommonUtcaController.OnUTCADispose();
		Log.Publish($"[Crosshair] OnClose trigger: {_NormalUtcaController.GetIsEnabled()}-{_SecondUtcaController.GetIsEnabled()}-{_CommonUtcaController.GetIsEnabled()}.");
	}
}
