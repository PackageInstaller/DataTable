using System.Collections.Generic;
using CSnap.Client;
using CSnap.Setting;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;

namespace Model;

public class ModelUrgentNotices : ModelBase
{
	private List<UrgentNotice> _noticeList = new List<UrgentNotice>();

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_UrgentNotice), On_SC_UrgentNotice);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_UrgentNotice), On_SC_UrgentNotice);
	}

	protected override void OnReset()
	{
		_noticeList.Clear();
	}

	public List<UrgentNotice> GetUrgentNotices()
	{
		List<UrgentNotice> list = new List<UrgentNotice>();
		long num = 0L;
		for (int i = 0; i < _noticeList.Count; i++)
		{
			UrgentNotice urgentNotice = _noticeList.get_Item(i);
			if (!(urgentNotice.Language != RuntimeSetting<LocalizationSetting>.inst.languageSelectType))
			{
				if (num == 0L)
				{
					num = Util.GetServerTimeStampMs();
				}
				if (num >= urgentNotice.StartTime && num <= urgentNotice.EndTime)
				{
					list.Add(urgentNotice);
				}
			}
		}
		return list;
	}

	private int NoticeSort(UrgentNotice a, UrgentNotice b)
	{
		if (a.Order != b.Order)
		{
			return a.Order - b.Order;
		}
		if (a.EndTime != b.EndTime)
		{
			return (int)(a.EndTime - b.EndTime);
		}
		return 0;
	}

	private void On_SC_UrgentNotice(IMessage message)
	{
		SC_UrgentNotice sC_UrgentNotice = (SC_UrgentNotice)message;
		if (sC_UrgentNotice != null)
		{
			_noticeList.Clear();
			for (int i = 0; i < sC_UrgentNotice.UrgentNoticeList.Count; i++)
			{
				UrgentNotice item = sC_UrgentNotice.UrgentNoticeList.get_Item(i);
				_noticeList.Add(item);
			}
			_noticeList.Sort(NoticeSort);
			Signals.Get<UpdateUrgentNoticesSignal>().Dispatch();
		}
	}
}
