using HttpProto;

namespace GameLogic.UI;

public abstract class UIComponent_noticeItem : UIComponentBase
{
	protected ProtoData_NoticeItemData _item;

	public NoticeItemTag ItemTag { get; private set; }

	public int Sort { get; set; }

	public abstract void RefreshBrief();

	public abstract void RefreshBanner();

	public abstract void RefreshEndings();

	public virtual void RefreshData(int sort, ProtoData_NoticeItemData item)
	{
		_item = item;
		Sort = sort;
		if (_item != null)
		{
			ItemTag = (NoticeItemTag)_item.item_tag;
		}
		else
		{
			ItemTag = NoticeItemTag.Banner;
		}
	}
}
