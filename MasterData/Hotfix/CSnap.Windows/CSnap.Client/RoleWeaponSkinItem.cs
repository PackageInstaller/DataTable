using System.Collections;
using CSnap.Core;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RoleWeaponSkinItem : AUISelectLoopCell
{
	[SerializeField]
	private bool showRed = true;

	[SerializeField]
	private ItemLabelItemView _labelItem;

	[SerializeField]
	private ItemQualityItemView _qualityItem;

	public MonoRoleWeaponSkinItem _monoData;

	private ModelItem _modelItem;

	private ModelSkin _modelSkin;

	private int _skinId;

	private int _roleId;

	private bool _isRoleSkin;

	private bool _isRedDot;

	private uint _trialTimer;

	public override void OnInitCell()
	{
		base.OnInitCell();
		_monoData = GetComponent<MonoRoleWeaponSkinItem>();
		_monoData.normalRoot.gameObject.SetActive(value: true);
		_monoData.isOnRoot.gameObject.SetActive(value: false);
		_modelSkin = ModelFacade4All.GetModel<ModelSkin>();
		_modelItem = ModelFacade4All.GetModel<ModelItem>();
		Signals.Get<UpdateWeaponSkinAddSignal>().AddListener(OnRefreshUnlock);
		Signals.Get<UpdateSkinRedDotSignal>().AddListener(OnUpdateSkinRedDotSignal);
		if (!showRed)
		{
			UIUtils.SetActive(_monoData.goWeaponSkin, flag: false);
		}
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		Signals.Get<UpdateWeaponSkinAddSignal>().RemoveListener(OnRefreshUnlock);
		DestroyTrialTimer();
		Signals.Get<UpdateSkinRedDotSignal>().RemoveListener(OnUpdateSkinRedDotSignal);
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		DestroyTrialTimer();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		SkinData skinData = (SkinData)dataList.get_Item(index);
		_skinId = skinData.Id;
		_isRoleSkin = skinData.IsRoleSkin;
		_roleId = skinData.roleId;
		ModelRole model = ModelFacade4All.GetModel<ModelRole>();
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_skinId);
		int roleIDByWeaponSkin = _modelSkin.GetRoleIDByWeaponSkin(_skinId);
		bool flag = model.TryGetRole(roleIDByWeaponSkin, out var role);
		bool active = false;
		if (skinData.type == 0)
		{
			active = flag && role.usingWeaponSkin == _skinId;
		}
		else if (skinData.type == 1)
		{
			active = ModelFacade4All.GetModel<ModelPlayer>().UserSkinShow.weaponSkinId == _skinId;
		}
		_monoData.imgSkinOn.gameObject.SetActive(active);
		UIUtils.SetImageAsync(weaponSkin.SIcon, _monoData.rawImgSkinCard);
		_monoData.imgSkinQualityLight.color = UIUtils.GetQualityColor(weaponSkin.Quality);
		ResourceItem resourceItem = new ResourceItem(_skinId, EResourceItemType.WeaponSkin);
		if (_labelItem != null)
		{
			_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Small);
		}
		if (_qualityItem != null)
		{
			_qualityItem.SetQuality(weaponSkin.Quality);
		}
		RefreshUnlock();
		OnSelected(IsSelect);
	}

	private void OnRefreshUnlock(int skinId)
	{
		if (skinId == _skinId)
		{
			RefreshUnlock();
		}
	}

	private void OnUpdateSkinRedDotSignal(int skinId)
	{
		if (skinId == _skinId)
		{
			RefreshRedDot();
		}
	}

	private void RefreshUnlock()
	{
		DestroyTrialTimer();
		_trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTrialTime, 0f, -1, 0.2f);
	}

	private void RefreshRedDot()
	{
		if (showRed)
		{
			_isRedDot = _modelSkin.CheckRoleWeaponIsNew(_skinId);
			_monoData.goWeaponSkin.gameObject.SetActive(_isRedDot);
		}
	}

	public override void OnSelected(bool selected)
	{
		_monoData.isOnRoot.gameObject.SetActive(selected);
		m_btn.interactable = !selected;
		RefreshRedDot();
	}

	public void RefreshTrialTime()
	{
		bool flag = _modelSkin.HasWeaponSkin(_skinId, _roleId);
		UIUtils.SetActive(_monoData.contentLock.gameObject, !flag);
		bool flag2 = false;
		WeaponSkinData weaponSkin = _modelSkin.GetWeaponSkin(_skinId);
		if (flag)
		{
			if (weaponSkin == null)
			{
				flag2 = false;
			}
			flag2 = _modelSkin.IsWeaponSkinInTrial(_skinId);
		}
		UIUtils.SetActive(_monoData.goTrialCard, flag2);
		UIUtils.SetActive(_monoData.goTrailCardInfo, flag2);
		if (flag2)
		{
			bool flag3 = weaponSkin != null && !weaponSkin.isVariantWeapon;
			UIUtils.SetActive(_monoData.txtExpiredTime.gameObject, flag3);
			if (flag3)
			{
				_monoData.txtExpiredTime.SetText(_modelSkin.GetWeaponSkinTrialTime(_skinId));
			}
		}
		else
		{
			DestroyTrialTimer();
		}
	}

	public void DestroyTrialTimer()
	{
		if (_trialTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_trialTimer);
			_trialTimer = 0u;
		}
	}
}
