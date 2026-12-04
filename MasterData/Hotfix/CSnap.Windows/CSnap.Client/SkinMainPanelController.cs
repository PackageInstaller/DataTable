using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class SkinMainPanelController : APanelController
{
	protected ModelRole _modelRole;

	protected ModelSkin _modelSkin;

	public RectTransform grpLeftInfo;

	public ItemLabelItemView _labelItem;

	public SkinQualityItemView _qualityItem;

	protected int _uiType;

	protected bool _isJump;

	public Animation _contentAnim;

	protected int _roleId;

	protected int _skinId;

	protected bool _isReturn;

	protected List<RoleSort> _roleList;

	protected WeaponVariantData _useVariant;

	protected List<WeaponVariantData> _listWeaponVariant;

	protected List<SkinData> _skinDataList = new List<SkinData>();

	protected bool isNotShowEffect;

	protected UISkinData _lastSkinUIData;

	protected bool isAnimPlaying;

	protected int _curUsedSkinId;

	protected uint _trialTimer;

	protected int UiType
	{
		get
		{
			return _uiType;
		}
		set
		{
			_uiType = value;
		}
	}

	protected override void OnOpen()
	{
		_modelRole = ModelFacade4All.GetModel<ModelRole>();
		_modelSkin = ModelFacade4All.GetModel<ModelSkin>();
		_roleList = CollectionPool<List<RoleSort>, RoleSort>.Get();
		Signals.Get<RoleSkinWindowRefresh>().AddListener(RefreshData);
		Signals.Get<RoleSelectRoleChanged>().AddListener(OnSelectRoleChanged);
		Signals.Get<RoleTrialExpiredSignal>().AddListener(RoleExpiredRefresh);
		Signals.Get<OnSubPackageLoaded>().AddListener(OnRoleAssetLoaded);
		Signals.Get<RoleUITransparentChanged>().AddListener(SetCanvasGroup);
		Signals.Get<SetRoleSkinUIHide>().AddListener(OnAnimStart);
	}

	protected override void OnReset()
	{
		UISkinData skinData = Data as UISkinData;
		RefreshData(skinData);
	}

	protected override void OnShow()
	{
		InTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(InTransitionBegin, new Action<IUIScreenController>(ChangeScreenVideo));
		OutTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(OutTransitionBegin, new Action<IUIScreenController>(ChangeScreenVideoBack));
	}

	private void ChangeScreenVideo(IUIScreenController screen)
	{
	}

	private void ChangeScreenVideoBack(IUIScreenController screen)
	{
		Signals.Get<SetRoleSkinUIHide>().RemoveListener(OnAnimStart);
		Signals.Get<RoleSelectRoleChanged>().RemoveListener(OnSelectRoleChanged);
		Signals.Get<RoleTrialExpiredSignal>().RemoveListener(RoleExpiredRefresh);
		Signals.Get<OnSubPackageLoaded>().RemoveListener(OnRoleAssetLoaded);
		Signals.Get<RoleSkinWindowRefresh>().RemoveListener(RefreshData);
		ChangeScreenVideo(isClose: true);
		MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("SkinSkipAnimPanelController");
		RoleDetailsGoController.Instance.StopRoleTimeline();
		Signals.Get<RoleUITransparentChanged>().RemoveListener(SetCanvasGroup);
	}

	protected void ChangeScreenVideo(bool isClose = false)
	{
		string windowName;
		if (_isJump)
		{
			windowName = "SkinOtherJumpWindowController";
		}
		else
		{
			windowName = ((UiType == 0) ? "RoleDetailsWindowController" : "WeaponSkinPanelController");
		}
		_modelSkin.ChangeScreenVideo(UiType, (!isClose) ? _skinId : 0, windowName);
	}

	protected virtual void RefreshData(UISkinData skinData)
	{
	}

	protected virtual void OnAnimStart(bool hideUI)
	{
	}

	protected override void OnClose()
	{
		InTransitionBegin = (Action<IUIScreenController>)Delegate.Remove(InTransitionBegin, new Action<IUIScreenController>(ChangeScreenVideo));
		OutTransitionBegin = (Action<IUIScreenController>)Delegate.Remove(OutTransitionBegin, new Action<IUIScreenController>(ChangeScreenVideoBack));
		_ = _isJump;
		isAnimPlaying = false;
		DestroyTrialTimer();
		if (_roleList != null)
		{
			CollectionPool<List<RoleSort>, RoleSort>.Release(_roleList);
			_roleList = null;
		}
	}

	protected override void OnHide()
	{
	}

	protected void RefreshCameraAvatarPos()
	{
		if (_isJump)
		{
			float duration = (_isReturn ? 0.2f : 0f);
			if (UiType == 0)
			{
				FormationCamera jumpRoleSkinCameraData = TbFormationCamera.Instance.GetJumpRoleSkinCameraData();
				RoleDetailsGoController.Instance.SetCameraPos(jumpRoleSkinCameraData, duration);
				FormationCamera jumpRoleSkinRolePosData = TbFormationCamera.Instance.GetJumpRoleSkinRolePosData();
				RoleDetailsGoController.Instance.UpdateRolePos(jumpRoleSkinRolePosData);
				FormationCamera jumpRoleSkinCameraScaleEndPos = TbFormationCamera.Instance.GetJumpRoleSkinCameraScaleEndPos();
				RoleDetailsGoController.Instance.SetCameraScale(isOpen: true, jumpRoleSkinCameraData, jumpRoleSkinCameraScaleEndPos);
			}
			else if (UiType == 1 || UiType == 2)
			{
				FormationCamera jumpWeaponSkinCameraData = TbFormationCamera.Instance.GetJumpWeaponSkinCameraData();
				RoleDetailsGoController.Instance.SetCameraPos(jumpWeaponSkinCameraData, duration);
				RoleDetailsGoController.Instance.UpdateWeaponPos(5);
				RoleDetailsGoController.Instance.SetWeaponOffsetPointType(6);
				FormationCamera jumpWeaponSkinCameraScaleEndPos = TbFormationCamera.Instance.GetJumpWeaponSkinCameraScaleEndPos();
				RoleDetailsGoController.Instance.SetCameraScale(isOpen: true, jumpWeaponSkinCameraData, jumpWeaponSkinCameraScaleEndPos);
			}
		}
		else if (UiType == 0)
		{
			int num = (_isReturn ? 0 : 0);
			FormationCamera skinCameraData = TbFormationCamera.Instance.GetSkinCameraData();
			RoleDetailsGoController.Instance.SetCameraPos(skinCameraData, num);
			FormationCamera skinRoleAvatarData = TbFormationCamera.Instance.GetSkinRoleAvatarData();
			RoleDetailsGoController.Instance.UpdateRolePos(skinRoleAvatarData);
			FormationCamera roleSkinCameraScaleEndPos = TbFormationCamera.Instance.GetRoleSkinCameraScaleEndPos();
			RoleDetailsGoController.Instance.SetCameraScale(isOpen: true, skinCameraData, roleSkinCameraScaleEndPos);
		}
		else if (UiType == 1 || UiType == 2)
		{
			int num2 = (_isReturn ? 0 : 0);
			FormationCamera skinWeaponCameraData = TbFormationCamera.Instance.GetSkinWeaponCameraData();
			RoleDetailsGoController.Instance.SetCameraPos(skinWeaponCameraData, num2);
			RoleDetailsGoController.Instance.UpdateWeaponPos(1);
			RoleDetailsGoController.Instance.SetWeaponOffsetPointType(2);
			FormationCamera weaponSkinCameraScaleEndPos = TbFormationCamera.Instance.GetWeaponSkinCameraScaleEndPos();
			RoleDetailsGoController.Instance.SetCameraScale(isOpen: true, skinWeaponCameraData, weaponSkinCameraScaleEndPos);
		}
	}

	protected virtual void RefreshUI()
	{
		RefreshCameraAvatarPos();
		if (grpLeftInfo != null)
		{
			Vector2 anchoredPosition = grpLeftInfo.anchoredPosition;
			anchoredPosition.x = (_isJump ? 55 : 360);
			grpLeftInfo.anchoredPosition = anchoredPosition;
		}
	}

	protected virtual void RoleExpiredRefresh(RoleExpiredData roleExpiredData)
	{
	}

	private void OnRoleAssetLoaded(string subTag)
	{
		ChangeScreenVideo();
	}

	private void OnSelectRoleChanged(int roleId)
	{
		_contentAnim?.Play();
		if (_roleId != roleId)
		{
			_roleId = roleId;
			if (UiType == 0)
			{
				_skinId = _modelRole.GetDefaultRoleSkin(_roleId);
			}
			if (UiType == 1)
			{
				_skinId = _modelRole.GetDefaultWeaponSkin(_roleId);
			}
			else if (UiType == 2)
			{
				_skinId = _modelRole.GetDefaultRoleSkin(_roleId);
			}
			_lastSkinUIData.roleId = roleId;
			RefreshUI();
		}
	}

	protected void DestroyTrialTimer()
	{
		if (_trialTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_trialTimer);
			_trialTimer = 0u;
		}
	}
}
