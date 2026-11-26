using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCGachaHistoryNtf : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__totalCount;

	private ulong? __pbn__nextCursor;

	private bool? __pbn__hasMore;

	[ProtoMember(1, Name = "items")]
	public List<GachaHistoryItem> items { get; } = new List<GachaHistoryItem>();

	[ProtoMember(2, Name = "total_count")]
	public ulong totalCount
	{
		get
		{
			return __pbn__totalCount.GetValueOrDefault();
		}
		set
		{
			__pbn__totalCount = value;
		}
	}

	[ProtoMember(3, Name = "next_cursor")]
	public ulong nextCursor
	{
		get
		{
			return __pbn__nextCursor.GetValueOrDefault();
		}
		set
		{
			__pbn__nextCursor = value;
		}
	}

	[ProtoMember(4, Name = "has_more")]
	public bool hasMore
	{
		get
		{
			return __pbn__hasMore == true;
		}
		set
		{
			__pbn__hasMore = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTotalCount(ulong totalCount)
	{
		if (!ProtoPoolBase.CheckDefault(totalCount))
		{
			this.totalCount = totalCount;
		}
	}

	public bool ShouldSerializeTotalCount()
	{
		return __pbn__totalCount.HasValue;
	}

	public void ResetTotalCount()
	{
		__pbn__totalCount = null;
	}

	public void SetNextCursor(ulong nextCursor)
	{
		if (!ProtoPoolBase.CheckDefault(nextCursor))
		{
			this.nextCursor = nextCursor;
		}
	}

	public bool ShouldSerializeNextCursor()
	{
		return __pbn__nextCursor.HasValue;
	}

	public void ResetNextCursor()
	{
		__pbn__nextCursor = null;
	}

	public void SetHasMore(bool hasMore)
	{
		if (!ProtoPoolBase.CheckDefault(hasMore))
		{
			this.hasMore = hasMore;
		}
	}

	public bool ShouldSerializeHasMore()
	{
		return __pbn__hasMore.HasValue;
	}

	public void ResetHasMore()
	{
		__pbn__hasMore = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (GachaHistoryItem item in items)
		{
			if (item != null)
			{
				ProtoFactory.Recycle(item);
			}
		}
		items.Clear();
		ResetTotalCount();
		ResetNextCursor();
		ResetHasMore();
	}
}
