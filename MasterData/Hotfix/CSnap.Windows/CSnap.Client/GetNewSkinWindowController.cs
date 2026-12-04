#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class GetNewSkinWindowController : AWindowController
{
	private enum StreakKillLanguageID
	{
		Default = 2252,
		DoubleKill = 18032,
		QuadraKill = 18087
	}

	private MonoGetNewSkinWindowController monoData;

	private ModelItem _modelItem;

	private ModelRole _modelRole;

	private ModelSkin _modelSkin;

	private string _subTag;

	private SkinShowData _skinData;

	[SerializeField]
	private ItemLabelItemView _labelItem;

	[SerializeField]
	private SkinQualityItemView _qualityItem;

	private int _roleId;

	private bool _isInTrial;

	private List<RewardData> _listExtraRewards;

	private bool _activelyClose;

	private MonoSubpackageProgress subpackageProgress;

	private string[] _qualityColor = new string[6]
	{
		string.Empty,
		string.Empty,
		string.Empty,
		"5b8eb5",
		"958dff",
		"fffd75"
	};

	protected override void OnOpen()
	{
		subpackageProgress = monoData.SubpackageProgress.GetComponent<MonoSubpackageProgress>();
		subpackageProgress.OnOpen();
		_activelyClose = false;
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
		if (_modelSkin == null)
		{
			_modelSkin = ModelFacade4All.GetModel<ModelSkin>();
		}
		_listExtraRewards = CollectionPool<List<RewardData>, RewardData>.Get();
		Signals.Get<RoleDetailWeaponStreakKillChanged>().AddListener(RefreshCurWeaponKillDesc);
		Signals.Get<RoleUITransparentChanged>().AddListener(SetCanvasGroup);
		Signals.Get<OnSubPackageLoaded>().AddListener(OnRoleAssetLoaded);
		Signals.Get<UpdateRoleSignal>().AddListener(OnUpdateRoleSignal);
		Signals.Get<SubpackageTagCompletedSignal>().AddListener(OnSubpackageTagCompletedSignal);
	}

	protected override void OnClose()
	{
		SetLobbyDecoShow(showDeco: false);
		CollectionPool<List<RewardData>, RewardData>.Release(_listExtraRewards);
		subpackageProgress.OnClose();
		InTransitionBegin = (Action<IUIScreenController>)Delegate.Remove(InTransitionBegin, new Action<IUIScreenController>(ChangeScreenVideo));
		OutTransitionFinished = (Action<IUIScreenController>)Delegate.Remove(OutTransitionFinished, new Action<IUIScreenController>(ChangeScreenVideoBack));
		Signals.Get<RoleDetailWeaponStreakKillChanged>().RemoveListener(RefreshCurWeaponKillDesc);
		Signals.Get<RoleUITransparentChanged>().RemoveListener(SetCanvasGroup);
		Signals.Get<OnSubPackageLoaded>().RemoveListener(OnRoleAssetLoaded);
		Signals.Get<UpdateRoleSignal>().RemoveListener(OnUpdateRoleSignal);
		Signals.Get<SubpackageTagCompletedSignal>().RemoveListener(OnSubpackageTagCompletedSignal);
		if (!_activelyClose)
		{
			_modelItem.ClearAllCache();
		}
	}

	protected override void OnShow()
	{
		InTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(InTransitionBegin, new Action<IUIScreenController>(ChangeScreenVideo));
		OutTransitionFinished = (Action<IUIScreenController>)Delegate.Combine(OutTransitionFinished, new Action<IUIScreenController>(ChangeScreenVideoBack));
		if (Data != null)
		{
			if (_modelItem.TryPopCacheVariantSkinQueue(out var data))
			{
				RefreshUI(data);
			}
		}
		else if (_skinData != null)
		{
			RefreshUI(_skinData);
		}
	}

	private void ChangeScreenVideo(IUIScreenController screen)
	{
		ChangeScreenVideo();
	}

	private void ChangeScreenVideoBack(IUIScreenController screen)
	{
		_modelSkin.ChangeScreenVideo((int)_skinData.SkinType, 0, GetScreenString());
	}

	protected void ChangeScreenVideo()
	{
		_modelSkin.ChangeScreenVideo((int)_skinData.SkinType, _skinData.id, GetScreenString());
		SetLobbyDecoShow(showDeco: true);
	}

	private string GetScreenString()
	{
		if (_skinData.SkinType == NormalSkinType.RoleSkin)
		{
			return "RoleSkinPanelController";
		}
		if (_skinData.SkinType == NormalSkinType.WeaponSkin)
		{
			return "WeaponSkinPanelController";
		}
		return "RoleSkinPanelController";
	}

	private void RefreshUI(SkinShowData data)
	{
		_listExtraRewards.Clear();
		_skinData = data;
		if (Anim != null)
		{
			if (Anim.isPlaying)
			{
				Anim.Stop();
			}
			Anim.Play("Ani_GetNewSkinWindowController_In");
		}
		if (_skinData.SkinType == NormalSkinType.RoleSkin)
		{
			Signals.Get<SceneLightChange>().Dispatch(eLightMode.RoleDetails);
			RefreshRoleSkin();
		}
		else if (_skinData.SkinType == NormalSkinType.WeaponSkin)
		{
			Signals.Get<SceneLightChange>().Dispatch(eLightMode.Weapon_Skin);
			RefreshWeaponSkin();
		}
		else if (_skinData.SkinType == NormalSkinType.AvatarDecoration)
		{
			Signals.Get<SceneLightChange>().Dispatch(eLightMode.RoleDetails);
			RefreshAvatarDecoration();
		}
		if (_roleId != 0)
		{
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(_roleId);
			if (roleBaseConfig != null)
			{
				monoData.txtRoleName.SetTBText(roleBaseConfig.Name);
			}
		}
		RefreshBtn();
		bool flag = !_isInTrial && _skinData.isGet;
		UIUtils.SetActive(monoData.txtGetNewCharacter.gameObject, flag);
		monoData.listRewardList.Clear();
		if (_isInTrial)
		{
			return;
		}
		for (int i = 0; i < _listExtraRewards.Count; i++)
		{
			GetPropRewardItem component = monoData.listRewardList.AddListItem().GetComponent<GetPropRewardItem>();
			if (component != null)
			{
				RewardData rewardData = _listExtraRewards.get_Item(i);
				component.RefreshItemInfo(rewardData.id, rewardData.count, flag);
			}
		}
	}

	private void RefreshRoleSkin()
	{
		UIUtils.SetActive(monoData.btnFunctionName.gameObject, flag: true);
		RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(_skinData.id);
		_roleId = roleSkin.RoleId;
		monoData.txtSkinName.SetTBText(roleSkin.Name);
		SetSkinNameQualityColor(roleSkin.Quality);
		RoleSkinData roleSkinData = _modelSkin.GetRoleSkinData(_skinData.id);
		_isInTrial = roleSkinData.IsInTrial();
		UIUtils.SetActive(monoData.goTrialInfo, _isInTrial);
		if (_isInTrial)
		{
			monoData.txtTrialTime.SetText(roleSkinData.GetAddTimeString());
		}
		monoData.goSkinKillDesc.SetActive(value: false);
		ResourceItem resourceItem = new ResourceItem(_skinData.id, EResourceItemType.RoleSkin);
		if (_labelItem != null)
		{
			_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.All);
		}
		FormationCamera newRoleSkinCameraData = TbFormationCamera.Instance.GetNewRoleSkinCameraData();
		RoleDetailsGoController.Instance.SetCameraPos(newRoleSkinCameraData, 0f);
		FormationCamera newSkinModelData = TbFormationCamera.Instance.GetNewSkinModelData();
		RoleDetailsGoController.Instance.UpdateRolePos(newSkinModelData);
		RoleDetailsGoController.Instance.ChangeRoleSkin(_roleId, _skinData.id, null, () =>
		{
			ChangeScreenVideo();
			RoleDetailsGoController.Instance.PlayRoleTimeline();
		});
		_skinData.isGet = !roleSkinData.isShow;
		RefreshRewardList(_modelSkin.GetSkinItemId(_skinData.id, (int)_skinData.SkinType), roleSkinData.isShow);
		roleSkinData.isShow = true;
		bool flag = _modelRole.TryGetRole(roleSkin.RoleId, out var role) && role.usingSkin == _skinData.id;
		UIUtils.SetActive(monoData.btnFunctionName.gameObject, !flag);
	}

	private void RefreshWeaponSkin()
	{
		UIUtils.SetActive(monoData.btnFunctionName.gameObject, flag: true);
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_skinData.id);
		_roleId = _modelSkin.GetRoleIDByWeaponSkin(_skinData.id);
		monoData.txtSkinName.SetTBText(weaponSkin.Name);
		SetSkinNameQualityColor(weaponSkin.Quality);
		ResourceItem resourceItem = new ResourceItem(_skinData.id, EResourceItemType.WeaponSkin);
		if (_labelItem != null)
		{
			_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.All);
		}
		_isInTrial = _modelSkin.IsWeaponSkinInTrial(_skinData.id, _skinData.variantId);
		UIUtils.SetActive(monoData.goTrialInfo, _isInTrial);
		if (_isInTrial)
		{
			string weaponSkinTrialAddedTime = _modelSkin.GetWeaponSkinTrialAddedTime(_skinData.id, _skinData.variantId);
			monoData.txtTrialTime.SetText(weaponSkinTrialAddedTime);
		}
		FormationCamera newWeaponSkinCameraData = TbFormationCamera.Instance.GetNewWeaponSkinCameraData();
		RoleDetailsGoController.Instance.SetCameraPos(newWeaponSkinCameraData, 0f);
		RoleDetailsGoController.Instance.UpdateWeaponPos(5);
		RoleDetailsGoController.Instance.SetWeaponOffsetPointType(6);
		monoData.goSkinKillDesc.SetActive(value: false);
		RoleDetailsGoController.Instance.GetNewWeaponInfo(weaponSkin.WeaponId, _skinData.id);
		ChangeScreenVideo();
		WeaponSkinData weaponSkin2 = _modelSkin.GetWeaponSkin(_skinData.id);
		if (_skinData.variantId != 0)
		{
			WeaponVariantData skinVariantData = ModelFacade4All.GetModel<ModelSkin>().GetSkinVariantData(_skinData.id, _skinData.variantId);
			RoleDetailsGoController.Instance.RefreshWeaponVariantInfo(skinVariantData);
			WeaponSkinVariantData weaponVariantData = weaponSkin2.GetWeaponVariantData(_skinData.variantId);
			_skinData.isGet = !weaponVariantData.isShow;
			RefreshRewardList(_modelSkin.GetSkinItemId(_skinData.id, (int)_skinData.SkinType, _skinData.variantId), weaponVariantData.isShow);
			weaponVariantData.isShow = true;
		}
		else
		{
			_skinData.isGet = !weaponSkin2.isShow;
			RefreshRewardList(_modelSkin.GetSkinItemId(_skinData.id, (int)_skinData.SkinType, _skinData.variantId), weaponSkin2.isShow);
			weaponSkin2.isShow = true;
		}
		bool flag = _modelRole.TryGetRole(_roleId, out var role) && role.usingWeaponSkin == _skinData.id;
		UIUtils.SetActive(monoData.btnFunctionName.gameObject, !flag);
	}

	private void SetLobbyDecoShow(bool showDeco)
	{
		if (_skinData.SkinType == NormalSkinType.RoleSkin)
		{
			RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(_skinData.id);
			if (roleSkin != null && roleSkin.VideoId != 0)
			{
				showDeco = false;
			}
		}
		else if (_skinData.SkinType == NormalSkinType.WeaponSkin)
		{
			WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_skinData.id);
			if (weaponSkin != null && weaponSkin.VideoId != 0)
			{
				showDeco = false;
			}
		}
		else
		{
			showDeco = false;
		}
		if (showDeco)
		{
			ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabDecoTextShow(E_LobbyScene_Type.Lobby, showNewRole: false, _skinData.SkinType == NormalSkinType.RoleSkin, _skinData.SkinType == NormalSkinType.WeaponSkin);
		}
		else
		{
			ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabDecoTextShow(E_LobbyScene_Type.Lobby, showNewRole: false, showRoleSkin: false, showWeaponSkin: false);
		}
	}

	private void RefreshCurWeaponKillDesc(int streakState)
	{
		monoData.goSkinKillDesc.SetActive(value: true);
		switch (streakState)
		{
		case 0:
			monoData.txtKillDesc.SetText(Util.EnumValue(StreakKillLanguageID.Default));
			break;
		case 1:
			monoData.txtKillDesc.SetText(Util.EnumValue(StreakKillLanguageID.DoubleKill));
			break;
		case 2:
			monoData.txtKillDesc.SetText(Util.EnumValue(StreakKillLanguageID.QuadraKill));
			break;
		}
	}

	private void RefreshAvatarDecoration()
	{
		UIUtils.SetActive(monoData.btnFunctionName.gameObject, flag: false);
		monoData.goSkinKillDesc.SetActive(value: false);
		monoData.goRoleName.SetActive(value: false);
		AvatarDecoration avatarDecoration = PbConfigManager.GetTables().TbAvatarDecoration.Get(_skinData.id);
		monoData.txtSkinName.SetTBText(avatarDecoration.Name);
		SetSkinNameQualityColor(avatarDecoration.Quality);
		ResourceItem resourceItem = new ResourceItem(_skinData.id, EResourceItemType.AvatarDecoration);
		if (_labelItem != null)
		{
			_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.All);
		}
		RoleAvatarDecorationData firstADDataById = ModelFacade4Lobby.GetModel<ModelAvatarDecoration>().GetFirstADDataById(_skinData.id);
		UIUtils.SetActive(monoData.goTrialInfo, flag: false);
		_isInTrial = firstADDataById.IsInTrial();
		UIUtils.SetActive(monoData.goTrialInfo, _isInTrial);
		if (_isInTrial)
		{
			string addTimeString = firstADDataById.GetAddTimeString();
			monoData.txtTrialTime.SetText(addTimeString);
		}
		FormationCamera avatarDecorationCameraPos = TbFormationCamera.Instance.GetAvatarDecorationCameraPos();
		RoleDetailsGoController.Instance.SetCameraPos(avatarDecorationCameraPos, 0f);
		RoleDetailsGoController.Instance.RefreshAvatarDecoration(_skinData.id, avatarDecoration.DefaultLocation);
		_skinData.isGet = !firstADDataById.isShow;
		RefreshRewardList(avatarDecoration.ObtainId, firstADDataById.isShow);
		firstADDataById.isShow = false;
	}

	private void RefreshRewardList(int itemId, bool isShow)
	{
		_listExtraRewards.Clear();
		if (itemId == 0)
		{
			return;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase != null)
		{
			if (!isShow && itemsBase.Associateditem != null && itemsBase.Associateditem.Count >= 2)
			{
				_listExtraRewards.Add(new RewardData((uint)itemsBase.Associateditem.get_Item(0), itemsBase.Associateditem.get_Item(1)));
			}
			if (isShow && itemsBase.Transform != null && itemsBase.Transform.Count >= 2)
			{
				_listExtraRewards.Add(new RewardData((uint)itemsBase.Transform.get_Item(0), itemsBase.Transform.get_Item(1)));
			}
		}
	}

	private void SetSkinNameQualityColor(int quality)
	{
		if (quality >= _qualityColor.Length)
		{
			CSnapLogInstance.Error("quality too high");
			return;
		}
		if (string.IsNullOrEmpty(_qualityColor[quality]))
		{
			CSnapLogInstance.Error("quality not exist");
			return;
		}
		if (_qualityItem != null)
		{
			_qualityItem.SetQuality(quality);
		}
		UIUtils.SetActive(monoData.goFxGolden, quality == 2);
		UIUtils.SetActive(monoData.goFxB, quality == 3);
		UIUtils.SetActive(monoData.goFxP, quality == 4);
		UIUtils.SetActive(monoData.goFxGreen, quality == 5);
	}

	private void RefreshBtn()
	{
		if (_modelRole.TryGetRole(_roleId, out var _))
		{
			monoData.txtFunctionName.SetText(337uL);
		}
		else
		{
			monoData.txtFunctionName.SetText(340uL);
		}
	}

	private void OnUpdateRoleSignal()
	{
		RefreshBtn();
	}

	private void OnBtnConfirmClick()
	{
		if (!_modelItem.TryPopCacheVariantSkinQueue(out var data))
		{
			_activelyClose = true;
			CloseUI();
			SetLobbyDecoShow(showDeco: false);
			_modelItem.ClearShowCacheSkinQueue();
			_modelItem.ResetQueuePopShowDiry();
		}
		else
		{
			RefreshUI(data);
		}
	}

	private void OnBtnFunctionNameClick()
	{
		ModelSkin model = ModelFacade4All.GetModel<ModelSkin>();
		if (_roleId == 0)
		{
			return;
		}
		if (_modelRole.TryGetRole(_roleId, out var _))
		{
			if (_skinData.SkinType == NormalSkinType.RoleSkin)
			{
				model.On_CS_SwitchRoleSkin(_roleId, _skinData.id);
			}
			else
			{
				model.On_CS_SwitchWeaponSkin(_roleId, _skinData.id);
				if (_skinData.variantId > 0)
				{
					WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_skinData.id);
					WeaponSkinVariant weaponSkinVariant = PbConfigManager.GetTables().TbWeaponSkinVariant.Get(_skinData.variantId);
					model.On_CS_UseVariantWeaponSkin(weaponSkin.ResourceId, _skinData.variantIdx, weaponSkinVariant.Type);
				}
			}
			OnBtnConfirmClick();
		}
		else
		{
			UISkinData uISkinData = new UISkinData();
			uISkinData.roleId = _roleId;
			uISkinData.skinId = _skinData.id;
			uISkinData.uiType = ((_skinData.SkinType != NormalSkinType.RoleSkin) ? 1 : 0);
			uISkinData.entry = 1;
			MonoSingleton<UIViewManager>.Instance.OpenScreen("SkinOtherJumpWindowController", uISkinData);
		}
	}

	private void OnBtnShareClick()
	{
		NormalSkinType skinType = _skinData.SkinType;
		ShareDataAnalyticsType shareDataAnalyticsType;
		string contentId;
		if (skinType == NormalSkinType.RoleSkin || skinType == NormalSkinType.AvatarDecoration)
		{
			shareDataAnalyticsType = ShareDataAnalyticsType.CharacterSkin;
			contentId = _roleId.ToString();
		}
		else
		{
			shareDataAnalyticsType = ShareDataAnalyticsType.WeaponSkin;
			contentId = _roleId.ToString();
		}
		ShareManager.OpenSharePanel(shareDataAnalyticsType, contentId);
	}

	private void OnBtnSkipAllClick()
	{
		_modelItem.JumpAllImportantItemShow();
		_activelyClose = true;
		SetLobbyDecoShow(showDeco: false);
		ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabDecoTextShow(E_LobbyScene_Type.Lobby, showNewRole: false, showRoleSkin: false, showWeaponSkin: false);
		CloseUI();
		_modelItem.ResetQueuePopShowDiry();
	}

	private void OnRoleAssetLoaded(string subTag)
	{
		ChangeScreenVideo();
	}

	private void OnSubpackageTagCompletedSignal(string tag)
	{
		if (_skinData.SkinType == NormalSkinType.AvatarDecoration)
		{
			AvatarDecoration avatarDecoration = PbConfigManager.GetTables().TbAvatarDecoration.Get(_skinData.id);
			RoleDetailsGoController.Instance.RefreshAvatarDecoration(_skinData.id, avatarDecoration.DefaultLocation);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoGetNewSkinWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
		monoData.btnFunctionName.onClick.AddListener(OnBtnFunctionNameClick);
		monoData.btnShare.onClick.AddListener(OnBtnShareClick);
		monoData.btnSkipAll.onClick.AddListener(OnBtnSkipAllClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
		monoData.btnFunctionName.onClick.RemoveListener(OnBtnFunctionNameClick);
		monoData.btnShare.onClick.RemoveListener(OnBtnShareClick);
		monoData.btnSkipAll.onClick.RemoveListener(OnBtnSkipAllClick);
	}
}
