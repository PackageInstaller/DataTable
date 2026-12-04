using System.Collections;
using CSnap.Gameplay;
using Model;
using cfg.common;

namespace CSnap.Client;

public class RoleLvPageListLargeItem : AUISelectLoopCell
{
	private MonoRoleLvPageListLargeItem monoData;

	private ModelRole modelRole;

	private bool _hasBD;

	protected override void OnInit()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleLvPageListLargeItem>();
		}
		if (modelRole == null)
		{
			modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		RoleUpgradeData roleUpgradeData = (RoleUpgradeData)dataList.get_Item(index);
		RoleGrade roleGrade = PbConfigManager.GetTables().TbRoleGrade.Get(roleUpgradeData.roleId, roleUpgradeData.grade);
		RoleGrade roleGrade2 = ((roleGrade.SkillLevel > 1) ? PbConfigManager.GetTables().TbRoleGrade.Get(roleUpgradeData.roleId, roleGrade.Grade - 1) : null);
		bool flag = roleGrade.SkillLevel > 0 && roleGrade2 != null && roleGrade.SkillLevel > roleGrade2.SkillLevel;
		_hasBD = flag || roleGrade.BdCard != 0;
		UIUtils.SetActive(monoData.goLock, roleUpgradeData.status != ERoleUpgradeStatus.Available);
		monoData.txtLvLock.SetText(IntToStringCache.ToStringCached(roleUpgradeData.grade));
		monoData.txtUnlockLv.SetText(IntToStringCache.ToStringCached(roleUpgradeData.grade));
		SetSeleted(IsSelect);
	}

	public override void OnSelected(bool isSelect)
	{
		SetSeleted(isSelect);
	}

	private void SetSeleted(bool isSelect)
	{
		UIUtils.SetActive(monoData.goSelected, isSelect);
		float num = (isSelect ? 1f : 0.62f);
		UIUtils.SetActive(monoData.imgHasSkillBD.gameObject, !isSelect && _hasBD);
		UIUtils.SetActive(monoData.goHasSkillBDSelect, isSelect && _hasBD);
		UIUtils.SetImageAlpha(monoData.imgBg, num);
		monoData.txtUnlockLv.alpha = num;
	}
}
