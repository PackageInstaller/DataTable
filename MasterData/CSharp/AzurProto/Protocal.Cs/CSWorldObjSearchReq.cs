using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWorldObjSearchReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__searchType;

	private uint? __pbn__attributeFilter;

	private uint? __pbn__searchCount;

	private uint? __pbn__searchRange;

	[ProtoMember(1, Name = "search_type")]
	public uint searchType
	{
		get
		{
			return __pbn__searchType.GetValueOrDefault();
		}
		set
		{
			__pbn__searchType = value;
		}
	}

	[ProtoMember(2, Name = "attribute_filter")]
	public uint attributeFilter
	{
		get
		{
			return __pbn__attributeFilter.GetValueOrDefault();
		}
		set
		{
			__pbn__attributeFilter = value;
		}
	}

	[ProtoMember(3, Name = "search_count")]
	public uint searchCount
	{
		get
		{
			return __pbn__searchCount.GetValueOrDefault();
		}
		set
		{
			__pbn__searchCount = value;
		}
	}

	[ProtoMember(4, Name = "search_range")]
	public uint searchRange
	{
		get
		{
			return __pbn__searchRange.GetValueOrDefault();
		}
		set
		{
			__pbn__searchRange = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSearchType(uint searchType)
	{
		if (!ProtoPoolBase.CheckDefault(searchType))
		{
			this.searchType = searchType;
		}
	}

	public bool ShouldSerializeSearchType()
	{
		return __pbn__searchType.HasValue;
	}

	public void ResetSearchType()
	{
		__pbn__searchType = null;
	}

	public void SetAttributeFilter(uint attributeFilter)
	{
		if (!ProtoPoolBase.CheckDefault(attributeFilter))
		{
			this.attributeFilter = attributeFilter;
		}
	}

	public bool ShouldSerializeAttributeFilter()
	{
		return __pbn__attributeFilter.HasValue;
	}

	public void ResetAttributeFilter()
	{
		__pbn__attributeFilter = null;
	}

	public void SetSearchCount(uint searchCount)
	{
		if (!ProtoPoolBase.CheckDefault(searchCount))
		{
			this.searchCount = searchCount;
		}
	}

	public bool ShouldSerializeSearchCount()
	{
		return __pbn__searchCount.HasValue;
	}

	public void ResetSearchCount()
	{
		__pbn__searchCount = null;
	}

	public void SetSearchRange(uint searchRange)
	{
		if (!ProtoPoolBase.CheckDefault(searchRange))
		{
			this.searchRange = searchRange;
		}
	}

	public bool ShouldSerializeSearchRange()
	{
		return __pbn__searchRange.HasValue;
	}

	public void ResetSearchRange()
	{
		__pbn__searchRange = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSearchType();
		ResetAttributeFilter();
		ResetSearchCount();
		ResetSearchRange();
	}
}
