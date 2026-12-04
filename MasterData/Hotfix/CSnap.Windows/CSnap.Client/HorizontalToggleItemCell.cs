using System.Collections;

namespace CSnap.Client;

public class HorizontalToggleItemCell : AUISelectLoopCell
{
	private MonoBDCompTopTabCell _monoData;

	private CommonTabData _data;

	public override void OnInitCell()
	{
		base.OnInitCell();
		_monoData = gameObject.GetComponent<MonoBDCompTopTabCell>();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		UIUtils.SetActive(_monoData.goLine, index > 0);
		_data = (CommonTabData)dataList.get_Item(index);
		_monoData.txtName.SetText(_data.titleTxt);
		_monoData.txtNameOn.SetText(_data.titleTxt);
		UIUtils.SetActive(_monoData.goRootNormal, !IsSelect);
		UIUtils.SetActive(_monoData.goRootOn, IsSelect);
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		UIUtils.SetActive(_monoData.goRootNormal, !isSelect);
		UIUtils.SetActive(_monoData.goRootOn, isSelect);
	}

	public void RefreshRedDot()
	{
	}
}
