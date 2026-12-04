using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class SettingRoleSelPopPanelController : APanelController
{
	private MonoSettingRoleSelPopPanelController monoData;

	[SerializeField]
	private ToggleGroup RoleSeleItemToggleGroup;

	private List<RoleData> roleDatas = new List<RoleData>();

	private List<CommonTabData> roleTypeDatas = new List<CommonTabData>();

	private List<int> selectedRoleIdList = new List<int>();

	private ERoleSelPopType popType;

	private const ulong applySuccessLanguageId = 30293uL;

	protected override void OnOpen()
	{
		base.OnOpen();
		popType = (ERoleSelPopType)PlayerPrefs.GetInt(XGameSettingDefine.KXGame_RoleSelPanelPopType, 0);
		switch (popType)
		{
		case ERoleSelPopType.SingleSelect:
			UIUtils.SetActive(monoData.goBtn, flag: false);
			break;
		case ERoleSelPopType.MultiSelect:
			UIUtils.SetActive(monoData.goBtn, flag: true);
			break;
		}
		UIUtils.SetActive(monoData.btnDisUse.gameObject, flag: true);
		UIUtils.SetActive(monoData.btnUse.gameObject, flag: false);
		LoadRoleTypeList();
	}

	protected override void OnClose()
	{
		OnResetBtnClick();
		roleDatas.Clear();
		roleTypeDatas.Clear();
		selectedRoleIdList.Clear();
		base.OnClose();
	}

	private void OnResetBtnClick()
	{
		selectedRoleIdList.Clear();
		UIUtils.SetActive(monoData.btnDisUse.gameObject, flag: true);
		UIUtils.SetActive(monoData.btnUse.gameObject, flag: false);
		foreach (RoleData roleData in roleDatas)
		{
			roleData.IsSelected = false;
		}
		monoData.scrollRoleList.UpdateData();
	}

	private void OnUseBtnClick()
	{
		int panelSelectedCharacterForCustomSettings = SettingWindowController.PanelSelectedCharacterForCustomSettings;
		if (panelSelectedCharacterForCustomSettings != 0 && selectedRoleIdList.Count > 0)
		{
			Dictionary<string, int> collectedSettingDict = UIUtils.CollectRoleOperationCustomSetting(panelSelectedCharacterForCustomSettings);
			UIUtils.ApplyOperationCustomSettingToTargetRoles(selectedRoleIdList, collectedSettingDict);
			Signals.Get<SettingShowResetStatusChange>().Dispatch(selectedRoleIdList);
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(30293uL);
		}
		MonoSingleton<UIViewManager>.Instance.CloseScreen("SettingRoleSelPopPanelController");
	}

	private void LoadRoleTypeList()
	{
		monoData.scrollRoleTypeList.Clear();
		roleTypeDatas.Clear();
		CommonTabData item = new CommonTabData();
		roleTypeDatas.Add(item);
		foreach (RoleType data in PbConfigManager.GetTables().TbRoleType.DataList)
		{
			CommonTabData commonTabData = new CommonTabData();
			commonTabData.cfgId = data.Id;
			commonTabData.iconId = data.TypeIcon;
			roleTypeDatas.Add(commonTabData);
		}
		monoData.scrollRoleTypeList.SetSelectChangeCallback(OnSelectRoleType);
		monoData.scrollRoleTypeList.UpdateScrollView(roleTypeDatas);
		monoData.scrollRoleTypeList.SetSelect(0);
	}

	private void OnSelectRoleType(int oldIndex, int newIndex)
	{
		LoadRoleList(roleTypeDatas.get_Item(newIndex).cfgId);
	}

	private void RefreshSelectedRoleId()
	{
		foreach (RoleData roleData in roleDatas)
		{
			int id = roleData.RoleBaseConfig.Id;
			if (roleData.IsSelected)
			{
				if (!selectedRoleIdList.Contains(id))
				{
					selectedRoleIdList.Add(id);
				}
			}
			else if (selectedRoleIdList.Contains(id))
			{
				selectedRoleIdList.Remove(id);
			}
		}
		UIUtils.SetActive(monoData.btnDisUse.gameObject, selectedRoleIdList.Count == 0);
		UIUtils.SetActive(monoData.btnUse.gameObject, selectedRoleIdList.Count > 0);
	}

	private void LoadRoleList(int roleTypeId)
	{
		monoData.scrollRoleList.Clear();
		roleDatas.Clear();
		int num = 0;
		num = SettingWindowController.PanelSelectedCharacterForCustomSettings;
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(num);
		if (roleBaseConfig != null && roleBaseConfig.IfShow && (roleTypeId == 0 || roleBaseConfig.CareerName == roleTypeId))
		{
			RoleData roleData = new RoleData();
			roleData.RoleBaseConfig = roleBaseConfig;
			roleData.PopType = popType;
			roleData.IsPanelSelectedRole = true;
			roleDatas.Add(roleData);
		}
		foreach (RoleBaseConfig data in PbConfigManager.GetTables().TbRoleBase.DataList)
		{
			if (data.IfShow && (roleTypeId == 0 || data.CareerName == roleTypeId) && data.Id != num)
			{
				RoleData roleData2 = new RoleData();
				roleData2.RoleBaseConfig = data;
				roleData2.PopType = popType;
				roleData2.IsSelected = selectedRoleIdList.Contains(data.Id);
				roleDatas.Add(roleData2);
			}
		}
		UIUtils.SetActive(monoData.goEmpty, roleDatas.Count == 0);
		if (roleDatas.Count > 0)
		{
			monoData.scrollRoleList.UpdateScrollView(roleDatas);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSettingRoleSelPopPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnUse.onClick.AddListener(OnUseBtnClick);
		monoData.btnReset.onClick.AddListener(OnResetBtnClick);
		Signals.Get<SettingToggleSelectedRoleSignal>().AddListener(RefreshSelectedRoleId);
	}

	protected override void RemoveListeners()
	{
		monoData.btnUse.onClick.RemoveListener(OnUseBtnClick);
		monoData.btnReset.onClick.RemoveListener(OnResetBtnClick);
		Signals.Get<SettingToggleSelectedRoleSignal>().RemoveListener(RefreshSelectedRoleId);
	}
}
