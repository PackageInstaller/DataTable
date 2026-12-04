using System.Collections;
using cfg.common;

namespace CSnap.Client;

public class TestTowerItem : AUISelectLoopCell
{
	private MonoTestTowerItem monoData;

	private TowerMain data;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoTestTowerItem>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (dataList != null && dataList.Count > index)
		{
			bool flag = false;
			if (_selectHandler != null)
			{
				flag = _selectHandler.CheckIsSelect(index);
			}
			data = (TowerMain)dataList.get_Item(index);
			UIUtils.SetActive(monoData.normalRoot.gameObject, !flag);
			UIUtils.SetActive(monoData.isOnRoot.gameObject, flag);
			monoData.txtIndex1.SetText($".{data.Id}");
			monoData.txtTitle1.SetText((uint)data.TowerName);
			monoData.txtIndex2.SetText($".{data.Id}");
			monoData.txtTitle2.SetText((uint)data.TowerName);
		}
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		UIUtils.SetActive(monoData.normalRoot.gameObject, !isSelect);
		UIUtils.SetActive(monoData.isOnRoot.gameObject, isSelect);
	}
}
