using System.Collections;
using Model;
using cfg.common;

namespace CSnap.Client;

public class BDCompModeLeftCellItem : AUISelectLoopCell
{
	private MonoBDCompModeLeftCellItem _monoData;

	private CommonTabData _cellData;

	private ModelBDComp _modelBDComp;

	public override void OnInitCell()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoBDCompModeLeftCellItem>();
		}
		if (_modelBDComp == null)
		{
			_modelBDComp = ModelFacade4Lobby.GetModel<ModelBDComp>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		if (dataList != null && dataList.Count > index)
		{
			_cellData = (CommonTabData)dataList.get_Item(index);
			_monoData.txtTitle.SetText(_cellData.titleTxt);
			SkillPassiveTag skillPassiveTag = PbConfigManager.GetTables().TbSkillPassiveTag.Get(_cellData.iconId);
			if (skillPassiveTag != null)
			{
				UIUtils.SetColor(_monoData.imgQualityBg, skillPassiveTag.Color);
				UIUtils.SetImageAsync(skillPassiveTag.Icon, _monoData.imgIcon);
				UIUtils.SetActive(_monoData.goLock, _modelBDComp.GetIsBDModeLock(_cellData.index));
				RefreshSelected();
			}
		}
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		RefreshSelected();
	}

	public void RefreshSelected()
	{
		UIUtils.SetActive(_monoData.goSelect, IsSelect);
	}
}
