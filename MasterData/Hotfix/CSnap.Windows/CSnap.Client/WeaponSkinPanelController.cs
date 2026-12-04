#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class WeaponSkinPanelController : SkinMainPanelController
{
	private enum StreakKillLanguageID
	{
		Default = 2252,
		DoubleKill = 18032,
		QuadraKill = 18087
	}

	private MonoWeaponSkinPanelController monoData;

	[SerializeField]
	private MonoSubpackageProgress subpackageProgress;

	protected override void OnOpen()
	{
		base.OnOpen();
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.Weapon_Skin);
		UIUtils.SetActive(monoData.btnDoubleClick.gameObject, flag: false);
		Signals.Get<SetRoleSkinUIShow>().AddListener(OnAnimStop);
		Signals.Get<RoleDetailWeaponStreakKillChanged>().AddListener(RefreshCurWeaponKillDesc);
		subpackageProgress.OnOpen();
	}

	protected override void OnReset()
	{
		base.OnReset();
		Signals.Get<SwitchWeaponSkinVariantSignal>().AddListener(RefreshWeaponScrollList);
		Signals.Get<SwitchWeaponSkinSignal>().AddListener(OnSwitchWeaponSkinSignal);
		Signals.Get<UpdateWeaponSkinAddSignal>().AddListener(OnUpdateWeaponSkinListSignal);
		UIButton btnDoubleClick = monoData.btnDoubleClick;
		btnDoubleClick.doubleClickCb = (Action)Delegate.Combine(btnDoubleClick.doubleClickCb, new Action(OnBtnDoubleClick));
	}

	protected override void OnClose()
	{
		UIButton btnDoubleClick = monoData.btnDoubleClick;
		btnDoubleClick.doubleClickCb = (Action)Delegate.Remove(btnDoubleClick.doubleClickCb, new Action(OnBtnDoubleClick));
		Signals.Get<SwitchWeaponSkinVariantSignal>().RemoveListener(RefreshWeaponScrollList);
		Signals.Get<UpdateWeaponSkinAddSignal>().RemoveListener(OnUpdateWeaponSkinListSignal);
		Signals.Get<SetRoleSkinUIShow>().RemoveListener(OnAnimStop);
		Signals.Get<SwitchWeaponSkinSignal>().RemoveListener(OnSwitchWeaponSkinSignal);
		Signals.Get<RoleDetailWeaponStreakKillChanged>().RemoveListener(RefreshCurWeaponKillDesc);
		base.OnClose();
		Signals.Get<SwitchWeaponSkinVariantSignal>().RemoveListener(RefreshWeaponScrollList);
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
		monoData.GetComponent<Animation>()?.Play("Ani_WeaponSkinPanelController_In");
		_roleId = skinData.roleId;
		UiType = skinData.uiType;
		_isJump = skinData.entry == 1;
		_isReturn = skinData.isReturn;
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(_roleId);
		if (skinData.uiType == 1)
		{
			if (skinData.skinId != 0)
			{
				_skinId = skinData.skinId;
			}
			else
			{
				_skinId = _modelRole.GetDefaultWeaponSkin(_roleId);
			}
		}
		else if (skinData.uiType == 2)
		{
			_skinId = roleBaseConfig.InitEquip2;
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
		if (UiType == 1)
		{
			RefreshWeaponList();
			RefreshSkinColor();
			RefreshWeaponLeftAtrList();
			RefreshCurWeaponInfo();
		}
		else if (UiType == 2)
		{
			RefreshWeaponList();
			RefreshSkinColor();
			RefreshWeaponLeftAtrList();
			RefreshCurWeaponInfo();
		}
	}

	private void RefreshWeaponScrollList()
	{
		RefreshWeaponList();
	}

	private void RefreshWeaponList(bool refreshWeapon = true)
	{
		monoData.scrollListWeaponSkin.Clear();
		_curUsedSkinId = 0;
		ModelRole model = ModelFacade4All.GetModel<ModelRole>();
		PbConfigManager.GetTables().TbRoleBase.Get(_roleId);
		bool flag = model.TryGetRole(_roleId, out var role);
		_skinDataList.Clear();
		List<SortSkinData> list = new List<SortSkinData>();
		foreach (WeaponSkin weaponSkinCfg in _modelSkin.GetWeaponSkinCfgList(_roleId))
		{
			list.Add(new SortSkinData(weaponSkinCfg.Id, weaponSkinCfg.ListNum));
		}
		list.Sort(SortWeaponSkin);
		for (int i = 0; i < list.Count; i++)
		{
			_skinDataList.Add(new SkinData(list.get_Item(i).skinId, isRoleSkin: false, _roleId));
		}
		int num = 0;
		for (int j = 0; j < _skinDataList.Count; j++)
		{
			if (_skinId == _skinDataList.get_Item(j).Id)
			{
				num = j;
			}
			if (flag)
			{
				if (UiType == 1 && role.usingWeaponSkin == _skinDataList.get_Item(j).Id)
				{
					_curUsedSkinId = _skinDataList.get_Item(j).Id;
				}
				else if (UiType == 2 && role.usingWeaponSkin_2 == _skinDataList.get_Item(j).Id)
				{
					_curUsedSkinId = _skinDataList.get_Item(j).Id;
				}
			}
		}
		if (num == 0 && flag)
		{
			for (int k = 0; k < _skinDataList.Count; k++)
			{
				if (UiType == 1 && role.usingWeaponSkin == _skinDataList.get_Item(k).Id)
				{
					num = k;
				}
				else if (UiType == 2 && role.usingWeaponSkin_2 == _skinDataList.get_Item(k).Id)
				{
					num = k;
				}
			}
		}
		if (!_isJump)
		{
			monoData.scrollListWeaponSkin.UpdateScrollView(_skinDataList, num);
			monoData.scrollListWeaponSkin.SetSelectChangeCallback(OnRoleSkinSelectChange);
		}
		if (refreshWeapon)
		{
			OnRoleSkinSelectChange(-1, num);
		}
	}

	private void OnRoleSkinSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex < 0)
		{
			return;
		}
		SkinData skinData = _skinDataList.get_Item(newIndex);
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(skinData.Id);
		if (weaponSkin.VariantList.Count == 0)
		{
			_useVariant = null;
		}
		_skinId = (_modelRole.UI_RoleData.skinId = skinData.Id);
		ChangeScreenVideo();
		RefreshCameraAvatarPos();
		bool showEffect = !_isJump && !isNotShowEffect && RoleDetailsGoController.Instance.CanPlayBySetting(1);
		RoleDetailsGoController.Instance.RefreshWeaponInfo(weaponSkin.WeaponId, skinData.Id, showEffect, playKillEffect: true, () =>
		{
			if (showEffect && RoleDetailsGoController.Instance.WeaponGObjInfo.HasTimeLine())
			{
				isAnimPlaying = true;
				SetCanvasGroup(0f, clickable: false);
				if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ItemDetailsTipsPanelController"))
				{
					MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("ItemDetailsTipsPanelController");
				}
				MonoSingleton<UIViewManager>.Instance.OpenScreen("SkinSkipAnimPanelController", new SkinSkipParamData(_uiType));
			}
		});
		RefreshWeaponInfo(weaponSkin.WeaponId, skinData.Id);
		_lastSkinUIData.skinId = skinData.Id;
		if (isNotShowEffect)
		{
			isNotShowEffect = false;
		}
	}

	public void RefreshWeaponLeftAtrList()
	{
		UISkinPerformanceData uISkinPerformanceData = new UISkinPerformanceData();
		uISkinPerformanceData.uiType = 1;
		uISkinPerformanceData.roleId = _roleId;
		uISkinPerformanceData.skinId = _skinId;
		uISkinPerformanceData.weaponId = _skinId;
		uISkinPerformanceData.weaponVariant = _useVariant;
		uISkinPerformanceData.performanceId = 0;
		uISkinPerformanceData.entry = (_isJump ? 1 : 0);
		monoData.SkinAttrItemView.GetComponent<SkinAttrItemView>().OnRefreshSkinAttr(uISkinPerformanceData);
	}

	private void RefreshSkinColor()
	{
		if (UiType == 0)
		{
			UIUtils.SetActive(monoData.transColorSkin.gameObject, flag: false);
			return;
		}
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_skinId);
		if (weaponSkin == null)
		{
			return;
		}
		if (weaponSkin.VariantList.Count < 1)
		{
			UIUtils.SetActive(monoData.transColorSkin.gameObject, flag: false);
			return;
		}
		_listWeaponVariant = new List<WeaponVariantData>();
		WeaponSkinData weaponSkin2 = _modelSkin.GetWeaponSkin(_skinId);
		_modelSkin.GetSkinVariantList(_skinId, ref _listWeaponVariant);
		int num = 0;
		if (_modelRole.TryGetRole(_roleId, out var role) && weaponSkin2 != null && (role.usingWeaponSkin == _skinId || role.usingWeaponSkin_2 == _skinId))
		{
			int weaponUsingVariantId = weaponSkin2.GetWeaponUsingVariantId();
			for (int i = 0; i < _listWeaponVariant.Count; i++)
			{
				if (weaponUsingVariantId > 0 && _listWeaponVariant.get_Item(i).variantId == weaponUsingVariantId)
				{
					num = i;
				}
			}
		}
		for (int j = 0; j < _listWeaponVariant.Count; j++)
		{
			_listWeaponVariant.get_Item(j).showTrial = true;
		}
		UIUtils.SetActive(monoData.transColorSkin.gameObject, flag: true);
		monoData.scrollSkinColorList.UpdateScrollView(_listWeaponVariant, num);
		monoData.scrollSkinColorList.SetSelectChangeCallback(OnSkinColorSelectChange);
		OnSkinColorSelectChange(-1, num);
		UIUtils.SetActive(monoData.transColorSkin.gameObject, _listWeaponVariant.Count > 1);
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

	private void RefreshWeaponSkinBtn()
	{
		InitBtn();
		DestroyTrialTimer();
		bool flag = _modelRole.TryGetRole(_roleId, out var role);
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_skinId);
		bool flag2 = _modelSkin.HasWeaponSkin(_skinId, _roleId);
		UIUtils.SetActive(monoData.btnShare.gameObject, !_isJump & flag2);
		_modelSkin.GetWeaponSkin(_skinId);
		bool flag3 = _skinId == weaponSkin.WeaponId;
		int obtainId = weaponSkin.ObtainId;
		bool flag4 = weaponSkin.VariantList.Count > 0;
		bool flag5 = flag2 && _modelSkin.IsWeaponSkinInTrial(_skinId, flag4 ? _useVariant.variantId : 0);
		bool flag6 = false;
		bool flag7 = false;
		if (flag4)
		{
			WeaponSkinData weaponSkin2 = _modelSkin.GetWeaponSkin(_skinId);
			if (weaponSkin2 != null)
			{
				flag6 = _useVariant.bUnlock;
				if (flag && (role.usingWeaponSkin == _skinId || role.usingWeaponSkin_2 == _skinId))
				{
					flag7 = _useVariant.variantIdx == weaponSkin2.useVariantIdx && _useVariant.variantType == weaponSkin2.useVariantType;
				}
			}
		}
		ResourceItem resourceItem = new ResourceItem(_modelSkin.GetSkinItemId(_skinId, _uiType, flag4 ? _useVariant.variantId : 0));
		if (_labelItem != null)
		{
			_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
		}
		if (_qualityItem != null)
		{
			_qualityItem.SetQuality(weaponSkin.Quality);
		}
		if (!flag & flag3)
		{
			UIUtils.SetActive(monoData.btnGoShopByRole.gameObject, flag: true);
			return;
		}
		bool flag8 = flag4 && !flag6;
		if (!flag2 | flag8)
		{
			RefreshWeaponObtainBtn(obtainId, weaponSkin);
		}
		else if (flag)
		{
			bool flag9 = role.usingWeaponSkin == _skinId && (!flag4 | flag7);
			if (flag5)
			{
				_trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTrialTime, 0f, -1, 0.2f);
			}
			UIUtils.SetActive(monoData.transWearing.gameObject, !flag5 & flag9);
			UIUtils.SetActive(monoData.btnExperienceWear.gameObject, !flag9);
			if (flag5 & flag9)
			{
				RefreshWeaponObtainBtn(obtainId, weaponSkin, isInTrial: true);
			}
		}
		else
		{
			UIUtils.SetActive(monoData.btnGoShopByRole.gameObject, flag: true);
		}
	}

	private void RefreshTrialTime()
	{
		bool flag = false;
		if (UiType == 1)
		{
			_modelSkin.HasWeaponSkin(_skinId, _roleId);
			flag = _modelSkin.IsWeaponSkinInTrial(_skinId, (_useVariant != null) ? _useVariant.variantId : 0);
		}
		if (!flag)
		{
			RefreshWeaponSkinBtn();
		}
	}

	private void RefreshWeaponObtainBtn(int skinObtainType, WeaponSkin tbWeaponSkin, bool isInTrial = false)
	{
		bool flag = tbWeaponSkin.VariantList.Count > 0;
		if (tbWeaponSkin.Splinter != null && tbWeaponSkin.Splinter.Count >= 2 && ModelFacade4All.GetModel<ModelItem>().GetItemCount(tbWeaponSkin.Splinter.get_Item(0)) >= tbWeaponSkin.Splinter.get_Item(1))
		{
			UIUtils.SetActive(monoData.btnSynthesis.gameObject, flag: true);
		}
		else if (_modelSkin.HasSkinNavigateId(_skinId, _uiType, flag ? _useVariant.variantId : 0))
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

	private void OnSkinColorSelectChange(int oldIndex, int newIndex)
	{
		if (_listWeaponVariant != null && newIndex > -1 && newIndex < _listWeaponVariant.Count)
		{
			ChangeScreenVideo();
			_useVariant = _listWeaponVariant.get_Item(newIndex);
			RefreshCurWeaponInfo();
			RefreshWeaponLeftAtrList();
		}
	}

	private void RefreshCurWeaponInfo()
	{
		_contentAnim?.Play();
		Tables tables = PbConfigManager.GetTables();
		WeaponSkin weaponSkin = tables.TbWeaponSkin.Get(_skinId);
		RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(_roleId);
		monoData.txtSkinName.SetTBText(weaponSkin.Name);
		monoData.txtRoleName.SetTBText(roleBaseConfig.Name);
		LayoutRebuilder.ForceRebuildLayoutImmediate(monoData.goRoleName.transform as RectTransform);
		UIUtils.SetActive(monoData.goSkinDesc, weaponSkin.Explain.HasValue && weaponSkin.Explain != 0);
		monoData.txtSkinDes.SetTBText(weaponSkin.Explain);
		monoData.goSkinKillDesc.SetActive(value: false);
		_modelSkin.On_CS_LookWeaponSkin(_skinId);
		RefreshWeaponSkinBtn();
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

	private int SortWeaponSkin(SortSkinData a, SortSkinData b)
	{
		bool flag = _modelSkin.HasWeaponSkin(a.skinId, _roleId);
		bool flag2 = _modelSkin.HasWeaponSkin(b.skinId, _roleId);
		_modelRole.TryGetRole(_roleId, out var role);
		bool flag3 = role != null && role.usingWeaponSkin == a.skinId;
		bool flag4 = role != null && role.usingWeaponSkin == b.skinId;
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
				return -1;
			}
			return a.listNum - b.listNum;
		}
		if (!flag)
		{
			return 1;
		}
		return -1;
	}

	protected override void RoleExpiredRefresh(RoleExpiredData roleExpiredData)
	{
		if (roleExpiredData.skinId != 0)
		{
			return;
		}
		if (roleExpiredData.weaponSkinId != 0)
		{
			RefreshWeaponList(refreshWeapon: false);
			if (_skinId == roleExpiredData.weaponSkinId)
			{
				RefreshSkinColor();
				RefreshCurWeaponInfo();
			}
		}
		else
		{
			RefreshWeaponSkinBtn();
		}
	}

	private void RefreshWeaponInfo(int roleId, int skinId)
	{
		_skinId = skinId;
		RefreshWeaponLeftAtrList();
		RefreshSkinColor();
		RefreshCurWeaponInfo();
	}

	private void OnSwitchWeaponSkinSignal(int roleId, int skinId)
	{
		if (UiType == 0)
		{
			if (roleId == _roleId)
			{
				RoleDetailsGoController.Instance.ChangeRoleSkin(roleId, _modelRole.GetDefaultRoleSkin(roleId));
			}
		}
		else
		{
			if (!_modelRole.TryGetRole(_roleId, out var role))
			{
				return;
			}
			int num = -1;
			int num2 = -1;
			for (int i = 0; i < _skinDataList.Count; i++)
			{
				if (UiType == 1 && _curUsedSkinId == _skinDataList.get_Item(i).Id)
				{
					num2 = i;
				}
				else if (UiType == 2 && _curUsedSkinId == _skinDataList.get_Item(i).Id)
				{
					num2 = i;
				}
				if (UiType == 1 && role.usingWeaponSkin == _skinDataList.get_Item(i).Id)
				{
					num = i;
				}
				else if (UiType == 2 && role.usingWeaponSkin_2 == _skinDataList.get_Item(i).Id)
				{
					num = i;
				}
			}
			if (num > -1)
			{
				monoData.scrollListWeaponSkin.UpdateItem(num);
				_curUsedSkinId = _skinDataList.get_Item(num).Id;
			}
			if (num2 > -1)
			{
				monoData.scrollListWeaponSkin.UpdateItem(num2);
			}
			RefreshCurWeaponInfo();
		}
	}

	private void OnUpdateWeaponSkinListSignal(int skinId)
	{
		if (skinId == _skinId)
		{
			RefreshCurWeaponInfo();
			WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_skinId);
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(792uL, (ulong)weaponSkin.Name.Value);
		}
	}

	private void OnBtnShareClick()
	{
		ShareManager.OpenSharePanel(ShareDataAnalyticsType.WeaponSkin, _skinId.ToString());
	}

	private void OnBtnGoShopByRoleClick()
	{
		_modelRole.GoToBuyRole(_roleId, monoData.btnGoShopByRole.transform);
	}

	private void OnBtnGoShopBySkinClick()
	{
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		bool flag = PbConfigManager.GetTables().TbWeaponSkin.Get(_skinId).VariantList.Count > 0;
		int skinItemId = _modelSkin.GetSkinItemId(_skinId, _uiType, flag ? _useVariant.variantId : 0);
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
		_modelSkin.On_CS_SwitchWeaponSkin(_roleId, _skinId);
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_skinId);
		if (weaponSkin.VariantList.Count > 0)
		{
			ModelFacade4All.GetModel<ModelSkin>();
			int selectIndex = monoData.scrollSkinColorList.selectIndex;
			_modelSkin.On_CS_UseVariantWeaponSkin(weaponSkin.ResourceId, _listWeaponVariant.get_Item(selectIndex).variantIdx, _listWeaponVariant.get_Item(selectIndex).variantType);
		}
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

	private void OnBtnDoubleClick()
	{
		RoleDetailsGoController.Instance.StopWeaponStageEffect();
	}

	protected override void OnAnimStart(bool hideUI)
	{
		UIUtils.SetActive(monoData.btnDoubleClick.gameObject, flag: true);
	}

	private void OnAnimStop()
	{
		if (isAnimPlaying)
		{
			isAnimPlaying = false;
			SetCanvasGroup(1f, true);
		}
		UIUtils.SetActive(monoData.btnDoubleClick.gameObject, flag: false);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoWeaponSkinPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnAtr.onClick.AddListener(OnBtnAtrFunctionClick);
		monoData.btnGoShopByRole.onClick.AddListener(OnBtnGoShopByRoleClick);
		monoData.btnGoShopBySkin.onClick.AddListener(OnBtnGoShopBySkinClick);
		monoData.btnSynthesis.onClick.AddListener(OnBtnSynthesisClick);
		monoData.btnExperienceWear.onClick.AddListener(OnBtnExperienceWearClick);
		monoData.btnShare.onClick.AddListener(OnBtnShareClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnAtr.onClick.RemoveListener(OnBtnAtrFunctionClick);
		monoData.btnGoShopByRole.onClick.RemoveListener(OnBtnGoShopByRoleClick);
		monoData.btnGoShopBySkin.onClick.RemoveListener(OnBtnGoShopBySkinClick);
		monoData.btnSynthesis.onClick.RemoveListener(OnBtnSynthesisClick);
		monoData.btnExperienceWear.onClick.RemoveListener(OnBtnExperienceWearClick);
		monoData.btnShare.onClick.RemoveListener(OnBtnShareClick);
	}
}
