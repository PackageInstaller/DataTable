using System.Collections;
using cfg.common;

namespace CSnap.Client;

public class RoleWeaponTypeInfoItem : AUISelectLoopCell
{
	private MonoRoleWeaponTypeInfoItem _monoData;

	private RoleType _typeCfg;

	private bool _isSelect;

	private UIButton _btn;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoRoleWeaponTypeInfoItem>();
		}
		if (_btn == null)
		{
			_btn = gameObject.GetComponent<UIButton>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (dataList != null && dataList.Count > index)
		{
			_typeCfg = (RoleType)dataList.get_Item(index);
			bool isSelect = false;
			if (_selectHandler != null)
			{
				isSelect = (_selectHandler as UISelectScrollView).CheckIsSelect(index);
			}
			RefreshCellData();
			OnSelected(isSelect);
		}
	}

	private void RefreshCellData()
	{
		UIUtils.SetImageAsync(_typeCfg.TypeIcon, _monoData.imgWeaponIcon);
		_monoData.txtName.SetText((uint)_typeCfg.Type);
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		_isSelect = isSelect;
		RefreshTabSelectStatus();
	}

	private void RefreshTabSelectStatus()
	{
		_btn.interactable = !_isSelect;
	}
}
