using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class LibraryBookStore : BaseStore
{
	private Dictionary<uint, LibraryBookItem> m_itemDic = new Dictionary<uint, LibraryBookItem>();

	public Dictionary<uint, LibraryBookItem> ItemDic => m_itemDic;

	public void ReqGetBook(uint bookId, uint getType, OnNetMsgCallback callback = null)
	{
	}

	public void ReqBookRead(List<uint> bookIds, OnNetMsgCallback callback = null)
	{
		if (bookIds != null && bookIds.Count != 0)
		{
			ReadHandbookId readHandbookId = ProtoFactory.Get<ReadHandbookId>();
			readHandbookId.bookIds = bookIds.ToArray();
			NetManager.SendMessage(CSProtoIDType.CSProtoReadHandbookRead, readHandbookId, (int errorCode, object msgData) =>
			{
				callback?.Invoke(errorCode, msgData);
			});
		}
	}

	public void ReqBookReadBySeriesId(int seriesId)
	{
		TDLibrarySeries data = TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetData(seriesId);
		if (data == null || data.subId == null)
		{
			return;
		}
		List<uint> list = new List<uint>();
		foreach (int item in data.subId)
		{
			if (IsLibraryBookUnReaded(item))
			{
				list.Add((uint)item);
			}
		}
		if (list.Count != 0)
		{
			ReqBookRead(list);
		}
	}

	public void OnSyncBookInfo(int errorCode, SCReadHandbookInfoSync msgData)
	{
		if (errorCode > 0 || msgData == null || msgData.infos == null)
		{
			return;
		}
		foreach (ReadHandbookInfo info in msgData.infos)
		{
			if (msgData.sendType == 1 && !IsLibraryBookCollect((int)info.bookId))
			{
				AzurWorld.FlymsgManager.Enqueue("libraryBook_flyMsg", (int)info.bookId);
			}
			if (m_itemDic.TryGetValue(info.bookId, out var value))
			{
				value.BookState = info.bookState;
				continue;
			}
			value = new LibraryBookItem
			{
				ItemId = info.bookId,
				BookState = info.bookState
			};
			m_itemDic.Add(info.bookId, value);
		}
		EventAdapter<ELibraryBookStoreEvent>.instance?.Dispatch(ELibraryBookStoreEvent.LibraryBookChange);
	}

	public void OnSyncBookReddotInfo(int errorCode, ReadHandbookId msgData)
	{
		if (errorCode > 0 || msgData == null || msgData.bookIds == null || msgData.bookIds.Length == 0)
		{
			return;
		}
		uint[] bookIds = msgData.bookIds;
		foreach (uint key in bookIds)
		{
			if (m_itemDic.TryGetValue(key, out var value))
			{
				value.BookState = 1u;
			}
		}
		EventAdapter<ELibraryBookStoreEvent>.instance?.Dispatch(ELibraryBookStoreEvent.LibraryBookChange);
	}

	public Dictionary<uint, LibraryBookItem> GetAllItem()
	{
		return m_itemDic;
	}

	public bool IsLibraryBookCollect(int id)
	{
		return m_itemDic.ContainsKey((uint)id);
	}

	public bool IsLibraryBookUnReaded(int id)
	{
		if (m_itemDic.TryGetValue((uint)id, out var value))
		{
			return value.BookState == 0;
		}
		return false;
	}

	public LibraryBookItem GetDataById(int id)
	{
		m_itemDic.TryGetValue((uint)id, out var value);
		return value;
	}

	public int GetSeriesCollectedCount(int seriesId)
	{
		TDLibrarySeries data = TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetData(seriesId);
		if (data == null || data.subId == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in data.subId)
		{
			if (IsLibraryBookCollect(item))
			{
				num++;
			}
		}
		return num;
	}

	public bool IsSeriesAnyCollected(int seriesId)
	{
		return GetSeriesCollectedCount(seriesId) > 0;
	}

	public bool IsSeriesContainNew(int seriesId)
	{
		TDLibrarySeries data = TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetData(seriesId);
		if (data == null || data.subId == null)
		{
			return false;
		}
		foreach (int item in data.subId)
		{
			if (IsLibraryBookUnReaded(item))
			{
				return true;
			}
		}
		return false;
	}

	public int GetCollectProcess(int seriesId)
	{
		TDLibrarySeries data = TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetData(seriesId);
		if (data == null || data.subId == null)
		{
			return 17;
		}
		int count = data.subId.Count;
		int seriesCollectedCount = GetSeriesCollectedCount(seriesId);
		if (count == seriesCollectedCount)
		{
			return 15;
		}
		if (seriesCollectedCount != 0)
		{
			return 16;
		}
		return 17;
	}

	public void GetBranchCollectProcess(int branchId, out int collectedNum, out int totalNum)
	{
		collectedNum = 0;
		totalNum = 0;
		TDLibraryBranch data = TDBaseTable<TDLibraryBranchTable, TDLibraryBranch, int>.GetData(branchId);
		if (data == null || data.seriesId == null)
		{
			return;
		}
		foreach (int item in data.seriesId)
		{
			TDLibrarySeries data2 = TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetData(item);
			if (data2 == null || data2.subId == null)
			{
				MJLogWarning(item);
				continue;
			}
			totalNum += data2.subId.Count;
			collectedNum += GetSeriesCollectedCount(item);
		}
	}

	public void GetTotalCollectProcess(out int collectedNum, out int totalNum)
	{
		collectedNum = 0;
		totalNum = 0;
		foreach (int branchId in TDLibraryBranchTable.GetBranchIdList())
		{
			GetBranchCollectProcess(branchId, out var collectedNum2, out var totalNum2);
			collectedNum += collectedNum2;
			totalNum += totalNum2;
		}
	}

	public int GetTotalCollectedNum()
	{
		GetTotalCollectProcess(out var collectedNum, out var _);
		return collectedNum;
	}

	public int GetTotalBookNum()
	{
		GetTotalCollectProcess(out var _, out var totalNum);
		return totalNum;
	}

	private void MJLogWarning(int seriesId)
	{
	}

	public static LibraryBookStore GetStore()
	{
		return StoreManager.GetStore<LibraryBookStore>();
	}

	public override void Initialize()
	{
		if (EventAdapter<ELibraryBookStoreEvent>.instance == null)
		{
			EventAdapter<ELibraryBookStoreEvent>.CreateInstance();
		}
		if (m_itemDic == null)
		{
			m_itemDic = new Dictionary<uint, LibraryBookItem>();
		}
	}

	public override void Clear()
	{
		m_itemDic?.Clear();
	}
}
