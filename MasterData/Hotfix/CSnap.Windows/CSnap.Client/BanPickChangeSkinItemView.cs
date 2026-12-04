using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using MagicaCloth;
using Model;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class BanPickChangeSkinItemView : AUIItemView
{
	[SerializeField]
	private UIToggleEx toggleSwitchSkinList;

	[SerializeField]
	private UISelectScrollView scrollRoleSkinList;

	[SerializeField]
	private UISelectScrollView scrollWeaponSkinList;

	[SerializeField]
	private UISelectScrollView scrollColorList;

	[SerializeField]
	private UITextMeshPro skinName;

	private List<(int, bool)> _roleSkinList;

	private List<(int, bool)> _weaponSkinList;

	private List<WeaponVariantData> _weaponSkinColorList;

	private bool _isEditingRoleSkin = true;

	private bool _timelineInterruptedFlag;

	public Action OnCameraStartMove;

	private uint _forceDisableRandomTriggerTimer;

	protected override void OnInit()
	{
		toggleSwitchSkinList.onValueChanged.AddListener(OnToggleSwitchSkinListValueChanged);
		UIUtils.DoCamera(TbFormationCamera.Instance.GetBanPickPreparePhaseCameraData(), isTween: false, 0f);
		scrollRoleSkinList.InitScrollView();
		scrollWeaponSkinList.InitScrollView();
		scrollColorList.InitScrollView();
		_roleSkinList = CollectionPool<List<(int, bool)>, (int, bool)>.Get();
		_weaponSkinList = CollectionPool<List<(int, bool)>, (int, bool)>.Get();
		_weaponSkinColorList = CollectionPool<List<WeaponVariantData>, WeaponVariantData>.Get();
		Signals.Get<RoleTrialExpiredSignal>().AddListener(OnItemExpiredSignalHandler);
		Signals.Get<TimelinePlayStop>().AddListener(OnTimelineStop);
		Signals.Get<TimelinePlayInterrupt>().AddListener(OnTimelineInterrupt);
	}

	protected override void OnClear()
	{
		RoleDetailsGoController.Instance.ClearAll();
		toggleSwitchSkinList.onValueChanged.RemoveListener(OnToggleSwitchSkinListValueChanged);
		if (_roleSkinList != null)
		{
			_roleSkinList.Clear();
			CollectionPool<List<(int, bool)>, (int, bool)>.Release(_roleSkinList);
			_roleSkinList = null;
		}
		if (_weaponSkinList != null)
		{
			_weaponSkinList.Clear();
			CollectionPool<List<(int, bool)>, (int, bool)>.Release(_weaponSkinList);
			_weaponSkinList = null;
		}
		if (_weaponSkinColorList != null)
		{
			_weaponSkinColorList.Clear();
			CollectionPool<List<WeaponVariantData>, WeaponVariantData>.Release(_weaponSkinColorList);
			_weaponSkinColorList = null;
		}
		_isEditingRoleSkin = true;
		_timelineInterruptedFlag = false;
		scrollColorList.Clear();
		scrollRoleSkinList.Clear();
		scrollWeaponSkinList.Clear();
		if (_forceDisableRandomTriggerTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_forceDisableRandomTriggerTimer);
			_forceDisableRandomTriggerTimer = 0u;
		}
		Signals.Get<RoleTrialExpiredSignal>().RemoveListener(OnItemExpiredSignalHandler);
		Signals.Get<TimelinePlayStop>().RemoveListener(OnTimelineStop);
		Signals.Get<TimelinePlayInterrupt>().RemoveListener(OnTimelineInterrupt);
		if (MainCamera.inst != null)
		{
			MainCamera.inst.SetLobbyNearClip();
		}
	}

	public void Show(bool playAnim)
	{
		_forceDisableRandomTriggerTimer = MonoSingleton<TimerManager>.Instance.AddTimer(OnForceDisableRandomTriggerTimerCallback, 0f, -1, 1f);
		scrollRoleSkinList.SetDragCallback(null, OnRoleSkinListEndDrag);
		scrollRoleSkinList.SetSelectChangeCallback(SwitchRoleSkinCallback);
		scrollWeaponSkinList.SetDragCallback(null, OnWeaponSkinListEndDrag);
		scrollWeaponSkinList.SetSelectChangeCallback(SwitchWeaponSkinCallback);
		scrollColorList.SetSelectChangeCallback(SwitchWeaponVariantCallback);
		scrollRoleSkinList.SetItemSizeFunc(GetRoleSkinItemSize);
		scrollWeaponSkinList.SetItemSizeFunc(GetWeaponSkinItemSize);
		UIUtils.SetActive(gameObject, flag: true);
		_isEditingRoleSkin = true;
		ModelFacade4Lobby.GetModel<ModelBanPick>().GetSelfRoleSelection(out var roleId, out var _);
		foreach (RoleSkin roleSkinCfg in ModelFacade4All.GetModel<ModelSkin>().GetRoleSkinCfgList(roleId))
		{
			_roleSkinList.Add((roleSkinCfg.Id, true));
		}
		PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		foreach (WeaponSkin weaponSkinCfg in ModelFacade4All.GetModel<ModelSkin>().GetWeaponSkinCfgList(roleId))
		{
			_weaponSkinList.Add((weaponSkinCfg.Id, false));
		}
		toggleSwitchSkinList.SetIsOnWithoutNotify(_isEditingRoleSkin);
		SwitchSkinList();
		if (playAnim)
		{
			PlayFadeInAnim();
		}
	}

	public void Hide(bool playAnim)
	{
		if (_forceDisableRandomTriggerTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_forceDisableRandomTriggerTimer);
			_forceDisableRandomTriggerTimer = 0u;
		}
		_roleSkinList.Clear();
		_weaponSkinList.Clear();
		_weaponSkinColorList.Clear();
		scrollRoleSkinList.Clear();
		scrollWeaponSkinList.Clear();
		scrollColorList.Clear();
		RoleDetailsGoController.Instance.ClearAll();
		if (!playAnim)
		{
			UIUtils.SetActive(gameObject, flag: false);
		}
		else
		{
			PlayFadeOutAnim();
		}
	}

	private void SwitchSkinList()
	{
		UIUtils.SetActive(scrollRoleSkinList.gameObject, _isEditingRoleSkin);
		UIUtils.SetActive(scrollWeaponSkinList.gameObject, !_isEditingRoleSkin);
		UpdateSelectedSkinIndex();
		UpdateCurrentSkinName();
		UISelectScrollView uISelectScrollView = (_isEditingRoleSkin ? scrollRoleSkinList : scrollWeaponSkinList);
		if (uISelectScrollView.selectIndex >= 0)
		{
			uISelectScrollView.ScrollToCenter(uISelectScrollView.selectIndex);
		}
		RefreshWeaponSkinColorList();
	}

	private void UpdateSelectedSkinIndex()
	{
		ModelFacade4Lobby.GetModel<ModelBanPick>().GetSelfRoleSelection(out var roleId, out var _);
		ModelFacade4All.GetModel<ModelRole>().TryGetRole(roleId, out var role);
		int roleSkinId = role.usingSkin;
		int weaponSkinId = role.usingWeaponSkin;
		int defIndex = _roleSkinList.FindIndex(((int, bool) data) => data.Item1 == roleSkinId);
		scrollRoleSkinList.UpdateScrollView(_roleSkinList, defIndex);
		int defIndex2 = _weaponSkinList.FindIndex(((int, bool) data) => data.Item1 == weaponSkinId);
		scrollWeaponSkinList.UpdateScrollView(_weaponSkinList, defIndex2);
	}

	private void RefreshWeaponSkinColorList()
	{
		_weaponSkinColorList.Clear();
		ModelFacade4Lobby.GetModel<ModelBanPick>().GetSelfRoleSelection(out var roleId, out var _);
		ModelFacade4All.GetModel<ModelRole>().TryGetRole(roleId, out var role);
		int skinId = role.usingWeaponSkin;
		if (scrollWeaponSkinList.selectIndex >= 0)
		{
			skinId = _weaponSkinList.get_Item(scrollWeaponSkinList.selectIndex).Item1;
		}
		ModelSkin model = ModelFacade4All.GetModel<ModelSkin>();
		int usingId = model.GetWeaponSkin(skinId)?.GetWeaponUsingVariantId() ?? 0;
		model.GetSkinVariantList(skinId, ref _weaponSkinColorList);
		int num = ((usingId == 0) ? (-1) : _weaponSkinColorList.FindIndex((WeaponVariantData data) => data.variantId == usingId));
		if (_weaponSkinColorList.Count > 0)
		{
			scrollColorList.UpdateScrollView(_weaponSkinColorList);
			scrollColorList.SetSelect(num);
		}
		UIUtils.SetActive(scrollColorList.gameObject, !_isEditingRoleSkin && _weaponSkinColorList.Count > 0);
	}

	private void OnRoleSkinListEndDrag()
	{
		int centerIndex = scrollRoleSkinList.GetCenterIndex();
		if (centerIndex >= 0 && centerIndex < scrollRoleSkinList.DataCount)
		{
			scrollRoleSkinList.SetSelect(centerIndex);
			(scrollRoleSkinList.GetItem(centerIndex) as AUISelectLoopCell).OnClick();
		}
	}

	private void OnWeaponSkinListEndDrag()
	{
		int centerIndex = scrollWeaponSkinList.GetCenterIndex();
		if (centerIndex >= 0 && centerIndex < scrollWeaponSkinList.DataCount)
		{
			scrollWeaponSkinList.SetSelect(centerIndex);
			(scrollWeaponSkinList.GetItem(centerIndex) as AUISelectLoopCell).OnClick();
		}
	}

	private void OnToggleSwitchSkinListValueChanged(bool isOn)
	{
		_isEditingRoleSkin = isOn;
		SwitchSkinList();
		if (!_isEditingRoleSkin)
		{
			UpdateModel();
		}
	}

	private void SwitchRoleSkinCallback(int preIndex, int newIndex)
	{
		if (preIndex != newIndex && newIndex >= 0)
		{
			scrollRoleSkinList.ForceResetAllCellTransform();
			scrollRoleSkinList.ScrollToCenter(newIndex, playAni: true, update: true);
			UpdateCurrentSkinName();
			UpdateModel();
		}
	}

	private void SwitchWeaponSkinCallback(int preIndex, int newIndex)
	{
		if (preIndex != newIndex && newIndex >= 0)
		{
			scrollWeaponSkinList.ForceResetAllCellTransform();
			scrollWeaponSkinList.ScrollToCenter(newIndex, playAni: true, update: true);
			RefreshWeaponSkinColorList();
			UpdateCurrentSkinName();
			UpdateModel();
		}
	}

	private void SwitchWeaponVariantCallback(int preIndex, int newIndex)
	{
		if (preIndex != newIndex && newIndex >= 0)
		{
			scrollColorList.UpdateData();
			UpdateCurrentSkinName();
			UpdateModel();
		}
	}

	private void OnItemExpiredSignalHandler(RoleExpiredData data)
	{
		UISelectScrollView uISelectScrollView = (_isEditingRoleSkin ? scrollRoleSkinList : scrollWeaponSkinList);
		uISelectScrollView.ForceResetAllCellTransform();
		uISelectScrollView.ScrollToCenter(uISelectScrollView.selectIndex, playAni: false, update: true);
		if (!_isEditingRoleSkin && scrollColorList.gameObject.activeSelf)
		{
			scrollColorList.UpdateData();
		}
	}

	private void UpdateModel()
	{
		ModelFacade4Lobby.GetModel<ModelBanPick>().GetSelfRoleSelection(out var roleId, out var _);
		ModelFacade4All.GetModel<ModelRole>().TryGetRole(roleId, out var role);
		int skinId = role.usingSkin;
		int weaponSkinId = role.usingWeaponSkin;
		if (scrollRoleSkinList.selectIndex >= 0)
		{
			skinId = _roleSkinList.get_Item(scrollRoleSkinList.selectIndex).Item1;
		}
		if (scrollWeaponSkinList.selectIndex >= 0)
		{
			weaponSkinId = _weaponSkinList.get_Item(scrollWeaponSkinList.selectIndex).Item1;
		}
		bool isEditingRoleSkin = _isEditingRoleSkin;
		bool loadWeaponSubpackage = !_isEditingRoleSkin;
		RoleDetailsGoController.Instance.ChangeRoleSkin(roleId, skinId, weaponSkinId, TbFormationCamera.Instance.GetBanPickPreparePhaseCharacterPosData(), OnRoleModelLoaded, isEditingRoleSkin, loadWeaponSubpackage);
	}

	private void OnRoleModelLoaded()
	{
		ModelFacade4Lobby.GetModel<ModelBanPick>().GetSelfRoleSelection(out var roleId, out var _);
		ModelFacade4All.GetModel<ModelRole>().TryGetRole(roleId, out var role);
		ModelSkin model = ModelFacade4All.GetModel<ModelSkin>();
		int num = role.usingWeaponSkin;
		if (scrollWeaponSkinList.selectIndex >= 0)
		{
			num = _weaponSkinList.get_Item(scrollWeaponSkinList.selectIndex).Item1;
		}
		int num2 = model.GetWeaponSkin(num)?.GetWeaponUsingVariantId() ?? 0;
		if (scrollColorList.selectIndex >= 0 && _weaponSkinColorList.Count > 0)
		{
			num2 = _weaponSkinColorList.get_Item(scrollColorList.selectIndex).variantId;
		}
		if (num2 != 0)
		{
			WeaponSkinVariant weaponSkinVariant = PbConfigManager.GetTables().TbWeaponSkinVariant.Get(num2);
			MonoSingleton<LobbyFactory>.Instance.RefreshWeaponSkinVariant(weaponSkinVariant.Subarea.ToArray(), weaponSkinVariant.VariantPlan.ToArray(), RoleDetailsGoController.Instance.GObjInfo.weapon_1, num);
		}
		if (_isEditingRoleSkin)
		{
			RoleDetailsGoController.Instance.PlayRoleTimeline("", hideUI: true, showTimelineScene: false);
			OnCameraStartMove?.Invoke();
			_timelineInterruptedFlag = false;
		}
	}

	private void OnTimelineStop()
	{
		if (MainCamera.inst != null)
		{
			MainCamera.inst.SetLobbyNearClip();
		}
		if (CreateSingleton<MagicaPhysicsManager>.Instance != null)
		{
			CreateSingleton<MagicaPhysicsManager>.Instance.IsActive = true;
		}
		FormationCamera banPickPreparePhaseCameraData = TbFormationCamera.Instance.GetBanPickPreparePhaseCameraData();
		if (_timelineInterruptedFlag)
		{
			_timelineInterruptedFlag = false;
			UIUtils.DoTimelineCamera(banPickPreparePhaseCameraData, null, instant: true);
		}
		else if (RoleDetailsGoController.Instance.HasRoleGObj())
		{
			UIUtils.DoTimelineCamera(banPickPreparePhaseCameraData, RoleDetailsGoController.Instance.GObjInfo, (float f) =>
			{
				if (MainCamera.inst != null)
				{
					MainCamera.inst.SetLobbyNearClip();
				}
			});
		}
		OnCameraStartMove?.Invoke();
	}

	private void OnTimelineInterrupt()
	{
		_timelineInterruptedFlag = true;
	}

	private void OnForceDisableRandomTriggerTimerCallback()
	{
		if (RoleDetailsGoController.Instance.HasRoleGObj())
		{
			LobbyAnimatorState animatorState = RoleDetailsGoController.Instance.GObjInfo.role.animatorState;
			if (animatorState.RandomTrigger)
			{
				animatorState.SetRandomIdleStatus(isRandom: false);
			}
		}
	}

	private void UpdateCurrentSkinName()
	{
		if (_isEditingRoleSkin)
		{
			if (scrollRoleSkinList.selectIndex >= 0)
			{
				Tables tables = PbConfigManager.GetTables();
				int item = _roleSkinList.get_Item(scrollRoleSkinList.selectIndex).Item1;
				RoleSkin roleSkin = tables.TbRoleSkin.Get(item);
				RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(roleSkin.RoleId);
				LocalizationManager.Instance.TryGetLanguage((ulong)roleBaseConfig.Name.GetValueOrDefault(), out var value);
				LocalizationManager.Instance.TryGetLanguage((ulong)roleSkin.Name.GetValueOrDefault(), out var value2);
				string text = value + " " + value2;
				skinName.SetText(text);
			}
			else
			{
				skinName.SetText("");
			}
		}
		else if (scrollWeaponSkinList.selectIndex >= 0)
		{
			Tables tables2 = PbConfigManager.GetTables();
			int item2 = _weaponSkinList.get_Item(scrollWeaponSkinList.selectIndex).Item1;
			WeaponSkin weaponSkin = tables2.TbWeaponSkin.Get(item2);
			WeaponBase weaponBase = tables2.TbWeaponBase.Get(weaponSkin.WeaponId);
			LocalizationManager.Instance.TryGetLanguage((ulong)weaponBase.Name, out var value3);
			LocalizationManager.Instance.TryGetLanguage((ulong)weaponSkin.Name.GetValueOrDefault(), out var value4);
			string text2 = value3 + " " + value4;
			skinName.SetText(text2);
		}
		else
		{
			skinName.SetText("");
		}
	}

	private Vector2 GetRoleSkinItemSize(int index)
	{
		return new Vector2((index == scrollRoleSkinList.selectIndex) ? 200 : 170, 106f);
	}

	private Vector2 GetWeaponSkinItemSize(int index)
	{
		return new Vector2((index == scrollWeaponSkinList.selectIndex) ? 200 : 170, 106f);
	}
}
