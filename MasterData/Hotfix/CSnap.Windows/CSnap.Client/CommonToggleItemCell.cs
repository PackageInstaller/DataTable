using System.Collections;
using CSnap.Gameplay;
using Model;

namespace CSnap.Client;

public class CommonToggleItemCell : AUISelectLoopCell
{
	public string cellId = string.Empty;

	private MonoCommonToggleItem _monoData;

	private CommonTabData _cellData;

	private ModelRedDot _modelRedDot;

	private bool _isSelect;

	public override void OnInitCell()
	{
		base.OnInitCell();
		ModelFacade4All.GetModel<ModelRedDot>();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoCommonToggleItem>();
		}
		if (_modelRedDot == null)
		{
			_modelRedDot = ModelFacade4All.GetModel<ModelRedDot>();
		}
		_isSelect = false;
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		if (dataList != null && dataList.Count > index)
		{
			_cellData = (CommonTabData)dataList.get_Item(index);
			cellId = IntToStringCache.ToStringCached(_cellData.index);
			bool flag = false;
			if (_selectHandler != null)
			{
				flag = (_selectHandler as UISelectScrollView).CheckIsSelect(index);
			}
			UIUtils.SetActive(_monoData.gounselected, !flag);
			UIUtils.SetActive(_monoData.goselect, flag);
			_monoData.txtlabelunselected.SetText(_cellData.titleTxt);
			_monoData.txtlabelselect.SetText(_cellData.titleTxt);
			if (!string.IsNullOrEmpty(_cellData.redDot))
			{
				_modelRedDot.BindRedDotName(_cellData.redDot, OnRefreshRedDot, _cellData.redParam);
			}
			RefreshRedDot();
		}
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		if (!string.IsNullOrEmpty(_cellData.redDot))
		{
			_modelRedDot.UnbindRedDotName(_cellData.redDot, OnRefreshRedDot, _cellData.redParam);
		}
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		_isSelect = isSelect;
		UIUtils.SetActive(_monoData.gounselected, !_isSelect);
		UIUtils.SetActive(_monoData.goselect, _isSelect);
		RefreshRedDot();
	}

	public void RefreshRedDot()
	{
		if (_isSelect)
		{
			UIUtils.SetActive(_monoData.imgnew.gameObject, flag: false);
		}
		else if (!string.IsNullOrEmpty(_cellData.redDot))
		{
			int redDotNumByName = _modelRedDot.GetRedDotNumByName(_cellData.redDot, _cellData.redParam);
			UIUtils.SetActive(_monoData.imgnew.gameObject, redDotNumByName > 0);
		}
		else if (_cellData.redCustomRefreshFunc != null)
		{
			int num = _cellData.redCustomRefreshFunc(_cellData.index);
			_monoData.imgnew.gameObject.SetActive(num > 0);
		}
	}

	private void OnRefreshRedDot(int result, eRedDotType type)
	{
		RefreshRedDot();
	}
}
