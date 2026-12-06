using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;
using HttpProto;

namespace GameLogic.Model;

public class NoticeModel : IDataModel
{
	private List<ProtoData_NoticeData> _listGameNotice = new List<ProtoData_NoticeData>();

	private List<ProtoData_NoticeData> _listSystemNotice = new List<ProtoData_NoticeData>();

	private List<ProtoData_NoticeData> _listMaintainNotice = new List<ProtoData_NoticeData>();

	public void UpdateCommonNotices(List<ProtoData_NoticeData> newList)
	{
		if (newList == null)
		{
			return;
		}
		_listGameNotice.Clear();
		_listSystemNotice.Clear();
		for (int i = 0; i < newList.Count; i++)
		{
			if (newList.get_Item(i).classify == 1)
			{
				_listGameNotice.Add(newList.get_Item(i));
			}
			else if (newList.get_Item(i).classify == 2)
			{
				_listSystemNotice.Add(newList.get_Item(i));
			}
		}
	}

	public void UpdateMaintainNotices(List<ProtoData_NoticeData> newList)
	{
		if (newList == null)
		{
			return;
		}
		_listMaintainNotice.Clear();
		for (int i = 0; i < newList.Count; i++)
		{
			if (newList.get_Item(i).classify == 0)
			{
				_listMaintainNotice.Add(newList.get_Item(i));
			}
		}
	}

	public List<ProtoData_NoticeData> GetListGameNotice()
	{
		return _listGameNotice;
	}

	public List<ProtoData_NoticeData> GetListSystemNotice()
	{
		return _listSystemNotice;
	}

	public List<ProtoData_NoticeData> GetListMaintainNotice()
	{
		return _listMaintainNotice;
	}

	public ProtoData_NoticeData GetNotice(int noticeId)
	{
		ProtoData_NoticeData protoData_NoticeData = null;
		if (_listGameNotice != null)
		{
			for (int i = 0; i < _listGameNotice.Count; i++)
			{
				if (_listGameNotice.get_Item(i).ID == noticeId)
				{
					protoData_NoticeData = _listGameNotice.get_Item(i);
					break;
				}
			}
		}
		if (protoData_NoticeData == null && _listSystemNotice != null)
		{
			for (int j = 0; j < _listSystemNotice.Count; j++)
			{
				if (_listSystemNotice.get_Item(j).ID == noticeId)
				{
					protoData_NoticeData = _listSystemNotice.get_Item(j);
					break;
				}
			}
		}
		if (protoData_NoticeData == null && _listMaintainNotice != null)
		{
			for (int k = 0; k < _listMaintainNotice.Count; k++)
			{
				if (_listMaintainNotice.get_Item(k).ID == noticeId)
				{
					protoData_NoticeData = _listMaintainNotice.get_Item(k);
					break;
				}
			}
		}
		return protoData_NoticeData;
	}

	public void Reset()
	{
		_listGameNotice.Clear();
		_listSystemNotice.Clear();
	}

	public void Dispose()
	{
		_listGameNotice.Clear();
		_listSystemNotice.Clear();
		_listGameNotice = null;
		_listSystemNotice = null;
	}
}
