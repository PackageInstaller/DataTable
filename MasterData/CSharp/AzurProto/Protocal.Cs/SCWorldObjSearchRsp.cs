using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCWorldObjSearchRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__searchType;

	private uint? __pbn__duration;

	[ProtoMember(1, Name = "results")]
	public List<WorldObjSearchResult> results { get; } = new List<WorldObjSearchResult>();

	[ProtoMember(2, Name = "search_type")]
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

	[ProtoMember(3, Name = "duration")]
	public uint duration
	{
		get
		{
			return __pbn__duration.GetValueOrDefault();
		}
		set
		{
			__pbn__duration = value;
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

	public void SetDuration(uint duration)
	{
		if (!ProtoPoolBase.CheckDefault(duration))
		{
			this.duration = duration;
		}
	}

	public bool ShouldSerializeDuration()
	{
		return __pbn__duration.HasValue;
	}

	public void ResetDuration()
	{
		__pbn__duration = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (WorldObjSearchResult result in results)
		{
			if (result != null)
			{
				ProtoFactory.Recycle(result);
			}
		}
		results.Clear();
		ResetSearchType();
		ResetDuration();
	}
}
