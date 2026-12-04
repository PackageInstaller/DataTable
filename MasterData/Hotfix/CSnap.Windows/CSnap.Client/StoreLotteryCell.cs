#define LOG_PUBLISH
using System.Collections;
using CSnap.Core;
using cfg.common;

namespace CSnap.Client;

public class StoreLotteryCell : AUISelectLoopCell
{
	private MonoStoreLotteryCell _monoData;

	private UIButton _btn;

	private int _id;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoStoreLotteryCell>();
		}
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		_id = (int)dataList.get_Item(index);
		GachaBox gachaBox = PbConfigManager.GetTables().TbGachaBox.Get(_id);
		if (gachaBox == null)
		{
			CSnapLogInstance.Error("tbGachaBox配置错误" + _id);
			return;
		}
		UIUtils.SetImageAsync(gachaBox.TabResourceID, _monoData.rawimgShowIcon);
		OnSelected(IsSelect);
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		_btn.interactable = !isSelect;
	}
}
