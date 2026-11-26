using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeOrderReplace : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private uint? __pbn__newGuid;

	[ProtoMember(1, Name = "guid")]
	public uint guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(2, Name = "new_guid")]
	public uint newGuid
	{
		get
		{
			return __pbn__newGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__newGuid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(uint guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetNewGuid(uint newGuid)
	{
		if (!ProtoPoolBase.CheckDefault(newGuid))
		{
			this.newGuid = newGuid;
		}
	}

	public bool ShouldSerializeNewGuid()
	{
		return __pbn__newGuid.HasValue;
	}

	public void ResetNewGuid()
	{
		__pbn__newGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetNewGuid();
	}
}
