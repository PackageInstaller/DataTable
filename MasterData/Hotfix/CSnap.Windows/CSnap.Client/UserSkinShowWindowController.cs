using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class UserSkinShowWindowController : AWindowController
{
	private MonoUserSkinShowWindowController monoData;

	private MonoSubpackageProgress subpackageProgress;

	protected string _subTag;

	[SerializeField]
	private ItemLabelItemView _labelItem;

	private ModelPlayer _modelPlayer;

	private ModelRole _modelRole;

	private ModelSkin _modelSkin;

	private List<RoleSort> _listRoleSort;

	private List<WeaponVariantData> _listWeaponVariant;

	private List<SortSkinData> _listSkinSort;

	private List<SkinData> _listSkinData;

	private List<CommonTabData> _listLeftTap;

	private int _roleSkinType;

	private RoleSortOrder _roleSortType;

	private int _roleIndex;

	private int _roleId;

	private int _roleSkinIndex;

	private int _roleSkinId;

	private int _weaponSkinIndex;

	private int _weaponSkinId;

	private int _weaponSkinVariantIndex;

	private int _weaponSkinVariantId;

	private LobbyWeaponGObjInfo _weaonGObjInfo;

	protected override void OnOpen()
	{
		subpackageProgress = monoData.SubpackageProgress.GetComponent<MonoSubpackageProgress>();
		subpackageProgress.OnOpen();
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		_modelRole = ModelFacade4All.GetModel<ModelRole>();
		_modelSkin = ModelFacade4All.GetModel<ModelSkin>();
		_listRoleSort = CollectionPool<List<RoleSort>, RoleSort>.Get();
		_listWeaponVariant = CollectionPool<List<WeaponVariantData>, WeaponVariantData>.Get();
		_listSkinSort = CollectionPool<List<SortSkinData>, SortSkinData>.Get();
		_listSkinData = CollectionPool<List<SkinData>, SkinData>.Get();
		_listLeftTap = CollectionPool<List<CommonTabData>, CommonTabData>.Get();
		Signals.Get<UserInfoRoleSkinShowChangeSignal>().AddListener(OnUserInfoRoleSkinShowChangeSignal);
	}

	protected override void OnClose()
	{
		subpackageProgress.OnClose();
		if (_listRoleSort != null)
		{
			CollectionPool<List<RoleSort>, RoleSort>.Release(_listRoleSort);
			_listRoleSort = null;
		}
		if (_listWeaponVariant != null)
		{
			CollectionPool<List<WeaponVariantData>, WeaponVariantData>.Release(_listWeaponVariant);
			_listWeaponVariant = null;
		}
		if (_listSkinSort != null)
		{
			CollectionPool<List<SortSkinData>, SortSkinData>.Release(_listSkinSort);
			_listSkinSort = null;
		}
		if (_listSkinData != null)
		{
			CollectionPool<List<SkinData>, SkinData>.Release(_listSkinData);
			_listSkinData = null;
		}
		if (_listLeftTap != null)
		{
			foreach (CommonTabData item in _listLeftTap)
			{
				GenericPool<CommonTabData>.Release(item);
			}
			CollectionPool<List<CommonTabData>, CommonTabData>.Release(_listLeftTap);
			_listLeftTap = null;
		}
		Signals.Get<UserInfoRoleSkinShowChangeSignal>().RemoveListener(OnUserInfoRoleSkinShowChangeSignal);
	}

	protected override void OnReset()
	{
		_roleId = _modelPlayer.UserSkinShow.RoleId;
		monoData.ComTitleBar.SetTitle(166712);
		RefreshRoleList();
		RefreshLeftTap();
		UIUtils.DoCamera(TbFormationCamera.Instance.GetUserSkinShowCameraData());
		RoleDetailsGoController.Instance.SetRotEnable(bValue: true);
	}

	private void RefreshRoleList()
	{
		monoData.btnAscending.gameObject.SetActive(_roleSortType == RoleSortOrder.Descending);
		monoData.btnDescending.gameObject.SetActive(_roleSortType == RoleSortOrder.Ascending);
		_listRoleSort.Clear();
		_modelRole.GetOwnedRoleList_ByGetTime(ref _listRoleSort, _roleSortType == RoleSortOrder.Ascending);
		_roleIndex = Mathf.Max(0, _listRoleSort.FindIndex((RoleSort sort) => sort.id == _roleId));
		monoData.scrollFoldList.ClearSelect();
		monoData.scrollFoldList.Clear();
		monoData.scrollFoldList.SetSelectChangeCallback(OnRoleSelectChange);
		monoData.scrollFoldList.UpdateScrollView(_listRoleSort, _roleIndex);
	}

	private void OnRoleSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex < 0 || newIndex >= _listRoleSort.Count)
		{
			return;
		}
		RoleSort roleSort = _listRoleSort.get_Item(newIndex);
		_roleId = roleSort.id;
		RoleSkinShow userSkinShow = _modelPlayer.UserSkinShow;
		RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(userSkinShow.roleSkinId);
		if (roleSkin == null || roleSkin.RoleId != _roleId)
		{
			RoleDetailsGoController.Instance.ChangeRoleSkin(_roleId, 0, 0, TbFormationCamera.Instance.GetUserSkinShowRolePos(), () =>
			{
				LobbyMemberGObjInfo gObjInfo = RoleDetailsGoController.Instance.GObjInfo;
				_roleSkinId = gObjInfo.role.roleSkinId;
				_weaponSkinId = gObjInfo.weapon_1.weaponSkinId;
				_weaponSkinVariantId = gObjInfo.weapon_1.weaponVariantId;
				RefreshSkinType(_roleSkinType);
				RoleDetailsGoController.Instance.GObjInfo.SetADShow(isShow: false);
			});
		}
		else
		{
			_roleSkinId = userSkinShow.roleSkinId;
			_weaponSkinId = userSkinShow.weaponSkinId;
			_weaponSkinVariantId = userSkinShow.weaponVariantId;
			RoleDetailsGoController.Instance.ChangeRoleSkin(_roleId, _roleSkinId, _weaponSkinId, TbFormationCamera.Instance.GetUserSkinShowRolePos(), () =>
			{
				RefreshSkinType(_roleSkinType);
				RoleDetailsGoController.Instance.GObjInfo.SetADShow(isShow: false);
			});
		}
	}

	private void RefreshLeftTap()
	{
		if (_listLeftTap.Count == 0)
		{
			CommonTabData commonTabData = GenericPool<CommonTabData>.Get();
			commonTabData.SetBaseInfo(0, 0uL, 2405);
			_listLeftTap.Add(commonTabData);
			CommonTabData commonTabData2 = GenericPool<CommonTabData>.Get();
			commonTabData2.SetBaseInfo(1, 0uL, 2406);
			_listLeftTap.Add(commonTabData2);
		}
		monoData.scrollCircleTab.ClearSelect();
		monoData.scrollCircleTab.Clear();
		monoData.scrollCircleTab.SetSelectChangeCallback(OnSkinTypeSelectChange);
		monoData.scrollCircleTab.UpdateScrollView(_listLeftTap, _roleSkinType);
	}

	private void OnSkinTypeSelectChange(int oldIndex, int newIndex)
	{
		_roleSkinType = newIndex;
		RefreshSkinType(newIndex);
	}

	private void RefreshSkinType(int type)
	{
		switch (type)
		{
		case 0:
			monoData.scrollListRoleSkin.gameObject.SetActive(value: true);
			monoData.scrollListWeaponSkin.gameObject.SetActive(value: false);
			monoData.goColorSkin.gameObject.SetActive(value: false);
			RefreshRoleSkin();
			break;
		case 1:
			monoData.scrollListRoleSkin.gameObject.SetActive(value: false);
			monoData.scrollListWeaponSkin.gameObject.SetActive(value: true);
			RefreshWeaponSkin();
			break;
		}
	}

	private void RefreshRoleSkin()
	{
		_listSkinSort.Clear();
		_listSkinData.Clear();
		_listSkinSort = _modelSkin.GetRoleSkinList(_roleId);
		foreach (SortSkinData item2 in _listSkinSort)
		{
			SkinData item = new SkinData(item2.skinId, isRoleSkin: true, _roleId, 1);
			_listSkinData.Add(item);
		}
		_roleSkinIndex = Mathf.Max(0, _listSkinData.FindIndex((SkinData skinData) => skinData.Id == _roleSkinId));
		monoData.scrollListRoleSkin.ClearSelect();
		monoData.scrollListRoleSkin.Clear();
		monoData.scrollListRoleSkin.SetSelectChangeCallback(OnRoleSkinSelectChange);
		monoData.scrollListRoleSkin.UpdateScrollView(_listSkinData, _roleSkinIndex);
	}

	private void OnRoleSkinSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && newIndex < _listSkinData.Count)
		{
			SkinData skinData = _listSkinData.get_Item(newIndex);
			_roleSkinIndex = newIndex;
			_roleSkinId = skinData.Id;
			RoleDetailsGoController.Instance.ChangeRoleShowSkin(_roleId, _roleSkinId, TbFormationCamera.Instance.GetUserSkinShowRolePos(), () =>
			{
				RoleDetailsGoController.Instance.GObjInfo.SetADShow(isShow: false);
			});
			RefreshButton();
			ResourceItem resourceItem = new ResourceItem(_roleSkinId, EResourceItemType.RoleSkin);
			if (_labelItem != null)
			{
				_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
			}
		}
	}

	private void RefreshWeaponSkin()
	{
		_listSkinSort.Clear();
		_listSkinData.Clear();
		_listSkinSort = _modelSkin.GetWeaponSkinList(_roleId);
		foreach (SortSkinData item2 in _listSkinSort)
		{
			SkinData item = new SkinData(item2.skinId, isRoleSkin: false, _roleId, 1);
			_listSkinData.Add(item);
		}
		_weaponSkinIndex = Mathf.Max(0, _listSkinSort.FindIndex((SortSkinData skinData) => skinData.skinId == _weaponSkinId));
		monoData.scrollListWeaponSkin.ClearSelect();
		monoData.scrollListWeaponSkin.Clear();
		monoData.scrollListWeaponSkin.SetSelectChangeCallback(OnWeaponSkinSelectChange);
		monoData.scrollListWeaponSkin.UpdateScrollView(_listSkinData, _weaponSkinIndex);
	}

	private void OnWeaponSkinSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex < 0 || newIndex >= _listSkinData.Count)
		{
			return;
		}
		SkinData skinData = _listSkinData.get_Item(newIndex);
		_weaponSkinIndex = newIndex;
		if (_weaponSkinId != skinData.Id)
		{
			_weaponSkinId = skinData.Id;
			RoleDetailsGoController.Instance.ChangeWeaponShowSkin(_weaponSkinId, RefreshSkinColor);
			RefreshButton();
			ResourceItem resourceItem = new ResourceItem(_weaponSkinId, EResourceItemType.WeaponSkin);
			if (_labelItem != null)
			{
				_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
			}
		}
	}

	private void RefreshSkinColor(LobbyWeaponGObjInfo weaponGObjInfo)
	{
		RoleDetailsGoController.Instance.GObjInfo.SetADShow(isShow: false);
		_weaonGObjInfo = weaponGObjInfo;
		_weaponSkinVariantId = 0;
		_listWeaponVariant.Clear();
		_modelSkin.GetSkinVariantList(_weaponSkinId, ref _listWeaponVariant);
		if (_listWeaponVariant.Count == 0)
		{
			monoData.goColorSkin.SetActive(value: false);
			return;
		}
		monoData.goColorSkin.SetActive(value: true);
		WeaponSkinData weaponSkin = _modelSkin.GetWeaponSkin(_weaponSkinId);
		_weaponSkinVariantIndex = 0;
		if (_modelRole.TryGetRole(_roleId, out var _) && weaponSkin != null && _modelPlayer.UserSkinShow.weaponSkinId == _weaponSkinId)
		{
			int weaponVariantId = _modelPlayer.UserSkinShow.weaponVariantId;
			for (int i = 0; i < _listWeaponVariant.Count; i++)
			{
				if (weaponVariantId > 0 && _listWeaponVariant.get_Item(i).variantId == weaponVariantId)
				{
					_weaponSkinVariantIndex = i;
				}
			}
		}
		monoData.scrollSkinColorList.ClearSelect();
		monoData.scrollSkinColorList.Clear();
		monoData.scrollSkinColorList.SetSelectChangeCallback(OnWeaponVariantSelectChange);
		monoData.scrollSkinColorList.UpdateScrollView(_listWeaponVariant, _weaponSkinVariantIndex);
	}

	private void OnWeaponVariantSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && newIndex < _listWeaponVariant.Count)
		{
			_weaponSkinVariantIndex = newIndex;
			WeaponVariantData weaponVariantData = _listWeaponVariant.get_Item(newIndex);
			_weaponSkinVariantId = weaponVariantData.variantId;
			WeaponSkinVariant tbVariant = weaponVariantData.tbVariant;
			MonoSingleton<LobbyFactory>.Instance.RefreshWeaponSkinVariant(tbVariant.Subarea.ToArray(), tbVariant.VariantPlan.ToArray(), _weaonGObjInfo, _weaponSkinId);
			RefreshButton();
		}
	}

	private void RefreshButton()
	{
		RoleSkinShow userSkinShow = _modelPlayer.UserSkinShow;
		bool flag = userSkinShow.roleSkinId != _roleSkinId || userSkinShow.weaponSkinId != _weaponSkinId || userSkinShow.weaponVariantId != _weaponSkinVariantId;
		monoData.goEquip.SetActive(flag);
		monoData.goEquiped.SetActive(!flag);
	}

	private void RefreshSubpackageDownload()
	{
		if (!AssetManagerSetting.LoadSetting().IsUseSubpackage())
		{
			return;
		}
		if (_roleSkinType == 0)
		{
			RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(_roleSkinId);
			if (roleSkin != null)
			{
				RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleSkin.AvatarId);
				_subTag = AssetBundleManager.GetSubpackageTag(roleAvatarConfig.Lobbyassetname);
			}
		}
		else if (_roleSkinType == 1)
		{
			WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_weaponSkinId);
			_subTag = AssetBundleManager.GetSubpackageTag(weaponSkin.WeaponName);
		}
	}

	private void OnUserInfoRoleSkinShowChangeSignal()
	{
		RefreshRoleList();
		MonoSingleton<UIViewManager>.Instance.ShowMessageTips(3515uL);
	}

	private void OnBtnAscendingClick()
	{
		_roleSortType = RoleSortOrder.Ascending;
		RefreshRoleList();
	}

	private void OnBtnDescendingClick()
	{
		_roleSortType = RoleSortOrder.Descending;
		RefreshRoleList();
	}

	private void OnBtnEquipClick()
	{
		_modelPlayer.CS_TakeOnRoleSkinShow(0, _roleSkinId, _weaponSkinId, _weaponSkinVariantId);
	}

	private void OnBtnReplaceClick()
	{
	}

	private void OnBtnGoToObtainClick()
	{
	}

	private void OnBtnGoShopByRoleClick()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoUserSkinShowWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnAscending.onClick.AddListener(OnBtnAscendingClick);
		monoData.btnDescending.onClick.AddListener(OnBtnDescendingClick);
		monoData.btnEquip.onClick.AddListener(OnBtnEquipClick);
		monoData.btnReplace.onClick.AddListener(OnBtnReplaceClick);
		monoData.btnGoToObtain.onClick.AddListener(OnBtnGoToObtainClick);
		monoData.btnGoShopByRole.onClick.AddListener(OnBtnGoShopByRoleClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnAscending.onClick.RemoveListener(OnBtnAscendingClick);
		monoData.btnDescending.onClick.RemoveListener(OnBtnDescendingClick);
		monoData.btnEquip.onClick.RemoveListener(OnBtnEquipClick);
		monoData.btnReplace.onClick.RemoveListener(OnBtnReplaceClick);
		monoData.btnGoToObtain.onClick.RemoveListener(OnBtnGoToObtainClick);
		monoData.btnGoShopByRole.onClick.RemoveListener(OnBtnGoShopByRoleClick);
	}
}
