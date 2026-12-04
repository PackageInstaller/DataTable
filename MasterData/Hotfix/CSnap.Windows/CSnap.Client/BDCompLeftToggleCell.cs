using Model;
using cfg.common;

namespace CSnap.Client;

public class BDCompLeftToggleCell : TabBtnSelectLoopCell
{
	private MonoBDCompLeftToggleItem _monoData;

	private ModelRole _modelRole;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoBDCompLeftToggleItem>();
		}
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		UIUtils.SetActive(_monoData.goSel, isSelect);
	}

	public override void RefreshTitle(string titleTxt)
	{
		_monoData.txtTitle.SetText(titleTxt);
	}

	public override void SetShowRedDot(bool isShow)
	{
		_monoData.reddotNew.SetShowRedDot(isShow);
	}

	public override void UnbindRedDotitem()
	{
		_monoData.reddotNew.UnbindRedDot();
	}

	public override void BindRedDotItem()
	{
		_monoData.reddotNew.SetCustomRefreshFunc(tabData.redCustomRefreshFunc);
		_monoData.reddotNew.BindRedDot(tabData.redDot, tabData.redParam);
	}

	public override void RefreshByCustom(CommonTabData data, int index)
	{
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(data.index);
		UIUtils.SetImageAsync(PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId).SIcon, _monoData.imgRoleHeadIcon);
		bool flag = _modelRole.TryGetRole(data.index, out var _);
		UIUtils.SetActive(_monoData.goLock, !flag);
	}
}
