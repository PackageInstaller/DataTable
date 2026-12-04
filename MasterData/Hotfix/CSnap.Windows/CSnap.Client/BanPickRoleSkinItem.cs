using System.Collections;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BanPickRoleSkinItem : AUISelectLoopCell
{
	private MonoBanPickRoleSkinItem monoData;

	private int _skinId;

	private bool _isRoleSkin;

	[SerializeField]
	private RectTransform root;

	[SerializeField]
	private ItemLabelItemView _labelItem;

	[SerializeField]
	private ItemQualityItemView _qualityItem;

	public override void OnInitCell()
	{
		monoData = GetComponent<MonoBanPickRoleSkinItem>();
	}

	public override void OnReleaseCell()
	{
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (dataList.Count != 0)
		{
			(_skinId, _isRoleSkin) = ((int, bool))dataList.get_Item(index);
			SetIcon();
			UIUtils.SetActive(monoData.goSelect, IsSelect);
			GetLocked(out var locked, out var isInTrial);
			UIUtils.SetActive(monoData.goLock, locked);
			UIUtils.SetActive(monoData.goTrial, isInTrial);
			root.offsetMax = new Vector2(0f, IsSelect ? 5 : 0);
			root.offsetMin = new Vector2(0f, IsSelect ? (-15) : 0);
			OnSelected(IsSelect);
		}
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		m_btn.interactable = !isSelect;
	}

	public override void OnClick()
	{
		GetLocked(out var locked, out var _);
		if (!locked)
		{
			ModelFacade4Lobby.GetModel<ModelBanPick>().GetSelfRoleSelection(out var roleId, out var _);
			ModelSkin model = ModelFacade4All.GetModel<ModelSkin>();
			if (_isRoleSkin)
			{
				model.On_CS_SwitchRoleSkin(roleId, _skinId);
			}
			else
			{
				model.On_CS_SwitchWeaponSkin(roleId, _skinId);
			}
		}
	}

	private void GetLocked(out bool locked, out bool isInTrial)
	{
		ModelBanPick model = ModelFacade4Lobby.GetModel<ModelBanPick>();
		bool flag = (_isRoleSkin ? model.GetRoleSkinAvailable(_skinId, out isInTrial) : model.GetWeaponSkinAvailable(_skinId, out isInTrial));
		locked = !flag;
	}

	private void SetIcon()
	{
		int num = 0;
		if (_isRoleSkin)
		{
			RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(_skinId);
			UIUtils.SetImageAsync(PbConfigManager.GetTables().TbRoleAvatar.Get(roleSkin.AvatarId).RoleCard, monoData.rawImgIcon);
			num = roleSkin.Quality;
		}
		else
		{
			WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_skinId);
			UIUtils.SetImageAsync(weaponSkin.SIcon, monoData.rawImgIcon);
			num = weaponSkin.Quality;
		}
		ResourceItem resourceItem = new ResourceItem(_skinId, _isRoleSkin ? EResourceItemType.RoleSkin : EResourceItemType.WeaponSkin);
		if (_labelItem != null)
		{
			_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Small);
		}
		if (_qualityItem != null)
		{
			_qualityItem.SetQuality(num);
		}
	}
}
