using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpEventRecord : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__completeCnt;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "complete_cnt")]
	public uint completeCnt
	{
		get
		{
			return __pbn__completeCnt.GetValueOrDefault();
		}
		set
		{
			__pbn__completeCnt = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetCompleteCnt(uint completeCnt)
	{
		if (!ProtoPoolBase.CheckDefault(completeCnt))
		{
			this.completeCnt = completeCnt;
		}
	}

	public bool ShouldSerializeCompleteCnt()
	{
		return __pbn__completeCnt.HasValue;
	}

	public void ResetCompleteCnt()
	{
		__pbn__completeCnt = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetCompleteCnt();
	}
}
