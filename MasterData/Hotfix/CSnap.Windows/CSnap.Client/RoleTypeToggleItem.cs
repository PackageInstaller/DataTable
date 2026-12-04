using System.Collections;

namespace CSnap.Client;

public class RoleTypeToggleItem : AUISelectLoopCell
{
	private MonoRoleTypeToggleItem monoData;

	private CommonTabData _typeCfg;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoRoleTypeToggleItem>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (dataList != null && dataList.Count > index)
		{
			_typeCfg = (CommonTabData)dataList.get_Item(index);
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
		bool flag = _typeCfg.cfgId == 0;
		bool flag2 = _typeCfg.cfgId != 0;
		UIUtils.SetActive(monoData.txtNormalAll.gameObject, flag);
		UIUtils.SetActive(monoData.txtSelectedAll.gameObject, flag);
		UIUtils.SetActive(monoData.imgSelectedIcon.gameObject, flag2);
		UIUtils.SetActive(monoData.imgNormalIcon.gameObject, flag2);
		if (flag2)
		{
			UIUtils.SetImageAsync(_typeCfg.iconId, monoData.imgNormalIcon);
			UIUtils.SetImageAsync(_typeCfg.iconId, monoData.imgSelectedIcon);
		}
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		UIUtils.SetActive(monoData.goNml, !isSelect);
		UIUtils.SetActive(monoData.goSel, isSelect);
	}
}
