using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCGuideUpdate : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__subId;

	private bool? __pbn__complete;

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

	[ProtoMember(2, Name = "sub_id")]
	public uint subId
	{
		get
		{
			return __pbn__subId.GetValueOrDefault();
		}
		set
		{
			__pbn__subId = value;
		}
	}

	[ProtoMember(3, Name = "complete")]
	public bool complete
	{
		get
		{
			return __pbn__complete == true;
		}
		set
		{
			__pbn__complete = value;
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

	public void SetSubId(uint subId)
	{
		if (!ProtoPoolBase.CheckDefault(subId))
		{
			this.subId = subId;
		}
	}

	public bool ShouldSerializeSubId()
	{
		return __pbn__subId.HasValue;
	}

	public void ResetSubId()
	{
		__pbn__subId = null;
	}

	public void SetComplete(bool complete)
	{
		if (!ProtoPoolBase.CheckDefault(complete))
		{
			this.complete = complete;
		}
	}

	public bool ShouldSerializeComplete()
	{
		return __pbn__complete.HasValue;
	}

	public void ResetComplete()
	{
		__pbn__complete = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetSubId();
		ResetComplete();
	}
}
