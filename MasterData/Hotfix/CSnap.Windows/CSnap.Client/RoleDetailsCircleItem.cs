using System.Collections;
using Model;
using cfg.common;

namespace CSnap.Client;

public class RoleDetailsCircleItem : AUISelectLoopCell
{
	private MonoRoleDetailsCircleItem monoData;

	private ModelRole _modelRole;

	public RoleSort roleSort;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleDetailsCircleItem>();
		}
		_modelRole = ModelFacade4All.GetModel<ModelRole>();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		roleSort = (RoleSort)dataList.get_Item(index);
		RefreshRoleInfo(roleSort.id);
		monoData.imgSelect.gameObject.SetActive(IsSelect);
	}

	public void RefreshRoleInfo(int roleId)
	{
		if (roleId != 0)
		{
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
			RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
			if (monoData == null)
			{
				monoData = GetComponent<MonoRoleDetailsCircleItem>();
			}
			if (_modelRole == null)
			{
				_modelRole = ModelFacade4All.GetModel<ModelRole>();
			}
			UIUtils.SetImageAsync(roleAvatarConfig.SIcon, monoData.imgIcon);
			bool active = _modelRole.GetRoleGradeStatus(roleId).Item1 == ERoleUpgradeStatus.RoleLocked;
			monoData.goLocked.SetActive(active);
		}
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		SetSelect(isSelect);
		Signals.Get<RoleSelectRoleChanged>().Dispatch(roleSort.id);
		RoleDetailsGoController.Instance.ChangeRoleSkin(roleSort.id);
	}

	public void SetSelect(bool isSelect)
	{
		monoData.imgSelect.gameObject.SetActive(isSelect);
	}
}
