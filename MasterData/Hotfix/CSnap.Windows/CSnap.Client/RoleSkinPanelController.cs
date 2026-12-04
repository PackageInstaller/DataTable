#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RoleSkinPanelController : SkinMainPanelController
{
	private MonoRoleSkinPanelController monoData;

	private MonoSubpackageProgress subpackageProgress;

	protected override void OnOpen()
	{
		base.OnOpen();
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.RoleDetails);
		UIUtils.SetActive(monoData.btnDoubleClick.gameObject, flag: false);
		Signals.Get<SetRoleSkinUIShow>().AddListener(OnAnimStop);
		subpackageProgress.OnOpen();
	}

	protected override void OnReset()
	{
		base.OnReset();
		Signals.Get<SwitchRoleSkinSignal>().AddListener(OnSwitchRoleSkinSignal);
		UIButton btnDoubleClick = monoData.btnDoubleClick;
		btnDoubleClick.doubleClickCb = (Action)Delegate.Combine(btnDoubleClick.doubleClickCb, new Action(OnBtnDoubleClick));
		UIUtils.SetActive(monoData.btnChangeLoad.gameObject, flag: false);
	}

	protected override void OnClose()
	{
		UIButton btnDoubleClick = monoData.btnDoubleClick;
		btnDoubleClick.doubleClickCb = (Action)Delegate.Remove(btnDoubleClick.doubleClickCb, new Action(OnBtnDoubleClick));
		Signals.Get<SetRoleSkinUIShow>().RemoveListener(OnAnimStop);
		Signals.Get<SwitchRoleSkinSignal>().RemoveListener(OnSwitchRoleSkinSignal);
		base.OnClose();
		subpackageProgress.OnClose();
	}

	protected override void RefreshData(UISkinData skinData)
	{
		if (skinData != null && !skinData.isReturn)
		{
			_lastSkinUIData = skinData;
		}
		else
		{
			isNotShowEffect = true;
			if (skinData == null)
			{
				skinData = _lastSkinUIData;
			}
			else
			{
				_lastSkinUIData = skinData;
			}
		}
		monoData.GetComponent<Animation>()?.Play("Ani_RoleSkinPanelController_In");
		_roleId = skinData.roleId;
		UiType = skinData.uiType;
		_isJump = skinData.entry == 1;
		_isReturn = skinData.isReturn;
		PbConfigManager.GetTables().TbRoleBase.Get(_roleId);
		if (skinData.uiType == 0)
		{
			if (skinData.skinId != 0)
			{
				_skinId = skinData.skinId;
			}
			else
			{
				_skinId = _modelRole.GetDefaultRoleSkin(_roleId);
			}
		}
		RefreshUI();
	}

	protected override void RefreshUI()
	{
		base.RefreshUI();
		UIUtils.SetActive(monoData.SkinScrollView.gameObject, !_isJump);
		RefreshContent();
	}

	private void RefreshContent()
	{
		RefreshRoleList();
		RefreshRoleLeftAtrList();
		RefreshCurRoleInfo();
	}

	private void RefreshRoleList(bool refreshRole = true)
	{
		monoData.scrollListRoleSkin.Clear();
		_curUsedSkinId = 0;
		int num = -1;
		bool flag = _modelRole.TryGetRole(_roleId, out var role);
		_skinDataList.Clear();
		List<SortSkinData> list = new List<SortSkinData>();
		foreach (RoleSkin roleSkinCfg in _modelSkin.GetRoleSkinCfgList(_roleId))
		{
			list.Add(new SortSkinData(roleSkinCfg.Id, roleSkinCfg.ListNum));
		}
		list.Sort(SortRoleSkin);
		for (int i = 0; i < list.Count; i++)
		{
			_skinDataList.Add(new SkinData(list.get_Item(i).skinId, isRoleSkin: true, _roleId));
			if (_skinId == _skinDataList.get_Item(i).Id)
			{
				num = i;
			}
			if (flag && role.usingSkin == _skinDataList.get_Item(i).Id)
			{
				_curUsedSkinId = role.usingSkin;
			}
		}
		if (num < 0)
		{
			if (flag)
			{
				for (int j = 0; j < _skinDataList.Count; j++)
				{
					if (role.usingSkin == _skinDataList.get_Item(j).Id)
					{
						num = j;
					}
				}
			}
			else
			{
				num = 0;
			}
		}
		if (!_isJump)
		{
			monoData.scrollListRoleSkin.UpdateScrollView(_skinDataList, num);
			monoData.scrollListRoleSkin.SetSelectChangeCallback(OnRoleSkinSelectChange);
		}
		if (refreshRole)
		{
			OnRoleSkinSelectChange(-1, num);
		}
	}

	private void RefreshRoleLeftAtrList()
	{
		UISkinPerformanceData uISkinPerformanceData = new UISkinPerformanceData();
		uISkinPerformanceData.uiType = 0;
		uISkinPerformanceData.roleId = _roleId;
		uISkinPerformanceData.skinId = _skinId;
		uISkinPerformanceData.weaponId = _skinId;
		uISkinPerformanceData.weaponVariant = _useVariant;
		uISkinPerformanceData.performanceId = 0;
		uISkinPerformanceData.entry = (_isJump ? 1 : 0);
		monoData.SkinAttrItemView.GetComponent<SkinAttrItemView>().OnRefreshSkinAttr(uISkinPerformanceData);
	}

	private void RefreshCurRoleInfo()
	{
		_contentAnim?.Play();
		RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(_skinId);
		if (roleSkin != null)
		{
			monoData.txtSkinName.SetTBText(roleSkin.Name);
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(_roleId);
			monoData.txtRoleName.SetTBText(roleBaseConfig.Name);
			UIUtils.SetActive(monoData.goSkinDesc, roleSkin.Explain.HasValue && roleSkin.Explain != 0);
			monoData.txtSkinDes.SetTBText(roleSkin.Explain);
			if (_qualityItem != null)
			{
				_qualityItem.SetQuality(roleSkin.Quality);
			}
			_modelSkin.On_CS_LookRoleSkin(_skinId);
			ResourceItem resourceItem = new ResourceItem(_skinId, EResourceItemType.RoleSkin);
			if (_labelItem != null)
			{
				_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
			}
			RefreshRoleSkinBtn();
		}
	}

	protected void InitBtn()
	{
		UIUtils.SetActive(monoData.contentExperience.gameObject, flag: true);
		UIUtils.SetActive(monoData.goMeansBg, flag: false);
		UIUtils.SetActive(monoData.btnGoShopByRole.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnGoShopBySkin.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnSynthesis.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnExperienceWear.gameObject, flag: false);
		UIUtils.SetActive(monoData.transWearing.gameObject, flag: false);
		UIUtils.SetActive(monoData.transCondition.gameObject, flag: false);
		UIUtils.SetActive(monoData.goTrialCard, flag: false);
	}

	private void RefreshRoleSkinBtn()
	{
		InitBtn();
		DestroyTrialTimer();
		RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(_skinId);
		bool flag = _modelRole.TryGetRole(_roleId, out var role);
		bool flag2 = _modelSkin.HasRoleSkin(roleSkin.Id, _roleId);
		UIUtils.SetActive(monoData.btnShare.gameObject, !_isJump & flag2);
		RoleSkinData roleSkinData = _modelSkin.GetRoleSkinData(_skinId);
		bool flag3 = flag2 && roleSkinData.IsInTrial();
		bool flag4 = _skinId == _roleId;
		int obtainId = roleSkin.ObtainId;
		if (!flag & flag4)
		{
			UIUtils.SetActive(monoData.btnGoShopByRole.gameObject, flag: true);
		}
		else if (!flag2)
		{
			RefreshRoleObtainBtn(obtainId);
		}
		else if (flag)
		{
			if (flag3)
			{
				_trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTrialTime, 0f, -1, 0.2f);
			}
			bool flag5 = role.usingSkin == _skinId;
			UIUtils.SetActive(monoData.transWearing.gameObject, !flag3 & flag5);
			UIUtils.SetActive(monoData.btnExperienceWear.gameObject, !flag5);
			if (flag3 & flag5)
			{
				RefreshRoleObtainBtn(obtainId, isInTrial: true);
			}
		}
		else
		{
			UIUtils.SetActive(monoData.btnGoShopByRole.gameObject, flag: true);
		}
	}

	private int SortRoleSkin(SortSkinData a, SortSkinData b)
	{
		bool flag = _modelSkin.HasRoleSkin(a.skinId, _roleId);
		bool flag2 = _modelSkin.HasRoleSkin(b.skinId, _roleId);
		_modelRole.TryGetRole(_roleId, out var role);
		bool flag3 = role != null && role.usingSkin == a.skinId;
		bool flag4 = role != null && role.usingSkin == b.skinId;
		if (flag3 != flag4)
		{
			if (!flag3)
			{
				return 1;
			}
			return -1;
		}
		if (flag == flag2)
		{
			if (a.listNum == b.listNum)
			{
				return a.skinId - b.skinId;
			}
			return a.listNum - b.listNum;
		}
		if (!flag)
		{
			return 1;
		}
		return -1;
	}

	private void OnRoleSkinSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex < 0)
		{
			return;
		}
		SkinData skinData = _skinDataList.get_Item(newIndex);
		RefreshCameraAvatarPos();
		RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(skinData.Id);
		bool showTimeline = !_isJump && !isNotShowEffect && RoleDetailsGoController.Instance.CanPlayBySetting(0);
		_skinId = (_modelRole.UI_RoleData.skinId = skinData.Id);
		RoleDetailsGoController.Instance.ChangeRoleSkin(roleSkin.RoleId, skinData.Id, null, () =>
		{
			if (showTimeline)
			{
				RoleDetailsGoController.Instance.PlayRoleTimeline();
			}
			ChangeScreenVideo();
		});
		_lastSkinUIData.skinId = skinData.Id;
		if (isNotShowEffect)
		{
			isNotShowEffect = false;
		}
		RefreshRoleInfo(roleSkin.RoleId, skinData.Id);
	}

	private void RefreshRoleObtainBtn(int skinObtainType, bool isInTrial = false)
	{
		if (_modelSkin.HasSkinNavigateId(_skinId, _uiType))
		{
			UIUtils.SetActive(monoData.btnGoShopBySkin.gameObject, flag: true);
			monoData.txtBuySkin.SetTBText(isInTrial ? 288 : 556);
			UIUtils.SetActive(monoData.goMeansBg, flag: false);
			monoData.txtMeans.SetText(795uL);
		}
		else
		{
			UIUtils.SetActive(monoData.transCondition.gameObject, flag: true);
		}
	}

	private void RefreshTrialTime()
	{
		_modelSkin.HasRoleSkin(_skinId, _roleId);
		if (!_modelSkin.GetRoleSkinData(_skinId).IsInTrial())
		{
			RefreshRoleSkinBtn();
		}
	}

	protected override void RoleExpiredRefresh(RoleExpiredData roleExpiredData)
	{
		if (roleExpiredData.skinId != 0)
		{
			RefreshRoleList(refreshRole: false);
			if (_skinId == roleExpiredData.skinId)
			{
				RefreshCurRoleInfo();
			}
		}
		else
		{
			RefreshRoleSkinBtn();
		}
	}

	private void RefreshRoleInfo(int roleId, int skinId)
	{
		_roleId = roleId;
		_skinId = skinId;
		RefreshRoleLeftAtrList();
		RefreshCurRoleInfo();
	}

	private void OnSwitchRoleSkinSignal(int roleId, int skinId)
	{
		if (UiType == 1 || !_modelRole.TryGetRole(_roleId, out var role))
		{
			return;
		}
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < _skinDataList.Count; i++)
		{
			if (_curUsedSkinId == _skinDataList.get_Item(i).Id)
			{
				num = i;
			}
			if (role.usingSkin == _skinDataList.get_Item(i).Id)
			{
				num2 = i;
			}
		}
		if (num2 > -1)
		{
			monoData.scrollListRoleSkin.UpdateItem(num2);
			_curUsedSkinId = _skinDataList.get_Item(num2).Id;
		}
		if (num > -1)
		{
			monoData.scrollListRoleSkin.UpdateItem(num);
		}
		RefreshCurRoleInfo();
	}

	private void OnBtnGoShopByRoleClick()
	{
		_modelRole.GoToBuyRole(_roleId, monoData.btnGoShopByRole.transform);
	}

	private void OnBtnGoShopBySkinClick()
	{
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		PbConfigManager.GetTables().TbRoleSkin.Get(_skinId);
		int skinItemId = _modelSkin.GetSkinItemId(_skinId, _uiType);
		model.GoToObtain(skinItemId, 1L, monoData.btnGoShopBySkin.transform);
	}

	private void OnBtnSynthesisClick()
	{
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_skinId);
		UIUtils.SetActive(monoData.btnSynthesis.gameObject, flag: true);
		int num = weaponSkin.Splinter.get_Item(0);
		int num2 = weaponSkin.Splinter.get_Item(1);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(num);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error($"找不到ItemsBase：{num}");
		}
		else if (ModelFacade4All.GetModel<ModelItem>().GetItemCount(num) >= num2)
		{
			LocalizationManager.Instance.TryGetLanguage(791uL, out var value);
			LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value2);
			value = string.Format(value, num2, value2);
			MonoSingleton<UIViewManager>.Instance.ShowMessageBox(value, LocalizationManager.Instance.GetLanguage(711uL), 0, () =>
			{
				_modelSkin.On_CS_WeaponSkinSynthesis(_skinId);
			});
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7200uL, (ulong)itemsBase.Name);
		}
	}

	private void OnBtnExperienceWearClick()
	{
		_modelSkin.On_CS_SwitchRoleSkin(_roleId, _skinId);
	}

	private void OnBtnAtrFunctionClick()
	{
		UISkinPerformanceData uISkinPerformanceData = new UISkinPerformanceData();
		uISkinPerformanceData.uiType = UiType;
		uISkinPerformanceData.roleId = _roleId;
		uISkinPerformanceData.skinId = _skinId;
		uISkinPerformanceData.weaponId = _skinId;
		uISkinPerformanceData.weaponVariant = _useVariant;
		uISkinPerformanceData.performanceId = 0;
		uISkinPerformanceData.entry = (_isJump ? 1 : 0);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleDetailsPerformanceWindowController", uISkinPerformanceData);
	}

	private void OnBtnChangeLoadClick()
	{
		RoleDetailsGoController.Instance.ChangeRoleLoadMode();
		monoData.txtCurMode.SetText(RoleDetailsGoController.Instance.bLoadRoleAsync ? "Async" : "Sync");
	}

	private void OnBtnDoubleClick()
	{
		RoleDetailsGoController.Instance.StopRoleTimeline();
	}

	private void OnBtnShareClick()
	{
		ShareManager.OpenSharePanel(ShareDataAnalyticsType.CharacterSkin, _skinId.ToString());
	}

	protected override void OnAnimStart(bool hideUI)
	{
		UIUtils.SetActive(monoData.btnDoubleClick.gameObject, flag: true);
		isAnimPlaying = hideUI;
		SetCanvasGroup((!hideUI) ? 1 : 0, !hideUI);
		if (hideUI)
		{
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ItemDetailsTipsPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("ItemDetailsTipsPanelController");
			}
			MonoSingleton<UIViewManager>.Instance.OpenScreen("SkinSkipAnimPanelController", new SkinSkipParamData(_uiType));
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("SkinSkipAnimPanelController");
		}
	}

	private void OnAnimStop()
	{
		if (isAnimPlaying)
		{
			isAnimPlaying = false;
			SetCanvasGroup(1f, true);
		}
		MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("SkinSkipAnimPanelController");
		UIUtils.SetActive(monoData.btnDoubleClick.gameObject, flag: false);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleSkinPanelController>();
		}
		if (subpackageProgress == null)
		{
			subpackageProgress = monoData.SubpackageProgress.GetComponent<MonoSubpackageProgress>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnAtr.onClick.AddListener(OnBtnAtrFunctionClick);
		monoData.btnGoShopByRole.onClick.AddListener(OnBtnGoShopByRoleClick);
		monoData.btnGoShopBySkin.onClick.AddListener(OnBtnGoShopBySkinClick);
		monoData.btnSynthesis.onClick.AddListener(OnBtnSynthesisClick);
		monoData.btnExperienceWear.onClick.AddListener(OnBtnExperienceWearClick);
		monoData.btnChangeLoad.onClick.AddListener(OnBtnChangeLoadClick);
		monoData.btnShare.onClick.AddListener(OnBtnShareClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnAtr.onClick.RemoveListener(OnBtnAtrFunctionClick);
		monoData.btnGoShopByRole.onClick.RemoveListener(OnBtnGoShopByRoleClick);
		monoData.btnGoShopBySkin.onClick.RemoveListener(OnBtnGoShopBySkinClick);
		monoData.btnSynthesis.onClick.RemoveListener(OnBtnSynthesisClick);
		monoData.btnExperienceWear.onClick.RemoveListener(OnBtnExperienceWearClick);
		monoData.btnChangeLoad.onClick.RemoveListener(OnBtnChangeLoadClick);
		monoData.btnShare.onClick.RemoveListener(OnBtnShareClick);
	}
}
