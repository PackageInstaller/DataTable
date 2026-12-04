#define LOG_PUBLISH
using System.Collections;
using CSnap.Core;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class SettingRoleSelItem : AUILoopCell
{
	private MonoSettingRoleSelItem monoData;

	[SerializeField]
	private RawImage roleImg;

	[SerializeField]
	private UIButton roleBtn;

	private RoleData roleData;

	private static string dataSourceItemColorHex = "A3FF57";

	private static string normalItemColorHex = "FFFFFF";

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoSettingRoleSelItem>();
		}
		roleBtn.onClick.RemoveListener(OnBtnClick);
		roleBtn.onClick.AddListener(OnBtnClick);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		RoleData newRoleData = (RoleData)dataList.get_Item(index);
		InitItem(newRoleData);
	}

	public void OnBtnClick()
	{
		switch (roleData.PopType)
		{
		case ERoleSelPopType.SingleSelect:
			SettingWindowController.PanelSelectedCharacterForCustomSettings = roleData.RoleBaseConfig.Id;
			Signals.Get<SettingChangeSelectedRoleSignal>().Dispatch();
			MonoSingleton<UIViewManager>.Instance.CloseScreen("SettingRoleSelPopPanelController");
			break;
		case ERoleSelPopType.MultiSelect:
			roleData.IsSelected = !roleData.IsSelected;
			monoData.toggleSel.SetIsOnWithoutNotify(roleData.IsSelected);
			Signals.Get<SettingToggleSelectedRoleSignal>().Dispatch();
			break;
		}
	}

	public void InitItem(RoleData newRoleData)
	{
		roleData = newRoleData;
		if (roleData.RoleBaseConfig == null)
		{
			CSnapLogInstance.Error($"[SettingRoleSelItem] RoleBaseConfig is null, {roleData.cfgId} ！");
			return;
		}
		RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleData.RoleBaseConfig.AvatarId);
		if (roleAvatarConfig == null)
		{
			CSnapLogInstance.Error($"[SettingRoleSelItem] tbRoleAvatar is null, {roleData.RoleBaseConfig.Id} ！");
			return;
		}
		RoleType roleType = PbConfigManager.GetTables().TbRoleType.Get(roleData.RoleBaseConfig.CareerName);
		if (roleType == null)
		{
			CSnapLogInstance.Error($"[SettingRoleSelItem] roleTypeConfig is null, {roleData.RoleBaseConfig.Id} ！");
			return;
		}
		UIUtils.SetImageAsync(roleAvatarConfig.RoleCard, roleImg);
		UIUtils.SetImageAsync(roleType.TypeIcon, monoData.imgIcon);
		UIUtils.SetActive(monoData.goSel, roleData.IsPanelSelectedRole);
		switch (roleData.PopType)
		{
		case ERoleSelPopType.SingleSelect:
			UIUtils.SetActive(monoData.imgUse.gameObject, flag: false);
			UIUtils.SetActive(monoData.toggleSel.gameObject, flag: false);
			break;
		case ERoleSelPopType.MultiSelect:
			UIUtils.SetActive(monoData.imgUse.gameObject, roleData.IsPanelSelectedRole);
			UIUtils.SetActive(monoData.toggleSel.gameObject, !roleData.IsPanelSelectedRole);
			break;
		}
		monoData.toggleSel.SetIsOnWithoutNotify(roleData.IsSelected);
		roleBtn.enabled = !roleData.IsPanelSelectedRole;
		bool flag = SettingWindowController.NeedShowResetRoleList.Contains(roleData.RoleBaseConfig.Id);
		monoData.txtName.text = (flag ? (UIUtils.GetLanguageText(roleData.RoleBaseConfig.Name) + " *") : UIUtils.GetLanguageText(roleData.RoleBaseConfig.Name));
		string hex = (roleData.IsPanelSelectedRole ? dataSourceItemColorHex : normalItemColorHex);
		UIUtils.SetTextColor(monoData.txtName, hex);
	}
}
