using System.Collections;
using Model;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class RoleSkinRewardItem : AUISelectLoopCell
{
	public MonoRoleSkinRewardItem _monoData;

	private ModelItem _modelItem;

	private ModelSkin _modelSkin;

	private int itemId;

	private bool _isRoleSkin;

	private bool _isRedDot;

	private string _subTag;

	public bool isGet;

	public override void OnInitCell()
	{
		base.OnInitCell();
		_monoData = GetComponent<MonoRoleSkinRewardItem>();
		_monoData.goNormalRoot.gameObject.SetActive(value: true);
		_monoData.goIsOnRoot.gameObject.SetActive(value: false);
		_modelSkin = ModelFacade4All.GetModel<ModelSkin>();
		_modelItem = ModelFacade4All.GetModel<ModelItem>();
		Signals.Get<UpdateWeaponSkinAddSignal>().AddListener(OnRefreshUnlock);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		Signals.Get<UpdateWeaponSkinAddSignal>().RemoveListener(OnRefreshUnlock);
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		RewardData rewardData = (RewardData)dataList.get_Item(index);
		itemId = (int)rewardData.id;
		isGet = rewardData.isGet;
		ModelFacade4All.GetModel<ModelItem>();
		ModelSkin model = ModelFacade4All.GetModel<ModelSkin>();
		Tables tables = PbConfigManager.GetTables();
		ItemsBase itemsBase = tables.TbItemsBase.Get(itemId);
		switch (itemsBase.Type)
		{
		case 100:
		case 105:
		{
			RoleSkin roleSkin = tables.TbRoleSkin.Get(itemsBase.Param1);
			RoleBaseConfig roleBaseConfig2 = tables.TbRoleBase.Get(roleSkin.RoleId);
			RoleAvatarConfig roleAvatarConfig = tables.TbRoleAvatar.Get(roleSkin.AvatarId);
			_monoData.txtRoleName.text = UIUtils.GetLanguageText(roleBaseConfig2.Name);
			if (isGet)
			{
				_monoData.txtSkinName.text = UIUtils.GetLanguageText(506);
				UIUtils.SetImageColor(_monoData.imgSkinNameBg, "F85023");
			}
			else
			{
				_monoData.txtSkinName.text = UIUtils.GetLanguageText(roleSkin.Name);
				UIUtils.SetImageColor(_monoData.imgSkinNameBg, "000000");
			}
			UIUtils.SetImageAsync(roleAvatarConfig.RoleCard, _monoData.rawImgSkinCard);
			_monoData.imgSkinQualityLine.color = UIUtils.GetQualityColor(itemsBase.Quality);
			break;
		}
		case 106:
		{
			WeaponSkin weaponSkin = tables.TbWeaponSkin.Get(itemsBase.Param1);
			int roleIDByWeaponSkin = model.GetRoleIDByWeaponSkin(itemsBase.Param1);
			RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(roleIDByWeaponSkin);
			_monoData.txtRoleName.text = UIUtils.GetLanguageText(roleBaseConfig.Name);
			if (isGet)
			{
				_monoData.txtSkinName.text = UIUtils.GetLanguageText(506);
			}
			else
			{
				_monoData.txtSkinName.text = UIUtils.GetLanguageText(weaponSkin.Name);
			}
			_monoData.rawImgSkinBg.texture = AssetFacade4Lobby.LoadAsset<Texture>(weaponSkin.CardImage);
			UIUtils.SetImageAsync(weaponSkin.LIcon, _monoData.rawImgSkinCard);
			_monoData.imgSkinQualityLine.color = UIUtils.GetQualityColor(weaponSkin.Quality);
			break;
		}
		default:
		{
			ItemsBase itemsBase2 = tables.TbItemsBase.Get(itemId);
			_monoData.txtSkinName.text = UIUtils.GetLanguageText(itemsBase2.Name);
			UIUtils.SetImageAsync(itemsBase2.Icon, _monoData.rawImgSkinCard);
			_monoData.imgSkinQualityLine.color = UIUtils.GetQualityColor(itemsBase2.Quality);
			break;
		}
		}
		RefreshUnlock();
		_monoData.goIsOnRoot.gameObject.SetActive(IsSelect);
	}

	private void OnRefreshUnlock(int skinId)
	{
		if (skinId == itemId)
		{
			RefreshUnlock();
		}
	}

	private void RefreshUnlock()
	{
	}

	public override void OnSelected(bool selected)
	{
		_monoData.goIsOnRoot.gameObject.SetActive(selected);
	}
}
