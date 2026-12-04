using System.Collections;
using CSnap.Gameplay;
using Model;
using cfg.common;

namespace CSnap.Client;

public class RoleDetailsStrategyNumItem : AUISelectLoopCell
{
	private MonoRoleDetailsStrategyNumItem monoData;

	private ModelRole _modelRole;

	private RoleUpgradeData _roleUpgradeData;

	protected override void OnInit()
	{
		base.OnInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleDetailsStrategyNumItem>();
		}
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_roleUpgradeData = (RoleUpgradeData)dataList.get_Item(index);
		RoleGrade roleGrade = PbConfigManager.GetTables().TbRoleGrade.Get(_roleUpgradeData.roleId, _roleUpgradeData.grade);
		bool flag = _modelRole.TryGetRole(_roleUpgradeData.roleId, out var role) && _roleUpgradeData.grade == role.grade + 1;
		UIUtils.SetActive(monoData.goNext, flag);
		UIUtils.SetActive(monoData.goLabel, roleGrade.GradeReward.Count > 0);
		string text = IntToStringCache.ToStringCached(_roleUpgradeData.grade);
		monoData.txtNml.SetText(text);
		monoData.txtSel.SetText(text);
		SetSeleted(IsSelect);
	}

	public override void OnSelected(bool isSelect)
	{
		SetSeleted(isSelect);
	}

	private void SetSeleted(bool isSelect)
	{
		UIUtils.SetActive(monoData.goSel, isSelect);
		Signals.Get<RoleUpgradeSelectChanged>().Dispatch(_roleUpgradeData.grade);
	}
}
