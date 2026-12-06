using Framework.Helper;
using Framework.Signal;
using HttpProto;

namespace GameLogic.UI;

public class UIComponent_noticeItemEditor : UIComponentBase
{
	public UILabel uiLabel_sort;

	public UILabel uiLabel_brief;

	private ProtoData_NoticeItemData _item;

	private int _sort;

	public override void Reset()
	{
		uiLabel_sort.text = string.Empty;
		uiLabel_brief.text = string.Empty;
	}

	public void CB_Edit()
	{
		Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_EditItem>()?.Invoke(_sort, _item);
	}

	public void CB_Delete()
	{
		Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_DeleteItem>()?.Invoke(_sort);
	}

	public void CB_Up()
	{
		Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_SetItemSort>()?.Invoke(_sort, -1);
	}

	public void CB_Down()
	{
		Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_SetItemSort>()?.Invoke(_sort, 1);
	}

	public void RefreshData(int sort, ProtoData_NoticeItemData item)
	{
		_sort = sort;
		_item = item;
		uiLabel_sort.text = (sort + 1).ToString();
		uiLabel_brief.text = _item.context;
	}
}
