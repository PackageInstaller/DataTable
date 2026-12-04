using System.Collections;
using CSnap.Core;
using Model;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class RoleSkinItemView : AUISelectLoopCell
{
	[SerializeField]
	private bool showRed = true;

	[SerializeField]
	private ItemLabelItemView _labelItem;

	[SerializeField]
	private ItemQualityItemView _qualityItem;

	public MonoRoleSkinItem _monoData;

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
		_monoData = GetComponent<MonoRoleSkinItem>();
		_monoData.normalRoot.gameObject.SetActive(value: true);
		_monoData.isOnRoot.gameObject.SetActive(value: false);
		_modelSkin = ModelFacade4All.GetModel<ModelSkin>();
		_modelItem = ModelFacade4All.GetModel<ModelItem>();
		Signals.Get<UpdateWeaponSkinAddSignal>().AddListener(OnRefreshUnlcok);
		Signals.Get<UpdateSkinRedDotSignal>().AddListener(OnUpdateSkinRedDotSignal);
		if (!showRed)
		{
			UIUtils.SetActive(_monoData.goRedDot, flag: false);
		}
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		Signals.Get<UpdateWeaponSkinAddSignal>().RemoveListener(OnRefreshUnlcok);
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
		Tables tables = PbConfigManager.GetTables();
		RoleSkin roleSkin = tables.TbRoleSkin.Get(_skinId);
		RoleAvatarConfig roleAvatarConfig = tables.TbRoleAvatar.Get(roleSkin.AvatarId);
		bool flag = model.TryGetRole(roleSkin.RoleId, out var role);
		bool active = false;
		if (skinData.type == 0)
		{
			active = flag && role.usingSkin == _skinId;
		}
		else if (skinData.type == 1)
		{
			active = ModelFacade4All.GetModel<ModelPlayer>().UserSkinShow.roleSkinId == _skinId;
		}
		_monoData.imgSkinOn.gameObject.SetActive(active);
		string path = "Assets/GameRes/UI/Lobby/Image/Image512/Role/Img_Role_Frm_Bg1.png";
		if (roleSkin.CardImage.Equals(""))
		{
			UIUtils.SetImageAsync(path, _monoData.rawImgSkinBg);
		}
		else
		{
			UIUtils.SetImageAsync(roleAvatarConfig.RoleCard, _monoData.rawImgSkinBg);
		}
		UIUtils.SetImageAsync(roleAvatarConfig.RoleCard, _monoData.rawImgSkinCard);
		_monoData.imgSkinQualityLine.color = UIUtils.GetQualityColor(roleSkin.Quality);
		ResourceItem resourceItem = new ResourceItem(_skinId, EResourceItemType.RoleSkin);
		if (_labelItem != null)
		{
			_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Small);
		}
		if (_qualityItem != null)
		{
			_qualityItem.SetQuality(roleSkin.Quality);
		}
		RefreshUnlock();
		OnSelected(IsSelect);
	}

	private void OnRefreshUnlcok(int skinId)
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
			_isRedDot = _modelSkin.CheckRoleSkinIsNew(_skinId);
			_monoData.goRedDot.gameObject.SetActive(_isRedDot);
		}
	}

	public override void OnSelected(bool selected)
	{
		if (!(_monoData == null))
		{
			_monoData.isOnRoot.gameObject.SetActive(selected);
			if (m_btn != null)
			{
				m_btn.interactable = !selected;
			}
			RefreshRedDot();
		}
	}

	public void RefreshTrialTime()
	{
		bool flag = _modelSkin.HasRoleSkin(_skinId, _roleId);
		UIUtils.SetActive(_monoData.contentLock.gameObject, !flag);
		bool flag2 = false;
		RoleSkinData roleSkinData = _modelSkin.GetRoleSkinData(_skinId);
		if (flag)
		{
			if (roleSkinData == null)
			{
				flag2 = false;
			}
			flag2 = roleSkinData.IsInTrial();
		}
		UIUtils.SetActive(_monoData.goTrialCard, flag2);
		UIUtils.SetActive(_monoData.goTrialCardInfo, flag2);
		if (flag2)
		{
			_monoData.txtExpiredTime.SetText(roleSkinData.GetTrialTime());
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
