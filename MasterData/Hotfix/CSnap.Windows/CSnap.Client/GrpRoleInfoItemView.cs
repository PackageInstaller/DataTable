using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class GrpRoleInfoItemView : AUIItemView
{
	[SerializeField]
	public Image imgIcon;

	[SerializeField]
	public GameObject goLocked;

	[SerializeField]
	public UITextMeshPro txtRoleName;

	public void RefreshSelectRoleInfo(int roleId)
	{
		if (roleId != 0)
		{
			ModelRole model = ModelFacade4All.GetModel<ModelRole>();
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
			UIUtils.SetImageAsync(PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId).SIcon, imgIcon);
			bool active = model.GetRoleGradeStatus(roleId).Item1 == ERoleUpgradeStatus.RoleLocked;
			goLocked.SetActive(active);
			txtRoleName.SetTBText(roleBaseConfig.Name);
		}
	}
}
